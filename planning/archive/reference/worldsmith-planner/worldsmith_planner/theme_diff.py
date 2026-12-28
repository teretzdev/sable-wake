"""Show git changes for one theme (or all themes).

Usage:
    python -m worldsmith_planner.theme_diff <theme|all> [--from REF] [--to REF]
                                             [--stat-only]

With no --to, compares the working tree against HEAD (or --from).
Exit code 0 = diff shown (even if empty), 1 = git error or unknown theme.
"""

from __future__ import annotations

import argparse
import subprocess
import sys

from .theme_registry import ROOT, get_theme, load_themes, theme_paths


def _git(args: list[str]) -> subprocess.CompletedProcess:
    return subprocess.run(["git"] + args, cwd=ROOT, capture_output=True, text=True)


def diff_paths(paths: list[str], rev_from: str | None, rev_to: str | None,
               stat_only: bool) -> int:
    base = ["diff", "--no-color"]
    if rev_from and rev_to:
        base += [rev_from, rev_to]
    elif rev_from:
        base += [rev_from]
    else:
        base += ["HEAD"]
    if stat_only:
        base += ["--stat"]
    base += ["--"] + paths
    proc = _git(base)
    if proc.returncode != 0:
        print(proc.stderr.strip() or proc.stdout.strip(), file=sys.stderr)
        return 1
    out = proc.stdout.rstrip()
    print(out if out else "(no changes)")
    return 0


def main(argv: list[str] | None = None) -> int:
    p = argparse.ArgumentParser(prog="theme_diff")
    p.add_argument("theme", help="theme slug/name, or 'all'")
    p.add_argument("--from", dest="rev_from", default=None, help="start ref (default HEAD)")
    p.add_argument("--to", dest="rev_to", default=None, help="end ref (default working tree)")
    p.add_argument("--stat-only", action="store_true", help="show only the summary")
    args = p.parse_args(argv)

    if args.theme.lower() == "all":
        themes = load_themes()
    else:
        try:
            themes = [get_theme(args.theme)]
        except KeyError as e:
            print(str(e), file=sys.stderr)
            return 1

    rc = 0
    for t in themes:
        print(f"=== {t.get('name', t['theme'])} ({t['theme']}) ===")
        rc = max(rc, diff_paths(theme_paths(t), args.rev_from, args.rev_to, args.stat_only))
    return rc


if __name__ == "__main__":
    raise SystemExit(main())
