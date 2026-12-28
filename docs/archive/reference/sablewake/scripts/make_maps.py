#!/usr/bin/env python3
"""Generate dark cyberpunk-style city maps and district street maps with Pillow."""
import json
import math
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent.parent
FONTS = ROOT / "assets" / "fonts"
OUT = ROOT / "docs" / "maps"
OUT.mkdir(parents=True, exist_ok=True)

city = json.loads((ROOT / "data" / "city.json").read_text())
sites = list(json.loads((ROOT / "data" / "sites.json").read_text())["sites"])
scene = json.loads((ROOT / "public" / "scene.json").read_text())
known = {s["id"] for s in sites}
for s in scene["sites"]:
    if s["id"] not in known:
        sites.append({**s, "desc": "Four cargo piers, two gantry cranes, a container yard, and the Tideborn smuggling berths."})
site_by_id = {s["id"]: s for s in sites}
districts = city["districts"]
district_by_id = {d["id"]: d for d in districts}

BG = "#050a13"
PANEL = "#08111e"
PANEL_2 = "#0a1524"
LINE = "#1c3952"
GRID = "#102033"
LAND = "#0e1d2e"
LAND_EDGE = "#2b577b"
ROAD = "#233850"
ROAD_EDGE = "#365571"
ROAD_MARK = "#9bb1c7"
TEXT = "#eaf4fc"
MUTED = "#8fa9bf"
DIM = "#5b7690"
CYAN = "#13e0ff"
AMBER = "#ffb020"
PINK = "#ff2e88"
GREEN = "#9dff5a"
ORANGE = "#ff6a3d"

RETAIL_COLOR = {"fuel": ORANGE, "liquor": PINK, "dispensary": GREEN}
KIND_LABEL = {
    "landmark": "Landmark", "civic": "Civic", "service": "Service", "nightlife": "Nightlife",
    "shop": "Shop", "retail": "Retail", "gang": "Gang HQ", "player": "Player crew",
    "mecha": "Mecha", "industrial": "Industry",
}
NS_ROADS = [(-320, -246, 262, 14), (-140, -244, 262, 14), (0, -246, 268, 18), (160, -246, 268, 14), (320, -246, 260, 14)]
EW_ROADS = [(-230, -338, 338, 14), (-110, -342, 448, 14), (20, -346, 346, 18), (140, -438, 340, 14)]
RING_RX, RING_RZ = 432.0, 300.0
ISLAND_RX, ISLAND_RZ, ISLAND_EXP = 470.0, 325.0, 2.8
BRIDGES = [
    {"name": "EASTGATE CAUSEWAY", "z": -110, "x0": 448, "x1": 660, "w": 20, "type": "road"},
    {"name": "TIDEWAY BRIDGE", "z": 140, "x0": -660, "x1": -444, "w": 20, "type": "road"},
    {"name": "METROLINK RAIL SPAN", "z": -20, "x0": -660, "x1": -462, "w": 13, "type": "rail"},
]
STATIONS = {s["id"]: s for s in city["metro"]["stations"]}
LINE_COLOR = {l["id"]: l["color"] for l in city["metro"]["lines"]}
LINE_NAME = {l["id"]: l["name"] for l in city["metro"]["lines"]}
LOOP_PATH = scene["loopPath"]
SPUR_PATH = scene["spurPath"]

_font_cache = {}


def font(name, size):
    key = (name, size)
    if key not in _font_cache:
        files = {"display": "Orbitron.ttf", "bold": "Rajdhani-Bold.ttf", "semi": "Rajdhani-SemiBold.ttf", "mono": "ShareTechMono.ttf"}
        _font_cache[key] = ImageFont.truetype(str(FONTS / files[name]), size)
    return _font_cache[key]


def hex_rgb(h):
    if isinstance(h, (tuple, list)):
        return tuple(h[:3])
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def rgba(h, a=255):
    return hex_rgb(h) + (a,)


def blend(c1, c2, t):
    a, b = hex_rgb(c1), hex_rgb(c2)
    return tuple(round(a[i] + (b[i] - a[i]) * t) for i in range(3))


def text(d, xy, s, fnt, fill, anchor="la", stroke=None, sw=3):
    if stroke:
        d.text(xy, s, font=fnt, fill=fill, anchor=anchor, stroke_width=sw, stroke_fill=stroke)
    else:
        d.text(xy, s, font=fnt, fill=fill, anchor=anchor)


def superellipse(rx, rz, n=ISLAND_EXP, k=260):
    pts = []
    for i in range(k):
        t = 2 * math.pi * i / k
        c, s = math.cos(t), math.sin(t)
        x = rx * math.copysign(abs(c) ** (2 / n), c)
        z = rz * math.copysign(abs(s) ** (2 / n), s)
        pts.append((x, z))
    return pts


def on_island(x, z, factor=0.97):
    return (abs(x) / (ISLAND_RX * factor)) ** ISLAND_EXP + (abs(z) / (ISLAND_RZ * factor)) ** ISLAND_EXP <= 1.0


class View:
    def __init__(self, xmin, xmax, zmin, zmax, px, py, pw, ph):
        self.xmin, self.xmax, self.zmin, self.zmax = xmin, xmax, zmin, zmax
        self.px, self.py, self.pw, self.ph = px, py, pw, ph
        self.s = min(pw / (xmax - xmin), ph / (zmax - zmin))
        self.ox = px + (pw - (xmax - xmin) * self.s) / 2 - xmin * self.s
        self.oy = py + (ph - (zmax - zmin) * self.s) / 2 - zmin * self.s

    def pt(self, x, z):
        return (self.ox + x * self.s, self.oy + z * self.s)

    def rect(self, x0, z0, x1, z1):
        a = self.pt(x0, z0)
        b = self.pt(x1, z1)
        return (min(a[0], b[0]), min(a[1], b[1]), max(a[0], b[0]), max(a[1], b[1]))


