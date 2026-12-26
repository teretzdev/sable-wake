#!/usr/bin/env python3
"""Build the Marrowhold (Fantasy) map reskin from the base SVG (W5: same shapes, new look)."""
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "raw/output/01-town-map-base.svg"
DST = ROOT / "raw/output/01-town-map-marrowhold.svg"

svg = SRC.read_text(encoding="utf-8")

# New style block: green-gold dusk, old stone, warm halo.
STYLE = """    <style>
      .dist { stroke:#5a6a44; stroke-width:1.5; }
      .dname { font-size:16.5px; font-weight:700; letter-spacing:1.2px; fill:#f7e9b0; text-anchor:middle; paint-order:stroke; stroke:#0c1109; stroke-width:3.5px; stroke-opacity:.9; stroke-linejoin:round; }
      .dsub { font-size:11.5px; fill:#c9d68f; text-anchor:middle; paint-order:stroke; stroke:#0c1109; stroke-width:3px; stroke-opacity:.85; stroke-linejoin:round; }
      .lname { font-size:13.5px; font-weight:700; fill:#fff3cf; paint-order:stroke; stroke:#0c1109; stroke-width:4px; stroke-opacity:.9; stroke-linejoin:round; }
      .street { font-size:10.5px; fill:#d8c48c; letter-spacing:.3px; paint-order:stroke; stroke:#0c1109; stroke-width:2.8px; stroke-opacity:.85; stroke-linejoin:round; }
      .road-c { fill:none; stroke:#3a3320; stroke-width:15; stroke-linecap:round; stroke-linejoin:round; }
      .road-f { fill:none; stroke:#b99b55; stroke-width:9; stroke-linecap:round; stroke-linejoin:round; }
      .bnum { font-size:8.2px; font-weight:700; fill:#ffffff; text-anchor:middle; }
      .bnum-dark { font-size:8.2px; font-weight:700; fill:#1a160e; text-anchor:middle; }
      .bnum-o { font-size:8.2px; font-weight:700; fill:#d8e0b0; text-anchor:middle; }
      .foot-h { font-size:11px; font-weight:700; letter-spacing:1.2px; fill:#f0c96a; }
      .foot-t { font-size:11px; fill:#c9d68f; }
    </style>"""

start = svg.index("    <style>")
end = svg.index("</style>", start) + len("</style>")
svg = svg[:start] + STYLE + svg[end:]

# Add rune-mote pattern and warm glow filter for the title and roads.
EXTRA_DEFS = """    <pattern id="motes" width="72" height="72" patternUnits="userSpaceOnUse" patternTransform="rotate(-6)">
      <circle cx="12" cy="14" r="1.2" fill="#f0c96a" fill-opacity=".20"/>
      <circle cx="48" cy="42" r="1.6" fill="#ffe6a0" fill-opacity=".16"/>
      <circle cx="64" cy="10" r=".9" fill="#9fdf80" fill-opacity=".18"/>
      <path d="M28 54 l4 -7 l4 7 M30 51 h4" stroke="#f0c96a" stroke-width="1" stroke-opacity=".16" fill="none" stroke-linecap="round"/>
      <path d="M8 44 l5 -4 l-5 -4" stroke="#c9d68f" stroke-width="1" stroke-opacity=".13" fill="none" stroke-linecap="round"/>
    </pattern>
    <radialGradient id="duskGlow" cx="50%" cy="38%" r="72%">
      <stop offset="0%" stop-color="#f0c96a" stop-opacity=".10"/>
      <stop offset="55%" stop-color="#3f6b3a" stop-opacity=".05"/>
      <stop offset="100%" stop-color="#0d120c" stop-opacity=".32"/>
    </radialGradient>
    <filter id="glow" x="-50%" y="-50%" width="200%" height="200%">
      <feGaussianBlur stdDeviation="2.4" result="blur"/>
      <feMerge>
        <feMergeNode in="blur"/>
        <feMergeNode in="SourceGraphic"/>
      </feMerge>
    </filter>
"""
svg = svg.replace("  <defs>\n", "  <defs>\n" + EXTRA_DEFS, 1)

