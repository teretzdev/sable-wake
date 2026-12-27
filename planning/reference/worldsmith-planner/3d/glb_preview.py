"""Render a .glb model to a PNG preview with three.js in headless Chromium.

Usage:
    python 3d/glb_preview.py <model.glb> [out.png] [options]
    python 3d/glb_preview.py --all                 # the 3 theme models -> renders/glb_<theme>.png

Options:
    --width N        canvas width  (default 1280)
    --height N       canvas height (default 720)
    --bg COLOR       background colour (default #1a1a2e)
    --az DEG         camera azimuth around the model (default 35)
    --el DEG         camera elevation (default 42)
    --zoom F         camera distance factor; larger moves the camera back (default 1.55)
    --fov DEG        vertical field of view (default 40)
    --light F        key light intensity (default 1.5)
    --three DIR      local three.js r160 folder (build/three.module.js, examples/jsm/)
                     instead of the jsdelivr CDN
    --chrome EXE     Chromium/Chrome executable (default: Playwright's chromium-1255,
                     then Playwright's own bundled browser)

Prints one line per render: output path, model pixel bbox, pixel coverage and
mean model colour. Needs network for the CDN unless --three is given.
"""

from __future__ import annotations

import argparse
import base64
import http.server
import json
import math
import sys
import threading
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
RENDERS = ROOT / "renders"

THREE_VERSION = "0.160.0"
THREE_CDN = f"https://cdn.jsdelivr.net/npm/three@{THREE_VERSION}/"

DEFAULT_CHROME = Path(
    r"C:/Users/Shadow/AppData/Local/ms-playwright/chromium-1255/chrome-win64/chrome.exe"
)

CHROME_ARGS = [
    "--enable-webgl",
    "--use-gl=angle",
    "--use-angle=swiftshader",
    "--disable-gpu-sandbox",
    "--ignore-gpu-blocklist",
    "--enable-unsafe-swiftshader",
]

# --all: theme -> (model path relative to the repo root, out png name, zoom)
# Zoom is set per theme so the whole model fits in the 1280x720 frame.
THEMES = {
    "tiddy_mountains": ("tiddy_mountains/glb/tiddy_mountains.glb", "glb_tiddy_mountains.png", 1.55),
    "cyberpunk_city": ("cyberpunk_city/glb/cyberpunk_city.glb", "glb_cyberpunk_city.png", 2.6),
    "nightshade_mile": ("nightshade_mile/glb/nightshade_mile.glb", "glb_nightshade_mile.png", 2.2),
}

