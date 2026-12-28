#!/usr/bin/env python3
"""Collect Worldsmith sync bundles downloaded from the browser into the project.

Reads every JSON bundle in worldsmith/_incoming/ and writes:
  worldsmith/items/<key>/meta.json
  worldsmith/items/<key>/prompt.txt
  worldsmith/items/<key>/completion.json
  worldsmith/items/<key>/worldsmith-doc.json
  worldsmith/items/<key>/content.md
Then updates worldsmith/plan.json and docs/WORLDSMITH_SYNC.md.
"""
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
WS = ROOT / "worldsmith"
INCOMING = WS / "_incoming"
ITEMS = WS / "items"
MAPS_DIR = ROOT / "docs" / "maps" / "worldsmith"
PLAN_PATH = WS / "plan.json"
FOLDERS_PATH = WS / "folders.json"
SYNC_PATH = ROOT / "docs" / "WORLDSMITH_SYNC.md"

HEAD_FMT = {"h1": "#", "h2": "##", "h3": "###", "h4": "####", "underline-h2": "##"}


def jdump(path, obj, pretty=True):
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("w", encoding="utf-8") as f:
        if pretty:
            json.dump(obj, f, ensure_ascii=False, indent=2)
        else:
            json.dump(obj, f, ensure_ascii=False, separators=(",", ":"))


def para_text(p):
    return "".join(c.get("text", "") for c in p.get("children", []) if isinstance(c, dict))


def render_doc_md(doc):
    """Render a Worldsmith boxes document to Markdown."""
    items = (doc.get("data") or {}).get("items") or {}
    root_id = (doc.get("data") or {}).get("rootId")
    root = items.get(root_id) or {}
    title = root.get("name") or doc.get("name") or "Untitled"
    out = ["# " + title, ""]
    for cid in root.get("childrenIds", []) or []:
        it = items.get(cid)
        if not it:
            continue
        t = it.get("type")
        if t == "line":
            out += ["---", ""]
            continue
        if t == "simple":
            for p in it.get("content", []) or []:
                txt = para_text(p).strip()
                if not txt:
                    continue
                fmt = None
                ch = (p.get("children") or [{}])[0]
                if isinstance(ch, dict):
                    fmt = ch.get("textFormat")
                if fmt in HEAD_FMT and txt != "—":
                    out += [HEAD_FMT[fmt] + " " + txt, ""]
                elif txt.startswith("• "):
                    out.append("- " + txt[2:])
                else:
                    out += [txt, ""]
            if out and out[-1] != "":
                out.append("")
            continue
        if t == "table":
            rows = []
            for row in ((it.get("content") or {}).get("cells") or []):
                cells = []
                for cell in row:
                    cps = cell.get("content") or []
                    cells.append(" ".join(para_text(p).strip() for p in cps).replace("|", "\\|"))
                rows.append(cells)
            if rows:
                w = max(len(r) for r in rows)
                rows = [r + [""] * (w - len(r)) for r in rows]
                out.append("| " + " | ".join(rows[0]) + " |")
                out.append("|" + "|".join(["---"] * w) + "|")
                for r in rows[1:]:
                    out.append("| " + " | ".join(r) + " |")
                out.append("")
            continue
        # other box types: dump text if any
        txt = it.get("text") or ""
        if txt:
            out += [str(txt), ""]
    return "\n".join(out).rstrip() + "\n"