def wrap_text(d, s, fnt, maxw):
    words = s.split()
    lines, cur = [], ""
    for w in words:
        test = (cur + " " + w).strip()
        if d.textlength(test, font=fnt) <= maxw or not cur:
            cur = test
        else:
            lines.append(cur)
            cur = w
    if cur:
        lines.append(cur)
    return lines


def draw_grid_and_frame(img, view, label_footer=None):
    d = ImageDraw.Draw(img)
    x0, y0 = view.px, view.py
    x1, y1 = view.px + view.pw, view.py + view.ph
    d.rectangle((x0, y0, x1, y1), fill=BG, outline=LINE, width=1)
    # coordinate grid every 100 m
    gx = math.ceil(view.xmin / 100) * 100
    while gx <= view.xmax:
        px, _ = view.pt(gx, 0)
        if x0 + 30 < px < x1 - 8:
            d.line((px, y0 + 1, px, y1 - 1), fill=GRID, width=1)
            text(d, (px + 3, y0 + 4), f"{gx:+d}" if gx else "0", font("mono", 10), "#33506c")
        gx += 100
    gz = math.ceil(view.zmin / 100) * 100
    while gz <= view.zmax:
        _, py = view.pt(0, gz)
        if y0 + 30 < py < y1 - 8:
            d.line((x0 + 1, py, x1 - 1, py), fill=GRID, width=1)
            text(d, (x0 + 5, py + 2), f"{gz:+d}" if gz else "0", font("mono", 10), "#33506c")
        gz += 100
    # corner ticks
    for (cx, cy, dx, dy) in ((x0, y0, 1, 1), (x1, y0, -1, 1), (x0, y1, 1, -1), (x1, y1, -1, -1)):
        d.line((cx, cy, cx + 18 * dx, cy), fill=CYAN, width=2)
        d.line((cx, cy, cx, cy + 18 * dy), fill=CYAN, width=2)
    if label_footer:
        text(d, (x0 + 12, y1 - 24), label_footer, font("mono", 11), DIM)


