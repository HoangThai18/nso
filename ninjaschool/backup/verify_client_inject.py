#!/usr/bin/env python3
"""Extract the injected oni from client's modified resources.assets to verify match."""
import sys, os
sys.stdout.reconfigure(encoding='utf-8')
import UnityPy

CLIENT = r"d:\game\teamobi\nso\Nso219Pc\Ninja School 2.1.9_Data\resources.assets"
OUT = r"d:\game\teamobi\nso\ninjaschool\backup\client_verify"
os.makedirs(OUT, exist_ok=True)

env = UnityPy.load(CLIENT)
counter = {}
for obj in env.objects:
    if obj.type.name != "Texture2D":
        continue
    try:
        data = obj.read()
        name = str(getattr(data, 'm_Name', '') or '')
        if not name.startswith("Big") or name.startswith("btn"):
            continue
        img = data.image.convert("RGBA")
        w = img.size[0]
        if w != 1020:
            continue
        # Crop area at (584, 0, 96, 88)
        crop = img.crop((584, 0, 584+96, 88))
        counter[name] = counter.get(name, 0) + 1
        outpath = os.path.join(OUT, f"{name}_extracted_{counter[name]}.png")
        crop.save(outpath)
        print(f"  extracted from {name} #{counter[name]}: saved {outpath}")
    except Exception as e:
        pass
