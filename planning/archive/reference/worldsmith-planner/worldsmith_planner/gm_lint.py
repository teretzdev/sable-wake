"""GM pack content checks for every saved theme.

Each self-check calls ``gm_checks(slug, folder)`` so content checks are part
of the normal self-check. Checks:
  - gm_pack exists and has markdown files
  - no file is tiny or empty, and no placeholder words are left
  - every GM file names the theme (cross-file consistency)
  - vault files have Lock 1, Lock 2, Lock 3
  - night file has at least 10 time marks
  - stats file has at least 5 stat blocks
  - arc has 10 jobs
"""

from __future__ import annotations

import re
from pathlib import Path

from .theme_registry import get_theme

PLACEHOLDER = re.compile(r"\b(TODO|TBD|FIXME|lorem ipsum|PLACEHOLDER)\b", re.I)


def _read(p: Path) -> str:
    return p.read_text(encoding="utf-8")


def gm_checks(slug: str, folder: Path) -> list[tuple[str, bool, str]]:
    results: list[tuple[str, bool, str]] = []

    def check(label: str, ok: bool, detail: str = "") -> None:
        results.append((label, bool(ok), detail))

    theme = get_theme(slug)
    display = theme.get("name", slug)
    gm = Path(folder) / "gm_pack"
    files = sorted(gm.glob("*.md")) if gm.is_dir() else []
    check(f"{slug} GM pack has markdown files", bool(files), f"{len(files)} files")
    if not files:
        return results

    texts = {f.name: _read(f) for f in files}

    tiny = [n for n, t in texts.items() if len(t.strip()) < 200]
    check(f"{slug} GM files are filled in", not tiny, ", ".join(tiny))

    bad_words = [n for n, t in texts.items() if PLACEHOLDER.search(t)]
    check(f"{slug} GM files have no placeholder text", not bad_words, ", ".join(bad_words))

    keys = [w.lower() for w in re.findall(r"[A-Za-z]{4,}", display)] or [slug.lower()]
    unnamed = [n for n, t in texts.items()
               if not any(k in t.lower() for k in keys)]
    check(f"{slug} every GM file names the theme", not unnamed, ", ".join(unnamed))

    if "vault.md" in texts:
        vault = texts["vault.md"]
        locks = [f"Lock {i}" in vault for i in (1, 2, 3)]
        check(f"{slug} vault has Lock 1, Lock 2 and Lock 3", all(locks),
              "locks " + ", ".join(str(i + 1) for i, ok in enumerate(locks) if ok))

    if "night.md" in texts:
        times = set(re.findall(r"\b\d{2}:\d{2}\b", texts["night.md"]))
        check(f"{slug} night clock has 10 or more time marks", len(times) >= 10,
              f"found {len(times)}")

    if "stats.md" in texts:
        blocks = re.findall(r"^#{2,3}\s+\S+", texts["stats.md"], re.M)
        check(f"{slug} stats has 5 or more stat blocks", len(blocks) >= 5,
              f"found {len(blocks)}")

    if "arc.md" in texts:
        jobs = re.findall(r"^### Job \d+\b", texts["arc.md"], re.M)
        check(f"{slug} arc has 10 jobs", len(jobs) == 10, f"found {len(jobs)}")

    if "opening_scene.md" in texts:
        check(f"{slug} opening scene has a heading",
              bool(re.search(r"^#\s+\S+", texts["opening_scene.md"], re.M)))

    return results