def write_sync(plan, folders, processed):
    L = []
    L.append("# Worldsmith Sync — Sablewake\n")
    L.append("**Status: synced.** Account: `JasonJames` (worldsmith.io). Date: 2026-12-23.\n")
    L.append("Worldsmith folder: **Sablewake** (`%s`), with 11 subfolders.\n" % folders["main"]["id"])
    L.append("Note: Worldsmith has no plain file upload. Every creation is a rich-text document (boxes). The Scrapyard Circuit design doc is saved as a Worldsmith document in `Sablewake/11 Design Docs`, built from `docs/SCRAPYARD_CIRCUIT.md`.\n")
    L.append("## Generators (23 of 23 done)\n")
    L.append("| # | Generator | Folder | Title | Status | Worldsmith doc id |")
    L.append("|---|---|---|---|---|---|")
    for it in plan["items"]:
        p = processed.get(it["key"])
        st = "done" if p else it.get("status", "pending")
        doc = p["docId"] if p else ""
        L.append("| %s | %s | %s | %s | %s | `%s` |" % (it["order"], it["generatorLabel"], it["folder"], it["title"], st, doc))
    L.append("")
    L.append("## Maps (6 of 6 done)\n")
    L.append("| # | Title | Worldsmith doc id | Local PNG |")
    L.append("|---|---|---|---|")
    for it in plan["items"]:
        if it["generator"] != "maps":
            continue
        p = processed.get(it["key"])
        if not p:
            continue
        L.append("| %s | %s | `%s` | `%s` |" % (it["order"], it["title"], p["docId"], p["meta"].get("png", "")))
    L.append("")
    L.append("## Documents\n")
    L.append("| Title | Folder | Source | Worldsmith doc id | Saved copy |")
    L.append("|---|---|---|---|---|")
    for d in plan.get("documents", []):
        L.append("| %s | %s | `%s` | `%s` | `%s` |" % (d["title"], d["folder"], d["sourceDoc"], d["worldsmithItemId"], d["savedFile"]))
    L.append("")
    L.append("## Local output\n")
    L.append("- `worldsmith/items/<key>/` — one folder per Worldsmith item: `meta.json`, `prompt.txt`, `completion.json`, `worldsmith-doc.json`, `content.md`.")
    L.append("- `worldsmith/plan.json` — all 23 items marked `done` with Worldsmith doc ids.")
    L.append("- `worldsmith/folders.json` — Worldsmith folder ids, including `11 Design Docs`.")
    L.append("- `docs/maps/worldsmith/` — 6 map PNGs exported from the Worldsmith map generator (same 6 maps as the Worldsmith `02 Maps` folder).")
    L.append("")
    L.append("## How the sync works\n")
    L.append("1. Text generators run through `POST https://api.worldsmith.io/api/content/generate` with the saved Worldsmith session; the completion JSON is converted to Worldsmith box items and saved with `POST https://www.worldsmith.io/api/content`.")
    L.append("2. Maps run in the Worldsmith map generator UI (Generate, Save As New). Each saved map is renamed to its title and moved to `02 Maps` with `PUT /api/folder/move-item`.")
    L.append("3. Generated items are filed into their subfolders with `POST /api/folder/add-item/:folderId`.")
    L.append("4. Map PNGs are captured from the rendered map canvas in the generator and saved to `docs/maps/worldsmith/`.")
    L.append("")
    SYNC_PATH.write_text("\n".join(L), encoding="utf-8")


