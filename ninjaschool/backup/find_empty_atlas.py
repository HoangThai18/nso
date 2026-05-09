#!/usr/bin/env python3
"""Find atlas regions that are empty AND not used by any nj_image sprite."""
import sys, subprocess, json, re
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

ATLAS_NUM = 4
ATLAS = rf"d:\game\teamobi\nso\ninjaschool\Data\Img\Object\4\{ATLAS_NUM}.png.bak"
TARGET_W = 24 * 4   # 96 px in size-4
TARGET_H = 22 * 4   # 88 px in size-4

# Load all nj_image entries that use atlas ATLAS_NUM
mysql = r"D:\MAMP\bin\mysql\bin\mysql.exe"
out = subprocess.check_output([mysql, "-uroot", "-proot", "nsozace",
    "-e", "SELECT smallImage FROM nj_image WHERE JSON_EXTRACT(smallImage, '$.id') = " + str(ATLAS_NUM)],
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
# Boxes are in size-4 units. Multiply by 4? No - they're already in size-4 units? Let me check.

im = Image.open(ATLAS).convert("RGBA")
w, h = im.size
print(f"atlas: {w}x{h}")

# Boxes are stored in size-1 units. Multiply by 4 for size-4 atlas:
def to_size4(x, y, bw, bh):
    return (x*4, y*4, bw*4, bh*4)

# Check our test box 'id':3191 we created with x=560, w=24 → if size-1 then 560*4=2240 (out of bounds 560 wide)
# So coords ARE in size-4 units already (no scaling).
# Let me verify with id 155: x=28, w=13. If size-4: would be at 28..41 in 560-wide atlas, sprite is 13 px wide.
# If size-1: 28*4=112, sprite 13*4=52 px wide → within 560.
# Hmm. Check actual pixels at x=28, y=0 vs x=112, y=0 to determine.

px = im.load()
def has_content(x, y, bw, bh):
    cnt = 0
    for dy in range(bh):
        for dx in range(bw):
            if 0 <= y+dy < h and 0 <= x+dx < w and px[x+dx, y+dy][3] > 32:
                cnt += 1
    return cnt

# Test sprite 155: {"w":13,"x":28,"h":14,"y":0,"id":4}
c1 = has_content(28, 0, 13, 14)         # if size-4 native
c2 = has_content(28*4, 0, 13*4, 14*4)   # if size-1 multiplied to size-4
print(f"sprite 155 test: as-native_opaque={c1}, scaled_opaque={c2}")
# Pick the version with more opaque pixels

if c2 > c1 * 2:
    print("=> coords are SIZE-1 units, multiply by 4 for atlas")
    boxes_s4 = [to_size4(*b) for b in boxes]
else:
    print("=> coords are SIZE-4 units, use directly")
    boxes_s4 = boxes

# Build occupancy map
occupied = [[False]*w for _ in range(h)]
for (x, y, bw, bh) in boxes_s4:
    for dy in range(bh):
        for dx in range(bw):
            if 0 <= y+dy < h and 0 <= x+dx < w:
                occupied[y+dy][x+dx] = True

# Search for empty (no sprite occupancy) AND transparent rectangle
found = []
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
            if len(found) >= 10:
                break
    if len(found) >= 10: break

print(f"\nFully-empty unused {TARGET_W}x{TARGET_H} regions:")
for x, y in found:
    print(f"  size-4 coord: x={x}, y={y}  (nj_image x={x//4}, y={y//4})")

if not found:
    # Find empty pixel regions but maybe overlap unused sprite slots
    print("\nNo such region. Try just transparent pixels (may overlap orphan sprites):")
    for y in range(0, h - TARGET_H + 1, 4):
        for x in range(0, w - TARGET_W + 1, 4):
            ok = True
            for dy in range(TARGET_H):
                for dx in range(TARGET_W):
                    if px[x+dx, y+dy][3] > 16:
                        ok = False; break
                if not ok: break
            if ok:
                found.append((x, y))
                if len(found) >= 5: break
        if len(found) >= 5: break
    for x, y in found:
        print(f"  size-4 coord: x={x}, y={y}  (nj_image x={x//4}, y={y//4})")
