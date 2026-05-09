#!/usr/bin/env python3
"""
Install user-supplied AI icon as Small<id>.png in 4 size dirs.
Auto-crops to content, removes gray background by flood-fill from corners.
Resize: 16/32/48/64 to match Size 1..4 conventions.

Usage: python install_icon.py <src_image> <icon_id>
"""
import sys
import os
from PIL import Image, ImageChops

SIZES = {1: 16, 2: 32, 3: 48, 4: 64}
DATA = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Small"
BG_TOLERANCE = 35   # how close to corner-gray to count as bg
ALPHA_FEATHER = True


def remove_bg(im: Image.Image) -> Image.Image:
    """Remove gray-ish gradient bg by per-pixel saturation+grayness test.
    Pixel is bg if (low saturation) AND (close to corner gray luminance ±50)."""
    import colorsys
    im = im.convert("RGBA")
    px = im.load()
    w, h = im.size
    # Sample bg: median of edge pixels (more robust than just corners)
    edge = []
    for x in range(0, w, max(1, w // 30)):
        edge.append(px[x, 0])
        edge.append(px[x, h - 1])
    for y in range(0, h, max(1, h // 30)):
        edge.append(px[0, y])
        edge.append(px[w - 1, y])
    edge.sort(key=lambda p: p[0] + p[1] + p[2])
    mid = edge[len(edge) // 2]
    bg_lum = (mid[0] + mid[1] + mid[2]) / 3
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            mx = max(r, g, b)
            mn = min(r, g, b)
            sat = 0 if mx == 0 else (mx - mn) / mx
            lum = (r + g + b) / 3
            # bg = low saturation AND luminance within ±60 of detected bg gray
            if sat < 0.25 and abs(lum - bg_lum) < 60:
                px[x, y] = (r, g, b, 0)
    return im


def auto_crop(im: Image.Image) -> Image.Image:
    """Crop to densest non-transparent region (drops outlying sparks/edges).
    For each row/col compute opaque-pixel ratio; trim rows/cols with <8%."""
    px = im.load()
    w, h = im.size
    row_density = []
    for y in range(h):
        cnt = 0
        for x in range(w):
            if px[x, y][3] > 16:
                cnt += 1
        row_density.append(cnt / max(1, w))
    col_density = []
    for x in range(w):
        cnt = 0
        for y in range(h):
            if px[x, y][3] > 16:
                cnt += 1
        col_density.append(cnt / max(1, h))
    threshold = 0.08
    y0 = next((i for i, d in enumerate(row_density) if d > threshold), 0)
    y1 = next((h - i for i, d in enumerate(reversed(row_density)) if d > threshold), h)
    x0 = next((i for i, d in enumerate(col_density) if d > threshold), 0)
    x1 = next((w - i for i, d in enumerate(reversed(col_density)) if d > threshold), w)
    pad = max(2, min(w, h) // 80)
    x0 = max(0, x0 - pad)
    y0 = max(0, y0 - pad)
    x1 = min(w, x1 + pad)
    y1 = min(h, y1 + pad)
    return im.crop((x0, y0, x1, y1))


def main():
    if len(sys.argv) != 3:
        print("usage: install_icon.py <src_image> <icon_id>", file=sys.stderr)
        sys.exit(2)
    src_path = sys.argv[1]
    icon_id = int(sys.argv[2])
    if not os.path.exists(src_path):
        print(f"not found: {src_path}", file=sys.stderr)
        sys.exit(1)
    im = Image.open(src_path)
    print(f"src: {im.size} mode={im.mode}")
    im = remove_bg(im)
    im = auto_crop(im)
    print(f"cropped to: {im.size}")
    # Make square (pad transparent edges to longest side)
    w, h = im.size
    side = max(w, h)
    sq = Image.new("RGBA", (side, side), (0, 0, 0, 0))
    sq.paste(im, ((side - w) // 2, (side - h) // 2))
    for size_idx, dim in SIZES.items():
        out = sq.resize((dim, dim), Image.LANCZOS)
        dst = os.path.join(DATA, str(size_idx), f"Small{icon_id}.png")
        out.save(dst, "PNG")
        print(f"  wrote {dst} {dim}x{dim}")
    print("done")


if __name__ == "__main__":
    main()
