"""Bake the Level Select's Boo stamp (Font/LevelSelect/StrokeBoo.png) from the hotel's defaced Dolpic poster.

SMS 288 (Jaysonn: "instead of the shine drawing when picked it should draw the boo from one of the posters"): Hotel Delfino's
"Benvenuti! DOLPIC" tourist poster carries a black Boo tagged over it in dripping paint (the GMS HD texture pack's
tex1_128x128_44321e8e4edc2c74_5.dds, 512x512; the game's own is 128x128). This pulls the black paint off the photo as the
stamp's shape and gives every pixel the moment a brush would reach it, so PaintReveal.gdshader can paint it on like the
letters and the Shine:

    R = when this pixel is painted (0 = first stroke, 255 = last)      A = the finished shape

The route is a handful of brush paths read off the poster (normalised source coordinates, in the order a tagger lays them
down: the body ring, the arms, the face, the drips last); a pixel's time is its nearest path point's. The alpha is the
poster's paint itself, so the stamp IS the poster's Boo, only the timing is made up.

    python tools/make_boo_stroke.py <poster.dds or .png> Font/LevelSelect/StrokeBoo.png [preview.png]

Needs Pillow 13+ for the BC7 .dds (or hand it a PNG of the same poster). Sister of bake_stroke_order.py / make_stroke.py.
"""
import math, sys
from PIL import Image, ImageFilter, ImageDraw
try:
    import numpy as np
except ImportError:
    sys.path.append('/Users/urbes/.local/share/mise/installs/python/3.12.10/lib/python3.12/site-packages')
    import numpy as np

N = 512
SCALE = 0.80           # the Boo's size in the stamp canvas (the M fills ~0.9 of its canvas; the Shine ~0.4)
CENTRE = (0.47, 0.68)  # where its middle lands: over the photo panel (the frame is the left 0.82 of the 220 px poster, the photo its lower
                       # half), the name art above it left readable, the arms out to the frame's edges, the drips to its foot
PAINT_LUM = 0.30       # the paint is black: darker than this ...
PAINT_SAT = 0.22       # ... and grey (the photo's own shadows are blue / red)

def ellipse_path(cx, cy, rx, ry, a0, a1, n=40):
    """Points round an ellipse from angle a0 to a1 (degrees, y down: -90 is the top, 0 the right, 90 the bottom)."""
    return [(cx + rx * math.cos(math.radians(a0 + (a1 - a0) * i / (n - 1))), cy + ry * math.sin(math.radians(a0 + (a1 - a0) * i / (n - 1))))
            for i in range(n)]


