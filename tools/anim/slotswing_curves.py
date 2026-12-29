"""slotswing_curves.py -- SMS 299: King Boo SWINGS the slot machine round himself and HURLS it (btelesa_slot_swing), written as MOTION CURVES.

Jaysonn: "can we improve the attack where he throws the slot machine? ... make it seem like king boo is throwing it rather than it just being launched ...
hurl it around himself and making an animation of king boo swinging it around himself throwing it at mario". 285's throw lifted the machine over his
head on a path of its own while he played his laugh, and launched it from there: nothing of his body threw it.

The clip is his whole body (the casino's btelesa rig: the root bone turns him, jnt_body carries everything else). The MACHINE is not in it: the game puts
it on his RIGHT HAND each frame (SmsKingBooRematch.SlotCarryTransform: its back to the hand, out along the line from his middle through the hand), so
where the hand goes the machine goes -- it circles him because he turns, and it is as far out as his arm is long. The beats (seconds, at speed 1):

    0.00  he faces Mario, the machine hanging before him as it has through his wait (and hiding most of him from Mario)
    0.03  "take": his right arm goes out and up for it -- the machine comes round his right side to the hand (so he is in plain view from here on);
          his tongue's lap (the wait's) runs on and eases out by 0.62
    0.52  "caught": it is ON the hand, off his right side: every move of it from here is his. The load lands: he sinks and squashes under it
    0.62  the BACKSWING's end: wound 25 degrees to his right, the machine drawn back behind his right shoulder, leaning back, the left arm across his front
          THE HEAVE: round his front, his left, behind him and out on his right again -- up to 300 degrees a second in a quarter of a second and
          held -- leaning AWAY from it more and more, the arm pulled to 1.6 times its length, the left arm thrown out the other side, the tail
          whipped out behind the turn, the TONGUE flung out off his front and streaming behind it
    2.03  "release" .. 2.22 "release_by": the game lets go when the machine's own heading is ON Mario (2.09 with him 20 m off; a nearer Mario a
          little later, a farther one a little sooner) -- he is facing Mario again as it leaves his hand, off his right side
    2.16  the arm WHIPS through after it, across his front; he lunges at Mario with the throw, carried on round another 60 degrees by it (to 2.46),
          the tongue still out (it is slow to come down) and swinging through to his other side as he stops
    2.46  ... and swings back to face him in one ease (222 degrees a second at its quickest, at rest at the end), the tongue sinking to its hang;
          the last frame is the wait's pose turned a whole turn (the same pose: the wait blends in clean)

The numbers below are the motion: edit them, run this file from the project root, then bake --
    python tools/anim/slotswing_curves.py
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Sms/Rematch/Anims/btelesa_slot_swing.pose.json res://assets/Sms/Rematch/Anims/btelesa_slot_swing.tres res://models/Eniemes/BossTelesa/btelesa.glb
The four markers ("take", "caught", "release", "release_by") are written into the clip and read by the game by name: in the editor they are the flags
on the clip's timeline, and dragging one re-times that beat. Turns: + "heading" / "up" = to his LEFT; + "left" = tipped FORWARD; on this rig + "forward"
rolls his top to his RIGHT (toward the machine), so the lean away from it is written negative. The rig's units: 74.44 to the metre (he is 8 m across).
jnt_body's own axes: x his front, y his height (down), z his width. His hands sit forward of his middle: facing Mario, the right one is 75 degrees to
his right, not 90.
"""
import json, math, os

FPS = 30

