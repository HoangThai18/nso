#!/usr/bin/env python3
"""
Generate 3 end-game gear tiers (lv 150, 180, 200) by hue-shifting existing
top-tier icons (Cửu Thiên Đế / Thái Dương) into 3 new color themes.

Source: Data/Img/Small/{1,2,3,4}/<src_icon>.png
Target: Data/Img/Small/{1,2,3,4}/<new_icon>.png

Tier color themes:
  - Tier 1 (lv 150) "Hồn Đế":      red (deg 0)
  - Tier 2 (lv 180) "Thiên Vương": purple (deg 280)
  - Tier 3 (lv 200) "Cửu Vũ Thần": cyan-gold (deg 180 with extra saturation)
"""
from PIL import Image
import colorsys
import os
import sys

DATA_DIR = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Small"

# slot_idx -> (slot_name_for_log, source_icon_id)
# Index 0..19 across all three tiers; new_icon = 3601 + slot_idx + tier*20
SLOTS = [
    # tier-internal index, slot_name, src_icon_id
    (0,  "Mũ Tuyến (m)",      2564),
    (1,  "Mũ Trâm (f)",       2560),
    (2,  "Vũ khí Kiếm",       2540),
    (3,  "Vũ khí Tiêu",       2541),
    (4,  "Vũ khí Dao",        2539),
    (5,  "Vũ khí Cung",       2538),
    (6,  "Vũ khí Đao",        2536),
    (7,  "Vũ khí Quạt",       2537),
    (8,  "Áo (m)",            2528),
    (9,  "Áo (f)",            2532),
    (10, "Quần",              2562),
    (11, "Găng (m)",          2531),
    (12, "Găng (f)",          2533),
    (13, "Giày",              2563),
    (14, "Hạ giáp (m)",       2530),
    (15, "Hạ giáp (f)",       2534),
    (16, "Trang sức",         2565),
    (17, "Ngoa (m)",          2529),
    (18, "Ngoa (f)",          2535),
    (19, "Phù",               2561),
]

# (tier_idx, hue_shift_deg, sat_mul, val_mul, label)
TIERS = [
    (0, 0,   1.35, 1.05, "Hồn Đế lv150"),       # red boost
    (1, 280, 1.30, 1.00, "Thiên Vương lv180"),  # purple
    (2, 200, 1.40, 1.10, "Cửu Vũ Thần lv200"),  # cyan-gold
]


def hue_shift(im: Image.Image, hue_deg: float, sat_mul: float, val_mul: float) -> Image.Image:
    """Rotate hue, scale sat/val. Preserve alpha. Skip near-greyscale pixels lightly."""
    im = im.convert("RGBA")
    px = im.load()
    w, h = im.size
    shift = (hue_deg % 360) / 360.0
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            r1, g1, b1 = r / 255.0, g / 255.0, b / 255.0
            hh, ss, vv = colorsys.rgb_to_hsv(r1, g1, b1)
            hh = (hh + shift) % 1.0
            ss = min(1.0, ss * sat_mul)
            vv = min(1.0, vv * val_mul)
            r2, g2, b2 = colorsys.hsv_to_rgb(hh, ss, vv)
            px[x, y] = (int(r2 * 255), int(g2 * 255), int(b2 * 255), a)
    return im


def main():
    if not os.path.isdir(DATA_DIR):
        print(f"ERR: Data dir not found: {DATA_DIR}", file=sys.stderr)
        sys.exit(1)
    sizes = ["1", "2", "3", "4"]
    n_done, n_skip = 0, 0
    for tier_idx, hue, sat_m, val_m, label in TIERS:
        print(f"\n=== Tier {tier_idx + 1}: {label} (hue={hue}°) ===")
        for slot_idx, slot_name, src_icon in SLOTS:
            new_icon = 3601 + slot_idx + tier_idx * 20
            for size in sizes:
                src = os.path.join(DATA_DIR, size, f"Small{src_icon}.png")
                dst = os.path.join(DATA_DIR, size, f"Small{new_icon}.png")
                if not os.path.exists(src):
                    print(f"  SKIP {slot_name}: no src {src}")
                    n_skip += 1
                    continue
                if os.path.exists(dst):
                    n_skip += 1
                    continue
                try:
                    im = Image.open(src)
                    out = hue_shift(im, hue, sat_m, val_m)
                    out.save(dst, "PNG")
                    n_done += 1
                except Exception as e:
                    print(f"  ERR {src} -> {dst}: {e}")
        # progress per tier
        print(f"  generated {n_done} pngs so far")
    print(f"\nDONE: {n_done} new files, {n_skip} skipped")


if __name__ == "__main__":
    main()
