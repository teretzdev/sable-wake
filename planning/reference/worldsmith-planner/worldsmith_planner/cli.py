"""Command-line interface for worldsmith-planner.

Usage:
    wsplan list-generators
    wsplan plan --goal "..." [--image path:purpose ...] [--choice id=label=value ...] [--backend ollama|rules] [--out plan.json] [--runbook runbook.md]
"""

from __future__ import annotations

import argparse
import sys
from pathlib import Path
from typing import List, Optional

from .catalog import GeneratorCatalog
from .models import ImageRef, Choice
from .planner import Planner, OllamaLLM
from .adapter import WorldsmithAdapter
from . import server


def _parse_image(s: str) -> ImageRef:
    # format: path[:purpose[:mime]]
    parts = s.split(":")
    path = parts[0]
    purpose = parts[1] if len(parts) > 1 and parts[1] else "reference"
    mime = parts[2] if len(parts) > 2 and parts[2] else "image/png"
    return ImageRef(path=path, purpose=purpose, mime=mime)


def _parse_choice(s: str) -> Choice:
    # format: id=label=value  (value may contain '='; split first two only)
    head, _, value = s.partition("=")
    id_, _, label = head.partition("=")
    return Choice(id=id_ or "c1", label=label or id_, value=value)


def build_parser() -> argparse.ArgumentParser:
    p = argparse.ArgumentParser(prog="wsplan", description="Plan Worldsmith asset generation from goals.")
    sub = p.add_subparsers(dest="command", required=True)

    p_list = sub.add_parser("list-generators", help="List Worldsmith generators and their settings.")
    p_list.set_defaults(func=_cmd_list_generators)

    p_server = sub.add_parser("server", help="Start the web UI server (localhost).")
    p_server.add_argument("--host", default="127.0.0.1", help="Bind host (default 127.0.0.1).")
    p_server.add_argument("--port", type=int, default=8765, help="Bind port (default 8765).")
    p_server.set_defaults(func=_cmd_server)

    p_plan = sub.add_parser("plan", help="Decompose a goal into Worldsmith requirements.")
    p_plan.add_argument("--goal", required=True, help="Goal text to decompose.")
    p_plan.add_argument("--goal-file", help="Read goal text from a file.")
    p_plan.add_argument("--image", action="append", default=[],
                        help="Image as path[:purpose[:mime]]. Repeatable.")
    p_plan.add_argument("--choice", action="append", default=[],
                        help="Choice as id=label=value. Repeatable.")
    p_plan.add_argument("--backend", choices=["ollama", "rules"], default="ollama",
                        help="Decomposition backend (default ollama; falls back to rules).")
    p_plan.add_argument("--model", default="qwen3.5:4b", help="Ollama model name.")
    p_plan.add_argument("--out", help="Write plan JSON to this file.")
    p_plan.add_argument("--runbook", help="Write human runbook markdown to this file.")
    p_plan.add_argument("--no-llm-fallback", action="store_true",
                        help="Fail instead of falling back to rules when Ollama is down.")
    p_plan.set_defaults(func=_cmd_plan)

    return p


def _cmd_list_generators(args) -> int:
    catalog = GeneratorCatalog()
    print("Worldsmith generators:")
    for g in catalog.entries:
        secs = ", ".join(catalog.output_sections(g.name)) or "(default)"
        print(f"  - {g.name}: {g.description}")
        print(f"      accepts_images={g.accepts_images}, accepts_library={g.accepts_library}")
        print(f"      output_sections: {secs}")
    return 0


def _cmd_server(args) -> int:
    server.start_server(host=args.host, port=args.port)
    return 0


def _cmd_plan(args) -> int:
    goal = args.goal
    if args.goal_file:
        goal = Path(args.goal_file).read_text(encoding="utf-8").strip()

    images = [_parse_image(s) for s in args.image]
    choices = [_parse_choice(s) for s in args.choice]

    catalog = GeneratorCatalog()
    llm = None
    if args.backend == "ollama":
        llm = OllamaLLM(model=args.model)

    planner = Planner(catalog=catalog, llm=llm, prefer_llm=(args.backend == "ollama"))
    try:
        result = planner.plan(goal=goal, images=images, choices=choices)
    except Exception as exc:
        if args.no_llm_fallback:
            print(f"ERROR: {exc}", file=sys.stderr)
            return 1
        # planner already falls back internally; this is a belt-and-braces.
        result = planner.plan(goal=goal, images=images, choices=choices)

    plan = result.plan
    print(f"Backend: {result.backend}")
    print(f"Goal: {plan.goal}")
    print(f"Requirements: {len(plan.requirements)}")
    print("Execution order:")
    for i, rid in enumerate(plan.order, 1):
        r = plan.requirement_by_id(rid)
        print(f"  {i}. {rid} [{r.generator}] priority={r.priority} deps={r.depends_on}")
        print(f"     prompt: {r.input_prompt[:100]}")

    adapter = WorldsmithAdapter(catalog=catalog)
    runbook = adapter.emit_runbook(plan)

    if args.out:
        Path(args.out).write_text(adapter.plan_to_json(plan), encoding="utf-8")
        print(f"Wrote plan JSON to {args.out}")
    if args.runbook:
        Path(args.runbook).write_text(runbook.to_markdown(), encoding="utf-8")
        print(f"Wrote runbook to {args.runbook}")
    if not args.out and not args.runbook:
        print("\n--- Runbook ---")
        print(runbook.to_markdown())
    return 0


def main(argv: Optional[List[str]] = None) -> int:
    parser = build_parser()
    args = parser.parse_args(argv)
    return args.func(args)


if __name__ == "__main__":
    raise SystemExit(main())
