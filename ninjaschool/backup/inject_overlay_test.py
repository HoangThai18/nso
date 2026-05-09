#!/usr/bin/env python3
"""Overlay oni helmet on EXISTING mặt nạ thợ sprite location (atlas 3, 297, 174 size-4).

This is a diagnostic: if atlas push from server works, client receives the modified
atlas and any sprite that references (297, 174) will render as oni. If not, sprite
renders as the original mặt nạ thợ from bundled atlas.

We pick coords from existing nj_image 1314 (mặt nạ thợ): {"w":21,"x":297,"h":19,"y":174,"id":3}
Sprite size: 21×19 in size-4 atlas (5×4 in size-1, 10×9 in size-2, 15×14 in size-3).
"""
import sys, os
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

DATA = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object"
SIZES = [1, 2, 3, 4]
ATLAS_NUM = 3
SPRITE_W4 = 21    # size-4 width
SPRITE_H4 = 19    # size-4 height
ANCHOR_X4 = 296   # use 296 instead of 297 for divisibility-by-4 alignment
ANCHOR_Y4 = 172   # use 172 (divisible by 4) instead of 174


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
        print("usage: inject_overlay_test.py <src_image>"); sys.exit(2)
    src = Image.open(sys.argv[1])
    print(f"source: {src.size} mode={src.mode}")
    src = remove_bg(src)
    src = tight_crop(src)
    print(f"after bg+crop: {src.size}")

    # Find an existing aligned size: SPRITE_W4 must be divisible by 4 for clean integer division
    # 21 % 4 = 1, so we round up to 24 width (existing was 21). Use 24×20 (multiples of 4).
    sw4 = ((SPRITE_W4 + 3) // 4) * 4   # 24
    sh4 = ((SPRITE_H4 + 3) // 4) * 4   # 20

    print(f"target: atlas {ATLAS_NUM}, anchor (size-4) ({ANCHOR_X4},{ANCHOR_Y4}), aligned size {sw4}x{sh4}")

    for s in SIZES:
        atlas_path = os.path.join(DATA, str(s), f"{ATLAS_NUM}.png")
        atlas = Image.open(atlas_path).convert("RGBA")
        sw, sh = sw4 * s // 4, sh4 * s // 4
        sprite = fit_to_box(src, sw, sh)
        sprite_x = ANCHOR_X4 * s // 4
        sprite_y = ANCHOR_Y4 * s // 4
        # Clear target area then paste oni
        clear_box = Image.new("RGBA", (sw, sh), (0, 0, 0, 0))
        atlas.paste(clear_box, (sprite_x, sprite_y))
        atlas.paste(sprite, (sprite_x, sprite_y), sprite)
        atlas.save(atlas_path, "PNG")
        if s == 4:
            sprite.save(os.path.join(os.path.dirname(__file__), "preview_overlay.png"))
        print(f"  size {s}: sprite at ({sprite_x},{sprite_y}) {sw}x{sh} (atlas {atlas.size})")

    print()
    print(f"Update nj_image 3191 to: {{\"w\":{sw4},\"h\":{sh4},\"x\":{ANCHOR_X4},\"y\":{ANCHOR_Y4},\"id\":{ATLAS_NUM}}}")


if __name__ == "__main__":
    main()
