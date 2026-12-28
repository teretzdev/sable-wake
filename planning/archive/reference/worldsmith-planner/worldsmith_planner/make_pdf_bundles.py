"""Build one print-ready PDF bundle per theme.

Each bundle holds the runbook, arc, every GM pack file and every map SVG.
Uses headless Chrome to print an HTML file to PDF.

Usage:
    python -m worldsmith_planner.make_pdf_bundles
Output:
    saved_items/<theme>/bundle.pdf
"""

from __future__ import annotations

import base64
import html
import os
import re
import shutil
import subprocess
import sys
import tempfile
from pathlib import Path

from .theme_registry import ROOT, load_themes


def find_chrome() -> str | None:
    env = os.environ.get("CHROME_PATH")
    if env and Path(env).is_file():
        return env
    for name in ("chrome", "google-chrome", "chromium", "chromium-browser"):
        found = shutil.which(name)
        if found:
            return found
    candidates = [
        r"C:\Program Files\Google\Chrome\Application\chrome.exe",
        r"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
        os.path.expandvars(r"%LOCALAPPDATA%\Google\Chrome\Application\chrome.exe"),
    ]
    for c in candidates:
        if c and Path(c).is_file():
            return c
    return None


def inline(text: str) -> str:
    text = html.escape(text)
    text = re.sub(r"\*\*(.+?)\*\*", r"<strong>\1</strong>", text)
    text = re.sub(r"`([^`]+)`", r"<code>\1</code>", text)
    return text


def md_to_html(md: str) -> str:
    lines = md.replace("\r\n", "\n").split("\n")
    out: list[str] = []
    i = 0
    para: list[str] = []
    in_code = False

    def flush() -> None:
        if para:
            out.append("<p>" + inline(" ".join(para)) + "</p>")
            para.clear()

    while i < len(lines):
        ln = lines[i]
        if ln.strip().startswith("```"):
            flush()
            in_code = not in_code
            out.append("<pre>" if in_code else "</pre>")
            i += 1
            continue
        if in_code:
            out.append(html.escape(ln))
            i += 1
            continue
        if ln.startswith("|") and i + 1 < len(lines) and re.match(r"^\|[\s:|-]+\|?\s*$", lines[i + 1]):
            flush()
            rows = []
            while i < len(lines) and lines[i].startswith("|"):
                rows.append([c.strip() for c in lines[i].strip().strip("|").split("|")])
                i += 1
            out.append("<table>")
            out.append("<tr>" + "".join(f"<th>{inline(c)}</th>" for c in rows[0]) + "</tr>")
            for row in rows[2:]:
                out.append("<tr>" + "".join(f"<td>{inline(c)}</td>" for c in row) + "</tr>")
            out.append("</table>")
            continue
        m = re.match(r"^(#{1,4})\s+(.*)$", ln)
        if m:
            flush()
            lvl = len(m.group(1))
            out.append(f"<h{lvl}>{inline(m.group(2))}</h{lvl}>")
            i += 1
            continue
        if re.match(r"^\s*[-*]\s+", ln):
            flush()
            items = []
            while i < len(lines) and re.match(r"^\s*[-*]\s+", lines[i]):
                items.append(re.sub(r"^\s*[-*]\s+", "", lines[i]))
                i += 1
            out.append("<ul>" + "".join(f"<li>{inline(x)}</li>" for x in items) + "</ul>")
            continue
        if re.match(r"^\s*\d+\.\s+", ln):
            flush()
            items = []
            while i < len(lines) and re.match(r"^\s*\d+\.\s+", lines[i]):
                items.append(re.sub(r"^\s*\d+\.\s+", "", lines[i]))
                i += 1
            out.append("<ol>" + "".join(f"<li>{inline(x)}</li>" for x in items) + "</ol>")
            continue
        if ln.strip():
            para.append(ln.strip())
        else:
            flush()
        i += 1
    flush()
    if in_code:
        out.append("</pre>")
    return "\n".join(out)


