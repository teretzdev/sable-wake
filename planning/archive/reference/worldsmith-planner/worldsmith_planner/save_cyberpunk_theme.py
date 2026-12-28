"""Save the Cyberpunk City theme into its own folder under saved_items/.

Each theme gets one folder: saved_items/<theme>/ and one empty template
saved_items/<theme>.json. Other themes (TittyMountains, NightshadeMile) have
their own folders, so this script never writes into them. It refuses to
overwrite a folder that already belongs to a different theme.

Everything is local. The theme folder saved_items/cyberpunk-city/ is the only
save location; no website is used.

Also refreshes saved_items/themes.json, the list of all themes and their folders.
"""

from __future__ import annotations

import json
from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT  # cyberpunk source files live in the project root
SAVED = ROOT / "saved_items"
THEME = "cyberpunk-city"
NAME = "Cyberpunk City"
PLAN_ID = "plan-cyberpunk-city-full"
FOLDER = SAVED / THEME
TEMPLATE = SAVED / "cyberpunk_city.json"

# source file -> path inside saved_items/cyberpunk-city/
COPY = {
    "plan_cyberpunk_city.json": "plan.json",
    "runbook_cyberpunk_city.md": "runbook.md",
    "map_cyberpunk_city.svg": "map.svg",
    "map_cyberpunk_city.txt": "map.txt",
    "map_cyberpunk_town.svg": "map_town.svg",
    "map_cyberpunk_town.txt": "map_town.txt",
    "arc_cyberpunk_city.md": "gm_pack/arc.md",
    "district_cyberpunk_city.md": "gm_pack/district.md",
    "vault_cyberpunk_city.md": "gm_pack/vault.md",
    "night_cyberpunk_city.md": "gm_pack/night.md",
    "stats_cyberpunk_city.md": "gm_pack/stats.md",
    "opening_scene_cyberpunk_city.md": "gm_pack/opening_scene.md",
    "cyberpunk_city/glb/pass1_shell.glb": "glb/pass1_shell.glb",
    "cyberpunk_city/glb/pass2_fixtures.glb": "glb/pass2_fixtures.glb",
    "cyberpunk_city/glb/pass3_props.glb": "glb/pass3_props.glb",
    "cyberpunk_city/glb/pass4_cast_exfils_vault.glb": "glb/pass4_cast_exfils_vault.glb",
    "cyberpunk_city/glb/cyberpunk_city.glb": "glb/cyberpunk_city.glb",
    "cyberpunk_city/glb/passes.json": "glb/passes.json",
    "cyberpunk_city/glb/passes.md": "glb/passes.md",
}


def _themes_index() -> None:
    """Update saved_items/themes.json with this theme's entry."""
    from .theme_registry import register_theme
    register_theme({
        "theme": "cyberpunk-city",
        "name": "Cyberpunk City",
        "folder": "saved_items/cyberpunk-city",
        "template": "saved_items/cyberpunk_city.json",
        "plan_id": "plan-cyberpunk-city-full",
        "plan": "plan_cyberpunk_city.json",
        "runbook": "runbook_cyberpunk_city.md",
        "generator_script": "python -m worldsmith_planner.make_cyberpunk_plan",
    })

def main() -> None:
    SAVED.mkdir(exist_ok=True)

    missing = [s for s in COPY if not (SRC / s).is_file()]
    if missing:
        raise SystemExit("Missing source files (run the generators first): " + ", ".join(missing))

    plan = json.loads((SRC / "plan_cyberpunk_city.json").read_text(encoding="utf-8"))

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
        "The runbook names the item for each step. Everything is local.",
        "",
        "This folder belongs to the Cyberpunk City theme only. Other themes have",
        "their own folder under `saved_items/` (see `saved_items/themes.json`).",
        "Regenerating this theme writes here and does not touch any other theme.",
        "",
        "## Files",
        "",
        "- `plan.json` — full plan with every generator's goal and prompt",
        "- `generators.json` — flat list of the generators (same content, one list)",
        "- `runbook.md` — step-by-step prompts",
        "- `map.svg` / `map.txt` — city map (districts, arena, shops, rooftop skycar patios)",
        "- `map_town.svg` / `map_town.txt` — town map (same refits, organic layout)",
        "- `gm_pack/district.md` — tile grid, zones, shops, rooftop patios, exfils",
        "- `gm_pack/vault.md` — arena vault, 3 locks, loot",
        "- `gm_pack/night.md` — 10-beat night clock",
        "- `gm_pack/stats.md` — NPC and mook stat blocks",
        "- `gm_pack/opening_scene.md` — 19:00 drop-in scene",
        "- `gm_pack/arc.md` — the Hollow Run arc: 5 acts, 10 jobs, City Skills, unique loot, one-long-night plan",
        "- `glb/pass1_shell.glb` — 3D model pass 1: shell (ground, barrier walls, 16 tile floors, arena tiers, skybridge, vault shell)",
        "- `glb/pass2_fixtures.glb` — pass 2: + city buildings, arena stage, server room, hab-pod, control room, shrine, shops, rooftop pads",
        "- `glb/pass3_props.glb` — pass 3: + skybridge crates and drone alcove, skycars, market stalls, cover crates, mesh nodes, data core",
        "- `glb/pass4_cast_exfils_vault.glb` — pass 4: + 4 named NPCs, 5 exfil pads, vault door, 3 locks, vault loot, quest beacons",
        "- `glb/cyberpunk_city.glb` — final 3D model (same as pass 4)",
        "- `glb/passes.json` / `glb/passes.md` — pass list with node, triangle and size counts",
        "",
        "## Regenerate",
        "",
        "```bash",
        "python -m worldsmith_planner.make_cyberpunk_plan",
        "python -m worldsmith_planner.make_cyberpunk_map",
        "python -m worldsmith_planner.make_cyberpunk_town_map",
        "python -m worldsmith_planner.make_cyberpunk_arc",
        "python -m worldsmith_planner.make_cyberpunk_gm",
        "python -m worldsmith_planner.make_cyberpunk_glb",
        "python -m worldsmith_planner.save_cyberpunk_theme",
        "python -m worldsmith_planner.selfcheck_cyberpunk",
        "```",
        "",
    ]
    (FOLDER / "README.md").write_text("\n".join(readme), encoding="utf-8")

    template = {
        "id": THEME,
        "name": NAME,
        "kind": "saved-item",
        "theme": THEME,
        "description": "Saved template for the Cyberpunk City theme. Generators start empty by default: supply your prompt and the generators fill in.",
        "prompt": "",
        "generators": [],
        "full_plan": "plan_cyberpunk_city.json",
        "save_folder": f"saved_items/{THEME}",
        "created": date.today().isoformat(),
        "notes": "This is an empty template. The finished plan (22 distinct generators) is kept intact in plan_cyberpunk_city.json and in saved_items/cyberpunk-city/plan.json. Save the 22 generator results in saved_items/cyberpunk-city/.",
    }
    TEMPLATE.write_text(json.dumps(template, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    _themes_index()

    print(f"Wrote theme folder {FOLDER} ({len(COPY) + 3} files)")
    print(f"Wrote template {TEMPLATE}")
    print(f"Wrote index {SAVED / 'themes.json'}")


if __name__ == "__main__":
    main()
