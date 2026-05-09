#!/usr/bin/env python3
"""Inject oni at coords (584, 0) into ALL client Big atlases (Big0..Big4) at all sizes.

nj_image 3191 = (584, 0, 24, 22, atlas=3). Coords are size-4 absolute.
For each Big{N} texture in resources.assets at width W, sprite goes at:
  x = 584 * W / 1020  (since size-4 client atlas is 1020-wide)
  y = 0
  size = 96 * W / 1020 wide, 88 * W / 1020 tall

Brute force: inject in ALL atlases so whichever client uses → has oni.
"""
import sys, os
sys.stdout.reconfigure(encoding='utf-8')
import UnityPy
from PIL import Image

CLIENT_ASSETS = r"d:\game\teamobi\nso\Nso219Pc\Ninja School 2.1.9_Data\resources.assets"
SOURCE = r"d:\game\teamobi\nso\AvGtx.jpg"

# nj_image 3191 coords interpreted on size-4 client atlas (1020 wide):
ANCHOR_X = 584
ANCHOR_Y = 0
SPRITE_W = 96
SPRITE_H = 88
BASE_W = 1020   # client size-4 atlas width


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
    src = Image.open(SOURCE)
    src = remove_bg(src)
    src = tight_crop(src)
    print(f"oni source: {src.size}")

    env = UnityPy.load(CLIENT_ASSETS)
    modified = 0
    for obj in env.objects:
        if obj.type.name != "Texture2D":
            continue
        try:
            data = obj.read()
            name = str(getattr(data, 'm_Name', '') or '')
            if not name.startswith("Big") or name.startswith("btn"):
                continue
            atlas_num = int(name[3:]) if name[3:].isdigit() else None
            if atlas_num is None:
                continue
            img = data.image.convert("RGBA")
            w = img.size[0]
            scale = w / BASE_W
            sx = int(ANCHOR_X * scale)
            sy = int(ANCHOR_Y * scale)
            sw = max(1, int(SPRITE_W * scale))
            sh = max(1, int(SPRITE_H * scale))
            if sx + sw > w or sy + sh > img.size[1]:
                print(f"  skip {name} {img.size}: sprite ({sx},{sy},{sw},{sh}) out of bounds")
                continue
            sprite = fit_to_box(src, sw, sh)
            clear = Image.new("RGBA", (sw, sh), (0,0,0,0))
            img.paste(clear, (sx, sy))
            img.paste(sprite, (sx, sy), sprite)
            data.image = img
            data.save()
            modified += 1
            print(f"  {name} {w}x{img.size[1]}: injected at ({sx},{sy}) {sw}x{sh}")
        except Exception as e:
            pass

    print(f"\nModified {modified} textures")
    if modified > 0:
        with open(CLIENT_ASSETS, 'wb') as f:
            f.write(env.file.save())
        print(f"Saved {CLIENT_ASSETS}")


if __name__ == "__main__":
    main()
