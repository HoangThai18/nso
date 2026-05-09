#!/usr/bin/env python3
"""Find empty regions in atlas 3 (masks atlas), excluding all referenced sprite boxes."""
import sys, subprocess, json
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

ATLAS_NUM = 3
ATLAS = rf"d:\game\teamobi\nso\ninjaschool\Data\Img\Object\4\{ATLAS_NUM}.png.bak"
TARGET_W = 24 * 4   # 96
TARGET_H = 22 * 4   # 88

mysql = r"D:\MAMP\bin\mysql\bin\mysql.exe"
out = subprocess.check_output([mysql, "-uroot", "-proot", "nsozace",
    "-e", f"SELECT smallImage FROM nj_image WHERE JSON_EXTRACT(smallImage, '$.id') = {ATLAS_NUM}"],
    text=True, encoding='utf-8')
boxes = []
for line in out.splitlines()[1:]:
    line = line.strip()
    if not line or not line.startswith('{'):
        continue
    try:
        d = json.loads(line)
        boxes.append((d['x'], d['y'], d['w'], d['h']))
    except Exception:
        pass
print(f"loaded {len(boxes)} sprite boxes for atlas {ATLAS_NUM}")

im = Image.open(ATLAS).convert("RGBA")
w, h = im.size
print(f"atlas: {w}x{h}")

px = im.load()
# Build occupancy map
occupied = [[False]*w for _ in range(h)]
for (x, y, bw, bh) in boxes:
    for dy in range(bh):
        for dx in range(bw):
            if 0 <= y+dy < h and 0 <= x+dx < w:
                occupied[y+dy][x+dx] = True

found = []
# Search aligned to multiples of 4
for y in range(0, h - TARGET_H + 1, 4):
    for x in range(0, w - TARGET_W + 1, 4):
        ok = True
        for dy in range(TARGET_H):
            for dx in range(TARGET_W):
                if occupied[y+dy][x+dx] or px[x+dx, y+dy][3] > 16:
                    ok = False; break
            if not ok: break
        if ok:
            found.append((x, y))
            if len(found) >= 5: break
    if len(found) >= 5: break

print(f"\nFully-empty unused {TARGET_W}x{TARGET_H} regions in atlas {ATLAS_NUM}:")
for x, y in found:
    print(f"  x={x}, y={y}")