def draw_island_layers(img, view, active_district=None, dim_other_districts=True):
    """Draw the island mask, district tint and mainland background. Returns island mask."""
    d = ImageDraw.Draw(img)
    # mainland slabs at the far edges
    for (x0, z0, x1, z1, name, lx, lz) in (
        (660, -190, view.xmax + 20, 230, "EAST MAINLAND", 668, -160),
        (view.xmin - 20, -110, -660, 260, "WEST MAINLAND", -652, -88),
    ):
        r = view.rect(x0, z0, x1, z1)
        if r[2] > view.px and r[0] < view.px + view.pw:
            d.rectangle(r, fill="#09131f", outline="#17314a", width=2)
            px, py = view.pt(lx, lz)
            text(d, (px, py), name, font("mono", 11), "#3c5d7a", anchor="mm")
            # small block texture
            step = 40
            bx = math.floor(x0 / step) * step
            while bx < x1:
                bz = math.floor(z0 / step) * step
                while bz < z1:
                    if bx > 660 and view.xmin <= bx <= view.xmax:
                        px_, py_ = view.pt(bx + 14, bz + 14)
                        if view.px < px_ < view.px + view.pw and view.py < py_ < view.py + view.ph:
                            d.rectangle((px_ - 4, py_ - 4, px_ + 4, py_ + 4), fill="#0f2033")
                    bz += step
                bx += step

    mask = Image.new("L", img.size, 0)
    md = ImageDraw.Draw(mask)
    poly = [view.pt(x, z) for x, z in superellipse(ISLAND_RX, ISLAND_RZ)]
    md.polygon(poly, fill=255)

    # water glow + land fill
    glow = Image.new("RGBA", img.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(glow)
    gp = [view.pt(x * 1.045, z * 1.07) for x, z in superellipse(ISLAND_RX, ISLAND_RZ)]
    gd.polygon(gp, fill=rgba("#0a2238", 140))
    img.alpha_composite(glow)

    land_layer = Image.new("RGBA", img.size, (0, 0, 0, 0))
    ld = ImageDraw.Draw(land_layer)
    ld.polygon(poly, fill=rgba(LAND, 255))
    # inner contour rings for depth
    for k, col in ((0.90, "#122539"), (0.80, "#112234")):
        rp = [view.pt(x * k, z * k) for x, z in superellipse(ISLAND_RX, ISLAND_RZ)]
        ld.line(rp + [rp[0]], fill=col, width=2)
    ld.line(poly + [poly[0]], fill=rgba(LAND_EDGE, 255), width=3)
    img.alpha_composite(Image.composite(land_layer, Image.new("RGBA", img.size, (0, 0, 0, 0)), mask))

    # district tints masked to the island
    dl = Image.new("RGBA", img.size, (0, 0, 0, 0))
    dd = ImageDraw.Draw(dl)
    for dist in districts:
        if active_district and dist["id"] != active_district and dim_other_districts:
            alpha_fill, alpha_line = 16, 60
        elif active_district and dist["id"] == active_district:
            alpha_fill, alpha_line = 46, 190
        else:
            alpha_fill, alpha_line = 34, 125
        col = dist.get("color") or CYAN
        r = view.rect(*dist["bounds"])
        dd.rectangle(r, fill=rgba(col, alpha_fill), outline=rgba(col, alpha_line), width=2 if active_district else 1)
        # corner brackets
        if active_district and dist["id"] == active_district:
            cx0, cy0, cx1, cy1 = r
            bl = 16
            for (cx, cy, sx, sy) in ((cx0, cy0, 1, 1), (cx1, cy0, -1, 1), (cx0, cy1, 1, -1), (cx1, cy1, -1, -1)):
                dd.line((cx, cy, cx + bl * sx, cy), fill=rgba(col, 255), width=3)
                dd.line((cx, cy, cx, cy + bl * sy), fill=rgba(col, 255), width=3)
    img.alpha_composite(Image.composite(dl, Image.new("RGBA", img.size, (0, 0, 0, 0)), mask))
    return mask


def draw_district_labels(img, view, active_district=None, placed=None):
    d = ImageDraw.Draw(img)
    for dist in districts:
        x0, z0, x1, z1 = dist["bounds"]
        px, py = view.pt(x0 + 6, z0 + 6)
        if px < view.px + 4 or px > view.px + view.pw - 80 or py < view.py + 4 or py > view.py + view.ph - 30:
            continue
        col = dist.get("color") or CYAN
        if active_district and dist["id"] != active_district:
            col = blend(col, BG, 0.55)
        label = dist["name"].upper()
        fnt = font("display", 11 if view.s < 2 else 13)
        text(d, (px, py), label, fnt, col, stroke="#040911", sw=3)
        w = d.textlength(label, font=fnt)
        bottom = py + fnt.size + 4
        if view.s >= 1.1:
            text(d, (px, py + 16), dist["role"].upper(), font("mono", 9), blend(col, MUTED, 0.4), stroke="#040911", sw=2)
            bottom = py + 30
        if placed is not None:
            placed.append((px - 2, py - 2, px + w + 2, bottom))


def draw_roads(img, view, mask, bridges=True):
    layer = Image.new("RGBA", img.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    # ring road
    rp = [view.pt(x, z) for x, z in superellipse(RING_RX, RING_RZ, 2.0, 240)]
    rw = max(3, round(12 * view.s))
    d.line(rp + [rp[0]], fill=rgba(ROAD_EDGE, 255), width=rw + 3, joint="curve")
    d.line(rp + [rp[0]], fill=rgba(ROAD, 255), width=rw, joint="curve")
    # ring dashes
    for i in range(72):
        t0 = 2 * math.pi * i / 72
        t1 = t0 + 0.028
        p0 = view.pt(RING_RX * math.cos(t0), RING_RZ * math.sin(t0))
        p1 = view.pt(RING_RX * math.cos(t1), RING_RZ * math.sin(t1))
        d.line((p0, p1), fill=rgba("#8097b0", 180), width=max(1, round(0.9 * view.s)))
    # straight roads
    for (x, zmin, zmax, w) in NS_ROADS:
        r = view.rect(x - w / 2, zmin, x + w / 2, zmax)
        d.rectangle(r, fill=rgba(ROAD, 255), outline=rgba(ROAD_EDGE, 255), width=max(1, round(1.2 * view.s)))
        for off in (-0.9, 0.9):
            if w >= 16:
                xa, _ = view.pt(x + off, 0)
                d.line((xa, view.pt(0, zmin)[1], xa, view.pt(0, zmax)[1]), fill=rgba(ROAD_MARK, 100), width=1)
        cx, _ = view.pt(x, 0)
        zz = zmin + 4
        while zz < zmax - 4:
            y0 = view.pt(0, zz)[1]
            y1 = view.pt(0, min(zz + 5, zmax))[1]
            d.line((cx, y0, cx, y1), fill=rgba(AMBER, 175), width=max(1, round(0.8 * view.s)))
            zz += 10
    for (z, xmin, xmax, w) in EW_ROADS:
        r = view.rect(xmin, z - w / 2, xmax, z + w / 2)
        d.rectangle(r, fill=rgba(ROAD, 255), outline=rgba(ROAD_EDGE, 255), width=max(1, round(1.2 * view.s)))
        for off in (-0.9, 0.9):
            if w >= 16:
                _, ya = view.pt(0, z + off)
                d.line((view.pt(xmin, 0)[0], ya, view.pt(xmax, 0)[0], ya), fill=rgba(ROAD_MARK, 100), width=1)
        _, cy = view.pt(0, z)
        xx = xmin + 4
        while xx < xmax - 4:
            x0 = view.pt(xx, 0)[0]
            x1 = view.pt(min(xx + 5, xmax), 0)[0]
            d.line((x0, cy, x1, cy), fill=rgba(AMBER, 175), width=max(1, round(0.8 * view.s)))
            xx += 10
    img.alpha_composite(Image.composite(layer, Image.new("RGBA", img.size, (0, 0, 0, 0)), mask))

    if bridges:
        top = Image.new("RGBA", img.size, (0, 0, 0, 0))
        bd = ImageDraw.Draw(top)
        for b in BRIDGES:
            col = CYAN if b["type"] == "rail" else ROAD_EDGE
            fill = "#12263c" if b["type"] == "road" else "#0d2332"
            r = view.rect(b["x0"], b["z"] - b["w"] / 2, b["x1"], b["z"] + b["w"] / 2)
            bd.rectangle(r, fill=fill, outline=col, width=2)
            if b["type"] == "road":
                _, cy = view.pt(0, b["z"])
                xa, _ = view.pt(min(b["x0"], b["x1"]), 0)
                xb, _ = view.pt(max(b["x0"], b["x1"]), 0)
                bd.line((xa, cy, xb, cy), fill=rgba(AMBER, 200), width=2)
                for off in (-0.34, 0.34):
                    _, yy = view.pt(0, b["z"] + off * b["w"])
                    bd.line((xa, yy, xb, yy), fill=rgba(ROAD_MARK, 110), width=1)
            else:
                _, cy = view.pt(0, b["z"])
                xa, _ = view.pt(min(b["x0"], b["x1"]), 0)
                xb, _ = view.pt(max(b["x0"], b["x1"]), 0)
                bd.line((xa, cy, xb, cy), fill=rgba(CYAN, 230), width=2)
                xx = xa
                while xx < xb:
                    bd.line((xx, cy - 4, min(xx + 8, xb), cy - 4), fill=rgba(CYAN, 90), width=1)
                    bd.line((xx, cy + 4, min(xx + 8, xb), cy + 4), fill=rgba(CYAN, 90), width=1)
                    xx += 16
            # bridge label
            mx = (b["x0"] + b["x1"]) / 2
            px, py = view.pt(mx, b["z"])
            ly = py - 24 if b["type"] == "road" else py + 20
            text(bd, (px, ly), b["name"], font("mono", 11 if view.s < 3 else 13), col if b["type"] == "rail" else "#c9dcec", anchor="mm", stroke="#040911", sw=3)
        img.alpha_composite(top)
        # arrow to mainland
        d = ImageDraw.Draw(img)
        for (tx, tz, label, anchor) in ((b["x1"], -110, "→ EAST MAINLAND", "lm") if False else (0, 0, "", "lm"),):
            pass


def draw_metro(img, view, show_labels=True, placed=None, part="all"):
    d = ImageDraw.Draw(img)
    if part in ("all", "lines"):
        # glow layer
        glow = Image.new("RGBA", img.size, (0, 0, 0, 0))
        gd = ImageDraw.Draw(glow)
        for path, col in ((LOOP_PATH, LINE_COLOR["cyan-loop"]), (SPUR_PATH, LINE_COLOR["causeway-spur"])):
            pts = [view.pt(x, z) for x, z in path]
            lw = max(2, round(3.2 * view.s)) if view.s < 3 else 5
            gd.line(pts, fill=rgba(col, 55), width=lw + 10, joint="curve")
        img.alpha_composite(glow)
        d = ImageDraw.Draw(img)
        for path, col in ((LOOP_PATH, LINE_COLOR["cyan-loop"]), (SPUR_PATH, LINE_COLOR["causeway-spur"])):
            pts = [view.pt(x, z) for x, z in path]
            lw = max(2, round(3.2 * view.s)) if view.s < 3 else 5
            d.line(pts, fill=rgba("#04101c", 255), width=lw + 4, joint="curve")
            d.line(pts, fill=col, width=lw, joint="curve")
    if part not in ("all", "stations"):
        return
    # stations
    for st in city["metro"]["stations"]:
        if not (view.xmin - 20 <= st["x"] <= view.xmax + 20 and view.zmin - 20 <= st["z"] <= view.zmax + 20):
            continue
        px, py = view.pt(st["x"], st["z"])
        col = LINE_COLOR[st["line"]]
        r = round(max(7, 9 * min(view.s, 1.8)))
        d.ellipse((px - r, py - r, px + r, py + r), fill="#04101c", outline=col, width=max(2, round(2.2 * min(view.s, 2))))
        d.ellipse((px - r * 0.38, py - r * 0.38, px + r * 0.38, py + r * 0.38), fill=col)
        if show_labels:
            label = st["name"].upper()
            fnt = font("mono", 12 if view.s < 2.5 else 13)
            w = d.textlength(label, font=fnt)
            cands = [(px + r + 6, py - 9), (px - r - 6 - w, py - 9), (px - w / 2, py - r - 20), (px - w / 2, py + r + 6)]
            best = None
            for (lx, ly) in cands:
                rect = (lx - 2, ly - 2, lx + w + 2, ly + 16)
                if rect[0] < view.px + 2 or rect[2] > view.px + view.pw - 2 or rect[1] < view.py + 2 or rect[3] > view.py + view.ph - 2:
                    continue
                if placed is not None and any(not (rect[2] <= q[0] or rect[0] >= q[2] or rect[3] <= q[1] or rect[1] >= q[3]) for q in placed):
                    continue
                best = (lx, ly, rect)
                break
            if best:
                lx, ly, rect = best
                text(d, (lx, ly), label, fnt, col, stroke="#040911", sw=3)
                if placed is not None:
                    placed.append(rect)


def draw_compass(img, view):
    d = ImageDraw.Draw(img)
    cx, cy = view.px + view.pw - 46, view.py + 48
    d.ellipse((cx - 24, cy - 24, cx + 24, cy + 24), fill="#07101c", outline=LINE, width=1)
    d.polygon([(cx, cy - 20), (cx - 6, cy + 2), (cx, cy - 3), (cx + 6, cy + 2)], fill=CYAN)
    text(d, (cx, cy + 13), "N", font("display", 10), TEXT, anchor="mm")


def draw_scale(img, view, x, y):
    d = ImageDraw.Draw(img)
    target_px = 150
    meters = target_px / view.s
    nice = 50
    for n in (25, 50, 100, 200, 400, 800):
        if n / meters <= 1.25:
            nice = n
    length = nice * view.s
    d.rectangle((x, y, x + length, y + 6), fill="#07101c", outline=TEXT, width=1)
    d.rectangle((x, y, x + length / 2, y + 6), fill=TEXT)
    text(d, (x, y + 10), "0", font("mono", 10), MUTED)
    text(d, (x + length, y + 10), f"{nice} m", font("mono", 10), MUTED, anchor="ra")


def marker(d, px, py, r, fill, ring="#04101c", rw=2):
    d.ellipse((px - r, py - r, px + r, py + r), fill=fill, outline=ring, width=rw)


def place_label(d, view, x, y, label, fnt, color, placed, r=6, force=False, gap=8, stroke="#040911"):
    w = d.textlength(label, font=fnt)
    h = fnt.size + 4
    cands = [
        (x + r + gap, y - h / 2), (x - r - gap - w, y - h / 2),
        (x - w / 2, y - r - gap - h), (x - w / 2, y + r + gap),
        (x + r + gap, y - r - h), (x - r - gap - w, y + r), (x + r + gap, y + r), (x - r - gap - w, y - r - h),
        (x - w / 2, y - r - gap - h - 16), (x - w / 2, y + r + gap + 16),
    ]
    for (lx, ly) in cands:
        rect = (lx - 2, ly - 1, lx + w + 2, ly + h + 1)
        if rect[0] < view.px + 3 or rect[2] > view.px + view.pw - 3 or rect[1] < view.py + 3 or rect[3] > view.py + view.ph - 3:
            continue
        if any(not (rect[2] <= q[0] or rect[0] >= q[2] or rect[3] <= q[1] or rect[1] >= q[3]) for q in placed):
            continue
        text(d, (lx, ly), label, fnt, color, stroke=stroke, sw=3)
        placed.append(rect)
        return True
    if force:
        lx, ly = cands[0]
        text(d, (lx, ly), label, fnt, color, stroke=stroke, sw=3)
        placed.append((lx - 2, ly - 1, lx + w + 2, ly + h + 1))
        return True
    return False


def make_city_map():
    W, H = 2200, 1300
    img = Image.new("RGBA", (W, H), rgba(BG))
    view = View(-720, 720, -350, 350, 40, 136, 1750, 1090)
    draw_grid_and_frame(img, view, "SABLEWAKE · 2089 · CITY AND BRIDGES MAP · 50 SITES · 7 DISTRICTS · 3 BRIDGES")
    mask = draw_island_layers(img, view)
    draw_roads(img, view, mask)
    placed = []
    draw_district_labels(img, view, placed=placed)
    draw_metro(img, view, True, placed)

    # retail nine numbering
    retail = [s for s in sites if s.get("retailType")]
    for i, s in enumerate(retail, 1):
        s["_n"] = i

    priority_names = set()
    for dist in districts:
        priority_names.update(dist["landmarks"])
    for s in sites:
        if s.get("retailType") or s["kind"] in ("gang", "player", "mecha", "landmark"):
            priority_names.add(s["name"])
    extra = {"VertiCorp Tower", "Tideglass Hotel & Casino", "Glasswater Marina", "Foundry Docks", "Sulfur Garage",
             "Stack Market", "The Sablewake Ledger", "Holovio Arcade", "Kuro Karaoke", "Undertow Night Market"}
    priority_names.update(extra)

    d = ImageDraw.Draw(img)
    # unlabeled minor sites first
    for s in sites:
        if s["name"] in priority_names or s.get("retailType"):
            continue
        px, py = view.pt(s["x"], s["z"])
        if not on_island(s["x"], s["z"], 1.0) and s["id"] not in ("foundry-docks",):
            pass
        marker(d, px, py, 3, blend(s.get("color") or CYAN, BG, 0.15), ring="#04101c", rw=1)

    # retail badges
    for s in retail:
        px, py = view.pt(s["x"], s["z"])
        col = RETAIL_COLOR[s["retailType"]]
        r = 11
        d.ellipse((px - r, py - r, px + r, py + r), fill="#071321", outline=col, width=3)
        text(d, (px, py), str(s["_n"]), font("mono", 12), TEXT, anchor="mm")

    # priority dots + labels (retail first)
    label_order = [s for s in sites if s.get("retailType")] + [s for s in sites if not s.get("retailType") and s["name"] in priority_names]
    fnt = font("bold", 15)
    for s in label_order:
        px, py = view.pt(s["x"], s["z"])
        col = s.get("color") or CYAN
        r = 6
        if s.get("retailType"):
            r = 11
        elif s["kind"] == "mecha":
            r = 7
        if s.get("retailType"):
            # label placed around the badge
            pass
        else:
            marker(d, px, py, r, col, ring="#04101c", rw=2)
        # retail badge labels in amber/type color; others in pale text
        label_color = TEXT if not s.get("retailType") else RETAIL_COLOR[s["retailType"]]
        place_label(d, view, px, py, s["name"], fnt, label_color, placed, r=r, force=False)

    draw_compass(img, view)
    draw_scale(img, view, view.px + 22, view.py + view.ph - 48)

    # header
    hd = ImageDraw.Draw(img)
    text(hd, (46, 34), "SABLEWAKE", font("display", 42), CYAN)
    text(hd, (44, 31), "SABLEWAKE", font("display", 42), TEXT)
    text(hd, (48, 86), "CYBERPUNK ISLAND CITY  ·  2089  ·  CITY & BRIDGES MAP", font("mono", 15), CYAN)
    text(hd, (47, 112), "The city that never sleeps, because the tide won't let it.", font("semi", 17), MUTED)
    text(hd, (W - 44, 44), "PLAN VIEW", font("display", 20), TEXT, anchor="ra")
    text(hd, (W - 44, 74), "NORTH UP  ·  METRES", font("mono", 12), CYAN, anchor="ra")
    text(hd, (W - 44, 96), "Tidefall Festival · 30 SEP 2089", font("mono", 12), AMBER, anchor="ra")

    # sidebar
    sx, sy, sw, sh = 1812, 136, 348, 1090
    sidebar = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    sd = ImageDraw.Draw(sidebar)
    sd.rounded_rectangle((sx, sy, sx + sw, sy + sh), radius=3, fill=rgba(PANEL, 235), outline=rgba(LINE, 255), width=1)
    sd.rectangle((sx, sy, sx + sw, sy + 3), fill=rgba(CYAN, 255))
    sd.rectangle((sx + sw - 80, sy, sx + sw, sy + 3), fill=rgba(PINK, 255))
    ix = sx + 18
    y = sy + 18
    text(sd, (ix, y), "CITY INDEX", font("mono", 13), CYAN)
    y += 26
    for dist in districts:
        col = dist.get("color") or CYAN
        sd.rectangle((ix, y + 4, ix + 4, y + 34), fill=col)
        names = [s for s in sites if s["district"] == dist["id"]]
        text(sd, (ix + 12, y), dist["name"].upper(), font("display", 12), TEXT)
        text(sd, (ix + 12, y + 17), f"{dist['role']}  ·  {len(names)} sites", font("semi", 13), MUTED)
        y += 42
    y += 4
    sd.line((ix, y, sx + sw - 18, y), fill=rgba(LINE, 255))
    y += 12
    text(sd, (ix, y), "METROLINK", font("mono", 13), CYAN)
    y += 22
    for line in city["metro"]["lines"]:
        sd.rectangle((ix, y + 5, ix + 18, y + 8), fill=line["color"])
        text(sd, (ix + 26, y), line["name"].upper(), font("mono", 12), TEXT)
        text(sd, (sx + sw - 18, y), f"{len(line['stations'])} stops", font("mono", 11), MUTED, anchor="ra")
        y += 21
    text(sd, (ix, y), "2.50 cr · day pass 6 · free with mecha parking", font("semi", 13), MUTED)
    y += 24
    sd.line((ix, y, sx + sw - 18, y), fill=rgba(LINE, 255))
    y += 12
    text(sd, (ix, y), "BRIDGES", font("mono", 13), CYAN)
    y += 22
    for b, col in ((city["bridges"][0], AMBER), (city["bridges"][1], AMBER), (city["bridges"][2], CYAN)):
        text(sd, (ix, y), b["name"].upper(), font("bold", 15), TEXT)
        text(sd, (ix, y + 16), f"{b['from']}  →  {b['to']}", font("semi", 12), MUTED)
        y += 36
    y += 2
    sd.line((ix, y, sx + sw - 18, y), fill=rgba(LINE, 255))
    y += 12
    text(sd, (ix, y), "THE NINE · FUEL / LIQUOR / DISPENSARY", font("mono", 12), CYAN)
    y += 20
    for s in retail:
        col = RETAIL_COLOR[s["retailType"]]
        sd.ellipse((ix, y + 1, ix + 20, y + 21), outline=col, width=2, fill="#071321")
        text(sd, (ix + 10, y + 10), str(s["_n"]), font("mono", 11), TEXT, anchor="mm")
        text(sd, (ix + 28, y), s["name"], font("bold", 15), TEXT)
        text(sd, (sx + sw - 18, y + 2), s["retailType"].upper(), font("mono", 10), col, anchor="ra")
        y += 25
    y += 6
    box_h = 100
    sd.rectangle((ix, y, sx + sw - 18, y + box_h), fill=rgba("#1c1408", 200), outline=rgba(AMBER, 170), width=1)
    text(sd, (ix + 10, y + 8), "SMC 44-B · MECHA LAW", font("mono", 12), AMBER)
    for i, ln in enumerate(["No unlicensed mech past the", "Rustline checkpoint. Park at the", "Rustline Mecha Bay, then ride the", "Metrolink from Causeway Gate."]):
        text(sd, (ix + 10, y + 27 + i * 16), ln, font("semi", 13), TEXT)
    img.alpha_composite(sidebar)

    out = OUT / "sablewake-city-map.png"
    img.convert("RGB").save(out, quality=95)
    return out


def make_street_map(district_id, filename, extra_view=None):
    dist = district_by_id[district_id]
    W, H = 1600, 1000
    img = Image.new("RGBA", (W, H), rgba(BG))
    x0, z0, x1, z1 = dist["bounds"]
    pad = 34
    vx0, vz0, vx1, vz1 = x0 - pad, z0 - pad, x1 + pad, z1 + pad
    if district_id == "rustline-yard":
        vx0, vz0, vx1, vz1 = 282, -286, 664, 44
    if extra_view:
        vx0, vz0, vx1, vz1 = extra_view
    plot_x, plot_y, plot_w, plot_h = 36, 132, 1058, 808
    view = View(vx0, vx1, vz0, vz1, plot_x, plot_y, plot_w, plot_h)
    mode = "streets" if district_id in ("neon-row", "meridian-core", "undertow") else "blocks"
    draw_grid_and_frame(img, view, f"SABLEWAKE · 2089 · {dist['name'].upper()} · STREET LEVEL")
    mask = draw_island_layers(img, view, active_district=district_id, dim_other_districts=True)
    draw_roads(img, view, mask)
    placed = []
    draw_district_labels(img, view, active_district=district_id, placed=placed)
    draw_metro(img, view, show_labels=False, placed=placed, part="lines")

    in_view = [s for s in sites if vx0 - 10 <= s["x"] <= vx1 + 10 and vz0 - 10 <= s["z"] <= vz1 + 10]
    local = sorted([s for s in in_view if s["district"] == district_id], key=lambda s: ((s.get("special") or ""), s["x"]))
    neighbours = [s for s in in_view if s["district"] != district_id]
    d = ImageDraw.Draw(img)
    fnt = font("bold", 16)
    for i, s in enumerate(local, 1):
        s["_n"] = i
    # reserve station marker circles so site labels do not sit under them
    for st in city["metro"]["stations"]:
        if vx0 - 20 <= st["x"] <= vx1 + 20 and vz0 - 20 <= st["z"] <= vz1 + 20:
            px, py = view.pt(st["x"], st["z"])
            r = round(max(7, 9 * min(view.s, 1.8)))
            placed.append((px - r - 2, py - r - 2, px + r + 2, py + r + 2))
    # neighbouring sites: dim context dots only
    for s in neighbours:
        px, py = view.pt(s["x"], s["z"])
        marker(d, px, py, 4, blend(s.get("color") or CYAN, BG, 0.55), ring="#04101c", rw=1)
    # draw markers, then labels
    for s in local:
        px, py = view.pt(s["x"], s["z"])
        col = s.get("color") or dist.get("color") or CYAN
        r = 12
        d.ellipse((px - r, py - r, px + r, py + r), fill=col, outline="#04101c", width=2)
        lum = 0.299 * hex_rgb(col)[0] + 0.587 * hex_rgb(col)[1] + 0.114 * hex_rgb(col)[2]
        text(d, (px, py), str(s["_n"]), font("mono", 12), "#04101c" if lum > 150 else "#ffffff", anchor="mm")
        placed.append((px - r, py - r, px + r, py + r))
    for s in local:
        px, py = view.pt(s["x"], s["z"])
        place_label(d, view, px, py, s["name"], fnt, TEXT, placed, r=13, force=True, gap=8)
    # stations and station names on top
    draw_metro(img, view, show_labels=True, placed=placed, part="stations")

    draw_compass(img, view)
    draw_scale(img, view, view.px + 22, view.py + view.ph - 48)

    # header
    hd = ImageDraw.Draw(img)
    text(hd, (38, 30), "SABLEWAKE", font("display", 30), CYAN)
    text(hd, (36, 28), "SABLEWAKE", font("display", 30), TEXT)
    text(hd, (38, 68), f"STREET-LEVEL MAP  ·  {dist['role'].upper()}  ·  2089", font("mono", 13), CYAN)
    idx = next(i for i, dd in enumerate(districts) if dd["id"] == district_id)
    text(hd, (W - 36, 34), f"DISTRICT {idx + 1:02d} / 07", font("display", 16), TEXT, anchor="ra")
    text(hd, (W - 36, 60), "NORTH UP · NOT TO SCALE", font("mono", 11), MUTED, anchor="ra")

    # sidebar
    sx, sy, sw, sh = 1118, 132, 446, 808
    sd = ImageDraw.Draw(img)
    sd.rounded_rectangle((sx, sy, sx + sw, sy + sh), radius=3, fill=rgba(PANEL, 238), outline=rgba(LINE, 255), width=1)
    sd.rectangle((sx, sy, sx + sw, sy + 3), fill=rgba(dist.get("color") or CYAN, 255))
    ix = sx + 20
    y = sy + 20
    text(sd, (ix, y), f"DISTRICT {idx + 1:02d} · {dist['role'].upper()}", font("mono", 11), dist.get("color") or CYAN)
    y += 20
    name = dist["name"].upper()
    size = 22
    while sd.textlength(name, font=font("display", size)) > sw - 40 and size > 14:
        size -= 1
    text(sd, (ix, y), name, font("display", size), TEXT)
    y += size + 14
    for ln in wrap_text(sd, dist["vibe"], font("semi", 15), sw - 40):
        text(sd, (ix, y), ln, font("semi", 15), MUTED)
        y += 19
    y += 8
    sd.line((ix, y, sx + sw - 20, y), fill=rgba(LINE, 255))
    y += 12
    text(sd, (ix, y), f"SITES IN THIS DISTRICT · {len(local)}", font("mono", 12), CYAN)
    y += 24
    row_h = min(36, max(24, (sy + sh - 24 - y) // max(1, len(local))))
    list_font = font("bold", 16 if row_h >= 32 else 14)
    kind_font = font("mono", 10)
    for s in local:
        col = s.get("color") or CYAN
        r = 10
        cy = y + r
        sd.ellipse((ix, cy - r, ix + 2 * r, cy + r), fill=col, outline="#04101c", width=1)
        text(sd, (ix + r, cy), str(s["_n"]), font("mono", 10), "#04101c" if sum(hex_rgb(col)) > 420 else "#ffffff", anchor="mm")
        text(sd, (ix + 30, y), s["name"], list_font, TEXT)
        kind = KIND_LABEL.get(s["kind"], s["kind"]).upper()
        if s.get("retailType"):
            kind += f" · {s['retailType'].upper()}"
        text(sd, (sx + sw - 18, y + 3), kind, kind_font, DIM, anchor="ra")
        if row_h >= 32:
            sub = s.get("desc", "")
            # a short tag line if there is room
            text(sd, (ix + 30, y + 17), sub[:62] + ("…" if len(sub) > 62 else ""), font("semi", 12), DIM)
        y += row_h
    # bottom note
    if district_id == "rustline-yard":
        note = "SMC 44-B: unlicensed mechs park at Rustline and ride the Causeway Spur."
        ncol = AMBER
    else:
        note = "Use this map with the district site list in the Sablewake city plan."
        ncol = MUTED
    if y + 26 < sy + sh:
        sd.line((ix, sy + sh - 34, sx + sw - 20, sy + sh - 34), fill=rgba(LINE, 255))
        text(sd, (ix, sy + sh - 24), note, font("semi", 13), ncol)

    out = OUT / filename
    img.convert("RGB").save(out, quality=95)
    return out


def make_roads_map():
    W, H = 2000, 1260
    img = Image.new("RGBA", (W, H), rgba(BG))
    view = View(-710, 710, -360, 360, 36, 134, 1420, 1050)
    draw_grid_and_frame(img, view, "SABLEWAKE · 2089 · ROADS, BRIDGES AND METROLINK DIAGRAM")
    mask = draw_island_layers(img, view)
    draw_roads(img, view, mask)
    draw_district_labels(img, view)
    placed = []
    draw_metro(img, view, True, placed)
    d = ImageDraw.Draw(img)

    # highlight mecha / checkpoint area
    for sid, label in (("mecha-bay", "MECHA BAY"), ("mech-parking", "MECH PARKING"), ("redline-gas", "REDLINE GAS")):
        s = site_by_id[sid]
        px, py = view.pt(s["x"], s["z"])
        marker(d, px, py, 7, AMBER, ring="#04101c", rw=2)
        place_label(d, view, px, py, label, font("mono", 12), AMBER, placed, r=8, force=True)
    # checkpoint mark
    cx, cy = view.pt(320, -142)
    d.rectangle((cx - 5, cy - 5, cx + 5, cy + 5), outline=AMBER, width=2)
    place_label(d, view, cx, cy, "CHECKPOINT", font("mono", 11), AMBER, placed, r=6, force=True)
    # line labels
    text(d, view.pt(0, -160), "CYAN LOOP", font("mono", 12), CYAN, anchor="mm", stroke="#040911", sw=3)
    text(d, view.pt(220, -96), "CAUSEWAY SPUR", font("mono", 12), LINE_COLOR["causeway-spur"], anchor="mm", stroke="#040911", sw=3)
    text(d, view.pt(-405, -22), "RAIL SPAN", font("mono", 11), CYAN, anchor="rm", stroke="#040911", sw=3)
    text(d, view.pt(250, 140), "RING ROAD", font("mono", 11), MUTED, anchor="mm", stroke="#040911", sw=3)
    text(d, view.pt(-280, 252), "SOUTH RING", font("mono", 11), MUTED, anchor="mm", stroke="#040911", sw=3)
    draw_compass(img, view)
    draw_scale(img, view, view.px + 22, view.py + view.ph - 48)

    hd = ImageDraw.Draw(img)
    text(hd, (42, 34), "SABLEWAKE", font("display", 38), CYAN)
    text(hd, (40, 31), "SABLEWAKE", font("display", 38), TEXT)
    text(hd, (42, 82), "ROADS, BRIDGES & METROLINK  ·  2089", font("mono", 14), CYAN)
    text(hd, (42, 106), "Ring road · 5 north-south roads · 4 east-west roads · 3 bridges · 2 rail lines", font("semi", 16), MUTED)
    text(hd, (W - 42, 42), "NETWORK DIAGRAM", font("display", 18), TEXT, anchor="ra")

    sx, sy, sw, sh = 1474, 134, 490, 1050
    sd = ImageDraw.Draw(img)
    sd.rounded_rectangle((sx, sy, sx + sw, sy + sh), radius=3, fill=rgba(PANEL, 238), outline=rgba(LINE, 255), width=1)
    sd.rectangle((sx, sy, sx + sw, sy + 3), fill=rgba(CYAN, 255))
    ix = sx + 20
    y = sy + 18
    text(sd, (ix, y), "ROAD NETWORK", font("mono", 13), CYAN)
    y += 24
    for ln, col in (
        ("Ring Road · 12 m loop around the shore", TEXT),
        ("North-south roads · x = -320, -140, 0, 160, 320", TEXT),
        ("East-west roads · z = -230, -110, 20, 140", TEXT),
        ("Lane lines, center lines, crosswalks and sidewalks", MUTED),
        ("Streetlights, trees, parked cars and moving-lane props", MUTED),
    ):
        for i, wl in enumerate(wrap_text(sd, ln, font("semi", 15), sw - 36)):
            text(sd, (ix + (0 if i == 0 else 14), y), ("•  " if i == 0 else "") + wl, font("semi", 15), col)
            y += 19
        y += 3
    y += 6
    sd.line((ix, y, sx + sw - 20, y), fill=rgba(LINE, 255))
    y += 12
    text(sd, (ix, y), "BRIDGES", font("mono", 13), CYAN)
    y += 24
    for b in city["bridges"]:
        col = CYAN if b["type"] == "rail" else AMBER
        sd.rectangle((ix, y + 4, ix + 4, y + 30), fill=col)
        text(sd, (ix + 12, y), b["name"].upper(), font("bold", 16), TEXT)
        text(sd, (ix + 12, y + 18), f"{b['from']} → {b['to']} · {b['lanes']} lanes", font("semi", 13), MUTED)
        y += 40
    y += 4
    sd.line((ix, y, sx + sw - 20, y), fill=rgba(LINE, 255))
    y += 12
    text(sd, (ix, y), "METROLINK", font("mono", 13), CYAN)
    y += 24
    for line in city["metro"]["lines"]:
        sd.rectangle((ix, y + 5, ix + 22, y + 9), fill=line["color"])
        text(sd, (ix + 30, y), line["name"].upper(), font("bold", 16), TEXT)
        text(sd, (sx + sw - 20, y + 2), f"{line['travelMinutes']} min · {'LOOP' if line['loop'] else 'SHUTTLE'}", font("mono", 11), line["color"], anchor="ra")
        y += 24
        for sid in line["stations"]:
            st = STATIONS[sid]
            sd.ellipse((ix + 8, y + 5, ix + 16, y + 13), outline=line["color"], width=2, fill="#04101c")
            text(sd, (ix + 26, y), st["name"], font("bold", 15), TEXT)
            text(sd, (sx + sw - 20, y + 1), st["district"].upper(), font("mono", 10), DIM, anchor="ra")
            y += 21
        y += 8
    y += 2
    sd.line((ix, y, sx + sw - 20, y), fill=rgba(LINE, 255))
    y += 12
    text(sd, (ix, y), "SERVICE & FARES", font("mono", 13), CYAN)
    y += 22
    facts = [
        ("Peak", "Every 5 min · 06:00–10:00, 16:00–20:00"),
        ("Off-peak", "Every 10 min"),
        ("Night", "Every 15 min to 01:00 · 24 h Fri–Sat"),
        ("Fare", "2.50 cr · day pass 6"),
        ("Mecha parking", "Free Metrolink with validation"),
    ]
    for k, v in facts:
        text(sd, (ix, y), k.upper(), font("mono", 11), MUTED)
        text(sd, (ix + 112, y - 2), v, font("semi", 14), TEXT)
        y += 21
    out = OUT / "sablewake-roads-metro.png"
    img.convert("RGB").save(out, quality=95)
    return out


if __name__ == "__main__":
    made = [make_city_map(), make_roads_map()]
    made.append(make_street_map("meridian-core", "meridian-square-street.png"))
    made.append(make_street_map("neon-row", "neon-row-street.png"))
    made.append(make_street_map("foundry-flats", "foundry-docks-street.png"))
    made.append(make_street_map("rustline-yard", "rustline-mecha-bay.png"))
    made.append(make_street_map("the-stack", "the-stack-street.png"))
    made.append(make_street_map("glasswater", "glasswater-street.png"))
    made.append(make_street_map("undertow", "undertow-street.png"))
    for p in made:
        print("Wrote", p.relative_to(ROOT))
