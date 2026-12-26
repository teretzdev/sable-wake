"""HTTP web server for the local worldsmith-planner UI.

Serves a local browser interface on 127.0.0.1 that calls the Planner backend.
Everything runs on this machine: no website, no login, no external call.
"""

from __future__ import annotations

import json
import mimetypes
import threading
from http.server import ThreadingHTTPServer, BaseHTTPRequestHandler
from pathlib import Path
from typing import Optional, Dict, Any

from .catalog import GeneratorCatalog
from .models import ImageRef, Choice, Plan
from .planner import Planner, OllamaLLM
from .adapter import WorldsmithAdapter

# In-memory plan store (plan_id -> Plan).  Simple, no persistence needed.
_PLANS: Dict[str, Plan] = {}
_PLANS_LOCK = threading.Lock()

WEB_DIR = Path(__file__).parent / "web"


class _Handler(BaseHTTPRequestHandler):
    """Request handler: static file serving + JSON API."""

    def log_message(self, format, *args):  # silence default stderr logging
        return

    # -- routing ------------------------------------------------------- #
    def do_GET(self):
        path = self.path.split("?", 1)[0]
        if path == "/" or path == "/index.html":
            self._serve_file(WEB_DIR / "index.html", "text/html")
        elif path == "/style.css":
            self._serve_file(WEB_DIR / "style.css", "text/css")
        elif path == "/app.js":
            self._serve_file(WEB_DIR / "app.js", "application/javascript")
        elif path == "/api/generators":
            self._api_generators()
        elif path == "/api/plans":
            self._api_list_plans()
        elif path.startswith("/api/plan/"):
            plan_id = path.rsplit("/", 1)[-1]
            self._api_get_plan(plan_id)
        else:
            self._send(404, {"error": "not found"})

    def do_POST(self):
        path = self.path.split("?", 1)[0]
        if path == "/api/plan":
            self._api_plan()
        elif path == "/api/export":
            self._api_export()
        else:
            self._send(404, {"error": "not found"})

    # -- static files -------------------------------------------------- #
    def _serve_file(self: "_Handler", file_path: Path, content_type: str):
        try:
            data = file_path.read_bytes()
        except FileNotFoundError:
            self._send(404, {"error": "file not found"})
            return
        self.send_response(200)
        self.send_header("Content-Type", content_type)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    # -- JSON helpers -------------------------------------------------- #
    def _read_body(self) -> bytes:
        length = int(self.headers.get("Content-Length", 0))
        return self.rfile.read(length) if length else b""

    def _send(self, code: int, obj: Any):
        body = json.dumps(obj).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    # -- API: generators ----------------------------------------------- #
    def _api_generators(self):
        catalog = GeneratorCatalog()
        gens = []
        for g in catalog.entries:
            gens.append({
                "name": g.name,
                "description": g.description,
                "accepts_images": g.accepts_images,
                "accepts_library": g.accepts_library,
                "output_sections": g.typical_output_sections,
                "example_prompts": g.example_prompts,
            })
        self._send(200, {"generators": gens})

    # -- API: list plans ----------------------------------------------- #
    def _api_list_plans(self):
        with _PLANS_LOCK:
            items = [
                {"id": pid, "goal": p.goal, "created_at": p.created_at,
                 "requirements": len(p.requirements)}
                for pid, p in _PLANS.items()
            ]
        items.sort(key=lambda x: x["created_at"], reverse=True)
        self._send(200, {"plans": items})

    # -- API: plan a goal ---------------------------------------------- #
    def _api_plan(self):
        try:
            data = json.loads(self._read_body().decode("utf-8"))
        except Exception:
            self._send(400, {"error": "invalid JSON body"})
            return

        goal = data.get("goal", "").strip()
        if not goal:
            self._send(400, {"error": "goal is required"})
            return

        backend = data.get("backend", "ollama")
        model = data.get("model", "qwen3.5:4b")

        images = [ImageRef(path=i["path"], purpose=i.get("purpose", "reference"),
                           mime=i.get("mime", "image/png"))
                  for i in data.get("images", [])]
        choices = [Choice(id=c["id"], label=c["label"], value=c.get("value", ""))
                   for c in data.get("choices", [])]

        catalog = GeneratorCatalog()
        llm = OllamaLLM(model=model) if backend == "ollama" else None
        planner = Planner(catalog=catalog, llm=llm, prefer_llm=(backend == "ollama"))

        try:
            result = planner.plan(goal=goal, images=images, choices=choices)
        except Exception as exc:  # planner falls back internally; belt-and-braces
            try:
                result = planner.plan(goal=goal, images=images, choices=choices)
            except Exception as exc2:
                self._send(500, {"error": str(exc2)})
                return

        plan = result.plan
        with _PLANS_LOCK:
            _PLANS[plan.id] = plan

        adapter = WorldsmithAdapter(catalog=catalog)
        payloads = adapter.plan_payloads(plan)

        self._send(200, {
            "plan_id": plan.id,
            "backend": result.backend,
            "goal": plan.goal,
            "requirements": [r.to_dict() for r in plan.requirements],
            "order": plan.order,
            "payloads": [p.to_dict() for p in payloads],
        })

    # -- API: get a stored plan ---------------------------------------- #
    def _api_get_plan(self, plan_id: str):
        with _PLANS_LOCK:
            plan = _PLANS.get(plan_id)
        if not plan:
            self._send(404, {"error": "plan not found"})
            return
        adapter = WorldsmithAdapter()
        self._send(200, {
            "plan": plan.to_dict(),
            "payloads": [p.to_dict() for p in adapter.plan_payloads(plan)],
        })

    # -- API: export plan + runbook ------------------------------------ #
    def _api_export(self):
        try:
            data = json.loads(self._read_body().decode("utf-8"))
        except Exception:
            self._send(400, {"error": "invalid JSON body"})
            return

        plan_id = data.get("plan_id")
        out_path = data.get("out")
        runbook_path = data.get("runbook")
        if not plan_id or not out_path:
            self._send(400, {"error": "plan_id and out are required"})
            return

        with _PLANS_LOCK:
            plan = _PLANS.get(plan_id)
        if not plan:
            self._send(404, {"error": "plan not found"})
            return

        adapter = WorldsmithAdapter()
        try:
            Path(out_path).write_text(adapter.plan_to_json(plan), encoding="utf-8")
            wrote = {"plan": out_path}
            if runbook_path:
                Path(runbook_path).write_text(
                    adapter.emit_runbook(plan).to_markdown(), encoding="utf-8")
                wrote["runbook"] = runbook_path
        except Exception as exc:
            self._send(500, {"error": str(exc)})
            return
        self._send(200, wrote)


def start_server(host: str = "127.0.0.1", port: int = 8765):
    """Start the web UI server.  Blocks until interrupted."""
    server = ThreadingHTTPServer((host, port), _Handler)
    print(f"worldsmith-planner UI: http://{host}:{port}")
    try:
        server.serve_forever()
    except KeyboardInterrupt:
        pass
    finally:
        server.server_close()


def start_server_background(host: str = "127.0.0.1", port: int = 8765):
    """Start the server in a background daemon thread.  Returns the thread."""
    t = threading.Thread(target=start_server, args=(host, port), daemon=True)
    t.start()
    return t
