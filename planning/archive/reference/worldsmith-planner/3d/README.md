# 3D previews

`glb_preview.py` renders a `.glb` model to a PNG with three.js r160 in headless
Chromium. Use it to check a theme model without a 3D tool.

## Requirements

- Python with Playwright installed (`.venv/Scripts/python.exe` has it).
- Chromium: the script uses
  `C:/Users/Shadow/AppData/Local/ms-playwright/chromium-1255/chrome-win64/chrome.exe`
  by default, then Playwright's own browser. Use `--chrome EXE` for another.
- Network for the three.js CDN (jsdelivr), or a local copy with `--three`.

## Usage

```bash
# one model -> PNG next to the model (<name>_preview.png)
.venv/Scripts/python.exe 3d/glb_preview.py tiddy_mountains/glb/tiddy_mountains.glb

# explicit output path
.venv/Scripts/python.exe 3d/glb_preview.py tiddy_mountains/glb/tiddy_mountains.glb renders/glb_tiddy_mountains.png

# render all 3 theme models -> renders/glb_<theme>.png
.venv/Scripts/python.exe 3d/glb_preview.py --all
```

Each run prints one line with the output path, the model pixel box, pixel
coverage, mean model colour, mesh count and model size.

## Options

| Option | Default | Meaning |
|--------|---------|---------|
| `--width N` | 1280 | canvas width |
| `--height N` | 720 | canvas height |
| `--bg COLOR` | `#1a1a2e` | background colour |
| `--az DEG` | 35 | camera azimuth around the model centre |
| `--el DEG` | 42 | camera elevation |
| `--zoom F` | 1.55 (per theme for `--all`) | camera distance factor; larger = farther back |
| `--fov DEG` | 40 | vertical field of view |
| `--light F` | 1.5 | key light intensity |
| `--three DIR` | CDN | local three.js r160 folder (`build/three.module.js`, `examples/jsm/`) |
| `--chrome EXE` | see above | Chrome/Chromium executable |

## Theme models

| Theme | Model | Output |
|-------|-------|--------|
| Tiddy Mountains | `tiddy_mountains/glb/tiddy_mountains.glb` | `renders/glb_tiddy_mountains.png` |
| Cyberpunk City | `cyberpunk_city/glb/cyberpunk_city.glb` | `renders/glb_cyberpunk_city.png` |
| Nightshade Mile | `nightshade_mile/glb/nightshade_mile.glb` | `renders/glb_nightshade_mile.png` |

`--all` uses the same camera angle for all three (az 35, el 42) and a zoom per
theme so the whole model fits in the frame: Tiddy Mountains 1.55, Cyberpunk
City 2.6, Nightshade Mile 2.2. Pass `--zoom` to override all three.

## Offline rendering

Download three.js r160 and point `--three` at the unpacked `build/` and
`examples/jsm/` folders:

```bash
.venv/Scripts/python.exe 3d/glb_preview.py model.glb out.png --three C:/path/to/three
```
