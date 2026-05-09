#!/usr/bin/env python3
"""Verify helmet was actually injected at (584, 0) in atlas 3 size 4."""
import sys
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

ATLAS = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object\4\3.png"
im = Image.open(ATLAS).convert("RGBA")
print(f"atlas 3 size 4: {im.size}")

# Crop the helmet region
crop = im.crop((584, 0, 584+96, 88))
print(f"crop at (584, 0, 96, 88): mode={crop.mode}")
crop.save(r"d:\game\teamobi\nso\ninjaschool\backup\extracted_helmet.png")
print(f"saved extracted_helmet.png")

# Also check atlas 3 size 1
ATLAS1 = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object\1\3.png"
im1 = Image.open(ATLAS1).convert("RGBA")
print(f"atlas 3 size 1: {im1.size}")
crop1 = im1.crop((146, 0, 146+24, 22))
crop1.save(r"d:\game\teamobi\nso\ninjaschool\backup\extracted_helmet_size1.png")

# Show pixel at (584, 5) in size-4 - should be NOT transparent
px = im.load()
print(f"size4 pixel at (584, 5): {px[584, 5]}")
print(f"size4 pixel at (610, 30): {px[610, 30]}")
print(f"size4 pixel at (640, 60): {px[640, 60]}")