# Brush paths in the poster's own coordinates (0..1, y down), in painting order. Each: (name, points, speed weight).
# A weight above 1 makes that stroke take longer than its length says (the drips run, they do not get brushed).
PATHS = [
    # the body: one ring along the paint's centreline (centre (0.475, 0.43), radii (0.275, 0.255)), open at the top right: put down on the
    # right side at -20 degrees, run clockwise down round the bottom, up the left and over the top, lifted at -37 degrees -- the two thin
    # scratches under the top arc are the brush coming off
    ('ring', ellipse_path(0.475, 0.43, 0.275, 0.255, -20, 323), 1.0),
    # the left arm: out along the top, back along the underside (it hangs off the ring's top left)
    ('left_arm_top', [(0.185, 0.272), (0.15, 0.275), (0.09, 0.29), (0.035, 0.31)], 1.0),
    ('left_arm_bottom', [(0.05, 0.335), (0.10, 0.365), (0.145, 0.40), (0.17, 0.425)], 1.0),
    # the right arm: out to the point, back along the underside
    ('right_arm_top', [(0.815, 0.36), (0.87, 0.39), (0.92, 0.425), (0.965, 0.455)], 1.0),
    ('right_arm_bottom', [(0.955, 0.465), (0.90, 0.49), (0.845, 0.505), (0.81, 0.505)], 1.0),
    # the face: the brow across, the two lower lids, the nose, the mouth line either side, the tongue
    ('brow', [(0.335, 0.275), (0.37, 0.30), (0.43, 0.315), (0.50, 0.32), (0.57, 0.315), (0.62, 0.305), (0.655, 0.29)], 1.0),
    ('left_lid', [(0.365, 0.355), (0.41, 0.375), (0.46, 0.395), (0.495, 0.41)], 1.0),
    ('right_lid', [(0.645, 0.345), (0.60, 0.37), (0.55, 0.39), (0.515, 0.41)], 1.0),
    ('nose', [(0.47, 0.42), (0.50, 0.455), (0.53, 0.42)], 1.0),
    ('mouth_left', [(0.285, 0.385), (0.33, 0.395), (0.39, 0.41), (0.45, 0.425)], 1.0),
    ('mouth_right', [(0.57, 0.44), (0.63, 0.45), (0.68, 0.46), (0.715, 0.465)], 1.0),
    ('tongue', [(0.365, 0.435), (0.375, 0.50), (0.40, 0.56), (0.45, 0.60), (0.51, 0.585), (0.56, 0.53), (0.59, 0.47), (0.60, 0.445)], 1.0),
    # the drips, last, top to bottom
    ('drip_left_a', [(0.03, 0.345), (0.03, 0.40), (0.03, 0.455)], 1.6),
    ('drip_left_b', [(0.07, 0.355), (0.07, 0.405)], 1.6),
    ('drip_mid', [(0.52, 0.715), (0.515, 0.78), (0.51, 0.86)], 1.6),
    ('drip_small', [(0.59, 0.71), (0.59, 0.745)], 1.6),
    ('drip_right', [(0.63, 0.725), (0.63, 0.80)], 1.6),
]
MIN_SHARE = 0.025      # no stroke shorter than this slice of the whole draw, so a flick still reads as its own beat


def spline(pts, step=0.004):
    """Catmull-Rom through the points, sampled every `step` of the canvas (two points = a straight line)."""
    if len(pts) == 2:
        (x0, y0), (x1, y1) = pts
        n = max(2, int(math.hypot(x1 - x0, y1 - y0) / step))
        return [(x0 + (x1 - x0) * i / (n - 1), y0 + (y1 - y0) * i / (n - 1)) for i in range(n)]
    p = [pts[0]] + list(pts) + [pts[-1]]
    out = []
    for i in range(len(p) - 3):
        p0, p1, p2, p3 = p[i:i + 4]
        n = max(2, int(math.hypot(p2[0] - p1[0], p2[1] - p1[1]) / step))
        for s in range(n):
            t = s / n
            t2, t3 = t * t, t * t * t
            out.append((
                0.5 * ((2 * p1[0]) + (-p0[0] + p2[0]) * t + (2 * p0[0] - 5 * p1[0] + 4 * p2[0] - p3[0]) * t2 + (-p0[0] + 3 * p1[0] - 3 * p2[0] + p3[0]) * t3),
                0.5 * ((2 * p1[1]) + (-p0[1] + p2[1]) * t + (2 * p0[1] - 5 * p1[1] + 4 * p2[1] - p3[1]) * t2 + (-p0[1] + 3 * p1[1] - 3 * p2[1] + p3[1]) * t3),
            ))
    out.append(pts[-1])
    return out


def path_length(samples):
    return sum(math.hypot(samples[i + 1][0] - samples[i][0], samples[i + 1][1] - samples[i][1]) for i in range(len(samples) - 1))


def to_canvas(x, y):
    """Poster coordinates -> stamp canvas pixels (the Boo scaled and centred)."""
    return ((CENTRE[0] + (x - 0.5) * SCALE) * N, (CENTRE[1] + (y - 0.5) * SCALE) * N)


