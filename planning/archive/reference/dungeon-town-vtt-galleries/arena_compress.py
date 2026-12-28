"""Write a compressed JPEG copy of a tabletop PNG.

Same pixel size, so a 100 px grid stays aligned. Quality 92 with no colour
subsampling keeps the thin grid lines crisp.

    python3 arena_compress.py files/arena-vtt.png files/arena-vtt-grid.png

Needs Pillow:  python3 -m venv /tmp/vtools && /tmp/vtools/bin/pip install pillow
"""

import sys
from pathlib import Path

from PIL import Image

QUALITY = 92


def compress(path: Path) -> None:
    out = path.with_suffix(".jpg")
    with Image.open(path) as im:
        im.convert("RGB").save(
            out,
            "JPEG",
            quality=QUALITY,
            subsampling=0,
            optimize=True,
            progressive=True,
        )
    print(f"{out.name}: {out.stat().st_size / 1048576:.2f} MB")


def main() -> None:
    args = sys.argv[1:]
    if not args:
        sys.exit(__doc__)
    for name in args:
        compress(Path(name))


if __name__ == "__main__":
    main()
