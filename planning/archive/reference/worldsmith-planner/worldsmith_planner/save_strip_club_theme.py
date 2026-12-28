"""Save the Tiddy Mountain theme into its own folder under saved_items/.

Each theme gets one folder: saved_items/<theme>/ and one empty template
saved_items/<theme>.json. Other themes (cyberpunk-city) have their own folders,
so this script never writes into them. It refuses to overwrite a folder that
already belongs to a different theme.

Everything is local. The theme folder saved_items/TittyMountains/ is the only
save location; no website is used.

Also refreshes saved_items/themes.json, the list of all themes and their folders.
"""

from __future__ import annotations

import json
from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "tiddy_mountains"
SAVED = ROOT / "saved_items"
THEME = "TittyMountains"  # folder name under saved_items/
NAME = "Tiddy Mountain"
PLAN_ID = "plan-strip-club-tiddy-mountains"
FOLDER = SAVED / THEME
TEMPLATE = SAVED / f"{THEME}.json"

# source file -> path inside saved_items/TittyMountains/
COPY = {
    "plan_strip_club.json": "plan.json",
    "runbook_strip_club.md": "runbook.md",
    "map_strip_club.svg": "map.svg",
    "map_strip_club.txt": "map.txt",
    "map_strip_club_handout.svg": "map_handout.svg",
    "map_strip_club_handout.txt": "map_handout.txt",
    "map_strip_club_rooms.svg": "map_rooms.svg",
    "map_strip_club_rooms.txt": "map_rooms.txt",
    "back_rooms_strip_club.md": "gm_pack/back_rooms.md",
    "keys_secrets_strip_club.md": "gm_pack/keys_secrets.md",
    "night_strip_club.md": "gm_pack/night.md",
    "stats_strip_club.md": "gm_pack/stats.md",
    "opening_scene_strip_club.md": "gm_pack/opening_scene.md",
    "arc_strip_club.md": "gm_pack/arc.md",
    "glb/pass1_shell.glb": "glb/pass1_shell.glb",
    "glb/pass2_fixtures.glb": "glb/pass2_fixtures.glb",
    "glb/pass3_furniture.glb": "glb/pass3_furniture.glb",
    "glb/pass4_cast_doors.glb": "glb/pass4_cast_doors.glb",
    "glb/tiddy_mountains.glb": "glb/tiddy_mountains.glb",
    "glb/passes.json": "glb/passes.json",
    "glb/passes.md": "glb/passes.md",
}


def _themes_index() -> None:
    """Update saved_items/themes.json with this theme's entry."""
    from .theme_registry import register_theme
    register_theme({
        "theme": THEME,
        "name": NAME,
        "folder": f"saved_items/{THEME}",
        "template": f"saved_items/{THEME}.json",
        "plan_id": PLAN_ID,
        "plan": "tiddy_mountains/plan_strip_club.json",
        "runbook": "tiddy_mountains/runbook_strip_club.md",
        "generator_script": "python -m worldsmith_planner.make_strip_club_plan",
    })

