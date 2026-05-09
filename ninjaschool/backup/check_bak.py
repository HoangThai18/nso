#!/usr/bin/env python3
import sys
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

ATLAS = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object\4\3.png.bak"
im = Image.open(ATLAS).convert("RGBA")
print(f"atlas 3 backup size: {im.size}")

# Crop the (584, 0, 96, 88) region to see what was there originally
crop = im.crop((584, 0, 584+96, 88))
crop.save(r"d:\game\teamobi\nso\ninjaschool\backup\original_at_584_0.png")
print("saved original_at_584_0.png")

# Pixel sample
px = im.load()
for y in [0, 20, 44, 60, 87]:
    for x in [584, 600, 632, 660, 679]:
        if x < im.size[0] and y < im.size[1]:
            p = px[x, y]
            if p[3] > 0:
                print(f"  ({x:3d},{y:2d}): rgb={p[:3]}, a={p[3]}")