# ---- the beats
T_TAKE = 0.03            # the machine starts round to his hand
T_CATCH = 0.52           # it is on the hand: from here it rides it
T_BACK = 0.62            # the backswing's end
BACK = 25.0              # how far he winds to his right with it before the heave (degrees)
RAMP = 0.26              # how long the heave takes to reach its speed
SPIN = 300.0             # ...which is this, degrees a second (the machine, 8.5 m out, goes 45 to 48 m/s)
REL_AT = 380.0           # his heading at the release with Mario 20 m off: a whole turn and 20 degrees, the machine off his right side
REL_FROM, REL_BY = 358.0, 410.0   # the headings between which the game may let go (Mario 45 m off .. 10 m off)
CARRY_ON = 60.0          # how far past the release the throw carries him round before he swings back
SWING = 1.0              # how much the body does with it all -- the lean, the squash, the arm's stretch, the tail (1 = as written, 0 = he only turns)
LEAN = 26.0              # the most he leans away from the machine (degrees)
STRETCH = 1.6            # the right arm's length at its longest (x its own; longer = the machine farther out and faster for the same turn)

BACK_AT = -BACK
T_REL = round(T_BACK + RAMP + (REL_AT - (BACK_AT + 0.5 * SPIN * RAMP)) / SPIN, 3)   # the release: the heave's ramp, then SPIN to REL_AT (2.1 s as written)
LEN = round(T_REL + 0.93, 1)


def pchip(points):
    """A smooth curve through (t, value) points that never overshoots them (monotone cubic): flat before the first and after the last."""
    xs = [p[0] for p in points]; ys = [float(p[1]) for p in points]; n = len(xs)
    d = [(ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]) for i in range(n - 1)]
    m = [0.0] * n
    for i in range(1, n - 1):
        if d[i - 1] * d[i] > 0.0:
            w1 = 2 * (xs[i + 1] - xs[i]) + (xs[i] - xs[i - 1]); w2 = (xs[i + 1] - xs[i]) + 2 * (xs[i] - xs[i - 1])
            m[i] = (w1 + w2) / (w1 / d[i - 1] + w2 / d[i])
    m[0] = d[0]; m[-1] = d[-1]

    def f(t):
        if t <= xs[0]: return ys[0]
        if t >= xs[-1]: return ys[-1]
        i = max(j for j in range(n - 1) if xs[j] <= t)
        h = xs[i + 1] - xs[i]; u = (t - xs[i]) / h
        return (2 * u ** 3 - 3 * u ** 2 + 1) * ys[i] + (u ** 3 - 2 * u ** 2 + u) * h * m[i] + (-2 * u ** 3 + 3 * u ** 2) * ys[i + 1] + (u ** 3 - u ** 2) * h * m[i + 1]
    return f


def vcurve(points):
    """The same through (t, (left, up, forward)) directions."""
    fs = [pchip([(p[0], p[1][i]) for p in points]) for i in range(3)]
    return lambda t: [fs[0](t), fs[1](t), fs[2](t)]


def heave_heading(t):
    """His heading through the heave: from rest at the backswing's end up to SPIN over RAMP, then SPIN held."""
    u = t - T_BACK
    return BACK_AT + 0.5 * SPIN * u * u / RAMP if u <= RAMP else BACK_AT + 0.5 * SPIN * RAMP + SPIN * (u - RAMP)


REL_HEADING = heave_heading(T_REL)
_knots = [(0.00, 0), (0.10, 0), (0.22, 0.12 * BACK_AT), (0.36, 0.45 * BACK_AT), (0.50, 0.85 * BACK_AT), (T_BACK, BACK_AT)]               # he winds to his right as it comes to hand
_knots += [(round(T_BACK + 0.05 * i, 3), heave_heading(T_BACK + 0.05 * i)) for i in range(1, int((T_REL - T_BACK) / 0.05) + 1)]           # the heave
T_TOP = T_REL + 0.36                                                                                                                      # the follow-through's far end
TOP = REL_HEADING + CARRY_ON
_knots += [(T_REL, REL_HEADING), (T_REL + 0.10, REL_HEADING + 26), (T_REL + 0.22, REL_HEADING + 0.85 * CARRY_ON), (T_TOP, TOP)]            # carried on round...
_knots += [(round(T_TOP + (LEN - T_TOP) * u, 3), TOP + (360.0 - TOP) * u * u * (3.0 - 2.0 * u)) for u in (0.2, 0.4, 0.6, 0.8)]            # ...and back: one ease from there
_knots += [(LEN, 360), (LEN + 0.25, 360)]                                                                                                 # to facing Mario, at REST as the clip ends
HEADING = pchip(sorted(set(_knots)))                                                                                                      # (222 degrees a second at its quickest)


