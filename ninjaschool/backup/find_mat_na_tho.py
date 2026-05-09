#!/usr/bin/env python3
"""Find mặt nạ thợ in client bundled atlases.

nj_image 1314 = mặt nạ thợ at (297, 174, 21, 19, atlas=3).
Check each Big{N}_4_1020x1020 atlas at these coords to find the actual sprite location.
"""
import sys, os
sys.stdout.reconfigure(encoding='utf-8')
from PIL import Image

ATLASES = r"d:\game\teamobi\nso\ninjaschool\backup\client_atlases"
COORDS = (297, 174, 21, 19)
OUT = r"d:\game\teamobi\nso\ninjaschool\backup\mat_na_search"
os.makedirs(OUT, exist_ok=True)

for fname in sorted(os.listdir(ATLASES)):
    if '_1020x1020' not in fname:
        continue
    path = os.path.join(ATLASES, fname)
    im = Image.open(path).convert("RGBA")
    x, y, w, h = COORDS
    # Try direct coords (size-4)
    crop = im.crop((x, y, x+w, y+h))
    crop = crop.resize((w*4, h*4), Image.NEAREST)  # zoom in for visibility
    crop.save(os.path.join(OUT, f"direct_{fname}"))

    # Also try server-equivalent: server atlas 3 is 688 wide, client 1020 wide. Ratio 1020/688=1.483
    # If coords stored at server scale, client reads at coords*ratio
    # Or maybe (x*1020/688, y*1020/688)
    sx, sy = int(x * 1020/688), int(y * 1020/688)
    if sx + w*2 < 1020 and sy + h*2 < 1020:
        crop2 = im.crop((sx, sy, sx+w*2, sy+h*2))
        crop2 = crop2.resize((w*4, h*4), Image.NEAREST)
        crop2.save(os.path.join(OUT, f"scaled_{fname}"))
    print(f"{fname}: direct=({x},{y}), scaled=({sx},{sy})")

print(f"\nResults in {OUT} - look for mặt nạ thợ (small green/yellow mask)")
