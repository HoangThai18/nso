#!/usr/bin/env python3
"""Extract front-view sprite (frame 0) of each existing mặt nạ part from server's atlas backups."""
import sys, os, subprocess, json
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

DATA = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Object"
OUT = r"d:\game\teamobi\nso\ninjaschool\backup\mask_options"
os.makedirs(OUT, exist_ok=True)
mysql = r"D:\MAMP\bin\mysql\bin\mysql.exe"

# Get items of type 11 with their parts and names
out = subprocess.check_output([mysql, "-uroot", "-proot", "nsozace",
    "--default-character-set=utf8mb4",
    "-e", "SELECT id, name, part FROM item WHERE type=11 ORDER BY id"],
    text=True, encoding='utf-8')

items = []
for line in out.splitlines()[1:]:
    parts = line.strip().split('\t')
    if len(parts) >= 3:
        try:
            items.append({"id": int(parts[0]), "name": parts[1], "part": int(parts[2])})
        except: pass

# Get nj_part data (frame 0 image id, dx, dy)
parts_seen = {}
for item in items:
    pid = item["part"]
    if pid in parts_seen:
        continue
    out2 = subprocess.check_output([mysql, "-uroot", "-proot", "nsozace",
        "-e", f"SELECT part FROM nj_part WHERE id={pid}"], text=True, encoding='utf-8')
    lines = out2.splitlines()
    if len(lines) >= 2:
        try:
            arr = json.loads(lines[1].strip())
            if arr:
                parts_seen[pid] = arr[0].get("id", 0)
        except: pass

# Get nj_image coords for each frame-0 image id
img_coords = {}
for img_id in set(parts_seen.values()):
    out3 = subprocess.check_output([mysql, "-uroot", "-proot", "nsozace",
        "-e", f"SELECT smallImage FROM nj_image WHERE id={img_id}"], text=True, encoding='utf-8')
    lines = out3.splitlines()
    if len(lines) >= 2:
        try:
            img_coords[img_id] = json.loads(lines[1].strip())
        except: pass

# Extract sprite from atlas (size 4, biggest detail)
atlas_path = os.path.join(DATA, "4")
extracted = []
for item in items:
    pid = item["part"]
    img_id = parts_seen.get(pid)
    if img_id is None:
        continue
    coords = img_coords.get(img_id)
    if coords is None:
        continue
    atlas_num = coords.get("id", 0)
    af = os.path.join(atlas_path, f"{atlas_num}.png.bak")
    if not os.path.exists(af):
        af = os.path.join(atlas_path, f"{atlas_num}.png")
    if not os.path.exists(af):
        continue
    im = Image.open(af).convert("RGBA")
    x, y, w, h = coords["x"], coords["y"], coords["w"], coords["h"]
    if x + w > im.size[0] or y + h > im.size[1]:
        continue
    crop = im.crop((x, y, x+w, y+h))
    if crop.size[0] > 0 and crop.size[1] > 0:
        # Scale up 4x for visibility
        crop = crop.resize((w*4, h*4), Image.NEAREST)
        safe_name = item["name"][:30].replace('?', '_').replace(' ', '_')
        outpath = os.path.join(OUT, f"id{item['id']}_part{pid}_atlas{atlas_num}_{safe_name}.png")
        crop.save(outpath)
        extracted.append(item)

print(f"\nExtracted {len(extracted)} mask sprites to {OUT}")
for it in extracted:
    print(f"  item {it['id']}: {it['name']} (part {it['part']})")