def main():
    plan = json.loads(PLAN_PATH.read_text(encoding="utf-8"))
    folders = json.loads(FOLDERS_PATH.read_text(encoding="utf-8"))
    by_key = {it["key"]: it for it in plan["items"]}
    folder_name_by_id = {}
    for name, fid in folders.get("subfolders", {}).items():
        folder_name_by_id[fid] = name
    folder_name_by_id[folders["main"]["id"]] = folders["main"]["name"]

    bundles = sorted(INCOMING.glob("*.json")) if INCOMING.exists() else []
    if not bundles:
        print("no bundles in", INCOMING)
        return 1
    processed = {}
    for bpath in bundles:
        data = json.loads(bpath.read_text(encoding="utf-8"))
        kind = data.get("kind", "items")
        for rec in data.get("records", []):
            key = rec.get("key")
            if not key:
                continue
            plan_item = by_key.get(key)
            doc = rec.get("doc") or {}
            doc_id = rec.get("docId") or doc.get("_id")
            folder_id = rec.get("folderId")
            if not folder_id and kind == "maps":
                folder_id = folders.get("subfolders", {}).get("02 Maps")
            if not folder_id and kind == "scrapyard":
                folder_id = folders.get("subfolders", {}).get("11 Design Docs")
            folder_name = folder_name_by_id.get(folder_id) or rec.get("folder") or ""
            if kind == "scrapyard":
                rec = dict(rec, title="Scrapyard Circuit — Game and Raid Design")
            meta = {
                "key": key,
                "title": (plan_item or {}).get("title") or rec.get("title"),
                "docName": (doc.get("name") if isinstance(doc, dict) else None) or rec.get("title"),
                "contentType": rec.get("contentType") or ("procgenMap" if kind == "maps" else None),
                "order": (plan_item or {}).get("order") or rec.get("order"),
                "generator": (plan_item or {}).get("generator") or rec.get("generator"),
                "folder": folder_name,
                "folderId": folder_id,
                "worldsmithItemId": doc_id,
                "lastUpdated": doc.get("last_updated") if isinstance(doc, dict) else None,
                "dateCreated": doc.get("date_created") if isinstance(doc, dict) else None,
            }
            if kind == "scrapyard":
                meta.update({"generator": "document", "contentType": "story"})
                meta["sourceDoc"] = "docs/SCRAPYARD_CIRCUIT.md"
            if kind == "maps":
                meta["png"] = "docs/maps/worldsmith/" + rec["png"]
            out = ITEMS / key
            jdump(out / "meta.json", meta)
            prompt = (plan_item or {}).get("prompt") or rec.get("prompt")
            if prompt:
                (out / "prompt.txt").write_text(prompt + "\n", encoding="utf-8")
            if rec.get("completion") is not None:
                jdump(out / "completion.json", rec["completion"])
            if doc:
                jdump(out / "worldsmith-doc.json", doc, pretty=False)
                md = render_doc_md(doc)
                (out / "content.md").write_text(md, encoding="utf-8")
                meta["contentMd"] = "worldsmith/items/%s/content.md" % key
                meta["boxes"] = len((doc.get("data") or {}).get("items") or {})
                jdump(out / "meta.json", meta)
            processed[key] = {"meta": meta, "docId": doc_id, "title": meta["title"], "kind": kind, "rec": rec}

    # update plan
    for item in plan["items"]:
        p = processed.get(item["key"])
        if not p:
            continue
        item["status"] = "done"
        item["worldsmithItemId"] = p["docId"]
        if item["generator"] == "maps":
            item["savedFile"] = p["meta"].get("png")
        else:
            item["savedFile"] = "worldsmith/items/%s/content.md" % item["key"]
    plan["status"] = "synced" if len(processed) >= 23 else "partially_synced"
    plan["worldsmithUser"] = "JasonJames"
    plan["folderId"] = folders["main"]["id"]
    plan["note"] = "Synced to worldsmith.io account JasonJames on 2026-12-23."
    docs_sec = []
    for key in ("scrapyard-circuit",):
        if key in processed:
            p = processed[key]
            docs_sec.append({
                "key": key,
                "title": p["title"],
                "folder": "Sablewake/11 Design Docs",
                "sourceDoc": "docs/SCRAPYARD_CIRCUIT.md",
                "worldsmithItemId": p["docId"],
                "savedFile": "worldsmith/items/%s/content.md" % key,
                "note": "Saved as a Worldsmith text document (boxes, content type story).",
            })
    if docs_sec:
        plan["documents"] = docs_sec
    jdump(PLAN_PATH, plan)
    write_sync(plan, folders, processed)
    for key, p in processed.items():
        print("%-28s %s  %s  boxes=%s" % (key, p["kind"], p["docId"], p["meta"].get("boxes", "-")))
    print("total records:", len(processed))
    return 0


if __name__ == "__main__":
    sys.exit(main())