def main() -> None:
    SAVED.mkdir(exist_ok=True)

    missing = [s for s in COPY if not (SRC / s).is_file()]
    if missing:
        raise SystemExit("Missing source files (run the generators first): " + ", ".join(missing))

    plan = json.loads((SRC / "plan_strip_club.json").read_text(encoding="utf-8"))

    # Guard: never overwrite a folder that holds a different theme.
    existing_plan = FOLDER / "plan.json"
    if existing_plan.is_file():
        old = json.loads(existing_plan.read_text(encoding="utf-8"))
        if old.get("id") != PLAN_ID:
            raise SystemExit(
                f"Refusing to overwrite {FOLDER}: it belongs to plan id {old.get('id')!r}, not {PLAN_ID!r}."
            )

    FOLDER.mkdir(exist_ok=True)
    (FOLDER / "gm_pack").mkdir(exist_ok=True)
    for src_name, dst_name in COPY.items():
        dst = FOLDER / dst_name
        dst.parent.mkdir(parents=True, exist_ok=True)
        dst.write_bytes((SRC / src_name).read_bytes())

    reqs = plan["requirements"]
    flat = {
        "id": plan["id"],
        "theme": THEME,
        "save_folder": f"saved_items/{THEME}",
        "goal": plan["goal"],
        "generator_count": len(reqs),
        "generators": [
            {
                "id": r["id"],
                "generator": r["generator"],
                "goal": r["goal"],
                "prompt": r["input_prompt"],
                "output_sections": r["output_sections"],
                "depends_on": r["depends_on"],
                "priority": r["priority"],
            }
            for r in reqs
        ],
    }
    (FOLDER / "generators.json").write_text(
        json.dumps(flat, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    readme = [
        f"# {NAME} — saved theme",
        "",
        f"- theme folder: `saved_items/{THEME}/`",
        f"- plan id: `{PLAN_ID}`",
        f"- generators: **{len(reqs)}** (all filled, every prompt distinct)",
        f"- goal: {plan['goal']}",
        "",
        f"Save the 22 generator results in this folder (`saved_items/{THEME}/`).",
        "The runbook names the item for each step (for example `01 World - Tiddy Mountain`).",
        "Everything is local.",
        "",
        "This folder belongs to the Tiddy Mountain theme only. Other themes have",
        "their own folder under `saved_items/` (see `saved_items/themes.json`).",
        "Regenerating this theme writes here and does not touch any other theme.",
        "",
        "## Files",
        "",
        "- `plan.json` — full plan with every generator's goal and prompt",
        "- `generators.json` — flat list of the generators (same content, one list)",
        "- `runbook.md` — step-by-step prompts, item name per step, checklist and cast roster",
        "- `map.svg` / `map.txt` — GM floor plan with staff posts, and its key",
        "- `map_handout.svg` / `map_handout.txt` — player handout (no staff names, no hall wing)",
        "- `map_rooms.svg` / `map_rooms.txt` — furniture-level sheet for the two big halls",
        "- `gm_pack/back_rooms.md` — 22 back rooms behind the hall doors",
        "- `gm_pack/keys_secrets.md` — keys, codes and secrets",
        "- `gm_pack/night.md` — one night at the club",
        "- `gm_pack/stats.md` — stat blocks for the 21 named staff",
        "- `gm_pack/opening_scene.md` — session-one opening scene",
        "- `gm_pack/arc.md` — the Velvet Ledger arc: 5 acts, 10 jobs, House Skills, unique weapons, one-long-night plan",
        "- `glb/pass1_shell.glb` — 3D model pass 1: shell (floors, walls, slabs, stairs, 22 back rooms)",
        "- `glb/pass2_fixtures.glb` — pass 2: + stages, runway, bars, DJ booth, restrooms, room fixtures",
        "- `glb/pass3_furniture.glb` — pass 3: + tables, chairs, stools, booths, waiting seats",
        "- `glb/pass4_cast_doors.glb` — pass 4: + 21 named staff posts and 22 locked hall doors",
        "- `glb/tiddy_mountains.glb` — final 3D model (same as pass 4)",
        "- `glb/passes.json` / `glb/passes.md` — pass list with node, triangle and size counts",
        "",
        "## Regenerate",
        "",
        "```bash",
        "python -m worldsmith_planner.make_strip_club_plan",
        "python -m worldsmith_planner.make_strip_club_map",
        "python -m worldsmith_planner.make_strip_club_extras",
        "python -m worldsmith_planner.make_strip_club_rooms",
        "python -m worldsmith_planner.make_strip_club_arc",
        "python -m worldsmith_planner.make_strip_club_glb",
        "python -m worldsmith_planner.save_strip_club_theme",
        "python -m worldsmith_planner.selfcheck_strip_club",
        "```",
        "",
    ]
    (FOLDER / "README.md").write_text("\n".join(readme), encoding="utf-8")

    template = {
        "id": THEME,
        "name": NAME,
        "kind": "saved-item",
        "theme": THEME,
        "description": "Saved template for the Tiddy Mountain strip club theme. Generators start empty by default: supply your prompt and the generators fill in.",
        "prompt": "",
        "generators": [],
        "full_plan": "tiddy_mountains/plan_strip_club.json",
        "save_folder": f"saved_items/{THEME}",
        "created": date.today().isoformat(),
        "notes": "This is an empty template. The finished plan (22 distinct generators) is kept intact in tiddy_mountains/plan_strip_club.json and in saved_items/TittyMountains/plan.json. Save the 22 generator results in saved_items/TittyMountains/.",
    }
    TEMPLATE.write_text(json.dumps(template, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    _themes_index()

    print(f"Wrote theme folder {FOLDER} ({len(COPY) + 3} files)")
    print(f"Wrote template {TEMPLATE}")
    print(f"Wrote index {SAVED / 'themes.json'}")


if __name__ == "__main__":
    main()
