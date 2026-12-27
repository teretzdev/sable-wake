"""Run all three theme self-checks, the offline audit and print one pass/fail table.

Usage:
    python -m worldsmith_planner.check_all

Exit code 0 = every theme passed and nothing needs the website, 1 = otherwise.
"""

from __future__ import annotations

import os
import re
import subprocess
import sys
from pathlib import Path

from .theme_registry import ROOT, SELFCHECKS, load_themes

SUMMARY = re.compile(r"SELF-CHECK (PASSED|FAILED): .*?(\d+) of (\d+)")
TOTAL = re.compile(r"SELF-CHECK (?:PASSED|FAILED): (\d+) of (\d+)")

# Text that belongs to the old online flow. Nothing shipped may contain it.
BANNED = [
    "worldsmith.io",
    "My Creations",
    "Saved Items",
    "playwright",
    "browser_driver",
    "How to run in Worldsmith",
    "after login",
    "log in yourself",
    "worldsmith_save_path",
]
SKIP_DIRS = {
    ".git", ".venv", ".thoth", ".session", "__pycache__", "build", "dist",
    "tests", "notes", "renders", "world", "3d",
}
SKIP_REL = {"worldsmith_planner/check_all.py"}
SKIP_SUFFIX = {".glb", ".pdf", ".png", ".jpg", ".jpeg", ".ico", ".pyc", ".lock"}


def offline_audit() -> list[str]:
    """Return every shipped file that still mentions the website or a browser driver."""
    hits: list[str] = []
    for dirpath, dirnames, filenames in os.walk(ROOT):
        dirnames[:] = [
            d for d in dirnames if d not in SKIP_DIRS and not d.endswith(".egg-info")
        ]
        for name in filenames:
            path = Path(dirpath) / name
            rel = path.relative_to(ROOT).as_posix()
            if rel in SKIP_REL or path.suffix.lower() in SKIP_SUFFIX:
                continue
            try:
                text = path.read_text(encoding="utf-8", errors="ignore").lower()
            except OSError:
                continue
            found = [b for b in BANNED if b.lower() in text]
            if found:
                hits.append(f"{rel}: {', '.join(found)}")
    return hits


def run_one(module: str) -> tuple[bool, int, int, str]:
    proc = subprocess.run(
        [sys.executable, "-m", module],
        cwd=ROOT, capture_output=True, text=True, timeout=600,
    )
    out = (proc.stdout or "") + "\n" + (proc.stderr or "")
    passed = failed = 0
    m = TOTAL.search(out)
    if m:
        passed, total = int(m.group(1)), int(m.group(2))
        failed = total - passed
        ok = proc.returncode == 0 and failed == 0
        return ok, passed, total, out
    fails = [ln.strip() for ln in out.splitlines() if ln.strip().startswith("[FAIL]")]
    return proc.returncode == 0, 0, 0, out if not fails else "\n".join(fails)


def main() -> int:
    themes = load_themes()
    rows: list[tuple[str, str, str, str]] = []
    failed_outputs: list[tuple[str, str]] = []

    for t in themes:
        slug = t["theme"]
        name = t.get("name", slug)
        module = SELFCHECKS.get(slug)
        if not module:
            rows.append((name, "FAIL", "no self-check", slug))
            continue
        try:
            ok, passed, total, out = run_one(module)
        except subprocess.TimeoutExpired:
            rows.append((name, "FAIL", "timeout", slug))
            continue
        if total:
            counts = f"{passed}/{total}"
        else:
            counts = "error"
        rows.append((name, "PASS" if ok else "FAIL", counts, slug))
        if not ok:
            failed_outputs.append((name, out))

    w = max(len(r[0]) for r in rows + [("Theme", "", "", "")])
    print(f"{'Theme':<{w}}  {'Status':<6}  Checks")
    print(f"{'-' * w}  {'-' * 6}  {'-' * 6}")
    for name, status, counts, slug in rows:
        print(f"{name:<{w}}  {status:<6}  {counts}")

    hits = offline_audit()
    print("")
    if hits:
        print("Offline audit: FAIL")
        for h in hits:
            print(f"  - {h}")
    else:
        print("Offline audit: PASS (no website links, login steps or browser driver left)")

    if failed_outputs:
        print("")
        for name, out in failed_outputs:
            print(f"--- {name} failing checks ---")
            print(out.strip()[-2000:])
    print("")

    if failed_outputs or hits:
        if failed_outputs:
            print(f"CHECK-ALL FAILED: {len(failed_outputs)} of {len(rows)} themes failed.")
        if hits:
            print(f"CHECK-ALL FAILED: offline audit found {len(hits)} file(s) with website text.")
        return 1

    print(f"CHECK-ALL PASSED: {len(rows)} of {len(rows)} themes passed.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