def time_at(heading, a=T_BACK, b=T_REL + 0.3):
    """When the heave's heading passes a value (for the release's markers)."""
    for _ in range(40):
        m = 0.5 * (a + b)
        if HEADING(m) < heading: a = m
        else: b = m
    return round(0.5 * (a + b), 3)


def rate(t, h=1.0 / 120.0):
    return (HEADING(t + h) - HEADING(t - h)) / (2.0 * h)


# ---- the body (jnt_body): the lean AWAY from the machine (his top to his left, the machine's side of him lifted), the tip at Mario, the rise and
# sink, the squash
AWAY = pchip([(0, 0), (0.25, -5), (T_CATCH, -8), (T_BACK, -4), (T_BACK + 0.14, 8), (T_BACK + RAMP, 0.55 * LEAN), (T_BACK + 0.60, 0.85 * LEAN), (T_REL - 0.30, LEAN),
              (T_REL, 0.92 * LEAN), (T_REL + 0.10, 8), (T_REL + 0.24, -7), (T_REL + 0.45, -3), (T_REL + 0.70, 0), (LEN, 0)])
# (the spring out of the backswing: the stretch, the rise and the tip forward each reach their most a beat apart -- 0.17, 0.19, 0.22 s after it --
# so the 8 m of tongue hanging off him is not snapped by all three stopping at once)
PITCH = pchip([(0, 0), (0.25, 3), (T_CATCH, -6), (T_BACK, -10), (T_BACK + 0.22, 8), (T_BACK + 0.44, 5), (T_REL - 0.05, 4), (T_REL + 0.10, 20),
               (T_REL + 0.22, 24), (T_REL + 0.45, 10), (T_REL + 0.70, 2), (LEN, 0)])
RISE = pchip([(0, 0), (0.25, 8), (T_CATCH, -20), (T_BACK, -48), (T_BACK + 0.19, 14), (T_BACK + 0.38, 4), (T_REL - 0.30, 12), (T_REL, 22),
              (T_REL + 0.10, 40), (T_REL + 0.26, -8), (T_REL + 0.50, 4), (LEN, 0)])
TALL = pchip([(0, 1), (0.25, 1.04), (T_CATCH, 0.93), (T_BACK, 0.87), (T_BACK + 0.17, 1.08), (T_BACK + 0.38, 0.97), (T_REL - 0.30, 0.97),
              (T_REL, 0.99), (T_REL + 0.08, 1.05), (T_REL + 0.24, 0.94), (T_REL + 0.45, 1.02), (T_REL + 0.70, 1.0), (LEN, 1)])
WIDE = pchip([(0, 0), (T_CATCH, 0), (T_BACK + RAMP, 0.05), (T_REL, 0.06), (T_REL + 0.12, -0.04), (T_REL + 0.40, 0), (LEN, 0)])   # pulled wide toward the machine through the heave
LONG = pchip([(0, 0), (T_REL, 0), (T_REL + 0.12, 0.08), (T_REL + 0.30, 0.02), (T_REL + 0.55, 0), (LEN, 0)])                     # ...and long at Mario with the throw

