"""Self-check for the Tiddy Mountain deliverables.

Regenerates the plan, the maps, the GM pack and the theme folder, then checks:
  - 22 requirements, all prompts unique
  - 21 roster rows in the runbook
  - 22 back rooms
  - 21 stat blocks
  - player handout has no staff names, no name tags, no roster panel and no hall wing
  - the three SVGs are valid XML
  - the GLB export has 4 stacked generation passes plus the final model, all valid
    glTF 2.0 binaries: pass 4 has the 21 staff posts and 22 locked doors, pass 1 has
    none, and tiddy_mountains.glb equals pass 4
  - each theme has its own save folder under saved_items/ and no two themes share one

Run from the project root:
    python -m worldsmith_planner.selfcheck_strip_club
Exit code 0 = all checks pass, 1 = at least one check failed.
"""

from __future__ import annotations

import hashlib
import json
import re
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

from .glb_export import glb_summary, validate_glb
from .make_strip_club_glb import STAFF_POSTS

ROOT = Path(__file__).resolve().parent.parent
TM = ROOT / "tiddy_mountains"
SAVED = ROOT / "saved_items"

STEPS = [
    "worldsmith_planner.make_strip_club_plan",
    "worldsmith_planner.make_strip_club_map",
    "worldsmith_planner.make_strip_club_extras",
    "worldsmith_planner.make_strip_club_rooms",
    "worldsmith_planner.make_strip_club_arc",
    "worldsmith_planner.make_strip_club_glb",
    "worldsmith_planner.save_strip_club_theme",
]

STAFF_NAMES = [
    "Donnie", "Draco", "Vex", "Vesper", "Cassis", "Marnie", "Cherry", "Pippa",
    "Neon", "Hilde", "Ivy", "Greta", "Onyx", "Bruno", "Otis", "Penny", "Sable",
    "Sapphire", "Lola", "Dahlia", "Ruby",
]
HANDOUT_FORBIDDEN = [
    "#0c1218",            # name tag chip fill
    "HALL 1", "HALL 2",   # dead-end hall wing
    "STAFF ROSTER",       # roster panel
    "DOOR BEHAVIOUR",     # wing cross-section box
]


def regenerate() -> tuple[bool, str]:
    for mod in STEPS:
        proc = subprocess.run(
            [sys.executable, "-m", mod], cwd=ROOT, capture_output=True, text=True
        )
        if proc.returncode != 0:
            return False, f"{mod} failed: {(proc.stderr or proc.stdout).strip()[-400:]}"
    return True, f"{len(STEPS)} generator steps ran"


