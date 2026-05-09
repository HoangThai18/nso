#!/usr/bin/env python3
"""Inject pixel-art oni helmet into character atlases (v2 - better bg removal & sizing)."""
import sys, os
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image, ImageFilter

DATA = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object"
SIZES = [1, 2, 3, 4]
ATLAS_NUM = 4
BASE_W = 24
BASE_H = 22


def remove_bg(im):
    """Aggressive bg removal for JPG with white-ish background."""
    im = im.convert("RGBA")
    px = im.load()
    w, h = im.size
    # Sample 4 corners + edge midpoints
    corners = [px[0, 0], px[w-1, 0], px[0, h-1], px[w-1, h-1]]
    edges = []
    for x in range(0, w, max(1, w//20)):
        edges.append(px[x, 0]); edges.append(px[x, h-1])
    for y in range(0, h, max(1, h//20)):
        edges.append(px[0, y]); edges.append(px[w-1, y])
    samples = corners + edges
    # Find dominant background color (median by luminance)
    samples.sort(key=lambda p: p[0]+p[1]+p[2])
    bg = samples[len(samples)//2]
    bg_lum = (bg[0]+bg[1]+bg[2])/3

    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            mx, mn = max(r, g, b), min(r, g, b)
            sat = 0 if mx == 0 else (mx - mn) / mx
            lum = (r + g + b) / 3
            # Remove if: light + low saturation (white/grey) OR similar to detected bg
            is_light_neutral = sat < 0.2 and lum > 200
            is_bg = sat < 0.15 and abs(lum - bg_lum) < 40
            # Also remove the JPG checkerboard pattern (alternating greys)
            is_checker = sat < 0.1 and 150 < lum < 240
            if is_light_neutral or is_bg or is_checker:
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
    """Resize keeping aspect ratio, center-pad to box."""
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
        print("usage: inject_mask_v2.py <src_image>"); sys.exit(2)
    src = Image.open(sys.argv[1])
    print(f"source: {src.size} mode={src.mode}")
    src = remove_bg(src)
    src = tight_crop(src)
    print(f"after bg removal + crop: {src.size}")

    coords = {}
    for s in SIZES:
        atlas_path = os.path.join(DATA, str(s), f"{ATLAS_NUM}.png")
        atlas = Image.open(atlas_path).convert("RGBA")
        sw, sh = BASE_W * s, BASE_H * s
        sprite = fit_to_box(src, sw, sh)
        old_w, old_h = atlas.size
        new_w = old_w + sw + 2
        if new_w > old_h:
            new_h = max(old_h, sh)
        else:
            new_h = old_h
        new_atlas = Image.new("RGBA", (new_w, new_h), (0, 0, 0, 0))
        new_atlas.paste(atlas, (0, 0))
        sprite_x = old_w + 1
        new_atlas.paste(sprite, (sprite_x, 0), sprite)
        new_atlas.save(atlas_path, "PNG")
        # Also save a preview for verification
        if s == 4:
            sprite.save(os.path.join(os.path.dirname(__file__), "preview_helmet_size4.png"))
            coords = {"w": BASE_W, "h": BASE_H, "x": sprite_x, "y": 0, "id": ATLAS_NUM}
        print(f"  size {s}: atlas {old_w}x{old_h} -> {new_w}x{new_h}, sprite at ({sprite_x},0) {sw}x{sh}")
    print()
    print(f"nj_image entry: {coords}")


if __name__ == "__main__":
    main()
