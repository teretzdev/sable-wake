"""Self-check for the Cyberpunk City deliverables.

Regenerates the plan, city map, town map, GLB model and theme folder, then checks:
  - 22 requirements, all prompts unique, dependency order complete
  - the 2 SVGs are valid XML
  - the GLB export has 4 stacked generation passes plus the final model, all valid
    glTF 2.0 binaries: pass 4 has the 4 named NPCs, 5 exfil pads and 3 vault locks,
    pass 1 has none, and cyberpunk_city.glb equals pass 4
  - each theme has its own save folder; cyberpunk-city folder is complete and matches

Run from the project root:
    python -m worldsmith_planner.selfcheck_cyberpunk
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
from .make_cyberpunk_glb import CAST, EXFILS

ROOT = Path(__file__).resolve().parent.parent
SAVED = ROOT / "saved_items"
CYBER = ROOT  # cyberpunk source files live in the project root

STEPS = [
    "worldsmith_planner.make_cyberpunk_plan",
    "worldsmith_planner.make_cyberpunk_map",
    "worldsmith_planner.make_cyberpunk_town_map",
    "worldsmith_planner.make_cyberpunk_arc",
    "worldsmith_planner.make_cyberpunk_gm",
    "worldsmith_planner.make_cyberpunk_glb",
    "worldsmith_planner.save_cyberpunk_theme",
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
    check("regenerate plan, maps, theme folder", ok, detail)
    if not ok:
        for label, passed, det in results:
            print(f"[{'PASS' if passed else 'FAIL'}] {label}" + (f" — {det}" if det else ""))
        return 1

    # ---- plan JSON: 22 requirements, unique prompts
    plan = json.loads((ROOT / "plan_cyberpunk_city.json").read_text(encoding="utf-8"))
    reqs = plan["requirements"]
    prompts = [r["input_prompt"] for r in reqs]
    check("plan has 22 requirements", len(reqs) == 22, f"found {len(reqs)}")
    check("all 22 prompts are unique", len(set(prompts)) == 22 and all(prompts),
          f"unique {len(set(prompts))} of {len(prompts)}")
    order_ok = all(d in plan["order"] for r in reqs for d in r["depends_on"])
    check("dependency order covers every dependency", order_ok)

    # ---- SVGs valid XML
    for svg_name in ("map_cyberpunk_city.svg", "map_cyberpunk_town.svg"):
        p = ROOT / svg_name
        try:
            ET.parse(p)
            check(f"{svg_name} is valid XML", True)
        except ET.ParseError as e:
            check(f"{svg_name} is valid XML", False, str(e))

    # ---- arc pack: 5 acts, 10 jobs, 6 City Skills, 6 unique loot, one-long-night plan
    arc = (ROOT / "arc_cyberpunk_city.md").read_text(encoding="utf-8")
    arc_jobs = re.findall(r"^### Job (\d+) — ", arc, re.M)
    check("arc has 10 jobs", len(arc_jobs) == 10 and len(set(arc_jobs)) == 10,
          f"found {len(arc_jobs)} jobs")
    arc_acts = re.findall(r"^\| \*\*(\d)\*\* \| \*\*[^*]+\*\* \| levels ", arc, re.M)
    check("arc has 5 acts", sorted(arc_acts) == ["1", "2", "3", "4", "5"],
          f"found acts {', '.join(arc_acts)}")
    skills_sec = arc.split("## City Skills", 1)[-1].split("## Unique loot", 1)[0]
    arc_skills = re.findall(r"^\| \*\*[^*]+\*\* \| [^|]+ \| Job \d+ \|", skills_sec, re.M)
    check("arc has 6 City Skills", len(arc_skills) == 6, f"found {len(arc_skills)}")
    loot_sec = arc.split("## Unique loot", 1)[-1].split("## Favors", 1)[0]
    arc_loot = re.findall(r"^\| \*\*[^*]+\*\* \| [^|]+ \| [^|]+ \| Job \d+ \|", loot_sec, re.M)
    check("arc has 6 unique loot pieces", len(arc_loot) == 6, f"found {len(arc_loot)}")
    check("arc has the one-long-night plan", "## Option: one long night" in arc and arc.count("| Job ") >= 10)

    # ---- saved folder
    folder = ROOT / "saved_items" / "cyberpunk-city"
    saved_plan = json.loads((folder / "plan.json").read_text(encoding="utf-8"))
    gens = json.loads((folder / "generators.json").read_text(encoding="utf-8"))
    need = ["README.md", "plan.json", "generators.json", "runbook.md",
            "map.svg", "map.txt", "map_town.svg", "map_town.txt",
            "gm_pack/district.md", "gm_pack/vault.md", "gm_pack/night.md",
            "gm_pack/stats.md", "gm_pack/opening_scene.md", "gm_pack/arc.md",
            "glb/cyberpunk_city.glb", "glb/pass1_shell.glb", "glb/pass2_fixtures.glb",
            "glb/pass3_props.glb", "glb/pass4_cast_exfils_vault.glb", "glb/passes.json",
            "glb/passes.md"]
    gone = [n for n in need if not (folder / n).is_file()]
    check("cyberpunk-city save folder has all files", not gone, ", ".join(gone))
    check("cyberpunk-city saved plan matches the generated plan",
          saved_plan.get("id") == plan["id"] and gens.get("generator_count") == 22,
          f"id {saved_plan.get('id')}, generators {gens.get('generator_count')}")

    # ---- GLB export: 4 stacked generation passes + final model, all valid glTF 2.0
    glb_dir = ROOT / "cyberpunk_city" / "glb"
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
        missing_cast = [c[0] for c in CAST if f"Cast/{c[0]}" not in final_names]
        check("pass 4 has all 4 named NPCs", not missing_cast,
              "missing: " + ", ".join(missing_cast) if missing_cast else "")
        want_exfils = sorted(f"Exfil/{e[0]}" for e in EXFILS)
        got_exfils = sorted(n for n in final_names if n.startswith("Exfil/"))
        check("pass 4 has the 5 exfil pads (E1-E5)", got_exfils == want_exfils,
              ", ".join(got_exfils))
        want_locks = ["Vault Room/Lock 1", "Vault Room/Lock 2", "Vault Room/Lock 3"]
        got_locks = sorted(n for n in final_names if n.startswith("Vault Room/Lock "))
        check("pass 4 has the 3 vault locks", got_locks == want_locks, ", ".join(got_locks))
        check("pass 1 shell has no cast, exfil or vault locks",
              not any(n.startswith(("Cast/", "Exfil/", "Vault Room/Lock ")) for n in first_names))
        check("passes stack (pass 1 nodes are inside pass 4)", first_names <= final_names,
              f"{len(first_names - final_names)} missing")
        final_path = glb_dir / manifest["final"]["file"]
        pass4_path = glb_dir / passes[-1]["file"]
        check("cyberpunk_city.glb is identical to pass 4",
              final_path.read_bytes() == pass4_path.read_bytes())

    # ---- themes index
    index = json.loads((SAVED / "themes.json").read_text(encoding="utf-8"))["themes"]
    slugs = [t["theme"] for t in index]
    folders = [t["folder"] for t in index]
    ids = [t.get("plan_id") for t in index]
    check("theme list includes cyberpunk-city, TittyMountains and NightshadeMile",
          {"cyberpunk-city", "TittyMountains", "NightshadeMile"} <= set(slugs), ", ".join(slugs))
    check("each theme has its own save folder (no shared folder)",
          len(set(folders)) == len(folders) and len(set(ids)) == len(ids),
          ", ".join(folders))

    # ---- GM pack content and cross-file checks
    from worldsmith_planner.gm_lint import gm_checks
    for label, ok_gm, det in gm_checks("cyberpunk-city", folder):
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