def main() -> int:
    results: list[tuple[str, bool, str]] = []

    def check(label: str, ok: bool, detail: str = "") -> None:
        results.append((label, bool(ok), detail))

    ok, detail = regenerate()
    check("regenerate plan, maps, GM pack, theme folder", ok, detail)
    if not ok:
        for label, passed, det in results:
            print(f"[{'PASS' if passed else 'FAIL'}] {label}" + (f" — {det}" if det else ""))
        return 1

    # ---- plan JSON: 22 requirements, unique prompts
    plan = json.loads((TM / "plan_strip_club.json").read_text(encoding="utf-8"))
    reqs = plan["requirements"]
    prompts = [r["input_prompt"] for r in reqs]
    check("plan has 22 requirements", len(reqs) == 22, f"found {len(reqs)}")
    check("all 22 prompts are unique", len(set(prompts)) == 22 and all(prompts),
          f"unique {len(set(prompts))} of {len(prompts)}")
    order_ok = all(d in plan["order"] for r in reqs for d in r["depends_on"])
    check("dependency order covers every dependency", order_ok)

    # ---- runbook roster: 21 named staff rows
    runbook = (TM / "runbook_strip_club.md").read_text(encoding="utf-8")
    roster_rows = len(re.findall(r"^\| [^|]+ \| \*\*[^*]+\*\* \|", runbook, re.M))
    check("runbook has 21 roster rows", roster_rows == 21, f"found {roster_rows}")
    save_line = "**Save to:** `saved_items/TittyMountains/`"
    save_steps = runbook.count(save_line)
    check("runbook names the local save folder in all 22 steps", save_steps == 22,
          f"found {save_steps} of 22")

    # ---- back rooms: 22
    back = (TM / "back_rooms_strip_club.md").read_text(encoding="utf-8")
    back_rows = re.findall(r"^\| \*\*([A-D]\d)\*\* \|", back, re.M)
    check("back rooms file has 22 rooms", len(back_rows) == 22 and len(set(back_rows)) == 22,
          f"found {len(back_rows)} rows, {len(set(back_rows))} unique codes")

    # ---- stat blocks: 21
    stats = (TM / "stats_strip_club.md").read_text(encoding="utf-8")
    blocks = re.findall(r"^### (.+?) — CR ", stats, re.M)
    check("stats file has 21 stat blocks", len(blocks) == 21 and len(set(blocks)) == 21,
          f"found {len(blocks)} blocks, {len(set(blocks))} unique names")

    # ---- arc pack: 5 acts, 10 jobs, 5 House Skills, 5 unique weapons, one-long-night plan
    arc = (TM / "arc_strip_club.md").read_text(encoding="utf-8")
    arc_jobs = re.findall(r"^### Job (\d+) — ", arc, re.M)
    check("arc has 10 jobs", len(arc_jobs) == 10 and len(set(arc_jobs)) == 10,
          f"found {len(arc_jobs)} jobs")
    arc_acts = re.findall(r"^\| \*\*(\d)\*\* \| \*\*[^*]+\*\* \| levels ", arc, re.M)
    check("arc has 5 acts", sorted(arc_acts) == ["1", "2", "3", "4", "5"],
          f"found acts {', '.join(arc_acts)}")
    skills_sec = arc.split("## House Skills", 1)[-1].split("## Unique weapons", 1)[0]
    arc_skills = re.findall(r"^\| \*\*[^*]+\*\* \| [^|]+ \| Job \d+ \|", skills_sec, re.M)
    check("arc has 5 House Skills", len(arc_skills) == 5, f"found {len(arc_skills)}")
    weapons_sec = arc.split("## Unique weapons", 1)[-1].split("## Favors", 1)[0]
    arc_weapons = re.findall(r"^\| \*\*[^*]+\*\* \| [^|]+ \| [^|]+ \| Job \d+ \|", weapons_sec, re.M)
    check("arc has 5 unique weapons", len(arc_weapons) == 5, f"found {len(arc_weapons)}")
    check("arc has the one-long-night plan", "## Option: one long night" in arc and arc.count("| Job ") >= 10)

    # ---- SVG files are valid XML
    svgs = ["map_strip_club.svg", "map_strip_club_handout.svg", "map_strip_club_rooms.svg"]
    bad = []
    for name in svgs:
        try:
            ET.parse(TM / name)
        except ET.ParseError as exc:
            bad.append(f"{name}: {exc}")
    check("the 3 SVG files are valid XML", not bad, "; ".join(bad))

    # ---- player handout: no staff names, no tags, no roster, no hall wing
    handout = (TM / "map_strip_club_handout.svg").read_text(encoding="utf-8")
    handout_txt = (TM / "map_strip_club_handout.txt").read_text(encoding="utf-8")
    found_names = [n for n in STAFF_NAMES if n in handout or n in handout_txt]
    check("handout has no staff names", not found_names, "found: " + ", ".join(found_names) if found_names else "")
    found_bad = [f for f in HANDOUT_FORBIDDEN if f in handout]
    check("handout has no name tags, roster or hall wing", not found_bad,
          "found: " + ", ".join(found_bad) if found_bad else "")

    # ---- GLB export: 4 stacked generation passes + final model, all valid glTF 2.0
    glb_dir = TM / "glb"
    manifest = json.loads((glb_dir / "passes.json").read_text(encoding="utf-8"))
    passes = manifest["passes"]
    check("GLB export has 4 generation passes", [p["pass"] for p in passes] == [1, 2, 3, 4],
          f"found passes {[p['pass'] for p in passes]}")
    glb_files = [p["file"] for p in passes] + [manifest["final"]["file"]]
    bad_glb: list[str] = []
    bad_meta: list[str] = []
    summaries: dict[str, dict] = {}
    for name in glb_files:
        path = glb_dir / name
        if not path.is_file():
            bad_glb.append(f"{name}: missing")
            continue
        data = path.read_bytes()
        errs = validate_glb(data)
        if errs:
            bad_glb.append(f"{name}: {errs[0]}")
        else:
            summaries[name] = glb_summary(data)
        entry = next((p for p in passes if p["file"] == name), None)
        if entry and (entry["bytes"] != len(data)
                      or entry["sha256"] != hashlib.sha256(data).hexdigest()):
            bad_meta.append(name)
    check("all 5 GLB files are valid glTF 2.0 binaries", not bad_glb, "; ".join(bad_glb))
    check("passes.json sizes and hashes match the GLB files", not bad_meta, ", ".join(bad_meta))
    if len(summaries) == len(glb_files) and len(passes) == 4:
        counts = [summaries[p["file"]]["nodes"] for p in passes]
        check("each pass adds content (node count rises 4 times)",
              counts == sorted(counts) and len(set(counts)) == 4, str(counts))
        final_names = set(summaries[passes[-1]["file"]]["node_names"])
        first_names = set(summaries[passes[0]["file"]]["node_names"])
        staff_full = [s[0] for s in STAFF_POSTS]
        missing_staff = [n for n in staff_full if f"Staff/{n}" not in final_names]
        check("pass 4 has all 21 named staff posts", not missing_staff,
              "missing: " + ", ".join(missing_staff) if missing_staff else "")
        door_names = [n for n in final_names if "/Door " in n and n.endswith(tuple(f"{c}{i}" for c in "ABCD" for i in range(1, 10)))]
        check("pass 4 has the 22 locked hall doors", len(door_names) == 22,
              f"found {len(door_names)}")
        check("pass 1 shell has no staff posts and no locked doors",
              not any(n.startswith("Staff/") or "/Door " in n for n in first_names))
        check("passes stack (pass 1 nodes are inside pass 4)", first_names <= final_names,
              f"{len(first_names - final_names)} missing")
        final_path = glb_dir / manifest["final"]["file"]
        pass4_path = glb_dir / passes[-1]["file"]
        check("tiddy_mountains.glb is identical to pass 4",
              final_path.read_bytes() == pass4_path.read_bytes())

    # ---- GM map still has its name tags (sanity: handout did not break the main map)
    gm_map = (TM / "map_strip_club.svg").read_text(encoding="utf-8")
    check("GM map still has staff name tags and roster",
          gm_map.count("#0c1218") == 25 and "STAFF ROSTER" in gm_map,
          f"chips {gm_map.count('#0c1218')}")

    # ---- themes: one save folder each, no shared folder
    index = json.loads((SAVED / "themes.json").read_text(encoding="utf-8"))["themes"]
    slugs = [t["theme"] for t in index]
    folders = [t["folder"] for t in index]
    ids = [t.get("plan_id") for t in index]
    check("theme list has TittyMountains and cyberpunk-city",
          {"TittyMountains", "cyberpunk-city"} <= set(slugs), ", ".join(slugs))
    check("each theme has its own save folder (no shared folder)",
          len(set(folders)) == len(folders) and len(set(ids)) == len(ids),
          ", ".join(folders))
    missing = []
    for t in index:
        folder = ROOT / t["folder"]
        if not (folder / "plan.json").is_file():
            missing.append(f"{t['theme']}: plan.json")
        if not (folder / "README.md").is_file():
            missing.append(f"{t['theme']}: README.md")
        tpl = ROOT / t.get("template", "")
        if not t.get("template") or not tpl.is_file():
            missing.append(f"{t['theme']}: template")
    check("every theme folder has plan.json, README.md and a template", not missing,
          "; ".join(missing))

    tt = next((t for t in index if t["theme"] == "TittyMountains"), None)
    if tt:
        folder = ROOT / tt["folder"]
        saved_plan = json.loads((folder / "plan.json").read_text(encoding="utf-8"))
        gens = json.loads((folder / "generators.json").read_text(encoding="utf-8"))
        need = ["README.md", "plan.json", "generators.json", "runbook.md",
                "map.svg", "map.txt", "map_handout.svg", "map_rooms.svg",
                "gm_pack/back_rooms.md", "gm_pack/stats.md", "gm_pack/arc.md",
                "glb/tiddy_mountains.glb", "glb/pass1_shell.glb", "glb/pass2_fixtures.glb",
                "glb/pass3_furniture.glb", "glb/pass4_cast_doors.glb", "glb/passes.json",
                "glb/passes.md"]
        gone = [n for n in need if not (folder / n).is_file()]
        check("TittyMountains save folder has all files", not gone, ", ".join(gone))
        stale = [k for k in tt if k.endswith("save_path")]
        check("TittyMountains theme records its local save folder only",
              tt.get("folder") == "saved_items/TittyMountains" and not stale,
              str(tt.get("folder")))
        check("TittyMountains saved plan matches the generated plan",
              saved_plan.get("id") == plan["id"] and gens.get("generator_count") == 22,
              f"id {saved_plan.get('id')}, generators {gens.get('generator_count')}")

    # ---- GM pack content and cross-file checks
    from worldsmith_planner.gm_lint import gm_checks
    for label, ok_gm, det in gm_checks("TittyMountains", ROOT / "saved_items" / "TittyMountains"):
        check(label, ok_gm, det)

    # ---- report
    failed = 0
    for label, passed, det in results:
        if not passed:
            failed += 1
        print(f"[{'PASS' if passed else 'FAIL'}] {label}" + (f" — {det}" if det else ""))
    print("")
    if failed:
        print(f"SELF-CHECK FAILED: {failed} of {len(results)} checks failed.")
        return 1
    print(f"SELF-CHECK PASSED: {len(results)} of {len(results)} checks passed.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
