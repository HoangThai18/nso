#!/usr/bin/env python3
"""Inject helmet at FIXED position (432, 500) in size-4 atlas - within original bounds.
Coords stored in nj_image: x=108, y=125 (size-1 units after /4 division).

Wait: actual stored x is in size-4 units. 432 / 4 = 108. So nj_image will store {"x":432,"y":500}.
Verified by existing entries (e.g. id 1314 x=297 - which is < 560 size-4 width).
"""
import sys, os
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

DATA = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object"
SIZES = [1, 2, 3, 4]
ATLAS_NUM = 4
BASE_W = 24
BASE_H = 22
ANCHOR_X4 = 432  # size-4 atlas coord (multiple of 4 for clean division)
ANCHOR_Y4 = 500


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


def main():
    if len(sys.argv) != 2:
        print("usage: inject_mask_v4.py <src_image>"); sys.exit(2)
    src = Image.open(sys.argv[1])
    print(f"source: {src.size} mode={src.mode}")
    src = remove_bg(src)
    src = tight_crop(src)
    print(f"after bg+crop: {src.size}")
    print(f"target anchor (size-4): ({ANCHOR_X4}, {ANCHOR_Y4})")

    for s in SIZES:
        atlas_path = os.path.join(DATA, str(s), f"{ATLAS_NUM}.png")
        atlas = Image.open(atlas_path).convert("RGBA")
        sw, sh = BASE_W * s, BASE_H * s
        sprite = fit_to_box(src, sw, sh)
        sprite_x = ANCHOR_X4 * s // 4
        sprite_y = ANCHOR_Y4 * s // 4
        # Verify within atlas bounds
        if sprite_x + sw > atlas.size[0] or sprite_y + sh > atlas.size[1]:
            print(f"  WARNING size {s}: sprite ({sprite_x},{sprite_y},{sw},{sh}) exceeds atlas {atlas.size}")
        # Paste preserving rest of atlas
        new_atlas = atlas.copy()
        # Clear target area first (to remove any existing pixels)
        clear = Image.new("RGBA", (sw, sh), (0, 0, 0, 0))
        new_atlas.paste(clear, (sprite_x, sprite_y))
        new_atlas.paste(sprite, (sprite_x, sprite_y), sprite)
        new_atlas.save(atlas_path, "PNG")
        if s == 4:
            sprite.save(os.path.join(os.path.dirname(__file__), "preview_helmet_size4.png"))
        print(f"  size {s}: atlas {atlas.size}, sprite at ({sprite_x},{sprite_y}) {sw}x{sh}")

    coords = {"w": BASE_W, "h": BASE_H, "x": ANCHOR_X4, "y": ANCHOR_Y4, "id": ATLAS_NUM}
    print()
    print(f"nj_image coords: {coords}")


if __name__ == "__main__":
    main()
