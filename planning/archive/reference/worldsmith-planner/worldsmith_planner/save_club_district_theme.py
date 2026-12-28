"""Save the Nightshade Mile theme into its own folder under saved_items/.

Each theme gets one folder: saved_items/<theme>/ and one empty template
saved_items/<theme>.json. Other themes (cyberpunk-city, TittyMountains) have
their own folders, so this script never writes into them. It refuses to
overwrite a folder that already belongs to a different theme.

Everything is local. The theme folder saved_items/NightshadeMile/ is the only
save location; no website is used.

Also refreshes saved_items/themes.json, the list of all themes and their folders.
"""

from __future__ import annotations

import json
from datetime import date
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "nightshade_mile"
SAVED = ROOT / "saved_items"
THEME = "NightshadeMile"  # folder name under saved_items/
NAME = "Nightshade Mile"
PLAN_ID = "plan-club-district-nightshade-mile"
FOLDER = SAVED / THEME
TEMPLATE = SAVED / f"{THEME}.json"

# source file -> path inside saved_items/NightshadeMile/
COPY = {
    "plan_club_district.json": "plan.json",
    "runbook_club_district.md": "runbook.md",
    "map_club_district.svg": "map.svg",
    "map_club_district.txt": "map.txt",
    "map_club_district_handout.svg": "map_handout.svg",
    "map_club_district_handout.txt": "map_handout.txt",
    "map_club_district_interiors.svg": "map_interiors.svg",
    "map_club_district_interiors.txt": "map_interiors.txt",
    "district_club_district.md": "gm_pack/district.md",
    "vault_club_district.md": "gm_pack/vault.md",
    "endings_club_district.md": "gm_pack/endings.md",
    "night_club_district.md": "gm_pack/night.md",
    "stats_club_district.md": "gm_pack/stats.md",
    "opening_scene_club_district.md": "gm_pack/opening_scene.md",
    "arc_club_district.md": "gm_pack/arc.md",
    "glb/pass1_shell.glb": "glb/pass1_shell.glb",
    "glb/pass2_fixtures.glb": "glb/pass2_fixtures.glb",
    "glb/pass3_props.glb": "glb/pass3_props.glb",
    "glb/pass4_cast_locks.glb": "glb/pass4_cast_locks.glb",
    "glb/nightshade_mile.glb": "glb/nightshade_mile.glb",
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
        "plan": "nightshade_mile/plan_club_district.json",
        "runbook": "nightshade_mile/runbook_club_district.md",
        "generator_script": "python -m worldsmith_planner.make_club_district_plan",
    })

def main() -> None:
    SAVED.mkdir(exist_ok=True)

    missing = [s for s in COPY if not (SRC / s).is_file()]
    if missing:
        raise SystemExit("Missing source files (run the generators first): " + ", ".join(missing))

    plan = json.loads((SRC / "plan_club_district.json").read_text(encoding="utf-8"))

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
        "The runbook names the item for each step (for example `01 World - Nightshade Mile`).",
        "Everything is local.",
        "",
        "This folder belongs to the Nightshade Mile theme only. Other themes have",
        "their own folder under `saved_items/` (see `saved_items/themes.json`).",
        "Regenerating this theme writes here and does not touch any other theme.",
        "",
        "## Files",
        "",
        "- `plan.json` — full plan with every generator's goal and prompt",
        "- `generators.json` — flat list of the generators (same content, one list)",
        "- `runbook.md` — step-by-step prompts, save path per step, checklist, cast roster and endings",
        "- `map.svg` / `map.txt` — GM district map (blocks, venues, cut-throughs, exfils, vault, endings)",
        "- `map_handout.svg` / `map_handout.txt` — player handout (no vault, tunnel, endings or gang names)",
        "- `map_interiors.svg` / `map_interiors.txt` — Club Halcyon, Hotel Velvet and the Vault Room",
        "- `gm_pack/district.md` — 9 blocks, 6 venues, alleys, cut-throughs, exfils, loot nodes",
        "- `gm_pack/vault.md` — the hidden Vault Room, its 3 locks and its loot",
        "- `gm_pack/endings.md` — Total Wipe, Ditch, Fail, Loot Room and the exfil rules",
        "- `gm_pack/night.md` — the 10-beat raid clock, alarm meter, d6 disruption, rave rules",
        "- `gm_pack/stats.md` — 20 stat blocks (12 named Velvet Jackals + 8 mooks)",
        "- `gm_pack/opening_scene.md` — 23:00 drop-in scene",
        "- `gm_pack/arc.md` — the Crown Job arc: 5 acts, 10 jobs, Mile Skills, unique loot, one-long-raid plan",
        "- `glb/pass1_shell.glb` — 3D model pass 1: shell (ground, 3 alleys, 2 streets, 11 block shells, hidden Vault Room and tunnel)",
        "- `glb/pass2_fixtures.glb` — pass 2: + Club Halcyon, Hotel Velvet, The Pit, Skyrail, Garage Lift, Canal Dock, market, tenements, subway, Cannery, Bassment, yard fixtures",
        "- `glb/pass3_props.glb` — pass 3: + 15 loot nodes (incl. vault crates V1-V5), 5 exfil pads, 9 cut-through markers, 3 breaker boxes, cover and hatch",
        "- `glb/pass4_cast_locks.glb` — pass 4: + 17 named cast tokens (12 Velvet Jackals + 5 neutrals) and the vault door with 3 locks",
        "- `glb/nightshade_mile.glb` — final 3D model (same as pass 4)",
        "- `glb/passes.json` / `glb/passes.md` — pass list with node, triangle and size counts",
        "",
        "## Regenerate",
        "",
        "```bash",
        "python -m worldsmith_planner.make_club_district_plan",
        "python -m worldsmith_planner.make_club_district_map",
        "python -m worldsmith_planner.make_club_district_extras",
        "python -m worldsmith_planner.make_club_district_interiors",
        "python -m worldsmith_planner.make_club_district_arc",
        "python -m worldsmith_planner.make_club_district_glb",
        "python -m worldsmith_planner.save_club_district_theme",
        "python -m worldsmith_planner.selfcheck_club_district",
        "```",
        "",
    ]
    (FOLDER / "README.md").write_text("\n".join(readme), encoding="utf-8")

    template = {
        "id": THEME,
        "name": NAME,
        "kind": "saved-item",
        "theme": THEME,
        "description": "Saved template for the Nightshade Mile club-district raid theme (PvPvE looter shooter). Generators start empty by default: supply your prompt and the generators fill in.",
        "prompt": "",
        "generators": [],
        "full_plan": "nightshade_mile/plan_club_district.json",
        "save_folder": f"saved_items/{THEME}",
        "created": date.today().isoformat(),
        "notes": "This is an empty template. The finished plan (22 distinct generators) is kept intact in nightshade_mile/plan_club_district.json and in saved_items/NightshadeMile/plan.json. Save the 22 generator results in saved_items/NightshadeMile/.",
    }
    TEMPLATE.write_text(json.dumps(template, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    _themes_index()

    print(f"Wrote theme folder {FOLDER} ({len(COPY) + 3} files)")
    print(f"Wrote template {TEMPLATE}")
    print(f"Wrote index {SAVED / 'themes.json'}")


if __name__ == "__main__":
    main()