def main():
    src, out = sys.argv[1], sys.argv[2]
    preview = sys.argv[3] if len(sys.argv) > 3 else None

    # 1. the paint off the poster: dark and grey pixels, with a soft ramp so the edge is not a staircase
    im = Image.open(src).convert('RGBA')
    a = np.asarray(im).astype(np.float32) / 255.0
    rgb = a[..., :3]
    lum = rgb @ np.array([0.299, 0.587, 0.114], dtype=np.float32)
    sat = rgb.max(axis=2) - rgb.min(axis=2)
    paint = np.clip((PAINT_LUM - lum) / 0.12, 0, 1) * np.clip((PAINT_SAT - sat) / 0.10, 0, 1)
    mask = Image.fromarray((paint * 255).astype(np.uint8), 'L')

    # 2. into the stamp canvas, scaled and centred
    side = int(round(SCALE * N))
    mask = mask.resize((side, side), Image.LANCZOS)   # the poster is square; a non-square one would need its aspect kept here
    alpha = Image.new('L', (N, N), 0)
    ox, oy = int(round(CENTRE[0] * N - side / 2)), int(round(CENTRE[1] * N - side / 2))
    alpha.paste(mask, (ox, oy))
    al = np.asarray(alpha).astype(np.float32) / 255.0

    # 3. the brush route: samples with their moment, strokes one after another, each as long as its length (and weight) says
    strokes = [(name, [to_canvas(x, y) for x, y in spline(pts)], w) for name, pts, w in PATHS]
    lengths = [max(path_length(s) * w, 1.0) for _, s, w in strokes]
    total = sum(lengths)
    shares = [max(l / total, MIN_SHARE) for l in lengths]
    shares = [s / sum(shares) for s in shares]
    sx, sy, st = [], [], []
    t0 = 0.0
    for (name, s, _), share in zip(strokes, shares):
        n = len(s)
        for i, (x, y) in enumerate(s):
            sx.append(x); sy.append(y); st.append(t0 + share * (i / max(n - 1, 1)))
        t0 += share
    sx, sy, st = np.array(sx, np.float32), np.array(sy, np.float32), np.array(st, np.float32)

    # 4. every painted pixel takes its nearest path point's moment
    ys, xs = np.nonzero(al > 0.01)
    order = np.ones((N, N), np.float32)
    CH = 4096
    for c in range(0, len(xs), CH):
        px, py = xs[c:c + CH].astype(np.float32), ys[c:c + CH].astype(np.float32)
        d2 = (px[:, None] - sx[None, :]) ** 2 + (py[:, None] - sy[None, :]) ** 2
        order[py.astype(int), px.astype(int)] = st[np.argmin(d2, axis=1)]

    # 5. a light blur so neighbouring strokes meet in a ramp, masked to the shape so no time leaks into the clear
    om = Image.fromarray((np.clip(order, 0, 1) * 255).astype(np.uint8), 'L')
    blur = om.filter(ImageFilter.GaussianBlur(1.6))
    hard = alpha.point(lambda p: 255 if p > 24 else 0)
    om = Image.composite(blur, om, hard)
    Image.merge('RGBA', (om, om, om, alpha)).save(out)
    cov = float((al > 0.5).mean())
    print(f"  {out}  {N}x{N}  {len(PATHS)} strokes  coverage {cov:.3f}")

    # 6. a preview strip: the stamp at six moments, as the shader shows it (soft leading edge 0.06), black on paper
    if preview:
        o = np.asarray(om).astype(np.float32) / 255.0
        frames = []
        for prog in (0.15, 0.3, 0.45, 0.6, 0.8, 1.0):
            soft = 0.06
            p = prog * (1 + soft)
            edge = np.clip((o - (p - soft)) / soft, 0, 1)
            reveal = 1 - (edge * edge * (3 - 2 * edge))
            cover = np.clip(al * reveal, 0, 1)
            paper = np.full((N, N, 3), (235, 228, 210), np.float32)
            img = paper * (1 - cover[..., None])
            fr = Image.fromarray(img.astype(np.uint8), 'RGB')
            ImageDraw.Draw(fr).text((8, 8), f"progress {prog:.2f}", fill=(120, 40, 40))
            frames.append(fr)
        strip = Image.new('RGB', (N * len(frames) + 10 * (len(frames) + 1), N + 20), (24, 24, 28))
        for i, fr in enumerate(frames):
            strip.paste(fr, (10 + i * (N + 10), 10))
        strip.save(preview)
        print(f"  {preview}")


if __name__ == '__main__':
    main()