CSS = """
@page { size: A4; margin: 14mm; }
body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 10.5pt; line-height: 1.4; color: #111; }
h1 { font-size: 21pt; border-bottom: 2px solid #333; padding-bottom: 4px; margin-top: 0; }
h2 { font-size: 14pt; margin-top: 18px; page-break-after: avoid; }
h3 { font-size: 12pt; page-break-after: avoid; }
table { border-collapse: collapse; width: 100%; margin: 8px 0; font-size: 9pt; }
th, td { border: 1px solid #999; padding: 3px 5px; text-align: left; vertical-align: top; }
th { background: #eee; }
code { background: #f2f2f2; padding: 0 3px; }
pre { background: #f5f5f5; padding: 6px; overflow-wrap: anywhere; white-space: pre-wrap; }
img.map { display: block; max-width: 100%; max-height: 250mm; margin: 8px auto; }
section { page-break-before: always; }
section.first { page-break-before: avoid; }
"""


def build_html(t: dict) -> str:
    folder = ROOT / t["folder"]
    parts = [f"<!doctype html><html><head><meta charset='utf-8'>",
             f"<style>{CSS}</style></head><body>"]
    parts.append(f"<h1>{html.escape(t.get('name', t['theme']))} — GM bundle</h1>")
    parts.append(f"<p><strong>Theme folder:</strong> {html.escape(t.get('folder', ''))}</p>")

    docs: list[Path] = []
    if (folder / "runbook.md").is_file():
        docs.append(folder / "runbook.md")
    gm = folder / "gm_pack"
    if gm.is_dir():
        # arc first, then the rest alphabetically
        arc = gm / "arc.md"
        if arc.is_file():
            docs.append(arc)
        docs += [p for p in sorted(gm.glob("*.md")) if p != arc]
    first = True
    for d in docs:
        cls = ' class="first"' if first else ""
        first = False
        parts.append(f"<section{cls}>{md_to_html(d.read_text(encoding='utf-8'))}</section>")

    for svg in sorted(folder.glob("map*.svg")):
        b64 = base64.b64encode(svg.read_bytes()).decode("ascii")
        parts.append(f"<section><h2>{html.escape(svg.stem)}</h2>"
                     f"<img class='map' src='data:image/svg+xml;base64,{b64}'></section>")
    parts.append("</body></html>")
    return "\n".join(parts)


def build_one(t: dict, chrome: str, tmp: Path) -> Path:
    folder = ROOT / t["folder"]
    out = folder / "bundle.pdf"
    html_path = tmp / f"{t['theme']}.html"
    html_path.write_text(build_html(t), encoding="utf-8")
    cmd = [chrome, "--headless=new", "--disable-gpu", "--no-sandbox",
           "--no-pdf-header-footer", f"--print-to-pdf={out}", html_path.as_uri()]
    proc = subprocess.run(cmd, capture_output=True, text=True, timeout=180)
    if not out.is_file() or out.stat().st_size == 0:
        raise RuntimeError((proc.stderr or proc.stdout).strip()[-400:])
    return out


def main() -> int:
    chrome = find_chrome()
    if not chrome:
        print("Chrome not found. Set CHROME_PATH to chrome.exe and retry.", file=sys.stderr)
        return 1
    tmp = Path(tempfile.mkdtemp(prefix="wsplan_pdf_"))
    rc = 0
    try:
        for t in load_themes():
            try:
                out = build_one(t, chrome, tmp)
                kb = out.stat().st_size // 1024
                print(f"[OK] {t.get('name', t['theme'])}: {out.relative_to(ROOT)} ({kb} KB)")
            except Exception as e:  # noqa: BLE001
                print(f"[FAIL] {t.get('name', t['theme'])}: {e}", file=sys.stderr)
                rc = 1
    finally:
        shutil.rmtree(tmp, ignore_errors=True)
    return rc


if __name__ == "__main__":
    raise SystemExit(main())
