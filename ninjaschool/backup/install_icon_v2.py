#!/usr/bin/env python3
"""
v2: detect the largest contiguous "dense" cluster (the wood frame area),
discard isolated sparks/embers outside it.
"""
import sys
import os
from PIL import Image

SIZES = {1: 16, 2: 32, 3: 48, 4: 64}
DATA = r"d:\game\teamobi\nso\ninjaschool\Data\Img\Small"


def to_rgba_no_bg(im: Image.Image) -> Image.Image:
    """Mark gray-ish low-saturation pixels as transparent."""
    im = im.convert("RGBA")
    px = im.load()
    w, h = im.size
    edge = []
    for x in range(0, w, max(1, w // 30)):
        edge.append(px[x, 0]); edge.append(px[x, h - 1])
    for y in range(0, h, max(1, h // 30)):
        edge.append(px[0, y]); edge.append(px[w - 1, y])
    edge.sort(key=lambda p: p[0] + p[1] + p[2])
    bg_mid = edge[len(edge) // 2]
    bg_lum = (bg_mid[0] + bg_mid[1] + bg_mid[2]) / 3
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            mx = max(r, g, b); mn = min(r, g, b)
            sat = 0 if mx == 0 else (mx - mn) / mx
            lum = (r + g + b) / 3
            if sat < 0.25 and abs(lum - bg_lum) < 60:
                px[x, y] = (r, g, b, 0)
    return im


def largest_cluster_bbox(im: Image.Image) -> tuple:
    """BFS over opaque pixels (downsampled). Return bbox of largest connected
    cluster — typically the wooden frame + content, ignoring detached sparks."""
    DOWN = 8  # downsample for speed
    w, h = im.size
    sw, sh = w // DOWN, h // DOWN
    px = im.load()
    grid = [[False] * sh for _ in range(sw)]
    for y in range(sh):
        for x in range(sw):
            cnt = 0
            for dy in range(DOWN):
                for dx in range(DOWN):
                    if px[x * DOWN + dx, y * DOWN + dy][3] > 32:
                        cnt += 1
                        if cnt >= DOWN * DOWN // 4:
                            break
                if cnt >= DOWN * DOWN // 4:
                    break
            grid[x][y] = cnt >= DOWN * DOWN // 4   # cell opaque if >=25% pixels are opaque
    visited = [[False] * sh for _ in range(sw)]
    best_bbox = None
    best_size = 0
    for sy in range(sh):
        for sx in range(sw):
            if grid[sx][sy] and not visited[sx][sy]:
                # BFS
                stack = [(sx, sy)]
                cells = []
                while stack:
                    x, y = stack.pop()
                    if x < 0 or y < 0 or x >= sw or y >= sh: continue
                    if visited[x][y] or not grid[x][y]: continue
                    visited[x][y] = True
                    cells.append((x, y))
                    stack.extend([(x-1,y),(x+1,y),(x,y-1),(x,y+1)])
                if len(cells) > best_size:
                    best_size = len(cells)
                    xs = [c[0] for c in cells]; ys = [c[1] for c in cells]
                    best_bbox = (min(xs)*DOWN, min(ys)*DOWN, (max(xs)+1)*DOWN, (max(ys)+1)*DOWN)
    return best_bbox or (0, 0, w, h)


def main():
    if len(sys.argv) != 3:
        print("usage: install_icon_v2.py <src> <icon_id>", file=sys.stderr); sys.exit(2)
    src, icon_id = sys.argv[1], int(sys.argv[2])
    im = Image.open(src)
    print(f"src: {im.size}")
    im = to_rgba_no_bg(im)
    bbox = largest_cluster_bbox(im)
    print(f"largest-cluster bbox: {bbox}")
    pad = max(2, min(im.size) // 80)
    bbox = (max(0, bbox[0]-pad), max(0, bbox[1]-pad),
            min(im.size[0], bbox[2]+pad), min(im.size[1], bbox[3]+pad))
    im = im.crop(bbox)
    print(f"cropped: {im.size}")
    # Square pad
    w, h = im.size
    side = max(w, h)
    sq = Image.new("RGBA", (side, side), (0, 0, 0, 0))
    sq.paste(im, ((side - w) // 2, (side - h) // 2))
    for size_idx, dim in SIZES.items():
        out = sq.resize((dim, dim), Image.LANCZOS)
        dst = os.path.join(DATA, str(size_idx), f"Small{icon_id}.png")
        out.save(dst, "PNG")
        print(f"  wrote {dst} {dim}x{dim}")


if __name__ == "__main__":
    main()