PAGE_HTML = """<!doctype html>
<html><head><meta charset="utf-8">
<style>html,body{margin:0;background:__BG__;overflow:hidden}canvas{display:block}</style>
<script type="importmap">
{"imports":{"three":"__BASE__build/three.module.js","three/addons/":"__BASE__examples/jsm/"}}
</script>
</head><body>
<script type="module">
import * as THREE from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';

const cfg = __CFG__;
(async () => {
  try {
    const W = cfg.width, H = cfg.height;
    const renderer = new THREE.WebGLRenderer({ antialias: false, preserveDrawingBuffer: true });
    renderer.setPixelRatio(1);
    renderer.setSize(W, H, false);
    document.body.appendChild(renderer.domElement);

    const scene = new THREE.Scene();
    scene.background = new THREE.Color(cfg.bg);

    const camera = new THREE.PerspectiveCamera(cfg.fov, W / H, 0.01, 1e6);

    const gltf = await new GLTFLoader().loadAsync('/model.glb');
    const model = gltf.scene;
    scene.add(model);

    const box = new THREE.Box3().setFromObject(model);
    const center = box.getCenter(new THREE.Vector3());
    const size = box.getSize(new THREE.Vector3());
    const maxDim = Math.max(size.x, size.y, size.z) || 1;
    const radius = size.length() / 2 || 1;

    const az = cfg.az * Math.PI / 180, el = cfg.el * Math.PI / 180;
    const dir = new THREE.Vector3(
      Math.sin(az) * Math.cos(el), Math.sin(el), Math.cos(az) * Math.cos(el)
    );
    // Frame the model by its bounding sphere; zoom > 1 moves the camera back.
    const fit = radius * 1.1;
    const dist = fit * cfg.zoom;
    camera.position.copy(center).addScaledVector(dir, dist);
    camera.near = Math.max(radius / 200, 0.001);
    camera.far = radius * 200;
    camera.lookAt(center);

    const hemi = new THREE.HemisphereLight(0xffffff, 0x444455, 1.0);
    scene.add(hemi);
    const key = new THREE.DirectionalLight(0xffffff, cfg.light);
    key.position.copy(camera.position).clone().add(new THREE.Vector3(0, dist * 0.6, 0));
    key.position.sub(center);
    scene.add(key);

    renderer.render(scene, camera);

    // Pixel stats from the rendered canvas (bg vs model pixels).
    const c2 = document.createElement('canvas');
    c2.width = W; c2.height = H;
    const ctx = c2.getContext('2d', { willReadFrequently: true });
    ctx.drawImage(renderer.domElement, 0, 0);
    const data = ctx.getImageData(0, 0, W, H).data;
    // Use the rendered corner pixel as the background reference (avoids
    // colour-space rounding differences between CSS bg and the GL frame).
    const br = data[0], bgc = data[1], bb = data[2];
    let x0 = W, y0 = H, x1 = -1, y1 = -1, count = 0, sr = 0, sg = 0, sb = 0;
    for (let y = 0; y < H; y++) {
      for (let x = 0; x < W; x++) {
        const i = (y * W + x) * 4;
        const d = Math.abs(data[i] - br) + Math.abs(data[i + 1] - bgc) + Math.abs(data[i + 2] - bb);
        if (d > 15) {
          count++; sr += data[i]; sg += data[i + 1]; sb += data[i + 2];
          if (x < x0) x0 = x; if (x > x1) x1 = x;
          if (y < y0) y0 = y; if (y > y1) y1 = y;
        }
      }
    }
    let objects = 0;
    model.traverse(o => { if (o.isMesh) objects++; });
    window.__result = {
      png: renderer.domElement.toDataURL('image/png'),
      width: W, height: H,
      bbox: count ? [x0, y0, x1, y1] : null,
      coverage: count / (W * H),
      mean: count ? [Math.round(sr / count), Math.round(sg / count), Math.round(sb / count)] : null,
      meshes: objects,
      modelSize: [size.x, size.y, size.z],
    };
  } catch (err) {
    window.__error = String(err && err.stack || err);
  }
})();
</script></body></html>
"""


class _Handler(http.server.BaseHTTPRequestHandler):
    glb_bytes = b""
    html = b""
    three_dir: Path | None = None

    def log_message(self, *args):  # quiet
        pass

    def _send(self, code: int, ctype: str, body: bytes) -> None:
        self.send_response(code)
        self.send_header("Content-Type", ctype)
        self.send_header("Content-Length", str(len(body)))
        self.send_header("Cache-Control", "no-store")
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        path = self.path.split("?", 1)[0]
        if path in ("/", "/index.html"):
            self._send(200, "text/html; charset=utf-8", self.html)
        elif path == "/model.glb":
            self._send(200, "model/gltf-binary", self.glb_bytes)
        elif path.startswith("/three/") and self.three_dir is not None:
            rel = path[len("/three/"):]
            target = (self.three_dir / rel).resolve()
            if self.three_dir.resolve() in target.parents and target.is_file():
                ctype = "application/javascript" if target.suffix == ".js" else "application/octet-stream"
                self._send(200, ctype, target.read_bytes())
            else:
                self._send(404, "text/plain", b"not found")
        else:
            self._send(404, "text/plain", b"not found")


