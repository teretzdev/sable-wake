"""Shared theme registry: one source of truth for saved theme folders.

Reads ``saved_items/themes.json``. New tooling (check_all, gm_lint,
make_pdf_bundles, save_tracker, theme_diff) uses this module.
"""

from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SAVED = ROOT / "saved_items"
INDEX = SAVED / "themes.json"

# Which self-check module belongs to each theme slug.
SELFCHECKS = {
    "cyberpunk-city": "worldsmith_planner.selfcheck_cyberpunk",
    "TittyMountains": "worldsmith_planner.selfcheck_strip_club",
    "NightshadeMile": "worldsmith_planner.selfcheck_club_district",
}


ORDER = ["cyberpunk-city", "TittyMountains", "NightshadeMile"]

DEFAULTS = [
    {
        "theme": "cyberpunk-city",
        "name": "Cyberpunk City",
        "folder": "saved_items/cyberpunk-city",
        "template": "saved_items/cyberpunk_city.json",
        "plan_id": "plan-cyberpunk-city-full",
        "plan": "plan_cyberpunk_city.json",
        "runbook": "runbook_cyberpunk_city.md",
        "generator_script": "python -m worldsmith_planner.make_cyberpunk_plan",
    },
    {
        "theme": "TittyMountains",
        "name": "Tiddy Mountain",
        "folder": "saved_items/TittyMountains",
        "template": "saved_items/TittyMountains.json",
        "plan_id": "plan-strip-club-tiddy-mountains",
        "plan": "tiddy_mountains/plan_strip_club.json",
        "runbook": "tiddy_mountains/runbook_strip_club.md",
        "generator_script": "python -m worldsmith_planner.make_strip_club_plan",
    },
    {
        "theme": "NightshadeMile",
        "name": "Nightshade Mile",
        "folder": "saved_items/NightshadeMile",
        "template": "saved_items/NightshadeMile.json",
        "plan_id": "plan-club-district-nightshade-mile",
        "plan": "nightshade_mile/plan_club_district.json",
        "runbook": "nightshade_mile/runbook_club_district.md",
        "generator_script": "python -m worldsmith_planner.make_club_district_plan",
    },
]


def load_themes() -> list[dict]:
    data = json.loads(INDEX.read_text(encoding="utf-8-sig"))
    return list(data.get("themes", []))


def register_theme(entry: dict) -> None:
    """Merge one theme's entry into the shared index without dropping others."""
    existing: dict[str, dict] = {}
    if INDEX.is_file():
        try:
            existing = {t["theme"]: t for t in load_themes()}
        except (json.JSONDecodeError, KeyError):
            existing = {}
    merged = {d["theme"]: dict(d) for d in DEFAULTS}
    for slug, old in existing.items():
        merged.setdefault(slug, {}).update(old)
    merged.setdefault(entry["theme"], {}).update(entry)
    for v in merged.values():  # offline: drop any old website save path key
        for k in [k for k in v if k.endswith("save_path")]:
            v.pop(k, None)
    ordered = [merged[s] for s in ORDER if s in merged]
    ordered += [v for k, v in merged.items() if k not in ORDER]
    INDEX.parent.mkdir(exist_ok=True)
    INDEX.write_text(
        json.dumps({"themes": ordered}, indent=2, ensure_ascii=False) + "\n",
        encoding="utf-8",
    )


def slugs() -> list[str]:
    return [t["theme"] for t in load_themes()]


def get_theme(slug: str) -> dict:
    wanted = slug.strip().lower()
    for t in load_themes():
        if t["theme"].lower() == wanted or t.get("name", "").lower() == wanted:
            return t
    raise KeyError(f"unknown theme: {slug}. Known: {', '.join(slugs())}")


def theme_paths(t: dict) -> list[str]:
    """Paths (relative to project root) that belong to one theme."""
    paths = [t["folder"]]
    for key in ("template", "plan", "runbook", "generator_script"):
        val = t.get(key)
        if not val:
            continue
        if key == "generator_script":
            mod = val.replace("python -m ", "").strip()
            val = "worldsmith_planner/" + mod.rsplit(".", 1)[-1] + ".py"
        paths.append(val)
    return paths