# ---- the right arm (the machine's): where it points (his left, up, his front), its length, the hand's size. The load drags the hand the way the
# machine is NOT going: forward of his side in the backswing, back of it as the heave starts.
ARM_R = vcurve([(0, (-1, 0, 0.28)), (0.20, (-0.95, 0.25, 0.3)), (T_CATCH, (-1, 0.05, 0.05)), (T_BACK, (-0.9, -0.1, 0.35)),
                (T_BACK + 0.20, (-0.85, 0.0, -0.5)), (T_BACK + 0.50, (-0.97, 0.04, -0.25)), (T_REL - 0.20, (-1, 0.06, -0.16)), (T_REL + 0.06, (-0.98, 0.06, -0.1)),
                (T_REL + 0.12, (-0.7, 0.12, 0.7)), (T_REL + 0.19, (-0.15, 0.15, 1.0)), (T_REL + 0.31, (0.4, 0.02, 0.92)), (T_REL + 0.48, (0.25, -0.05, 0.95)),
                (T_REL + 0.70, (-0.6, 0, 0.7)), (LEN, (-1, 0, 0.28))])   # the whip starts once the machine is surely gone (the release's window ends near T_REL + 0.05)
ARM_R_LEN = pchip([(0, 1), (0.20, 1.25), (T_CATCH, 1.12), (T_BACK, 1.25), (T_BACK + 0.20, 0.9 * STRETCH), (T_BACK + 0.45, 0.95 * STRETCH), (T_REL - 0.30, 0.98 * STRETCH),
                   (T_REL + 0.05, STRETCH), (T_REL + 0.12, 1.35), (T_REL + 0.19, 0.8), (T_REL + 0.31, 1.12), (T_REL + 0.48, 0.97), (T_REL + 0.62, 1.0), (LEN, 1)])
HAND_R = pchip([(0, 1), (0.15, 1.2), (T_CATCH, 1.3), (T_REL, 1.3), (T_REL + 0.14, 1.45), (T_REL + 0.40, 1.0), (LEN, 1)])

# ---- the left arm: across his front in the backswing, thrown out and back the other side through the heave
ARM_L = vcurve([(0, (1, 0, 0.28)), (0.25, (1, 0.15, 0.2)), (T_BACK, (0.75, -0.08, 0.65)), (T_BACK + 0.20, (0.95, 0.2, -0.1)),
                (T_BACK + 0.50, (0.9, 0.32, -0.38)), (T_REL, (0.85, 0.35, -0.45)), (T_REL + 0.12, (0.75, 0.25, -0.7)), (T_REL + 0.30, (0.9, 0.0, -0.3)),
                (T_REL + 0.60, (1, 0, 0.2)), (LEN, (1, 0, 0.28))])

# ---- the tail: whipped out behind the turn (so many degrees for each degree a second he turns, a beat late), each joint a little more
TAIL_PER_RATE = 0.11
TAIL_LATE = 0.07
TAIL_MAX = 48.0

# ---- the tongue (8 m of it, hanging off his front): the turn FLINGS it out and up off his front and it TRAILS the turn, each joint a beat after the
# one above -- so it whips out as the heave starts, streams round with him, and swings through as he stops and comes back
TONGUE_OUT = (15.0, 21.0, 4.0, -14.0)  # how far each joint (root .. tip) is flung out at the heave's full speed, degrees off its hang: the root and the
                                       # middle lift (20 and 32 degrees under the level), the tip still droops (54) -- an arc reaching 8 m out, not a stick
TONGUE_PER_RATE = 0.09                # how far it trails: degrees for each degree a second he turns...
TONGUE_TRAIL_MAX = 28.0               # ...and no further than this
TONGUE_TRAIL_SHARE = (0.15, 0.25, 0.3, 0.3)   # ...most of it toward the tip: it streams in a curve, not as a stick
TONGUE_LATE = 0.045                   # each joint this much after the one above (the whip down its length)
TONGUE_SOFT = 0.10                    # its own weight: it answers the turn's speed averaged over this long (seconds)
TONGUE_HANG = 0.12                    # it is quick to fly out and SLOW to come down: once he slows it stays out this long...
TONGUE_FALL = 0.70                    # ...and then takes this long to sink (8 m of tongue cannot drop in the quarter second he is stopped
                                      # between the throw and the swing back: without this it fell limp to 0.9 m off the floor and flapped out again)