# Color map: base -> Marrowhold (order matters: replace longer values first when they overlap).
COLORS = {
    "#fbf8f1": "#0d120c",
    "#f1ece2": "#182015",
    "#d3ccbd": "#33412c",
    "#d8d2c4": "#2a3623",
    "#26323d": "#f0c96a",
    "#5c6771": "#b8c48a",
    "#a9d0e2": "#163b3a",
    "#7fa9bd": "#3f7f6a",
    "#cfe6ef": "#6fbfa0",
    "#4f7d95": "#7fd0b0",
    "#3f6e85": "#8fd8b8",
    "#6f6a60": "#6b7a4a",
    "#4e4a42": "#b8c48a",
    "#dcd3c3": "#2a2f1f",
    "#d7dde3": "#243326",
    "#dfcdc2": "#332a1c",
    "#cfe2c4": "#263a24",
    "#e6dcc8": "#2f2a1e",
    "#f0dfb4": "#37301c",
    "#d2dde2": "#1f3229",
    "#e2d9c6": "#2c3320",
    "#c8c0b0": "#3a3320",
    "#fbfaf5": "#b99b55",
    "#dccaa8": "#5a4a32",
    "#7c6b52": "#d8b56a",
    "#b8a582": "#8a7346",
    "#f8f4ea": "#2c2a1c",
    "#5a5246": "#f0c96a",
    "#ece7db": "#1c2416",
    "#a39b8a": "#8a9a55",
    "#93a9bb": "#3a3a22",
    "#3e566b": "#f0d27a",
    "#dce9f2": "#fff0b0",
    "#6f8ea6": "#5a4a2a",
    "#b07a6e": "#4a3a2a",
    "#6b5049": "#e0a85a",
    "#8a5d55": "#6a4a2a",
    "#c3e4d4": "#213a26",
    "#4f7a63": "#8fd070",
    "#7fb27a": "#4faa5a",
    "#6b533f": "#8a6a3a",
    "#cf7a55": "#c25a4a",
    "#7a4a36": "#d88a6a",
    "#dba64b": "#d8a04a",
    "#7a5a2a": "#c9a35a",
    "#7fa88a": "#7fae6a",
    "#47614f": "#a8c890",
    "#f6eedd": "#e8dab0",
    "#c2a07a": "#3a3222",
    "#7a6a52": "#c9a860",
    "#ffe28a": "#ffe9a0",
    "#f6f1e6": "#2a261a",
    "#4a463d": "#f0d27a",
    "#1f6f96": "#e0a83a",
    "#8a5a2b": "#9a5f2e",
    "#6a6a6a": "#b8c48a",
    "#6b3fa0": "#7a4fa8",
    "#2b4a5c": "#f0c96a",
    "#6a7f8c": "#8a9a55",
    "#4b5560": "#b99b55",
    "#7a7468": "#9aa57a",
    "#8a8578": "#8a9a55",
}
for old, new in COLORS.items():
    svg = svg.replace(old, new)
    svg = svg.replace(old.upper(), new)
svg = svg.replace('fill="#ffffff"', 'fill="#fff6da"')
svg = svg.replace('stroke="#ffffff"', 'stroke="#fff6da"')

# The first badge text group is the timed group (dark text on gold).
svg = svg.replace('    <g class="bnum">\n      <text x="836" y="563">B01</text>', '    <g class="bnum-dark">\n      <text x="836" y="563">B01</text>', 1)

# Header and labels.
svg = svg.replace(">GRAYHAVEN</text>", ' filter="url(#glow)">MARROWHOLD</text>', 1)
svg = svg.replace("Base map · Modern layer · one shape, three skins", "Fantasy layer · green-gold dusk, stone, timber, torches · same shape as the base map")
svg = svg.replace("Base map v1 · Dec 20, 2026 · drawn from planning/10-town-plan.md", "Reskin 2 of 2 · copied from 01-town-map-base.svg (W5)")
svg = svg.replace("WorldSmith has no prompt-driven town map: this base is drawn in SVG.", "Same shapes as Grayhaven. Only the look changes: green-gold dusk, torches, old stone.")
svg = svg.replace("Copy this shape twice; reskin for Neon Grid and Marrowhold (W5).", "Drawn from planning/10-town-plan.md.")
svg = svg.replace("L6 THE UNDERCROFT — under every district (subway · sewers · old line)", "L6 THE UNDERCROFT — under every district (catacombs · flood drains · sealed vaultways)")
svg = svg.replace(">ironworks · machine shops</text>", ">forge row</text>")
svg = svg.replace('<rect x="0" y="0" width="1600" height="1150" fill="#0d120c"/>', '<rect x="0" y="0" width="1600" height="1150" fill="#0d120c"/>', 1)

# Warm overlays inside the clipped map: rune motes and dusk vignette.
svg = svg.replace(
    '    <!-- street labels -->',
    '    <rect x="40" y="92" width="1520" height="943" fill="url(#motes)"/>\n    <rect x="40" y="92" width="1520" height="943" fill="url(#duskGlow)" pointer-events="none"/>\n\n    <!-- street labels -->',
    1,
)

DST.write_text(svg, encoding="utf-8")
print(f"wrote {DST} ({len(svg)} bytes)")
