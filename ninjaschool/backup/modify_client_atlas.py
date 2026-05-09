#!/usr/bin/env python3
"""Modify Big3.png inside Unity resources.assets to inject oni helmet sprite.

We'll inject helmet at (584, 0, 96, 88) in size-4 atlas. Update nj_image 3191
back to (584, 0, 24, 22) so item references this location.
"""
import sys, os, shutil
sys.stdout.reconfigure(encoding='utf-8')
import UnityPy
from PIL import Image

CLIENT_DATA = r"d:\game\teamobi\nso\Nso219Pc\Ninja School 2.1.9_Data"
SOURCE_IMG = r"d:\game\teamobi\nso\AvGtx.jpg"

# Helmet target: size-4 atlas at (584, 0) with size 24x22 in size-4 units
ANCHOR_X4 = 584
ANCHOR_Y4 = 0
SPRITE_W4 = 96  # size-4 pixels
SPRITE_H4 = 88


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
    # Prepare oni helmet sprite
    src = Image.open(SOURCE_IMG)
    src = remove_bg(src)
    src = tight_crop(src)
    print(f"oni source after bg+crop: {src.size}")

    # Process each Unity asset file
    targets = ['resources.assets', 'sharedassets0.assets', 'globalgamemanagers.assets', 'level0']
    found_atlas = False

    for fname in targets:
        path = os.path.join(CLIENT_DATA, fname)
        if not os.path.exists(path):
            print(f"  skip (not found): {fname}")
            continue
        print(f"\nProcessing {fname}...")
        env = UnityPy.load(path)
        modified = False
        for obj in env.objects:
            if obj.type.name not in ('Texture2D', 'Sprite'):
                continue
            try:
                data = obj.read()
                name = data.m_Name if hasattr(data, 'm_Name') else getattr(data, 'name', '')
                if not name or 'Big' not in str(name):
                    continue
                print(f"  found texture: {name} type={obj.type.name}")
                if str(name) == 'Big3':
                    print(f"    Big3 found! Injecting oni at ({ANCHOR_X4},{ANCHOR_Y4}) size {SPRITE_W4}x{SPRITE_H4}")
                    img = data.image
                    print(f"    original size: {img.size}")
                    sprite = fit_to_box(src, SPRITE_W4, SPRITE_H4)
                    img = img.convert("RGBA")
                    # Clear target area
                    clear = Image.new("RGBA", (SPRITE_W4, SPRITE_H4), (0,0,0,0))
                    img.paste(clear, (ANCHOR_X4, ANCHOR_Y4))
                    img.paste(sprite, (ANCHOR_X4, ANCHOR_Y4), sprite)
                    data.image = img
                    data.save()
                    found_atlas = True
                    modified = True
                    print(f"    INJECTED!")
            except Exception as e:
                pass  # not all objects are readable
        if modified:
            # Save back
            with open(path, 'wb') as f:
                f.write(env.file.save())
            print(f"  saved {fname}")

    if not found_atlas:
        print("\nERROR: Big3 atlas not found in any asset file.")
        sys.exit(1)


if __name__ == "__main__":
    main()