def render(
    glb: Path,
    out: Path,
    *,
    width: int = 1280,
    height: int = 720,
    bg: str = "#1a1a2e",
    az: float = 35.0,
    el: float = 42.0,
    zoom: float = 1.55,
    fov: float = 40.0,
    light: float = 1.5,
    three_dir: Path | None = None,
    chrome: Path | None = None,
) -> dict:
    """Render one .glb to out (PNG). Returns the pixel stats dict."""
    from playwright.sync_api import sync_playwright

    glb = Path(glb).resolve()
    out = Path(out).resolve()
    if not glb.is_file():
        raise FileNotFoundError(f"model not found: {glb}")

    base = "/three/" if three_dir else THREE_CDN
    cfg = dict(width=width, height=height, bg=bg, az=az, el=el, zoom=zoom, fov=fov, light=light)
    html = (
        PAGE_HTML.replace("__BASE__", base)
        .replace("__BG__", bg)
        .replace("__CFG__", json.dumps(cfg))
    ).encode("utf-8")

    _Handler.html = html
    _Handler.glb_bytes = glb.read_bytes()
    _Handler.three_dir = Path(three_dir).resolve() if three_dir else None
    server = http.server.ThreadingHTTPServer(("127.0.0.1", 0), _Handler)
    port = server.server_address[1]
    thread = threading.Thread(target=server.serve_forever, daemon=True)
    thread.start()

    exe = str(chrome) if chrome else (str(DEFAULT_CHROME) if DEFAULT_CHROME.is_file() else None)
    try:
        with sync_playwright() as p:
            launch_kw = {"headless": True, "args": CHROME_ARGS}
            if exe:
                launch_kw["executable_path"] = exe
            browser = p.chromium.launch(**launch_kw)
            try:
                page = browser.new_page(viewport={"width": width, "height": height}, device_scale_factor=1)
                page.goto(f"http://127.0.0.1:{port}/", wait_until="load")
                page.wait_for_function("window.__result || window.__error", timeout=90_000)
                err = page.evaluate("window.__error || null")
                if err:
                    raise RuntimeError(f"page error: {err}")
                result = page.evaluate("({...window.__result, png: undefined})")
                png_url = page.evaluate("window.__result.png")
            finally:
                browser.close()
    finally:
        server.shutdown()
        server.server_close()

    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_bytes(base64.b64decode(png_url.split(",", 1)[1]))
    result["out"] = str(out)
    return result


def _print_result(r: dict) -> None:
    if r["bbox"]:
        x0, y0, x1, y1 = r["bbox"]
        mean = "rgb({},{},{})".format(*r["mean"])
        bbox = f"bbox=({x0},{y0})-({x1},{y1}) cover={r['coverage'] * 100:.1f}% mean={mean}"
    else:
        bbox = "model not visible (empty frame)"
    sx, sy, sz = r["modelSize"]
    print(
        f"wrote {r['out']} | {r['width']}x{r['height']} {bbox} "
        f"| meshes={r['meshes']} size=({sx:.2f},{sy:.2f},{sz:.2f})"
    )


def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(
        prog="glb_preview.py",
        description="Render a .glb model to a PNG preview with three.js.",
    )
    ap.add_argument("glb", nargs="?", help="path to the .glb model")
    ap.add_argument("out", nargs="?", help="output PNG (default: <glb stem>_preview.png next to the model)")
    ap.add_argument("--all", action="store_true", help="render the 3 theme models into renders/glb_<theme>.png")
    ap.add_argument("--width", type=int, default=1280)
    ap.add_argument("--height", type=int, default=720)
    ap.add_argument("--bg", default="#1a1a2e")
    ap.add_argument("--az", type=float, default=35.0)
    ap.add_argument("--el", type=float, default=42.0)
    ap.add_argument("--zoom", type=float, default=None,
                    help="camera distance factor; larger moves the camera back (default 1.55, "
                         "or the per-theme value for --all)")
    ap.add_argument("--fov", type=float, default=40.0)
    ap.add_argument("--light", type=float, default=1.5)
    ap.add_argument("--three", metavar="DIR", help="local three.js r160 folder instead of the CDN")
    ap.add_argument("--chrome", metavar="EXE", help="Chrome/Chromium executable path")
    args = ap.parse_args(argv)

    three_dir = Path(args.three) if args.three else None
    if three_dir and not (three_dir / "build" / "three.module.js").is_file():
        ap.error(f"--three: {three_dir}/build/three.module.js not found")
    chrome = Path(args.chrome) if args.chrome else None
    if chrome and not chrome.is_file():
        ap.error(f"--chrome: {chrome} not found")

    common = dict(
        width=args.width, height=args.height, bg=args.bg, az=args.az, el=args.el,
        fov=args.fov, light=args.light, three_dir=three_dir, chrome=chrome,
    )

    if args.all:
        for theme, (rel, png_name, theme_zoom) in THEMES.items():
            glb = ROOT / rel
            zoom = args.zoom if args.zoom is not None else theme_zoom
            r = render(glb, RENDERS / png_name, zoom=zoom, **common)
            _print_result(r)
        return 0

    if not args.glb:
        ap.error("give a .glb path, or --all")
    glb = Path(args.glb)
    out = Path(args.out) if args.out else glb.with_name(glb.stem + "_preview.png")
    if out.is_dir():
        out = out / f"{glb.stem}.png"
    zoom = args.zoom if args.zoom is not None else 1.55
    r = render(glb, out, zoom=zoom, **common)
    _print_result(r)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