TONGUE_KEEP = 0.7                     # how much of his tip forward or back the tongue does NOT follow: 1 = it hangs as it was while he tips over it,
                                      # 0 = stiff with him (tipped 24 degrees at Mario in the lunge, a stiff tongue's tip swung down to 1.1 m off the floor)
TONGUE_KEEP_SHARE = (0.6, 0.4, 0.0, 0.0)   # ...and which joints give (root .. tip)
SETTLE = 0.45                         # the tail and the tongue come to rest over the clip's last seconds (its end is the wait's pose exactly)
# In his wait the tongue never stops: it laps out and back once a second (its tip 5 m forward and up, and back). The clip's own pose is the wait's
# first frame, held -- so, played from a wait, the tongue would stop dead a quarter of a second in (the blend's end). Instead the wait's own lap runs on
# into the clip and is eased out as the machine comes to his hand: whole to WAG_FROM, gone by WAG_OUT (seconds).
WAIT_CLIP = "btelesa_wait"
WAG_FROM, WAG_OUT = 0.10, 0.62
TONGUE_JOINTS = ("jnt_mouth", "jnt_sita_1", "jnt_sita_2", "jnt_sita_3", "jnt_sita_4")


def r2(x): return round(float(x), 3)


def mix(a, b, k): return a + (b - a) * k


def soft_rate(t, over=TONGUE_SOFT, n=6):
    """His turn's speed averaged over the last `over` seconds (a heavy thing's answer to it)."""
    return sum(rate(max(0.0, t - over * j / (n - 1))) for j in range(n)) / n


def flung(r):
    """How far out the turn's speed throws the tongue: 0 at rest, 1 at the heave's speed, the same whichever way he turns -- and level where he
    stops turning one way and starts the other (a square there: no tick in the tongue as the backswing becomes the heave)."""
    x = (r / SPIN) ** 2
    return min(1.0, 1.35 * x / (x + 0.35))


def settle(t):
    """1 through the clip, easing to 0 over its last SETTLE seconds."""
    u = max(0.0, min(1.0, (LEN - t) / SETTLE))
    return u * u * (3.0 - 2.0 * u)


_GRID = 240                           # the tongue's fling is worked out this many times a second, once


def _fling_table():
    """flung() of his turn through the clip, with a slow release: each moment keeps the most of what it was up to TONGUE_HANG ago, and of what it
    was before that eased down over TONGUE_FALL; then smoothed (twice over a tenth of a second) so the hand-overs between those leave no corner."""
    n = int(round(LEN * _GRID))
    raw = [flung(soft_rate(i / _GRID)) for i in range(n + 1)]
    back = int(round((TONGUE_HANG + TONGUE_FALL) * _GRID))
    held = []
    for i in range(n + 1):
        best = raw[i]
        for j in range(max(0, i - back), i):
            u = max(0.0, ((i - j) / _GRID - TONGUE_HANG) / TONGUE_FALL)
            best = max(best, raw[j] * (1.0 - u * u * (3.0 - 2.0 * u)))
        held.append(best)
    half = int(round(0.05 * _GRID))
    for _ in range(2):
        held = [sum(held[max(0, i - half):min(n, i + half) + 1]) / (min(n, i + half) - max(0, i - half) + 1) for i in range(n + 1)]
    return held


_FLING = _fling_table()


def fling(t):
    """How far out the tongue is flung at a time of the clip, 0..1 (flung() of his turn, slow to come down)."""
    x = max(0.0, min(LEN, t)) * _GRID
    i = min(int(x), len(_FLING) - 2)
    return _FLING[i] + (_FLING[i + 1] - _FLING[i]) * (x - i)


