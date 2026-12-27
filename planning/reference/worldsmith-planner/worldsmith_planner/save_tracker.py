"""Track WorldSmith save progress for each theme's 22 runbook steps.

Usage:
    python -m worldsmith_planner.save_tracker status [theme]
    python -m worldsmith_planner.save_tracker mark <theme> <step> [<step> ...]
    python -m worldsmith_planner.save_tracker unmark <theme> <step>
    python -m worldsmith_planner.save_tracker reset <theme>

Progress is stored in saved_items/<theme>/save_progress.json.
"""

from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path

from .theme_registry import ROOT, get_theme, load_themes

PROGRESS_NAME = "save_progress.json"


def _steps_for(t: dict) -> list[str]:
    runbook = ROOT / t["runbook"]
    if not runbook.is_file():
        runbook = ROOT / t["folder"] / "runbook.md"
    text = runbook.read_text(encoding="utf-8")
    return re.findall(r"^### (Step \d+)", text, re.M)


def _progress_file(t: dict) -> Path:
    return ROOT / t["folder"] / PROGRESS_NAME


def load_progress(t: dict) -> dict:
    p = _progress_file(t)
    if p.is_file():
        try:
            return json.loads(p.read_text(encoding="utf-8"))
        except json.JSONDecodeError:
            pass
    return {"theme": t["theme"], "done": []}


def save_progress(t: dict, data: dict) -> None:
    data["theme"] = t["theme"]
    data["done"] = sorted(set(int(x) for x in data.get("done", [])))
    data["total"] = len(_steps_for(t))
    _progress_file(t).write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")


def show(t: dict) -> None:
    steps = _steps_for(t)
    data = load_progress(t)
    done = set(int(x) for x in data.get("done", []))
    total = len(steps)
    pct = int(round(100 * len(done) / total)) if total else 0
    print(f"{t.get('name', t['theme'])}: {len(done)} of {total} steps done ({pct}%)")
    line = []
    for i in range(1, total + 1):
        line.append(f"[{'x' if i in done else ' '}] {i}")
    for i in range(0, len(line), 11):
        print("  " + "  ".join(line[i:i + 11]))
    todo = [i for i in range(1, total + 1) if i not in done]
    if todo:
        print(f"  Next step: {todo[0]}")
    else:
        print("  All steps done.")


def main(argv: list[str] | None = None) -> int:
    p = argparse.ArgumentParser(prog="save_tracker")
    sub = p.add_subparsers(dest="cmd", required=True)
    s = sub.add_parser("status")
    s.add_argument("theme", nargs="?")
    m = sub.add_parser("mark")
    m.add_argument("theme")
    m.add_argument("steps", nargs="+", type=int)
    u = sub.add_parser("unmark")
    u.add_argument("theme")
    u.add_argument("steps", nargs="+", type=int)
    r = sub.add_parser("reset")
    r.add_argument("theme")
    args = p.parse_args(argv)

    if args.cmd == "status":
        themes = load_themes() if not args.theme else [get_theme(args.theme)]
        for t in themes:
            show(t)
        return 0

    t = get_theme(args.theme)
    steps = _steps_for(t)
    total = len(steps)
    data = load_progress(t)
    done = set(int(x) for x in data.get("done", []))

    if args.cmd == "mark":
        bad = [x for x in args.steps if x < 1 or x > total]
        if bad:
            print(f"step out of range 1..{total}: {bad}")
            return 1
        done.update(args.steps)
    elif args.cmd == "unmark":
        done.difference_update(args.steps)
    elif args.cmd == "reset":
        done.clear()

    data["done"] = sorted(done)
    save_progress(t, data)
    show(t)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
