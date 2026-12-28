"""Procedural textures for Sablewake: facade tiles, neon signs, plaques, billboards."""
import hashlib
import io
import math
import os
import random

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
FONT_DISPLAY = os.path.join(ROOT, "assets", "fonts", "Orbitron.ttf")
FONT_BOLD = os.path.join(ROOT, "assets", "fonts", "Rajdhani-Bold.ttf")
FONT_SEMI = os.path.join(ROOT, "assets", "fonts", "Rajdhani-SemiBold.ttf")
FONT_MONO = os.path.join(ROOT, "assets", "fonts", "ShareTechMono.ttf")


def hex_rgb(color):
    h = color.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4))


def mix(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))


def png_bytes(img):
    buf = io.BytesIO()
    img.save(buf, format="PNG", optimize=True)
    return buf.getvalue()


def load_font(path, size):
    try:
        return ImageFont.truetype(path, size)
    except Exception:
        return ImageFont.load_default()


def fit_font(text, path, max_w, max_h, start=None, min_size=14):
    size = start or int(max_h * 1.3)
    while size > min_size:
        font = load_font(path, size)
        dummy = ImageDraw.Draw(Image.new("RGB", (8, 8)))
        box = dummy.textbbox((0, 0), text, font=font)
        if box[2] - box[0] <= max_w and box[3] - box[1] <= max_h:
            return font
        size -= 2
    return load_font(path, min_size)


