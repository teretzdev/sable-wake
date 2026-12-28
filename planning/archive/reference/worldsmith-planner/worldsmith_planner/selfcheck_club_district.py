"""Self-check for the Nightshade Mile deliverables (PvPvE club-district raid).

Regenerates the plan, district maps, interiors, GM pack and theme folder, then checks:
  - 22 requirements, all prompts unique, dependency order complete
  - runbook: 17 roster rows, 4 ending rows, save path in all 22 steps
  - district key: 9 blocks, 6 venues, 9 cut-throughs, 5 exfils
  - vault file: 3 locks, 5 crates
  - endings file: 4 endings (Total Wipe, Ditch, Fail, Loot Room) + exfil rules
  - night clock: 10 beats, 6 disruption rows
  - stats: 20 stat blocks, all 12 named Velvet Jackals present
  - the 3 SVGs are valid XML
  - GM map has the vault, the 12 Jackals and the endings
  - player handout has no GM info (vault, tunnel, endings, gang names) and keeps E1-E5
  - the GLB export has 4 stacked generation passes plus the final model, all valid
    glTF 2.0 binaries: pass 4 has the 17 named cast tokens (12 Jackals + 5 neutrals),
    5 exfil pads, 9 cut-through markers and 3 vault locks; pass 1 has none; and
    nightshade_mile.glb equals pass 4
  - each theme has its own save folder; NightshadeMile folder is complete and matches

Run from the project root:
    python -m worldsmith_planner.selfcheck_club_district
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
from .make_club_district_glb import CAST, CUTS, EXFILS

ROOT = Path(__file__).resolve().parent.parent
NM = ROOT / "nightshade_mile"
SAVED = ROOT / "saved_items"

STEPS = [
    "worldsmith_planner.make_club_district_plan",
    "worldsmith_planner.make_club_district_map",
    "worldsmith_planner.make_club_district_extras",
    "worldsmith_planner.make_club_district_interiors",
    "worldsmith_planner.make_club_district_arc",
    "worldsmith_planner.make_club_district_glb",
    "worldsmith_planner.save_club_district_theme",
]

JACKAL_NAMES = [
    "Vanta Six", "Rook Halloran", "Moxie Cyan", "Deacon Pale", "Sister Static",
    "Tally Vane", "Gutter Saint", "Nyx Caliber", "Kilowatt Brask", "Lace Marrow",
    "Pup Mendoza", "Old Cass",
]
HANDOUT_FORBIDDEN = [
    "VAULT ROOM", "vault tunnel", "VAULT", "Crown", "TOTAL WIPE", "DITCH",
    "LOOT ROOM", "FAIL", "P8", "P1", "P2", "P3", "P4", "P5", "P6", "P7", "P9",
    "Vanta", "Tally", "Deacon", "Sister Static", "Rook", "Moxie", "Gutter",
    "Nyx", "Kilowatt", "Lace", "Pup", "Old Cass", "PENTHOUSE", "Jackal HQ",
]
# "Jackal HQ" in the B7 subtitle would leak GM info too, so the handout must not carry it.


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
    plan = json.loads((NM / "plan_club_district.json").read_text(encoding="utf-8"))
    reqs = plan["requirements"]
    prompts = [r["input_prompt"] for r in reqs]
    check("plan has 22 requirements", len(reqs) == 22, f"found {len(reqs)}")
    check("all 22 prompts are unique", len(set(prompts)) == 22 and all(prompts),
          f"unique {len(set(prompts))} of {len(prompts)}")
    order_ok = all(d in plan["order"] for r in reqs for d in r["depends_on"])
    check("dependency order covers every dependency", order_ok)

    # ---- runbook
    runbook = (NM / "runbook_club_district.md").read_text(encoding="utf-8")
    roster_rows = len(re.findall(r"^\| [^|]+ \| \*\*[^*]+\*\* \|", runbook, re.M))
    check("runbook has 17 roster rows (12 Jackals + 5 neutrals)", roster_rows == 17,
          f"found {roster_rows}")
    ending_rows = len(re.findall(r"^\| \d \| (TOTAL WIPE|DITCH|FAIL|LOOT ROOM)", runbook, re.M))
    check("runbook has 4 ending rows", ending_rows == 4, f"found {ending_rows}")
    save_line = "**Save to:** `saved_items/NightshadeMile/`"
    save_steps = runbook.count(save_line)
    check("runbook names the local save folder in all 22 steps", save_steps == 22,
          f"found {save_steps} of 22")
    check("runbook lists all 12 named Jackals", all(n in runbook for n in JACKAL_NAMES))

    # ---- district key
    dist = (NM / "district_club_district.md").read_text(encoding="utf-8")
    blocks = re.findall(r"^\| \*\*(B\d+)\*\* \|", dist, re.M)
    venues = re.findall(r"^### (C\d) · ", dist, re.M)
    exfils = re.findall(r"^\| \*\*(E\d)\*\* \|", dist, re.M)
    cuts = re.findall(r"^\| \*\*(P\d)\*\* \|", dist, re.M)
    check("district key has 9 blocks", len(blocks) == 9 and len(set(blocks)) == 9, f"found {len(blocks)}")
    check("district key has 6 venues", len(venues) == 6 and len(set(venues)) == 6, f"found {len(venues)}")
    check("district key has 5 exfils", len(exfils) == 5 and len(set(exfils)) == 5,
          ", ".join(exfils))
    check("district key has 9 cut-throughs", len(cuts) == 9 and len(set(cuts)) == 9, f"found {len(cuts)}")

    # ---- vault
    vault = (NM / "vault_club_district.md").read_text(encoding="utf-8")
    locks = re.findall(r"^### Lock (\d) — ", vault, re.M)
    crates = re.findall(r"^\| \*\*(V\d)\*\* \|", vault, re.M)
    check("vault file has 3 locks", locks == ["1", "2", "3"], ", ".join(locks))
    check("vault file has 5 crates", len(crates) == 5, f"found {len(crates)}")

    # ---- endings
    endings = (NM / "endings_club_district.md").read_text(encoding="utf-8")
    end_heads = re.findall(r"^## Ending (\d) — (.+)$", endings, re.M)
    end_txt = " ".join(t for _, t in end_heads).upper()
    check("endings file has 4 endings", [n for n, _ in end_heads] == ["1", "2", "3", "4"],
          f"found {len(end_heads)}")
    check("endings cover Total Wipe, Ditch, Fail and Loot Room",
          all(k in end_txt for k in ("TOTAL WIPE", "DITCH", "FAIL", "LOOT ROOM")))
    check("endings file states exfils are by choice", "by choice" in endings and "E1" in endings)

    # ---- night clock
    night = (NM / "night_club_district.md").read_text(encoding="utf-8")
    beats = re.findall(r"^\| (\d+) \| \d\d:\d\d \|", night, re.M)
    night_part = night.split("## d6 disruption", 1)[1].split("## Alarm meter", 1)[0]
    disrupt = re.findall(r"^\| (\d) \| ", night_part, re.M)
    check("night clock has 10 beats", len(beats) == 10, f"found {len(beats)}")
    check("disruption table has 6 entries", len(disrupt) == 6, f"found {len(disrupt)}")

    # ---- stats: 20 blocks, 12 named Jackals
    stats = (NM / "stats_club_district.md").read_text(encoding="utf-8")
    stat_heads = re.findall(r"^### (.+?) — CR ", stats, re.M)
    check("stats file has 20 stat blocks", len(stat_heads) == 20 and len(set(stat_heads)) == 20,
          f"found {len(stat_heads)} blocks, {len(set(stat_heads))} unique names")
    missing_named = [n for n in JACKAL_NAMES if n not in stat_heads]
    check("stats include all 12 named Velvet Jackals", not missing_named,
          ", ".join(missing_named))

    # ---- arc pack: 5 acts, 10 jobs, 6 Mile Skills, 6 unique loot, one-long-raid plan
    arc = (NM / "arc_club_district.md").read_text(encoding="utf-8")
    arc_jobs = re.findall(r"^### Job (\d+) — ", arc, re.M)
    check("arc has 10 jobs", len(arc_jobs) == 10 and len(set(arc_jobs)) == 10,
          f"found {len(arc_jobs)} jobs")
    arc_acts = re.findall(r"^\| \*\*(\d)\*\* \| \*\*[^*]+\*\* \| levels ", arc, re.M)
    check("arc has 5 acts", sorted(arc_acts) == ["1", "2", "3", "4", "5"],
          f"found acts {', '.join(arc_acts)}")
    skills_sec = arc.split("## Mile Skills", 1)[-1].split("## Unique loot", 1)[0]
    arc_skills = re.findall(r"^\| \*\*[^*]+\*\* \| [^|]+ \| Job \d+ \|", skills_sec, re.M)
    check("arc has 6 Mile Skills", len(arc_skills) == 6, f"found {len(arc_skills)}")
    weapons_sec = arc.split("## Unique loot", 1)[-1].split("## Favors", 1)[0]
    arc_weapons = re.findall(r"^\| \*\*[^*]+\*\* \| [^|]+ \| [^|]+ \| Job \d+ \|", weapons_sec, re.M)
    check("arc has 6 unique loot pieces", len(arc_weapons) == 6, f"found {len(arc_weapons)}")
    check("arc has the one-long-night plan", "## Option: one long night" in arc and arc.count("| Job ") >= 10)

    # ---- SVG files are valid XML
    svgs = ["map_club_district.svg", "map_club_district_handout.svg", "map_club_district_interiors.svg"]
    bad = []
    for name in svgs:
        try:
            ET.parse(NM / name)
        except ET.ParseError as exc:
            bad.append(f"{name}: {exc}")
    check("the 3 SVG files are valid XML", not bad, "; ".join(bad))

    # ---- GLB export: 4 stacked generation passes + final model, all valid glTF 2.0
    glb_dir = NM / "glb"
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
        check("pass 4 has all 17 named cast tokens (12 Jackals + 5 neutrals)",
              len(CAST) == 17 and not missing_cast,
              "missing: " + ", ".join(missing_cast) if missing_cast else "")
        jackals = [c[0] for c in CAST if c[2] == "Velvet Jackals"]
        neutrals = [c[0] for c in CAST if c[2] == "Neutral"]
        check("cast has 12 Velvet Jackals and 5 neutrals",
              len(jackals) == 12 and len(neutrals) == 5,
              f"{len(jackals)} Jackals, {len(neutrals)} neutrals")
        check("every named Jackal is on the GLB cast",
              all(n in jackals for n in JACKAL_NAMES),
              ", ".join(n for n in JACKAL_NAMES if n not in jackals))
        want_exfils = sorted(f"Exfil/{e[0]}" for e in EXFILS)
        got_exfils = sorted(n for n in final_names if n.startswith("Exfil/"))
        check("pass 4 has the 5 exfil pads (E1-E5)", got_exfils == want_exfils,
              ", ".join(got_exfils))
        want_cuts = sorted(f"Cut-through/{c[0]}" for c in CUTS)
        got_cuts = sorted(n for n in final_names if n.startswith("Cut-through/"))
        check("pass 4 has the 9 cut-through markers (P1-P9)", got_cuts == want_cuts,
              ", ".join(got_cuts))
        want_locks = ["Vault Room/Lock 1", "Vault Room/Lock 2", "Vault Room/Lock 3"]
        got_locks = sorted(n for n in final_names if n.startswith("Vault Room/Lock "))
        check("pass 4 has the 3 vault locks", got_locks == want_locks, ", ".join(got_locks))
        check("pass 1 shell has no cast, exfil, cut-through or vault lock",
              not any(n.startswith(("Cast/", "Exfil/", "Cut-through/", "Vault Room/Lock "))
                      for n in first_names))
        check("passes stack (pass 1 nodes are inside pass 4)", first_names <= final_names,
              f"{len(first_names - final_names)} missing")
        final_path = glb_dir / manifest["final"]["file"]
        pass4_path = glb_dir / passes[-1]["file"]
        check("nightshade_mile.glb is identical to pass 4",
              final_path.read_bytes() == pass4_path.read_bytes())

    # ---- GM map content
    gm_map = (NM / "map_club_district.svg").read_text(encoding="utf-8")
    check("GM map has the vault room, 5 exfils, 4 endings and 12 Jackals",
          all(k in gm_map for k in ("VAULT ROOM", "THE FOUR ENDINGS", "TOTAL WIPE", "DITCH",
                                    "FAIL", "LOOT ROOM", "FIVE EXFILS"))
          and all(n in gm_map for n in JACKAL_NAMES))

    # ---- player handout: no GM info, still shows the 5 exfils
    handout = (NM / "map_club_district_handout.svg").read_text(encoding="utf-8")
    handout_txt = (NM / "map_club_district_handout.txt").read_text(encoding="utf-8")
    found_bad = [f for f in HANDOUT_FORBIDDEN if f in handout or f in handout_txt]
    check("handout has no vault, tunnel, endings or gang names", not found_bad,
          "found: " + ", ".join(found_bad) if found_bad else "")
    missing_e = [e for e in ("E1", "E2", "E3", "E4", "E5")
                 if e not in handout or e not in handout_txt]
    check("handout keeps all 5 exfils and the 'by choice' rule",
          not missing_e and "BY CHOICE" in handout and "BY CHOICE" in handout_txt,
          ", ".join(missing_e))

    # ---- themes: one save folder each, no shared folder
    index = json.loads((SAVED / "themes.json").read_text(encoding="utf-8"))["themes"]
    slugs = [t["theme"] for t in index]
    folders = [t["folder"] for t in index]
    ids = [t.get("plan_id") for t in index]
    check("theme list has NightshadeMile, TittyMountains and cyberpunk-city",
          {"NightshadeMile", "TittyMountains", "cyberpunk-city"} <= set(slugs), ", ".join(slugs))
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

    nm = next((t for t in index if t["theme"] == "NightshadeMile"), None)
    if nm:
        folder = ROOT / nm["folder"]
        saved_plan = json.loads((folder / "plan.json").read_text(encoding="utf-8"))
        gens = json.loads((folder / "generators.json").read_text(encoding="utf-8"))
        need = ["README.md", "plan.json", "generators.json", "runbook.md",
                "map.svg", "map.txt", "map_handout.svg", "map_handout.txt",
                "map_interiors.svg", "map_interiors.txt",
                "gm_pack/district.md", "gm_pack/vault.md", "gm_pack/endings.md",
                "gm_pack/night.md", "gm_pack/stats.md", "gm_pack/opening_scene.md",
                "gm_pack/arc.md",
                "glb/nightshade_mile.glb", "glb/pass1_shell.glb", "glb/pass2_fixtures.glb",
                "glb/pass3_props.glb", "glb/pass4_cast_locks.glb", "glb/passes.json",
                "glb/passes.md"]
        gone = [n for n in need if not (folder / n).is_file()]
        check("NightshadeMile save folder has all files", not gone, ", ".join(gone))
        stale = [k for k in nm if k.endswith("save_path")]
        check("NightshadeMile theme records its local save folder only",
              nm.get("folder") == "saved_items/NightshadeMile" and not stale,
              str(nm.get("folder")))
        check("NightshadeMile saved plan matches the generated plan",
              saved_plan.get("id") == plan["id"] and gens.get("generator_count") == 22,
              f"id {saved_plan.get('id')}, generators {gens.get('generator_count')}")

    # ---- GM pack content and cross-file checks
    from worldsmith_planner.gm_lint import gm_checks
    for label, ok_gm, det in gm_checks("NightshadeMile", ROOT / "saved_items" / "NightshadeMile"):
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
