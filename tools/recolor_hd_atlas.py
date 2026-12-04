"""Carry Mario's alternate colours (SMS 258, Jaysonn's four 256 x 256 recolours of the old body atlas) onto the GMS HD 1024 atlas (SMS 286).

SMS 289. The four colours were painted on the OLD 256 atlas, so after 286 a picked colour dropped Mario back to the blurry body while his gloves
and eyes stayed HD. The pack has no colour variants, so each HD recolour is MADE here: for every cell of the old atlas the change Jaysonn made
(old -> his recolour) is read as a hue turn, a saturation move and a brightness ratio, and the same change is applied to the HD pixels under
that cell -- his colours, the pack's detail. Edges of the HD art do not sit exactly on the 256 grid, so each HD pixel takes the transform of
whichever nearby cell (a 3 x 3 window) the pixel's own colour matches best: a red pixel at the cap's edge gets the red cell's change, not the
blue cell's next to it.

    python tools/recolor_hd_atlas.py OLD_256.png HD_1024.png RECOLOR_256.png OUT_1024.png [PREVIEW.png]

Needs numpy and Pillow (the venv_art python). Low-saturation cells (white, grey, black) have no hue: their hue turn is 0 and the saturation
move is additive, so a white glove stays white and a yellow button going grey goes grey.
"""
import sys
import numpy as np
from PIL import Image

LOW_SAT = 0.16        # below this a colour has no usable hue
WIN = 1               # cells either side in the colour-matched window (1 = 3 x 3)


def rgb_to_hsv(rgb):
    """rgb float 0..1 (..., 3) -> h in degrees 0..360, s, v"""
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    mx = rgb.max(axis=-1); mn = rgb.min(axis=-1); d = mx - mn
    h = np.zeros_like(mx)
    m = d > 1e-6
    rc = np.where(m & (mx == r), ((g - b) / np.where(d == 0, 1, d)) % 6, 0)
    gc = np.where(m & (mx == g) & (mx != r), (b - r) / np.where(d == 0, 1, d) + 2, 0)
    bc = np.where(m & (mx == b) & (mx != r) & (mx != g), (r - g) / np.where(d == 0, 1, d) + 4, 0)
    h = (rc + gc + bc) * 60.0
    s = np.where(mx > 1e-6, d / np.where(mx == 0, 1, mx), 0)
    return h % 360.0, s, mx


def hsv_to_rgb(h, s, v):
    h = (h % 360.0) / 60.0
    i = np.floor(h).astype(int) % 6
    f = h - np.floor(h)
    p = v * (1 - s); q = v * (1 - s * f); t = v * (1 - s * (1 - f))
    r = np.choose(i, [v, q, p, p, t, v]); g = np.choose(i, [t, v, v, q, p, p]); b = np.choose(i, [p, p, t, v, v, q])
    return np.stack([r, g, b], axis=-1)


def main():
    old_p, hd_p, rec_p, out_p = sys.argv[1:5]
    prev_p = sys.argv[5] if len(sys.argv) > 5 else None
    old = np.asarray(Image.open(old_p).convert('RGB')).astype(np.float32) / 255.0
    rec = np.asarray(Image.open(rec_p).convert('RGB')).astype(np.float32) / 255.0
    hd_img = Image.open(hd_p).convert('RGBA')
    hd = np.asarray(hd_img).astype(np.float32) / 255.0
    N, M = old.shape[0], hd.shape[0]
    assert old.shape == rec.shape, "the old atlas and the recolour must match"
    assert M % N == 0, "the HD atlas must be a whole multiple of the old"
    K = M // N

    # the change per old cell, in HSV
    ho, so, vo = rgb_to_hsv(old); hr, sr, vr = rgb_to_hsv(rec)
    dh = ((hr - ho + 180.0) % 360.0) - 180.0
    coloured = (so >= LOW_SAT) & (sr >= LOW_SAT)
    dh = np.where(coloured, dh, 0.0)
    # saturation: a ratio for coloured cells, an additive move where the old cell has no colour to scale
    s_ratio = np.where(so >= LOW_SAT, np.clip(sr / np.maximum(so, 1e-3), 0.0, 4.0), 1.0)
    s_add = np.where(so >= LOW_SAT, 0.0, sr - so)
    v_ratio = np.clip(vr / np.maximum(vo, 0.02), 0.15, 4.0)

    # each HD pixel's cell, and the best colour match among the 3 x 3 cells round it (the HD edges are not on the 256 grid)
    ys, xs = np.mgrid[0:M, 0:M]
    cy, cx = ys // K, xs // K
    hd_rgb = hd[..., :3]
    best_d = np.full((M, M), np.inf, np.float32)
    best_cy = cy.copy(); best_cx = cx.copy()
    for oy in range(-WIN, WIN + 1):
        for ox in range(-WIN, WIN + 1):
            ny = np.clip(cy + oy, 0, N - 1); nx = np.clip(cx + ox, 0, N - 1)
            d = ((hd_rgb - old[ny, nx]) ** 2).sum(axis=-1) + (0.0 if (oy == 0 and ox == 0) else 0.004)   # the own cell wins ties
            take = d < best_d
            best_d = np.where(take, d, best_d); best_cy = np.where(take, ny, best_cy); best_cx = np.where(take, nx, best_cx)

    h, s, v = rgb_to_hsv(hd_rgb)
    h2 = h + dh[best_cy, best_cx]
    s2 = np.clip(s * s_ratio[best_cy, best_cx] + s_add[best_cy, best_cx], 0.0, 1.0)
    v2 = np.clip(v * v_ratio[best_cy, best_cx], 0.0, 1.0)
    out = hsv_to_rgb(h2, s2, v2)
    out = np.concatenate([out, hd[..., 3:4]], axis=-1)
    Image.fromarray((np.clip(out, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGBA').save(out_p)

    # how far the HD art sits from the old grid: the HD boxed down against the old
    down = hd_rgb.reshape(N, K, N, K, 3).mean(axis=(1, 3))
    err = np.sqrt(((down - old) ** 2).sum(axis=-1)).mean()
    moved = float((best_cy != cy).mean() + (best_cx != cx).mean())
    # how close the result is to his recolour, boxed down the same way
    down2 = out[..., :3].reshape(N, K, N, K, 3).mean(axis=(1, 3))
    err2 = np.sqrt(((down2 - rec) ** 2).sum(axis=-1)).mean()
    print(f"  {out_p}  {M}x{M}  HD-vs-old mean colour distance {err:.3f}; pixels taking a neighbour cell {moved * 100:.1f}%; result-vs-his (boxed down) {err2:.3f}")

    if prev_p:
        tiles = [Image.open(old_p).convert('RGB').resize((512, 512), Image.NEAREST), Image.open(rec_p).convert('RGB').resize((512, 512), Image.NEAREST),
                 hd_img.convert('RGB').resize((512, 512), Image.LANCZOS), Image.fromarray((np.clip(out[..., :3], 0, 1) * 255 + 0.5).astype(np.uint8), 'RGB').resize((512, 512), Image.LANCZOS)]
        sheet = Image.new('RGB', (4 * 522 + 10, 532), (24, 24, 28))
        for i, t in enumerate(tiles): sheet.paste(t, (10 + i * 522, 10))
        sheet.save(prev_p)


if __name__ == '__main__':
    main()