def key_for(t):
    k = SWING
    tall = mix(1.0, TALL(t), k)
    fat = 1.0 + (1.0 - tall) * 0.55                       # what the height loses the girth takes (a ghost is a bag of air)
    arm = mix(1.0, ARM_R_LEN(t), k)
    hand = mix(1.0, HAND_R(t), k)
    ar = ARM_R(t); al = ARM_L(t)
    base_r = [-1, 0, 0.28]; base_l = [1, 0, 0.28]
    ar = [mix(base_r[i], ar[i], k) for i in range(3)]; al = [mix(base_l[i], al[i], k) for i in range(3)]
    rest = settle(t)
    tail = max(-TAIL_MAX, min(TAIL_MAX, -TAIL_PER_RATE * rate(max(0.0, t - TAIL_LATE)) * k)) * rest
    tongue = {}
    for i in range(4):
        late = max(0.0, t - TONGUE_LATE * (i + 1))
        r = soft_rate(late)
        out = TONGUE_OUT[i] * fling(late) * k * rest                                                   # flung out: off his front and up ("left" negative)
        out += TONGUE_KEEP * TONGUE_KEEP_SHARE[i] * PITCH(t) * k                                       # ...and left behind as he tips forward or back
        trail = max(-TONGUE_TRAIL_MAX, min(TONGUE_TRAIL_MAX, -TONGUE_PER_RATE * r)) * TONGUE_TRAIL_SHARE[i] * k * rest
        tongue["jnt_sita_%d" % (i + 1)] = [["left", r2(-out)], ["up", r2(trail)]]
    pose = {
        "jnt_body": [["forward", r2(-AWAY(t) * k)], ["left", r2(PITCH(t) * k)], ["move_up", r2(RISE(t) * k)],
                     ["scale", [r2(fat + LONG(t) * k), r2(tall), r2(fat + WIDE(t) * k)]]],
        "jnt_rhand1": [["aim", [r2(ar[0]), r2(ar[1]), r2(ar[2])]], ["scale", [r2(arm), 1, 1]]],
        "jnt_rhand2": [["scale", [r2(hand / arm), r2(hand), r2(hand)]]],     # the hand keeps its shape as the arm stretches under it
        "jnt_lhand1": [["aim", [r2(al[0]), r2(al[1]), r2(al[2])]]],
        "jnt_tail_1": [["up", r2(tail)]],
        "jnt_tail_2": [["up", r2(tail * 0.6)]],
        "jnt_tail_3": [["up", r2(tail * 0.6)]],
    }
    pose.update(tongue)
    key = {"t": round(t, 4), "heading": r2(HEADING(t)), "pose": pose}
    u = max(0.0, min(1.0, (t - WAG_FROM) / (WAG_OUT - WAG_FROM)))
    wag = 1.0 - u * u * (3.0 - 2.0 * u)
    if wag > 0.001:
        key["from"] = [{"clip": WAIT_CLIP, "t": round(t, 4), "w": r2(wag), "bones": list(TONGUE_JOINTS)}]
    return key


def main():
    n = int(round(LEN * FPS))
    keys = [key_for(i / FPS) for i in range(n + 1)]
    markers = {"take": T_TAKE, "caught": T_CATCH, "release": time_at(REL_FROM), "release_by": time_at(REL_BY)}
    script = {"name": "btelesa_slot_swing", "length": LEN, "fps": FPS, "loop": False, "base_clip": "btelesa_wait", "base_frame": 0, "quiet_readback": True,
              "markers": markers, "keys": keys}
    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "assets", "Sms", "Rematch", "Anims", "btelesa_slot_swing.pose.json")
    out = os.path.normpath(out)
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, "w", newline="\n") as f:
        json.dump(script, f, separators=(",", ":"))
        f.write("\n")
    print("btelesa_slot_swing: %d keys over %.2f s -> %s" % (len(keys), LEN, out))
    print("  the release heading %.1f (a whole turn + %.1f) at %.3f s; markers %s" % (REL_HEADING, REL_HEADING - 360.0, T_REL, markers))
    print("  his turn: %.0f deg/s in the backswing at its quickest, %.0f at the release" % (min(rate(i / 240.0) for i in range(int(T_BACK * 240))), rate(T_REL - 0.01)))


if __name__ == "__main__":
    main()
