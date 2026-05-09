#!/usr/bin/env python3
"""Inject AI helmet image as a new mặt nạ sprite into character atlas."""
import sys, os
from PIL import Image

DATA = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object"
SIZES = [1, 2, 3, 4]
ATLAS_NUM = 4               # which atlas file (head-related sprites)
BASE_W = 22                 # sprite width in size-1 units
BASE_H = 20                 # sprite height in size-1 units

def make_helmet(src_path):
    """Load + bg-remove + tight-crop the AI helmet."""
    im = Image.open(src_path).convert("RGBA")
    px = im.load(); w, h = im.size
    # bg removal
    edge = []
    for x in range(0, w, max(1, w // 30)):
        edge.append(px[x, 0]); edge.append(px[x, h - 1])
    edge.sort(key=lambda p: p[0]+p[1]+p[2])
    bg_lum = sum(edge[len(edge)//2][:3]) / 3
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            mx, mn = max(r, g, b), min(r, g, b)
            sat = 0 if mx == 0 else (mx - mn) / mx
            lum = (r + g + b) / 3
            if sat < 0.25 and abs(lum - bg_lum) < 60:
                px[x, y] = (r, g, b, 0)
    # tight crop using density rows
    rows = [sum(1 for x in range(w) if px[x, y][3] > 16) / w for y in range(h)]
    cols = [sum(1 for y in range(h) if px[x, y][3] > 16) / h for x in range(w)]
    THRESH = 0.10
    y0 = next((i for i, d in enumerate(rows) if d > THRESH), 0)
    y1 = next((h - i for i, d in enumerate(reversed(rows)) if d > THRESH), h)
    x0 = next((i for i, d in enumerate(cols) if d > THRESH), 0)
    x1 = next((w - i for i, d in enumerate(reversed(cols)) if d > THRESH), w)
    im = im.crop((x0, y0, x1, y1))
    # square pad
    cw, ch = im.size
    side = max(cw, ch)
    sq = Image.new("RGBA", (side, side), (0, 0, 0, 0))
    sq.paste(im, ((side - cw) // 2, (side - ch) // 2))
    return sq


def main():
    if len(sys.argv) != 2:
        print("usage: inject_mask_sprite.py <src_image>", file=sys.stderr); sys.exit(2)
    helmet = make_helmet(sys.argv[1])
    print(f"helmet cropped: {helmet.size}")
    coords = {}
    for s in SIZES:
        atlas_path = os.path.join(DATA, str(s), f"{ATLAS_NUM}.png")
        atlas = Image.open(atlas_path).convert("RGBA")
        sprite_w = BASE_W * s
        sprite_h = BASE_H * s
        helmet_r = helmet.resize((sprite_w, sprite_h), Image.LANCZOS)
        old_w, old_h = atlas.size
        new_w = old_w + sprite_w + 2
        new_atlas = Image.new("RGBA", (new_w, old_h), (0, 0, 0, 0))
        new_atlas.paste(atlas, (0, 0))
        sprite_x = old_w + 1
        new_atlas.paste(helmet_r, (sprite_x, 0))
        new_atlas.save(atlas_path, "PNG")
        if s == ATLAS_NUM:
            coords = {"w": BASE_W, "h": BASE_H, "x": sprite_x, "y": 0, "id": ATLAS_NUM}
        print(f"  atlas {s}: extended {old_w}->{new_w}px, helmet at ({sprite_x},0) {sprite_w}x{sprite_h}")
    print()
    print("Insert this nj_image row (next ID):")
    print(f"  smallImage = {coords}")
    print()
    print("Then nj_part: 8 frames all pointing to this nj_image id, dx=0 dy=0")


if __name__ == "__main__":
    main()
