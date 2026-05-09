#!/usr/bin/env python3
"""Pre-process AvGtx.jpg into PNGs sized to match existing mặt nạ thợ sprites.

Existing nj_image 1314 = (297, 174, 21, 19, atlas=3) for mặt nạ thợ frame 0.
We'll generate oni at exactly 21x19 (size-2 atlas) and 42x38 (size-4) so plugin can
overlay at the same coords without size mismatch.
"""
import sys
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

SRC = r"d:\game\teamobi\nso\AvGtx.jpg"
OUT_DIR = r"d:\game\teamobi\nso\NinjaOniHelmet"

# Sprite sizes per atlas zoom level matching mặt nạ thợ dimensions in existing data.
# Atlas widths in client: 255 (z1), 510 (z2), 765 (z3), 1020 (z4).
# nj_image 1314 sprite: 21x19 reads at zoom 2. Scale linearly.
SIZES = [
    ("oni_z1.png", int(21 * 0.5), int(19 * 0.5)),   # ~10x9 for 255-wide atlas
    ("oni_z2.png", 21, 19),                         # 21x19 for 510-wide
    ("oni_z3.png", int(21 * 1.5), int(19 * 1.5)),   # ~31x28 for 765-wide
    ("oni_z4.png", 42, 38),                         # 42x38 for 1020-wide
]


def remove_bg(im):
    im = im.convert("RGBA")
    px = im.load()
    w, h = im.size
    samples = []
    for x in range(0, w, max(1, w//30)):
        samples.append(px[x, 0]); samples.append(px[x, h-1])
    for y in range(0, h, max(1, h//30)):
        samples.append(px[0, y]); samples.append(px[w-1, y])
    samples.sort(key=lambda p: p[0]+p[1]+p[2])
    bg = samples[len(samples)//2]
    bg_lum = (bg[0]+bg[1]+bg[2])/3
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            mx, mn = max(r, g, b), min(r, g, b)
            sat = 0 if mx == 0 else (mx - mn) / mx
            lum = (r + g + b) / 3
            if (sat < 0.2 and lum > 200) or (sat < 0.15 and abs(lum - bg_lum) < 40) or (sat < 0.1 and 150 < lum < 240):
                px[x, y] = (r, g, b, 0)
    return im


def tight_crop(im):
    px = im.load()
    w, h = im.size
    rows = [sum(1 for x in range(w) if px[x, y][3] > 32) for y in range(h)]
    cols = [sum(1 for y in range(h) if px[x, y][3] > 32) for x in range(w)]
    THR = 3
    y0 = next((i for i, d in enumerate(rows) if d > THR), 0)
    y1 = next((h - i for i, d in enumerate(reversed(rows)) if d > THR), h)
    x0 = next((i for i, d in enumerate(cols) if d > THR), 0)
    x1 = next((w - i for i, d in enumerate(reversed(cols)) if d > THR), w)
    return im.crop((x0, y0, x1, y1))


def fit_to_box(im, target_w, target_h):
    cw, ch = im.size
    ratio = min(target_w / cw, target_h / ch)
    nw = max(1, int(cw * ratio))
    nh = max(1, int(ch * ratio))
    resized = im.resize((nw, nh), Image.LANCZOS)
    box = Image.new("RGBA", (target_w, target_h), (0, 0, 0, 0))
    box.paste(resized, ((target_w - nw)//2, (target_h - nh)//2), resized)
    return box


import os
src = Image.open(SRC)
src = remove_bg(src)
src = tight_crop(src)
print(f"source after preprocess: {src.size}")

for fname, w, h in SIZES:
    out = os.path.join(OUT_DIR, fname)
    fit = fit_to_box(src, w, h)
    fit.save(out, "PNG")
    print(f"  saved {fname}: {fit.size}")
