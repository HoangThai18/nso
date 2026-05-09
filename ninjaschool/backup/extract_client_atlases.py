#!/usr/bin/env python3
"""Extract Big3 textures from client's resources.assets to investigate layout."""
import sys, os
sys.stdout.reconfigure(encoding='utf-8')
import UnityPy

CLIENT = r"d:\game\teamobi\nso\Nso219Pc\Ninja School 2.1.9_Data\resources.assets"
OUT = r"d:\game\teamobi\nso\ninjaschool\backup\client_atlases"
os.makedirs(OUT, exist_ok=True)

env = UnityPy.load(CLIENT)
counter = {}
for obj in env.objects:
    if obj.type.name != 'Texture2D':
        continue
    try:
        data = obj.read()
        name = str(getattr(data, 'm_Name', '') or '')
        if 'Big' in name and not name.startswith('btn'):
            img = data.image
            counter[name] = counter.get(name, 0) + 1
            idx = counter[name]
            outpath = os.path.join(OUT, f"{name}_{idx}_{img.size[0]}x{img.size[1]}.png")
            img.save(outpath)
            print(f"saved {name} #{idx}: {img.size} → {outpath}")
    except Exception as e:
        pass