def draw_glow_text(base, text, xy, font, fill, glow=None, glow_radius=10, anchor="mm"):
    glow = glow or fill
    layer = Image.new("RGBA", base.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    d.text(xy, text, font=font, fill=tuple(glow) + (220,), anchor=anchor)
    blurred = layer.filter(ImageFilter.GaussianBlur(glow_radius))
    base_rgba = base.convert("RGBA")
    base_rgba = Image.alpha_composite(base_rgba, blurred)
    d2 = ImageDraw.Draw(base_rgba)
    d2.text(xy, text, font=font, fill=tuple(fill) + (255,), anchor=anchor)
    return base_rgba


def label_png(text, color, sub=None, w=1024, h=256, style="sign", kicker=None):
    col = hex_rgb(color)
    pad = int(h * 0.055)
    if style == "plaque":
        img = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        draw = ImageDraw.Draw(img)
        # underline rules
        draw.rectangle([pad, h - pad - 8, w - pad, h - pad - 2], fill=col + (210,))
        draw.rectangle([pad, pad, w - pad, pad + 3], fill=col + (150,))
        max_h = int(h * (0.56 if sub else 0.62))
        cy = int(h * (0.43 if sub else 0.46))
        title = text.upper()
        font = fit_font(title, FONT_DISPLAY, w * 0.9, max_h)
        out = draw_glow_text(img, title, (w / 2, cy), font, tuple(min(255, c + 55) for c in col), col, glow_radius=max(5, h // 28))
        d2 = ImageDraw.Draw(out)
        if kicker:
            kf = load_font(FONT_MONO, max(14, int(h * 0.13)))
            d2.text((pad + 6, pad + 8), kicker.upper(), font=kf, fill=tuple(min(255, c + 60) for c in col) + (230,), anchor="la")
        if sub:
            sf = fit_font(sub, FONT_SEMI, w * 0.86, h * 0.2)
            d2.text((w / 2, h * 0.8), sub, font=sf, fill=(220, 234, 246, 235), anchor="mm")
        return png_bytes(out)

    # opaque glowing sign panel
    img = Image.new("RGBA", (w, h), (5, 8, 15, 255))
    draw = ImageDraw.Draw(img)
    for y in range(h):
        t = y / max(1, h - 1)
        c = mix((9, 14, 26), (3, 6, 11), t)
        draw.line([(0, y), (w, y)], fill=c + (255,))
    # subtle grid lines
    for x in range(0, w, max(8, w // 32)):
        draw.line([(x, 0), (x, h)], fill=(255, 255, 255, 8))
    draw.rectangle([0, 0, w - 1, h - 1], outline=col + (255,), width=max(4, h // 42))
    draw.rectangle([pad, pad, w - pad, h - pad], outline=col + (90,), width=2)
    # corner blocks
    cs = max(10, h // 16)
    for cx, cy in ((0, 0), (w - cs, 0), (0, h - cs), (w - cs, h - cs)):
        draw.rectangle([cx, cy, cx + cs, cy + cs], fill=col + (255,))

    title = text.upper()
    title_y = int(h * (0.5 if not sub else 0.42))
    max_title_h = h * (0.52 if sub else 0.58)
    font = fit_font(title, FONT_DISPLAY, w * 0.86, max_title_h)
    bright = tuple(min(255, int(c + (255 - c) * 0.28)) for c in col)
    out = draw_glow_text(img, title, (w / 2, title_y), font, bright, col, glow_radius=max(6, h // 24))
    d2 = ImageDraw.Draw(out)
    if kicker:
        kf = load_font(FONT_MONO, max(14, int(h * 0.115)))
        d2.text((pad + 14, pad + 12), kicker.upper(), font=kf, fill=tuple(min(255, c + 50) for c in col) + (240,), anchor="la")
    if sub:
        sf = fit_font(sub, FONT_SEMI, w * 0.82, h * 0.22)
        d2.text((w / 2, int(h * 0.8)), sub, font=sf, fill=(226, 238, 250, 250), anchor="mm")
    # scanline texture
    scan = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    sd = ImageDraw.Draw(scan)
    for y in range(0, h, 4):
        sd.line([(0, y), (w, y)], fill=(0, 0, 0, 26))
    out = Image.alpha_composite(out, scan)
    return png_bytes(out.convert("RGB"))


def screen_png(title, lines, color, kicker="SABLEWAKE", w=1024, h=576):
    col = hex_rgb(color)
    img = Image.new("RGB", (w, h), (4, 7, 14))
    draw = ImageDraw.Draw(img)
    for y in range(h):
        t = y / h
        draw.line([(0, y), (w, y)], fill=mix((8, 15, 30), (2, 4, 9), t))
    # scan grid
    for y in range(0, h, 6):
        draw.line([(0, y), (w, y)], fill=(0, 0, 0))
    for x in range(0, w, 48):
        draw.line([(x, 0), (x, h)], fill=(10, 24, 36))
    for y in range(0, h, 48):
        draw.line([(0, y), (w, y)], fill=(10, 24, 36))
    draw.rectangle([0, 0, w - 1, h - 1], outline=col, width=10)
    draw.rectangle([22, 22, w - 22, h - 22], outline=mix(col, (255, 255, 255), 0.3), width=2)
    kf = load_font(FONT_MONO, 30)
    draw.text((46, 40), kicker, font=kf, fill=col)
    draw.line([(46, 80), (w - 46, 80)], fill=col, width=3)
    title_font = fit_font(title.upper(), FONT_DISPLAY, w * 0.86, h * 0.22)
    out = draw_glow_text(img, title.upper(), (w / 2, h * 0.36), title_font, tuple(min(255, c + 70) for c in col), col, glow_radius=14)
    d2 = ImageDraw.Draw(out)
    y = h * 0.56
    for i, line in enumerate(lines):
        f = fit_font(line, FONT_BOLD, w * 0.82, h * 0.095)
        d2.text((w / 2, y), line, font=f, fill=(232, 240, 250, 255) if i else tuple(min(255, c + 60) for c in col) + (255,), anchor="mm")
        y += h * 0.11
    # bottom ticker strip
    d2.rectangle([46, h - 90, w - 46, h - 46], fill=(8, 16, 28, 255), outline=col + (180,), width=2)
    tf = load_font(FONT_MONO, 24)
    d2.text((60, h - 68), "METROLINK 24H  //  MECHA LICENSE REQUIRED BEYOND RUSTLINE  //  SEE SOMETHING, SAY SOMETHING", font=tf, fill=(180, 220, 235, 240), anchor="lm")
    return png_bytes(out.convert("RGB"))


FACADE_PALETTES = {
    "res": {"base": (14, 22, 36), "off": (7, 13, 22), "lit": [(255, 205, 130), (255, 228, 170), (120, 215, 255), (255, 170, 110)], "frame": (28, 40, 58), "cols": 8, "rows": 9, "lit_p": 0.5, "band": True},
    "office": {"base": (10, 22, 34), "off": (7, 17, 28), "lit": [(88, 210, 255), (160, 232, 255), (255, 222, 160), (50, 150, 200)], "frame": (24, 42, 58), "cols": 9, "rows": 11, "lit_p": 0.43, "band": True},
    "corp": {"base": (5, 19, 30), "off": (5, 16, 27), "lit": [(90, 228, 255), (160, 242, 255), (30, 130, 170), (220, 248, 255)], "frame": (16, 44, 62), "cols": 6, "rows": 10, "lit_p": 0.56, "stripes": True},
    "neon": {"base": (17, 9, 30), "off": (9, 6, 18), "lit": [(255, 70, 160), (19, 224, 255), (150, 100, 255), (255, 180, 60)], "frame": (34, 18, 52), "cols": 6, "rows": 8, "lit_p": 0.52, "stripes": True, "band": True},
    "industrial": {"base": (34, 25, 22), "off": (16, 12, 12), "lit": [(255, 205, 105), (255, 170, 80), (140, 220, 255)], "frame": (58, 42, 34), "cols": 4, "rows": 4, "lit_p": 0.32, "corrugated": True},
    "medical": {"base": (154, 180, 190), "off": (22, 54, 64), "lit": [(190, 246, 255), (225, 252, 255), (120, 220, 240)], "frame": (86, 116, 128), "cols": 6, "rows": 8, "lit_p": 0.55, "clean": True, "band": True},
    "police": {"base": (9, 20, 42), "off": (6, 13, 28), "lit": [(110, 190, 255), (180, 228, 255), (70, 120, 220)], "frame": (26, 40, 70), "cols": 10, "rows": 8, "lit_p": 0.32, "clean": True, "blue_band": True},
    "shop": {"base": (15, 18, 28), "off": (7, 10, 18), "lit": [(255, 220, 150), (255, 110, 180), (90, 225, 255), (255, 180, 80)], "frame": (36, 34, 48), "cols": 5, "rows": 2, "lit_p": 0.85, "storefront": True},
    "civic": {"base": (36, 42, 52), "off": (16, 22, 32), "lit": [(255, 214, 150), (170, 226, 255), (255, 236, 200)], "frame": (60, 68, 82), "cols": 8, "rows": 8, "lit_p": 0.4, "band": True},
}


def facade_png(kind, seed=7):
    pal = FACADE_PALETTES.get(kind, FACADE_PALETTES["office"])
    rng = random.Random(seed + sum(ord(c) for c in kind) * 13)
    W = H = 512
    img = Image.new("RGB", (W, H), pal["base"])
    d = ImageDraw.Draw(img)
    base = pal["base"]
    # subtle vertical gradient and noise blocks
    for y in range(0, H, 4):
        t = y / H
        c = mix(mix(base, (255, 255, 255), 0.05), mix(base, (0, 0, 0), 0.28), t)
        d.rectangle([0, y, W, y + 4], fill=c)
    for _ in range(90):
        x, y = rng.randrange(W), rng.randrange(H)
        r = rng.randrange(6, 28)
        c = mix(base, (0, 0, 0) if rng.random() < 0.5 else (255, 255, 255), rng.uniform(0.02, 0.08))
        d.rectangle([x, y, x + r, y + r * 2], fill=c)

    cols, rows = pal["cols"], pal["rows"]
    if pal.get("storefront"):
        # top strip: apartments / signage band
        d.rectangle([0, 0, W, H * 0.36], fill=mix(base, (0, 0, 0), 0.15))
        for i in range(5):
            x0 = i * W / 5 + 10
            d.rectangle([x0, 20, x0 + W / 5 - 26, H * 0.28], fill=(7, 11, 20), outline=(50, 58, 78), width=3)
            if rng.random() < 0.68:
                c = rng.choice(pal["lit"])
                d.rectangle([x0 + 6, 28, x0 + W / 5 - 32, H * 0.28 - 10], fill=mix(c, (10, 15, 25), 0.45))
        # awning
        acol = rng.choice([(255, 46, 136), (19, 224, 255), (255, 176, 32), (122, 92, 255), (157, 255, 90)])
        for i in range(10):
            d.rectangle([i * W / 10, H * 0.34, (i + 1) * W / 10 - 1, H * 0.40], fill=acol if i % 2 == 0 else mix(acol, (0, 0, 0), 0.45))
        # storefront windows and doors
        for i in range(4):
            x0 = 18 + i * (W / 4)
            x1 = x0 + W / 4 - 30
            lit = rng.random() < 0.8
            c = rng.choice(pal["lit"]) if lit else pal["off"]
            d.rectangle([x0, H * 0.44, x1, H * 0.86], fill=mix(c, (5, 9, 16), 0.36), outline=pal["frame"], width=5)
            # window display silhouettes
            for k in range(3):
                sx = rng.uniform(x0 + 14, x1 - 26)
                sh = rng.uniform(H * 0.07, H * 0.2)
                d.rectangle([sx, H * 0.86 - sh, sx + rng.uniform(12, 24), H * 0.86], fill=mix(c, (5, 9, 16), 0.6))
            d.line([(x0 + (x1 - x0) / 2, H * 0.44), (x0 + (x1 - x0) / 2, H * 0.86)], fill=pal["frame"], width=4)
        d.rectangle([0, H * 0.86, W, H], fill=mix(base, (0, 0, 0), 0.35))
        for x in range(0, W, 64):
            d.line([(x, H * 0.86), (x, H)], fill=(70, 80, 96), width=3)
        return png_bytes(img)

    if pal.get("corrugated"):
        for x in range(0, W, 10):
            d.line([(x, 0), (x, H)], fill=mix(base, (255, 255, 255), 0.055), width=2)
            d.line([(x + 5, 0), (x + 5, H)], fill=mix(base, (0, 0, 0), 0.25), width=2)
        for _ in range(18):
            x, y = rng.randrange(W), rng.randrange(H)
            d.rectangle([x, y, x + rng.randrange(20, 70), y + rng.randrange(10, 50)], fill=(96, 48, 28))
            d.rectangle([x + 3, y + 3, x + rng.randrange(22, 60), y + 28], fill=(62, 34, 24))
    if pal.get("clean"):
        for x in range(0, W, 64):
            d.line([(x, 0), (x, H)], fill=mix(base, (0, 0, 0), 0.28), width=3)
        for y in range(0, H, 128):
            d.line([(0, y), (W, y)], fill=mix(base, (0, 0, 0), 0.25), width=4)

    # window grid
    margin_x, margin_y = (30, 22) if not pal.get("corrugated") else (40, 34)
    cw = (W - 2 * margin_x) / cols
    ch = (H - 2 * margin_y) / rows
    win_w = cw * (0.66 if pal.get("corrugated") else 0.7)
    win_h = ch * (0.42 if pal.get("corrugated") else 0.6)
    for r in range(rows):
        for c in range(cols):
            x0 = margin_x + c * cw + (cw - win_w) / 2
            y0 = margin_y + r * ch + (ch - win_h) / 2
            lit = rng.random() < pal["lit_p"]
            if lit:
                wc = rng.choice(pal["lit"])
                wc = mix(wc, (255, 255, 255), rng.uniform(0.0, 0.18))
            else:
                wc = pal["off"]
            d.rectangle([x0, y0, x0 + win_w, y0 + win_h], fill=wc)
            # window reflection/frame
            d.rectangle([x0, y0, x0 + win_w, y0 + win_h], outline=pal["frame"], width=3)
            if pal.get("clean") or pal.get("stripes"):
                d.line([(x0 + win_w / 2, y0), (x0 + win_w / 2, y0 + win_h)], fill=pal["frame"], width=2)
            if rng.random() < 0.35 and not pal.get("clean"):
                d.rectangle([x0 + 4, y0 + win_h * 0.55, x0 + win_w * 0.55, y0 + win_h - 4], fill=mix(wc, (0, 0, 0), 0.4))
            if pal.get("band") and rng.random() < 0.5:
                # balcony / sill shadow
                d.rectangle([x0 - 6, y0 + win_h + 2, x0 + win_w + 6, y0 + win_h + 7], fill=mix(base, (0, 0, 0), 0.45))
    # horizontal slabs
    for r in range(rows + 1):
        y = margin_y + r * ch
        d.line([(0, y), (W, y)], fill=mix(base, (255, 255, 255), 0.07), width=3)
    if pal.get("stripes"):
        for x, col in ((8, (19, 224, 255)), (W - 8, (255, 46, 136))):
            d.rectangle([x - 4, 0, x + 4, H], fill=mix(col, (5, 10, 20), 0.25))
            d.rectangle([x - 1, 0, x + 1, H], fill=col)
    if pal.get("blue_band"):
        d.rectangle([0, H * 0.485, W, H * 0.515], fill=(43, 140, 255))
        d.rectangle([0, H * 0.47, W, H * 0.478], fill=(180, 220, 255))
    if kind == "medical":
        d.rectangle([0, H * 0.0, W, 10], fill=(30, 190, 190))
        d.rectangle([0, H - 12, W, H], fill=(30, 190, 190))
    return png_bytes(img)


def noise_png(kind="top"):
    W = H = 512
    rng = np.random.default_rng({"top": 11, "rock": 23, "water": 37}.get(kind, 5))
    if kind == "top":
        base = np.array([28, 46, 42], dtype=np.float32)
        n = rng.normal(0, 1, (H, W, 1)) * 9
        yy, xx = np.mgrid[0:H, 0:W]
        wave = np.sin(xx / 37.0) * 4 + np.cos(yy / 53.0) * 4
        arr = np.clip(base + n + wave[..., None], 0, 255).astype(np.uint8)
        # sparse teal ground light speckles
        for _ in range(35):
            x, y = rng.integers(0, W - 12), rng.integers(0, H - 12)
            arr[y:y + 3, x:x + 3] = (17, 88, 90)
    elif kind == "rock":
        base = np.array([50, 53, 60], dtype=np.float32)
        yy, xx = np.mgrid[0:H, 0:W]
        strata = np.sin(yy / 9.0 + np.sin(xx / 40.0) * 2.2) * 14
        n = rng.normal(0, 1, (H, W, 1)) * 8
        arr = np.clip(base + strata[..., None] + n, 0, 255).astype(np.uint8)
    else:
        yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
        base = np.zeros((H, W, 3), dtype=np.float32)
        base[..., 0] = 5
        base[..., 1] = 33 + 10 * np.sin(xx / 31.0 + yy / 47.0) + 5 * np.sin(xx / 11.0 - yy / 19.0)
        base[..., 2] = 55 + 18 * np.sin(xx / 43.0 - yy / 29.0) + 7 * np.cos(xx / 9.0 + yy / 13.0)
        sparkle = (rng.random((H, W)) > 0.997).astype(np.float32) * 80
        arr = np.clip(base + sparkle[..., None], 0, 255).astype(np.uint8)
    return png_bytes(Image.fromarray(arr, "RGB"))


def plaza_png():
    W = H = 512
    img = Image.new("RGB", (W, H), (28, 36, 50))
    d = ImageDraw.Draw(img)
    for y in range(0, H, 64):
        for x in range(0, W, 64):
            c = (34, 44, 60) if ((x // 64 + y // 64) % 2 == 0) else (26, 34, 48)
            d.rectangle([x, y, x + 63, y + 63], fill=c, outline=(50, 64, 86), width=2)
    d.ellipse([96, 96, 416, 416], outline=(19, 224, 255), width=5)
    d.ellipse([140, 140, 372, 372], outline=(255, 46, 136), width=3)
    for i in range(8):
        a = i * math.pi / 4
        d.line([(256 + 30 * math.cos(a), 256 + 30 * math.sin(a)), (256 + 150 * math.cos(a), 256 + 150 * math.sin(a))], fill=(46, 74, 96), width=6)
    return png_bytes(img)


def helipad_png():
    W = 256
    img = Image.new("RGB", (W, W), (24, 32, 44))
    d = ImageDraw.Draw(img)
    d.ellipse([14, 14, W - 14, W - 14], fill=(30, 40, 54), outline=(255, 190, 40), width=10)
    d.ellipse([48, 48, W - 48, W - 48], outline=(230, 238, 244), width=5)
    d.rectangle([86, 62, 112, 194], fill=(240, 248, 255))
    d.rectangle([144, 62, 170, 194], fill=(240, 248, 255))
    d.rectangle([108, 116, 148, 140], fill=(240, 248, 255))
    d.line([(128, 20), (128, 48)], fill=(255, 190, 40), width=5)
    return png_bytes(img)


class TextureFactory:
    """Creates and caches textured materials on a GLB/MaterialLib pair."""

    def __init__(self, glb, mats):
        self.glb = glb
        self.mats = mats
        self.cache = {}
        self.facade_mats = {}

    def _slug(self, text):
        s = "".join(ch if ch.isalnum() else "_" for ch in text.lower())[:28].strip("_")
        return s or "label"

    def label(self, text, color="#13e0ff", sub=None, style="sign", kicker=None, w=1024, h=256, alpha=False):
        key = ("lbl", text, color, sub, style, kicker, w, h)
        if key in self.cache:
            return self.cache[key]
        digest = hashlib.md5(repr(key).encode()).hexdigest()[:8]
        name = f"label_{self._slug(text)}_{digest}"
        data = label_png(text, color, sub=sub, w=w, h=h, style=style, kicker=kicker)
        wrap = "clamp"
        tex = self.glb.add_texture(name, data, wrap=wrap)
        mat = self.mats.unlit_texture(name, tex, alpha_blend=alpha or style == "plaque")
        idx = mat if isinstance(mat, int) else mat
        self.cache[key] = idx
        return idx

    def screen(self, title, lines, color="#13e0ff", kicker="SABLEWAKE"):
        key = ("screen", title, tuple(lines), color, kicker)
        if key in self.cache:
            return self.cache[key]
        digest = hashlib.md5(repr(key).encode()).hexdigest()[:8]
        name = f"screen_{self._slug(title)}_{digest}"
        tex = self.glb.add_texture(name, screen_png(title, lines, color, kicker), wrap="clamp")
        mat = self.mats.unlit_texture(name, tex, alpha_blend=False)
        self.cache[key] = mat
        return mat

    def facade(self, kind, emissive_strength=1.25):
        if kind in self.facade_mats:
            return self.facade_mats[kind]
        tex = self.glb.add_texture(f"facade_{kind}", facade_png(kind), wrap="repeat")
        mat = self.mats.facade(f"facade_{kind}", tex, emissive_strength=emissive_strength)
        self.facade_mats[kind] = mat
        return mat

    def simple_image_mat(self, name, data, wrap="repeat", unlit=False, alpha=1.0, rough=0.8, metal=0.0, emissive_tex=False, strength=1.0):
        if name in self.cache:
            return self.cache[name]
        tex = self.glb.add_texture(name, data, wrap=wrap)
        if unlit:
            mat = self.mats.unlit_texture(name, tex, alpha_blend=alpha < 1.0)
        else:
            mat = self.mats.pbr(name, "#ffffff", rough=rough, metal=metal, tex=tex,
                                emissive_tex=tex if emissive_tex else None,
                                emissive_strength=strength, alpha=alpha, double=alpha < 1.0)
        self.cache[name] = mat
        return mat
