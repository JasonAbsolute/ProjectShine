"""kbattack_curves.py -- SMS 300+: King Boo's ATTACK GESTURES, written as motion curves (one clip per attack of the rematch).

Jaysonn, after 299's slot machine swing: "can you look at the other attacks and tell me what you think should be improved to better match the attacks?"
-- four of them looped the same laugh while the attack happened somewhere else, three froze on one frame of the spit -- then: "do them all and then i
can judge them". Each clip here is his whole body DOING the attack, as the swing is his throw.

How a clip is written: a few named POSES (what every part of him is doing at a beat) and a SCORE (which pose at which second, and what lies between).
Every part is a curve through the score's points (a monotone cubic: it never overshoots a point), written out with a key every 30th of a second.
The game does not play a clip straight through: it plays the stretch between two MARKERS for as long as that beat of the attack lasts (the walls'
closing, a Boo's fall ...), so the body stays on the attack whatever the attack's knobs say. A marker is a flag on the clip's timeline in the editor.
Two markers on the SAME pose (a loop's two ends) let the game jump between them unseen.

Run from the project root, then bake (the third path is the model the clip is made on):
    python tools/anim/kbattack_curves.py                 (all the clips; or name one: python tools/anim/kbattack_curves.py btelesa_walls_clap)
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Sms/Rematch/Anims/<clip>.pose.json res://assets/Sms/Rematch/Anims/<clip>.tres res://models/Eniemes/BossTelesa/btelesa.glb

A pose's parts (what is not named is as in his wait):
    wide, tall, front   his body's girth across, its height, its depth (1 = as he is; a ghost is a bag of air: what one loses another takes)
    pitch               tipped FORWARD (+) or back (-), degrees          roll   his top to his RIGHT (+) or left (-)
    rise, ahead, aside  moved up, moved toward where he faces, moved to his left (rig units: 74.44 to the metre; he is 8 m across)
    arm_r, arm_l        where each upper arm points: (to his left, up, forward)       len_r, len_l   each arm's length (x its own)
    hand_r, hand_l      each hand's size
    jaw_up, jaw_low     the upper and the lower jaw opened, degrees (his wait's mouth is already open)
    tongue              how far each of its four joints is lifted out and up off its hang, degrees (root .. tip)
    tongue_side         ...and swung to his left (+), degrees, shared down its length
    tongue_len          the tongue's length (x its own): under 1 it is drawn up into his mouth, thinning as it goes -- as the casino's spit draws it in
    tongue_to           (314) the tongue laid along a line: where each of its four joints points, (to his left, up, forward) four times over; named
                        in every pose of a clip that uses it (then `tongue` and `tongue_side` are not used)
    tongue_out_thick, tongue_out_wide   (315) the tongue's outer part (its second joint on) thinner or narrower (x its own): for a tongue the game
                        stretches long. Only where that part lies straight -- across a bend it would be sheared
    tail                the tail lifted (+), degrees a joint
    tail_side           ...and swung to his left (+), degrees, shared down its length
    crown_tip, crown_hop   the crown tipped forward (+), degrees; hopped up off his head (rig units)
    heading             all of him turned to his LEFT (+), degrees
    lap                 how much of the wait's own tongue lap (it never stops in his wait) runs on: 1 = all of it, 0 = the tongue is this clip's
"""
import json, math, os, sys

FPS = 30
WAIT_CLIP = "btelesa_wait"
WAIT_LEN = 0.983
TONGUE_JOINTS = ("jnt_mouth", "jnt_sita_1", "jnt_sita_2", "jnt_sita_3", "jnt_sita_4")

REST = dict(wide=1.0, tall=1.0, front=1.0, pitch=0.0, roll=0.0, rise=0.0, ahead=0.0, aside=0.0,
            arm_r=(-1.0, 0.0, 0.28), arm_l=(1.0, 0.0, 0.28), len_r=1.0, len_l=1.0, hand_r=1.0, hand_l=1.0,
            jaw_up=0.0, jaw_low=0.0, tongue=(0.0, 0.0, 0.0, 0.0), tongue_side=0.0, tongue_len=1.0, tail=0.0, tail_side=0.0, crown_tip=0.0, crown_hop=0.0,
            heading=0.0, lap=0.0, tongue_to=(), tongue_out_thick=1.0, tongue_out_wide=1.0)

# 314: his tongue LAID ALONG A LINE -- tongue_to: where each of its four joints points, (to his left, up, forward) four times over, root .. tip. A
# clip that names it names it in every pose (then `tongue` and `tongue_side` are not used): the lifts of `tongue` are turns about his side-to-side
# axis, so a tongue swung far to one side by `tongue_side` is rolled by them, not lifted -- it crumples. HANG is about where his wait hangs it.
HANG = (0.0, -0.43, 0.90, 0.0, -0.87, 0.49, 0.0, -0.94, 0.35, 0.0, -0.87, 0.48)


def pose(**parts):
    """A pose: the wait's, with the parts named changed."""
    p = dict(REST)
    for k, v in parts.items():
        if k not in REST: raise KeyError(k)
        p[k] = v
    return p


def both(left_up_fwd):
    """The two arms pointed alike: (out to the side, up, forward) -> arm_r, arm_l."""
    o, u, f = left_up_fwd
    return dict(arm_r=(-o, u, f), arm_l=(o, u, f))


def mix(a, b, k, **parts):
    """A pose between two (k = 0 the first, 1 the second), with the parts named set outright."""
    p = {}
    for key in REST:
        x, y = a[key], b[key]
        p[key] = tuple(x[i] + (y[i] - x[i]) * k for i in range(len(x))) if isinstance(x, tuple) else x + (y - x) * k
    p.update(parts)
    return p


def pchip(points):
    """A smooth curve through (t, value) points that never overshoots them (monotone cubic): flat before the first and after the last."""
    xs = [p[0] for p in points]; ys = [float(p[1]) for p in points]; n = len(xs)
    if n == 1: return lambda t: ys[0]
    d = [(ys[i + 1] - ys[i]) / (xs[i + 1] - xs[i]) for i in range(n - 1)]
    m = [0.0] * n
    for i in range(1, n - 1):
        if d[i - 1] * d[i] > 0.0:
            w1 = 2 * (xs[i + 1] - xs[i]) + (xs[i] - xs[i - 1]); w2 = (xs[i + 1] - xs[i]) + 2 * (xs[i] - xs[i - 1])
            m[i] = (w1 + w2) / (w1 / d[i - 1] + w2 / d[i])
    # (the ends are at rest: a clip starts from the wait and ends in it)

    def f(t):
        if t <= xs[0]: return ys[0]
        if t >= xs[-1]: return ys[-1]
        i = max(j for j in range(n - 1) if xs[j] <= t)
        h = xs[i + 1] - xs[i]; u = (t - xs[i]) / h
        return (2 * u ** 3 - 3 * u ** 2 + 1) * ys[i] + (u ** 3 - 2 * u ** 2 + u) * h * m[i] + (-2 * u ** 3 + 3 * u ** 2) * ys[i + 1] + (u ** 3 - u ** 2) * h * m[i + 1]
    return f


def curves(score):
    """The score -- [(second, pose), ...] -- as one curve a part (a tuple part: one a number of it)."""
    out = {}
    for key, rest in REST.items():
        if isinstance(rest, tuple):
            fs = [pchip([(t, p[key][i]) for t, p in score]) for i in range(len(score[0][1][key]))]   # (314: as many numbers as the score's poses give it)
            out[key] = (lambda fs: lambda t: tuple(f(t) for f in fs))(fs)
        else:
            out[key] = pchip([(t, p[key]) for t, p in score])
    return out


def turn_from_rate(points, step=1.0 / 960):
    """A heading drawn as its turn RATE -- (second, degrees a second) points, a smooth curve through them, summed up -- so a spin speeds up and slows
    down evenly, with no bump where two poses meet. A clip hands it over as curves={"heading": ...}: it then stands in for the score's headings."""
    f = pchip(points)
    t_end = points[-1][0]; n = int(round(t_end / step))
    total = [0.0]
    for i in range(n): total.append(total[-1] + 0.5 * (f(i * step) + f((i + 1) * step)) * step)

    def h(t):
        x = min(max(t, 0.0), t_end) / step; i = min(n - 1, int(x))
        return total[i] + (total[i + 1] - total[i]) * (x - i)
    return h


def r3(x): return round(float(x), 3)


def key_at(t, c):
    """The baker's key for a second of a clip: every part's curve read there."""
    v = {k: f(t) for k, f in c.items()}
    lr, ll = max(0.05, v["len_r"]), max(0.05, v["len_l"])
    p = {
        "jnt_body": [["forward", r3(v["roll"])], ["left", r3(v["pitch"])], ["move_up", r3(v["rise"])], ["move_forward", r3(v["ahead"])],
                     ["scale", [r3(v["front"]), r3(v["tall"]), r3(v["wide"])]]],
        "jnt_rhand1": [["aim", [r3(x) for x in v["arm_r"]]], ["scale", [r3(lr), 1, 1]]],
        "jnt_rhand2": [["scale", [r3(v["hand_r"] / lr), r3(v["hand_r"]), r3(v["hand_r"])]]],     # a hand keeps its shape as its arm stretches under it
        "jnt_lhand1": [["aim", [r3(x) for x in v["arm_l"]]], ["scale", [r3(ll), 1, 1]]],
        "jnt_lhand2": [["scale", [r3(v["hand_l"] / ll), r3(v["hand_l"]), r3(v["hand_l"])]]],
        "jnt_up": [["left", r3(-v["jaw_up"])]],
        "jnt_mouth": [["left", r3(v["jaw_low"])]],
        "jnt_crown": [["left", r3(v["crown_tip"])], ["move_up", r3(v["crown_hop"])]],
    }
    if abs(v["aside"]) > 0.0005: p["jnt_body"].append(["move_left", r3(v["aside"])])   # (305; a clip without it is written as before)
    for i in range(3):
        p["jnt_tail_%d" % (i + 1)] = [["left", r3(v["tail"])]]
        if abs(v["tail_side"]) > 0.0005: p["jnt_tail_%d" % (i + 1)].append(["up", r3(v["tail_side"] * (0.3, 0.35, 0.35)[i])])   # (302; a clip without it is written as before)
    if len(v["tongue_to"]) == 12:                                             # (314: laid along a line; a clip without it is written as before)
        for i in range(4): p["jnt_sita_%d" % (i + 1)] = [["aim", [r3(x) for x in v["tongue_to"][3 * i:3 * i + 3]]]]
    else:
        for i in range(4): p["jnt_sita_%d" % (i + 1)] = [["left", r3(-v["tongue"][i])], ["up", r3(v["tongue_side"] * (0.15, 0.25, 0.3, 0.3)[i])]]
    if abs(v["tongue_len"] - 1.0) > 0.0005:                                   # (306; a clip without it is written as before)
        n = max(0.03, v["tongue_len"])
        p["jnt_sita_1"].append(["scale", [r3(n), r3(0.77 + 0.23 * n), 1]])     # (the spit's own numbers: drawn in to a twentieth, it is three quarters as thick)
    if abs(v["tongue_out_thick"] - 1.0) > 0.0005 or abs(v["tongue_out_wide"] - 1.0) > 0.0005:   # (315; a clip without it is written as before)
        p["jnt_sita_2"].append(["scale", [1, r3(v["tongue_out_thick"]), r3(v["tongue_out_wide"])]])
    key = {"t": round(t, 4), "heading": r3(v["heading"]), "pose": p}
    if v["lap"] > 0.001:
        key["from"] = [{"clip": WAIT_CLIP, "t": round(t % WAIT_LEN, 4), "w": r3(min(1.0, v["lap"])), "bones": list(TONGUE_JOINTS)}]
    return key


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 300 -- THE THUNDER WALLS: he swells wide as the walls stand, and CLAPS himself shut as they close.
# The beats (the game plays each stretch for as long as that beat of the lightning lasts; the seconds here are the lightning's as shipped):
#   0     .. "wide"  0.50  the tell: he rises and swells WIDE, the arms flung out and back
#   "wide" .. "set"  0.45  a wall stands on each side of Mario (the warning): he draws back further, filling
#   "set" .. "clap"  0.75  the walls close: his arms swing in, his whole body squeezes NARROW and tall and lunges at Mario -- shut as they meet
#   "clap" .. "open" 0.35  the flash, the pause: he springs open again -- "open" is the same pose as "wide", so the next squeeze starts from there
#   "clap_out" .. end 0.45 after the last squeeze: from the clap (the same pose as "clap") back down into his wait's pose, as the wait takes over
def walls_clap():
    # (he is seen from below: tipped back more than a few degrees his eyes go out of sight, so the wind-up is a drawing BACK and UP, not a lean)
    WIDE = pose(wide=1.20, tall=0.92, front=1.0, pitch=-3, rise=35, ahead=-15, len_r=1.35, len_l=1.35, hand_r=1.25, hand_l=1.25,
                jaw_up=4, jaw_low=4, tail=6, **both((0.95, 0.45, -0.2)))
    SET = pose(wide=1.27, tall=0.88, front=0.98, pitch=-6, rise=52, ahead=-42, len_r=1.5, len_l=1.5, hand_r=1.35, hand_l=1.35,
               jaw_up=8, jaw_low=6, tail=12, **both((0.85, 0.4, -0.6)))
    # (shut: taller and tipped at Mario, his 8 m of tongue would swing into the floor -- it is thrown out and up off his front with the clap)
    CLAP = pose(wide=0.76, tall=1.16, front=1.12, pitch=10, rise=10, ahead=70, len_r=2.2, len_l=2.2, hand_r=1.6, hand_l=1.6,
                jaw_up=18, jaw_low=16, tongue=(30, 24, 10, -4), tail=-18, **both((0.2, 0.05, 1.0)))
    R = pose()
    t_wide, t_set, t_clap, t_open, t_out, length = 0.50, 0.95, 1.70, 2.05, 2.20, 2.65
    score = [
        (0.00, pose(lap=1.0)), (0.08, pose(lap=1.0)),
        (0.28, mix(R, WIDE, 0.55, lap=0.35)),
        (t_wide, WIDE),
        (t_set, SET),
        (t_set + 0.30, mix(SET, CLAP, 0.18)),                                 # the swing in starts slowly ...
        (t_set + 0.55, mix(SET, CLAP, 0.55)),
        (t_clap, CLAP),                                                       # ... and is quickest as the hands shut
        (t_clap + 0.07, mix(CLAP, WIDE, -0.06)),                              # the shudder of it: a touch further shut
        (t_clap + 0.22, mix(CLAP, WIDE, 0.80)),
        (t_open, WIDE), (t_open + 0.06, WIDE),                                # (held a moment past the marker: a frame over it shows nothing)
        (t_out - 0.02, CLAP), (t_out, CLAP),                                  # (nothing plays "open" .. "clap_out": the game jumps)
        (t_out + 0.07, mix(CLAP, WIDE, -0.06)),
        (t_out + 0.27, mix(CLAP, R, 0.70)),                                   # he lets go ...
        (length, R),                                                          # ... and is his wait's pose as the clip ends (0.45 s: the flash and his watch)
    ]
    return dict(name="btelesa_walls_clap", length=length, score=score,
                markers={"wide": t_wide, "set": t_set, "clap": t_clap, "open": t_open, "clap_out": t_out})


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 309 -- THE THUNDER WALLS, AGAIN: THE CHOMP. Jaysonn, of 300's clap: "the thunder clap one ... should be redone ... for thunder wall we need to work
# shop it", and of the ideas put to him: "lets see the chomp". THE WALLS ARE HIS JAWS: two walls close on Mario, and so does his mouth.
# The same beats and the same five markers as 300's clip, so the game plays either (LightningOwnClip names which):
#   0     .. "wide"  0.50  the tell: his tongue is drawn up into his mouth and his jaws part into a great GAPE, drawn back from Mario
#   "wide" .. "set"  0.45  a wall stands on each side of Mario (the warning): he draws back further, the jaws at their widest
#   "set" .. "clap"  0.75  the walls close: his jaws come down WITH them -- slowly, shaking with the strain -- and SNAP shut as they meet, the whole
#                          of him thrown forward into the bite
#   "clap" .. "open" 0.35  the flash, the pause: the clack of it (his crown jumps on his head), held shut a moment, then the jaws spring open again --
#                          "open" is the same pose as "wide", so the next bite starts from there
#   "clap_out" .. end 0.45 after the last bite: from the bite (the same pose as "clap") his mouth falls open and the tongue lolls back out, into his
#                          wait's pose as the wait takes over
# His arms keep their own size (307: "i dont think we need his arms getting so big"). The bite goes BACK AND FORTH, at Mario -- the smash's cast is the
# one that goes up and down. Keyed at 60 a second: the snap is a tenth of a second long.
def walls_chomp():
    IN = (-30, 16, 6, 0)          # the tongue's joints while it is drawn in (306's: its root turned so that it comes out along his front)
    GAPE = pose(wide=1.03, tall=1.08, front=1.02, pitch=5, rise=14, ahead=-36, jaw_up=24, jaw_low=14, tongue=IN, tongue_len=0.05,
                tail=-8, crown_hop=4, **both((0.85, 0.5, 0.15)))
    WIDEST = pose(wide=1.0, tall=1.14, front=1.03, pitch=7, rise=24, ahead=-66, jaw_up=32, jaw_low=22, tongue=IN, tongue_len=0.05,
                  tail=-14, crown_hop=8, **both((0.75, 0.72, -0.1)))
    # (shut: the lower jaw 50 degrees up from where his wait hangs it -- the casino spit's own shut mouth -- and all of him thrown at Mario behind it)
    BITE = pose(wide=1.14, tall=0.92, front=1.05, pitch=15, rise=-12, ahead=105, jaw_up=-2, jaw_low=-50, tongue=IN, tongue_len=0.05,
                tail=18, crown_tip=8, **both((0.72, -0.4, 0.6)))
    R = pose()
    t_wide, t_set, t_clap, t_open, t_out, length = 0.50, 0.95, 1.70, 2.05, 2.20, 2.65
    score = [
        (0.00, pose(lap=1.0)), (0.06, pose(lap=1.0)),
        (0.24, mix(R, GAPE, 0.42, lap=0.3, tongue_len=0.72)),                 # the jaws part, the tongue starting up into his mouth (gently: the game is still fading in from his wait)
        (0.40, mix(R, GAPE, 0.90, tongue_len=0.14)),
        (t_wide, GAPE),                                                       # the gape
        (t_set, WIDEST),                                                      # the walls stand: back further, the jaws at their widest
        (t_set + 0.35, mix(WIDEST, BITE, 0.09)),                              # they close: the jaws come down with them, slowly ...
        (t_set + 0.60, mix(WIDEST, BITE, 0.22)),
        (t_clap - 0.07, mix(WIDEST, BITE, 0.52)),                             # ... and SNAP
        (t_clap, BITE),                                                       # shut as they meet
        (t_clap + 0.06, mix(BITE, GAPE, -0.05, crown_hop=22)),                # the clack of it: a touch further, the crown jumping on his head
        (t_clap + 0.15, mix(BITE, GAPE, 0.03)),                               # held shut through the flash ...
        (t_clap + 0.27, mix(BITE, GAPE, 0.82)),                               # ... and the jaws spring open again
        (t_open, GAPE), (t_open + 0.06, GAPE),                                # (held a moment past the marker: a frame over it shows nothing)
        (t_out - 0.02, BITE), (t_out, BITE),                                  # (nothing plays "open" .. "clap_out": the game jumps)
        (t_out + 0.06, mix(BITE, GAPE, -0.05, crown_hop=22)),
        (t_out + 0.16, mix(BITE, R, 0.10, tongue_len=0.10)),
        (t_out + 0.31, mix(BITE, R, 0.72, tongue_len=0.66)),                  # the last one: his mouth falls open, the tongue lolling back out ...
        (length, R),                                                          # ... and he is his wait's pose as the clip ends
    ]
    base = curves(score)
    # the strain: his jaws shake as they come down with the walls (none as the walls stand, most just before the snap, none in it)
    strain = pchip([(0.0, 0), (t_set, 0), (t_set + 0.30, 0.8), (t_clap - 0.16, 1.0), (t_clap - 0.06, 0), (length, 0)])

    def shake(amount, hz, phase=0.0): return lambda t: amount * strain(t) * math.sin(2.0 * math.pi * hz * (t - t_set) + phase)

    def add(part, f): return lambda t: base[part](t) + f(t)

    chomp = {"jaw_up": add("jaw_up", shake(2.5, 13.0)), "jaw_low": add("jaw_low", shake(2.0, 13.0, 0.9)), "roll": add("roll", shake(0.9, 13.0, 2.0)),
             "crown_tip": add("crown_tip", shake(3.0, 13.0, 1.4))}
    return dict(name="btelesa_walls_chomp", length=length, score=score, curves=chomp, fps=60,
                markers={"wide": t_wide, "set": t_set, "clap": t_clap, "open": t_open, "clap_out": t_out})


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 310 -- THE THUNDER WALLS, A THIRD TIME: THE JOLT. Jaysonn, of 309's chomp: "hmmm not having the tounge looks off. lets try the jolt one".
# HE IS THE LIGHTNING ROD: the charge builds in him as the walls close on Mario, and each strike goes through him. His TONGUE IS OUT all through.
# The same beats and the same five markers as 300's and 309's clips, so the game plays any of the three (LightningOwnClip names which):
#   0     .. "wide"  0.50  the tell: he goes STIFF -- drawn up, his arms shot straight out to his sides, the tail up
#   "wide" .. "set"  0.45  a wall stands on each side of Mario (the warning): he sinks into a crouch, hunched at Mario, his arms clenched down --
#                          the charge starts in him: a slow shiver
#   "set" .. "clap"  0.75  the walls close: the charge builds -- he crouches deeper, the shiver quickening to a buzz, his crown rattling on his
#                          head -- and as the walls MEET the strike goes down through him: he SNAPS tall and thin, rigid, his arms flung up in
#                          a V, his tail end stabbing at the floor, his mouth torn open, the crown thrown off his head
#   "clap" .. "open" 0.35  the flash, the pause: the hard shake of it, rattling him from side to side, dying away as he comes down stiff again --
#                          "open" is the same pose as "wide", so the next one starts from there
#   "clap_out" .. end 0.45 after the last strike: from the strike (the same pose as "clap") the shake dies away and he lets go, into his wait's pose
# His arms keep their own size (307). Keyed at 60 a second: the snap is a tenth of a second long, the shakes up to 15 a second.
def walls_jolt():
    TENSE = pose(wide=0.95, tall=1.06, front=0.98, pitch=-1, rise=2, ahead=-8, jaw_up=2, jaw_low=-4, tongue=(6, 3, 0, 0), tail=8, crown_hop=3,
                 **both((1.0, 0.22, 0.05)))
    CHARGE = pose(wide=1.13, tall=0.89, front=1.04, pitch=6, rise=-22, ahead=-22, jaw_up=-2, jaw_low=-12, tongue=(5, 3, 1, 0), tail=-10,
                  crown_tip=4, **both((0.8, -0.38, 0.38)))
    FULL = pose(wide=1.20, tall=0.83, front=1.07, pitch=8, rise=-34, ahead=-30, jaw_up=-3, jaw_low=-15, tongue=(6, 3, 1, 0), tail=-14,
                crown_tip=6, **both((0.78, -0.48, 0.42)))
    # (the strike goes DOWN through him: he hangs at the top of the fight's picture, his crown at its edge, so what he grows by he grows downward --
    # his head stays in sight and his tail end stabs at the floor. Tall, his 8 m of tongue hangs the longer: it is lifted off its hang far enough to
    # clear the floor and no further -- flung out at Mario it is all but out of sight from where he stands, and "not having the tounge looks off")
    # (his arms' aim is squeezed with his girth and stretched with his height: aimed a little above level they stand out at 45 degrees, a V)
    STRIKE = pose(wide=0.77, tall=1.28, front=0.97, pitch=-4, rise=-70, ahead=16, jaw_up=14, jaw_low=16, tongue=(42, 6, 0, -3), tail=24,
                  crown_hop=38, crown_tip=-8, **both((1.0, 0.62, -0.05)))
    R = pose()
    t_wide, t_set, t_clap, t_open, t_out, length = 0.50, 0.95, 1.70, 2.05, 2.20, 2.65
    score = [
        (0.00, pose(lap=1.0)), (0.06, pose(lap=1.0)),
        (0.26, mix(R, TENSE, 0.45, lap=0.3)),                                 # he starts to stiffen (gently: the game is still fading in from his wait)
        (0.42, mix(R, TENSE, 0.94)),
        (t_wide, TENSE),                                                      # stiff
        (t_wide + 0.25, mix(TENSE, CHARGE, 0.62)),                            # the walls stand: he sinks into the crouch
        (t_set, CHARGE),
        (t_set + 0.45, mix(CHARGE, FULL, 0.7)),                               # they close: deeper ...
        (t_clap - 0.10, FULL),                                                # ... the deepest a beat before they meet
        (t_clap - 0.04, mix(FULL, STRIKE, 0.38)),                             # the strike, up through him
        (t_clap, STRIKE),                                                     # tall and thin as they meet
        (t_clap + 0.05, mix(STRIKE, FULL, -0.05)),                            # (the top of it: a touch further)
        (t_clap + 0.14, STRIKE),                                              # rigid in the flash, rattling ...
        (t_clap + 0.25, mix(STRIKE, TENSE, 0.55)),                            # ... and down stiff again as it dies away
        (t_open, TENSE), (t_open + 0.04, TENSE),                              # (held a moment past the marker: a frame over it shows nothing)
        # (nothing plays "open" .. "clap_out": the game jumps from "clap" to "clap_out" -- in mid-strike, so what leads up to "clap_out" here is
        # "clap"'s own lead-up over again: he goes through the two markers at the same speed, and the last strike is the other two's)
        (t_out - 0.10, FULL), (t_out - 0.04, mix(FULL, STRIKE, 0.38)), (t_out, STRIKE),
        (t_out + 0.05, mix(STRIKE, FULL, -0.05)),
        (t_out + 0.16, STRIKE),
        (t_out + 0.30, mix(STRIKE, R, 0.62)),                                 # the last one: he lets go ...
        (length, R),                                                          # ... and is his wait's pose as the clip ends
    ]
    base = curves(score)
    # the charge's tremble: none as he stiffens, a shiver as the walls stand, most just before the strike, none in the snap -- and QUICKENING all
    # the way (8 a second as it starts, 15 as the walls meet), so it is seen to build
    charge = pchip([(0.0, 0), (t_wide, 0), (t_wide + 0.20, 0.2), (t_set, 0.34), (t_clap - 0.14, 1.0), (t_clap - 0.03, 0), (length, 0)])

    def shakes(t):                                                            # how many of them have gone by (the rate rising evenly, 8 to 15)
        x = min(max(t - t_wide, 0.0), t_clap - t_wide)
        return 8.0 * x + (15.0 - 8.0) * x * x / (2.0 * (t_clap - t_wide))

    def tremble(amount, phase=0.0): return lambda t: amount * charge(t) * math.sin(2.0 * math.pi * shakes(t) + phase)

    # the strike's shake: all at once and dying away, 10 a second (five whole shakes lie between "clap" and "clap_out", so the two start alike).
    # A shake is sized by how far it throws a point in ONE FRAME: his top goes 0.45 m to a side here, under half a metre a frame at its fastest --
    # further, at 60 frames a second, and he is in two places at once instead of shaking
    def dying(t0, t1): return [(t0, 0), (t0 + 0.035, 1.0), (t0 + 0.14, 0.62), (t0 + 0.26, 0.24), (t1, 0)]
    struck = pchip([(0.0, 0)] + dying(t_clap, t_open) + dying(t_out, t_out + 0.40) + [(length, 0)])

    def rattle(amount, phase=0.0): return lambda t: amount * struck(t) * math.sin(2.0 * math.pi * 10.0 * (t - t_clap) + phase)

    def two(f, g): return lambda t: f(t) + g(t)

    def plus(part, *offsets): return lambda t: tuple(a + f(t) for a, f in zip(base[part](t), offsets))

    def add(part, f): return lambda t: base[part](t) + f(t)

    nil = lambda t: 0.0
    # (his roll swings the tongue's end furthest of all, hung 8 m under him: the tongue is swung back against it -- the opposite sign -- so that it
    # quivers and wags under him instead of whipping)
    jolt = {
        "roll": add("roll", two(tremble(2.0), rattle(4.0))),
        "aside": add("aside", two(tremble(3.0, 0.5), rattle(10.0, 0.4))),
        "crown_tip": add("crown_tip", two(tremble(5.0, 1.4), rattle(9.0, 1.1))),
        "tail": add("tail", tremble(3.0, 2.1)),
        "tail_side": add("tail_side", rattle(12.0, -0.9)),
        "tongue_side": add("tongue_side", two(tremble(-1.2), rattle(-1.5))),
        "jaw_low": add("jaw_low", tremble(1.2, 0.9)),
        "arm_r": plus("arm_r", nil, two(tremble(0.06, 0.6), rattle(0.10, -0.5)), nil),
        "arm_l": plus("arm_l", nil, two(tremble(0.06, 0.6), rattle(-0.10, -0.5)), nil),
    }
    return dict(name="btelesa_walls_jolt", length=length, score=score, curves=jolt, fps=60,
                markers={"wide": t_wide, "set": t_set, "clap": t_clap, "open": t_open, "clap_out": t_out})


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 301 -- THE SLEEPY BOO SMASH: he rears up, calling them down out of the dark, and CASTS each one at Mario.
# (He is back in his wait a second after the last one is out -- before most of them land -- so his body goes with their coming, not their landing.)
#   0    .. "up"    0.60  the tell: he rears up TALL, arms thrown up, mouth wide: the call
#   "up" .. "back"  0.50  one comes (they are half a second apart): he chops his whole body forward and DOWN at Mario -- at its lowest 0.22 s in,
#                         as the Boo has faded in and starts its dive -- and is up again ("back" is "up"'s pose) for the next
#   "last" .. end   1.00  the last one: the same cast (from "last", "up"'s pose), then down into his wait's pose through his watch
def smash_call():
    # (307, Jaysonn: "i dont think we need his arms getting so big. otherwise its fine" -- they grew to 1.7 .. 1.9 times their length, the hands
    # half as big again. His arms now KEEP THEIR OWN SIZE all through: thrown up for the call and down with the cast, as they were)
    UP = pose(wide=0.90, tall=1.18, front=0.96, pitch=-5, rise=85, ahead=-10,
              jaw_up=14, jaw_low=10, tongue=(6, 4, 0, 0), tail=-10, crown_hop=20, **both((0.45, 0.9, 0.1)))
    CAST = pose(wide=1.16, tall=0.84, front=1.08, pitch=22, rise=-35, ahead=55,
                jaw_up=10, jaw_low=18, tongue=(34, 26, 10, -2), tail=16, **both((0.55, -0.55, 0.65)))
    R = pose()
    t_up, t_back, t_last, length = 0.60, 1.10, 1.25, 2.25

    def cast(t0, back):     # the chop from a second on: down by t0 + 0.22, and where it goes after
        return [(t0 + 0.11, mix(UP, CAST, 0.42)), (t0 + 0.22, CAST), (t0 + 0.28, mix(CAST, UP, -0.05))] + back

    score = [(0.00, pose(lap=1.0)), (0.08, pose(lap=1.0)), (0.32, mix(R, UP, 0.6, lap=0.3)), (t_up, UP)]
    score += cast(t_up, [(t_up + 0.40, mix(CAST, UP, 0.78)), (t_back, UP), (t_back + 0.06, UP)])                 # ... and up again
    score += [(t_last - 0.02, UP), (t_last, UP)]
    score += cast(t_last, [(t_last + 0.50, mix(CAST, R, 0.70)), (t_last + 0.78, mix(CAST, R, 0.96)), (length, R)])   # ... and down into his wait
    return dict(name="btelesa_smash_call", length=length, score=score, markers={"up": t_up, "back": t_back, "last": t_last})


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 302 -- THE TORNADOS: he winds himself up and SPINS like a top, whipping up the wind -- and the tornados rise out of the floor as he spins down.
#   0       .. "whirl" 0.60  the tell: he coils back to his right, squat, then whips round to his LEFT (the way the funnels turn), spun out flat by it,
#                            arms flung wide, the tongue streaming out and round behind the turn
#   "whirl" .. end     0.60  the tornados rise (they take 0.6 s): he is at full spin as they break the floor, and spins down as they grow -- two turns in
#                            all, a jolt to a stop facing Mario again (what trails him swings on round), and into his wait's pose
# "whirl" is passed THROUGH, mid-spin (the game does not hold him on it): the two stretches are one motion, the marker only keeps the launch on its beat.
def wind_whirl():
    COIL = pose(wide=1.08, tall=0.90, front=1.05, pitch=4, rise=-20, len_r=1.15, len_l=1.15, hand_r=1.15, hand_l=1.15, jaw_low=4,
                tongue=(8, 4, 0, 0), tongue_side=30, tail=6, tail_side=-20, arm_r=(-0.7, 0.0, -0.7), arm_l=(0.45, 0.0, 0.9))
    # (turning to his left, what hangs off him trails to the right of where it sits: the tongue off his front to his right, his left arm forward,
    # his right arm back, the tail off his back to his left)
    SPIN = pose(wide=1.15, tall=0.84, front=1.15, rise=55, len_r=1.7, len_l=1.7, hand_r=1.35, hand_l=1.35, jaw_up=8, jaw_low=6,
                tongue=(48, 22, 8, 0), tongue_side=-85, tail=22, tail_side=45, crown_hop=6, arm_r=(-1.0, 0.12, -0.35), arm_l=(1.0, 0.12, 0.35))
    # (the stop: he springs tall, and what trailed him swings on round the way he was turning)
    STOP = pose(wide=0.93, tall=1.12, front=0.95, rise=22, len_r=1.3, len_l=1.3, hand_r=1.2, hand_l=1.2, jaw_up=10, jaw_low=8,
                tongue=(16, 8, 2, 0), tongue_side=50, tail=8, tail_side=-30, crown_hop=26, arm_r=(-0.85, 0.2, 0.5), arm_l=(0.85, 0.2, -0.5))
    R = pose()
    t_coil, t_full, t_slow, t_stop, t_whirl, length = 0.22, 0.48, 0.68, 0.98, 0.60, 1.20
    score = [
        (0.00, pose(lap=1.0)), (0.06, pose(lap=1.0)),
        (t_coil, mix(R, COIL, 1.0, lap=0.25)),                                # coiled, to his right
        (0.35, mix(COIL, SPIN, 0.5)),
        (0.44, mix(COIL, SPIN, 0.9)),                                         # (flung out fast, and eased into it: no snap as it gets there)
        (t_full + 0.04, SPIN), (t_slow, SPIN),                                # full spin as the tornados break the floor ("whirl" lies in it)
        (0.84, mix(SPIN, STOP, 0.45, tongue_side=-30)),                       # (the tongue catching him up as he slows)
        (t_stop + 0.03, STOP),                                                # the jolt
        (1.11, mix(STOP, R, 0.78)),
        (length, R),                                                          # ... and his wait's pose, two whole turns on
    ]

    # his turn, drawn as its rate (degrees a second): back to his right into the coil; up to full spin; held; down to a stop a touch past facing
    # Mario; back; still. The full spin's rate is whatever makes the whole of it two turns exactly.
    def turn(top):
        return turn_from_rate([(0.0, 0), (0.06, 0), (0.14, -470), (t_coil, 0), (t_full, top), (t_slow, top), (t_stop, 0), (t_stop + 0.05, -260),
                               (t_stop + 0.10, 0), (t_stop + 0.15, 70), (t_stop + 0.20, 0), (length, 0)])
    lo, hi = 400.0, 4000.0
    for _ in range(60):
        top = 0.5 * (lo + hi)
        if turn(top)(length) < 720.0: lo = top
        else: hi = top
    heading = turn(top)
    return dict(name="btelesa_wind_whirl", length=length, score=score, markers={"whirl": t_whirl},
                curves={"heading": lambda t: heading(t) if t < length - 1e-6 else 720.0})


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 303 -- THE FIREBALLS: the lava balls pop out of his CROWN, so his body is the mortar under it -- he swells up with each charge and is punched
# down by each shot, the crown kicked up off his head.
#   0       .. "ready"  0.60  the tell: he crouches, gathering, then SWELLS tall, leaning at Mario, arms raised -- loaded
#   "ready" .. "again"  0.45  a pop (they are 0.45 s apart): the shot leaves the crown and he is punched DOWN and wide by it (at the bottom a tenth
#                             of a second on), nodding it at Mario, arms slapped down, the crown thrown up off his head; he rebounds and swells for
#                             the next ("again" is "ready"'s pose)
#   "last"  .. end      0.40  the last pop: the same kick (from "last", "ready"'s pose), then down into his wait's pose through his watch
# The kick is a BLOW -- a tenth of a second from loaded to flat -- so this clip is keyed at 60 a second (at 30 a blow is three keys, and jerks).
def fire_pop():
    CROUCH = pose(wide=1.12, tall=0.88, front=1.04, pitch=3, rise=-22, len_r=0.9, len_l=0.9, jaw_low=-2, tail=8, **both((0.75, -0.3, 0.45)))
    # (swollen tall and leaning at Mario his tongue hangs a metre longer: it is lifted off its hang a little, clear of the floor)
    READY = pose(wide=0.94, tall=1.12, front=0.98, pitch=6, rise=25, len_r=1.3, len_l=1.3, hand_r=1.25, hand_l=1.25, jaw_up=4, jaw_low=2,
                 tongue=(12, 8, 2, 0), tail=-8, **both((0.85, 0.55, 0.15)))
    # (nodded forward and squashed, his tongue would swing at the floor: it kicks out and up with the shot)
    KICK = pose(wide=1.18, tall=0.80, front=1.10, pitch=12, rise=-45, len_r=1.45, len_l=1.45, hand_r=1.35, hand_l=1.35, jaw_up=12, jaw_low=14,
                tongue=(18, 12, 4, 0), tail=14, crown_tip=-10, crown_hop=12, **both((0.9, -0.45, 0.25)))
    R = pose()
    t_ready, t_again, t_last, length = 0.60, 1.05, 1.20, 1.60

    def pop(t0, after):     # the kick from a second on: at the bottom by t0 + 0.10, the crown at the top of its hop at t0 + 0.18 -- and where it goes after
        return [(t0 + 0.10, KICK), (t0 + 0.18, mix(KICK, READY, 0.22, crown_hop=75, crown_tip=-6))] + after

    score = [(0.00, pose(lap=1.0)), (0.08, pose(lap=1.0)), (0.30, mix(R, CROUCH, 1.0, lap=0.3)), (t_ready, READY)]
    score += pop(t_ready, [(t_ready + 0.29, mix(KICK, READY, 0.88, crown_hop=22)), (t_ready + 0.36, mix(KICK, READY, 1.06, crown_hop=0)),   # the crown lands as he tops out
                           (t_again, READY), (t_again + 0.06, READY)])
    score += [(t_last - 0.02, READY), (t_last, READY)]
    score += pop(t_last, [(t_last + 0.27, mix(KICK, R, 0.80, crown_hop=18)), (t_last + 0.34, mix(KICK, R, 0.97)), (length, R)])   # ... and down into his wait
    return dict(name="btelesa_fire_pop", length=length, score=score, markers={"ready": t_ready, "again": t_again, "last": t_last}, fps=60)


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 304 -- THE BOMB BOO VOLLEY: the Bomb Boos come out of his MOUTH, one after another -- so he SPITS each one: rears back, blown up full, and
# thrusts it out at Mario.
#   0      .. "spit"   0.70  the tell: he dips, rears BACK and up, blown up like a balloon, arms raised -- a mouthful -- and THRUSTS: lunged at
#                            Mario, squeezed long, jaws thrown wide, the tongue flung out, arms whipped back. The thrust LANDS on "spit", as the
#                            first Boo leaves his mouth (a spit is the cause of what flies, where the fireballs' kick is the effect)
#   "spit" .. "again"  0.40  to the next Boo (they are 0.4 s apart): a touch further, back and full again, and the next thrust -- landing on
#                            "again" ("spit"'s pose) as that Boo leaves
#   "last" .. end      0.50  after the last Boo (from "last", "spit"'s pose): down into his wait's pose through his watch
# Keyed at 60 a second, as the fireballs' clip is: the thrust is a blow.
def boo_spit():
    DIP = pose(wide=1.04, tall=0.95, front=1.02, pitch=5, rise=-12, ahead=12, jaw_low=3, **both((0.9, -0.15, 0.4)))
    # (he is seen from below: reared back more than a few degrees his eyes go out of sight -- he draws BACK and UP instead, and swells)
    READY = pose(wide=1.22, tall=1.10, front=1.18, pitch=-5, rise=32, ahead=-48, len_r=1.25, len_l=1.25, hand_r=1.2, hand_l=1.2, jaw_up=-2, jaw_low=-3,
                 tongue=(6, 4, 0, 0), tail=10, **both((0.8, 0.5, -0.1)))
    # (lunged and tipped at Mario his tongue would swing at the floor: it is flung out and up with the spit)
    THRUST = pose(wide=0.90, tall=0.94, front=1.20, pitch=15, rise=-10, ahead=72, len_r=1.5, len_l=1.5, hand_r=1.3, hand_l=1.3, jaw_up=14, jaw_low=22,
                  tongue=(40, 26, 10, 0), tail=-14, crown_tip=8, **both((0.75, -0.2, -0.75)))
    R = pose()
    t_spit, t_again, t_last, length = 0.70, 1.10, 1.30, 1.80

    def thrust(t1):         # the thrust that LANDS at a second: back and full 0.2 s before it, a slow start, most of the way in the last 0.09 s
        return [(t1 - 0.20, READY), (t1 - 0.09, mix(READY, THRUST, 0.30)), (t1, THRUST)]

    score = [(0.00, pose(lap=1.0)), (0.08, pose(lap=1.0)), (0.24, mix(R, DIP, 1.0, lap=0.3))]
    score += thrust(t_spit)                                                   # the first Boo
    score += [(t_spit + 0.05, mix(THRUST, READY, -0.05))]                     # a touch further ...
    score += thrust(t_again) + [(t_again + 0.06, THRUST)]                     # ... back, full, and the next (held a moment past the marker)
    score += [(t_last - 0.02, THRUST), (t_last, THRUST)]
    score += [(t_last + 0.05, mix(THRUST, READY, -0.05)), (t_last + 0.30, mix(THRUST, R, 0.75)), (t_last + 0.42, mix(THRUST, R, 0.96)), (length, R)]   # ... and down into his wait
    return dict(name="btelesa_boo_spit", length=length, score=score, markers={"spit": t_spit, "again": t_again, "last": t_last}, fps=60)


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 305 -- THE BOO CIRCLE: he STIRS the ring up -- his whole body swung round once in a circle, as a spoon round a pot -- and throws it OPEN about
# Mario. (The ring closes over the eight seconds after, with him back in his wait or at his next move: his body goes with its coming.)
#   0      .. "ring"  0.80  the tell: he tips to his left and swings ROUND -- forward (low, at Mario), to his right, back -- his arms see-sawing,
#                           the tongue and the tail trailing the swing; as it comes round he is drawn back and gathered small; then he bursts
#                           OPEN -- big all round, arms flung wide and up -- landing on "ring", as the Boos appear about Mario
#   "ring" .. end     0.50  his watch: a touch further, then down into his wait's pose
# The swing is not in the poses: it is a lean that goes ROUND (which way he leans, drawn as its rate, and how much), laid over the score's curves.
def ring_stir():
    STIR = pose(wide=1.08, tall=0.94, front=1.04, pitch=6, rise=-8, len_r=1.3, len_l=1.3, hand_r=1.2, hand_l=1.2, jaw_up=4, jaw_low=5,
                tongue=(14, 8, 2, 0), tail=6, **both((0.95, 0.0, 0.2)))
    GATHER = pose(wide=0.90, tall=1.05, front=0.94, pitch=0, rise=22, ahead=-38, len_r=0.95, len_l=0.95, jaw_up=-2, jaw_low=-3,
                  tongue=(6, 4, 0, 0), tail=10, **both((0.6, -0.3, 0.4)))
    OPEN = pose(wide=1.22, tall=1.10, front=1.06, pitch=5, rise=50, ahead=28, len_r=1.8, len_l=1.8, hand_r=1.5, hand_l=1.5, jaw_up=14, jaw_low=14,
                tongue=(24, 16, 6, 0), tail=-12, crown_hop=28, **both((0.8, 0.7, -0.1)))
    R = pose()
    t_stir, t_gather, t_ring, length = 0.24, 0.66, 0.80, 1.30
    score = [
        (0.00, pose(lap=1.0)), (0.06, pose(lap=1.0)),
        (t_stir, mix(R, STIR, 1.0, lap=0.2)), (0.50, STIR),
        (t_gather, GATHER),
        (t_gather + 0.06, mix(GATHER, OPEN, 0.22)),                           # a slow start ...
        (t_ring, OPEN),                                                       # ... and open as the ring appears
        (t_ring + 0.06, mix(OPEN, GATHER, -0.05)),
        (t_ring + 0.30, mix(OPEN, R, 0.74)), (t_ring + 0.42, mix(OPEN, R, 0.96)), (length, R),
    ]
    base = curves(score)
    # which way he leans (0 = at Mario, 90 = to his right, 180 = back), drawn as its rate -- it ends at 180: drawn back, as he gathers -- and how
    # much of the lean there is (none at the start, none once he has gathered)
    turn = turn_from_rate([(0.0, 0), (0.08, 0), (0.22, 420), (0.42, 760), (0.58, 620), (t_gather + 0.04, 0), (length, 0)])
    # (the swing WIDENS as it goes -- under half of it as he first tips to his left, all of it as he comes round at Mario: the game cross-fades into
    # a clip over a quarter second, and a clip that is far from his wait's pose as that ends is caught up with, then let go: a hitch in its speed)
    much = pchip([(0.0, 0), (0.05, 0), (0.22, 0.42), (0.40, 1), (0.52, 1), (t_gather + 0.02, 0.25), (t_gather + 0.10, 0), (length, 0)])

    def c(t, lag=0.0): return much(t) * math.cos(math.radians(180.0 - turn(length) + turn(t) - lag))

    def s(t, lag=0.0): return much(t) * math.sin(math.radians(180.0 - turn(length) + turn(t) - lag))

    def plus(part, *offsets):     # a tuple part of the score's, with an offset a number of it added
        return lambda t: tuple(a + f(t) for a, f in zip(base[part](t), offsets))

    nil = lambda t: 0.0
    swing = {
        # (he is seen from below: tipped back more than 6 degrees his eyes go out of sight, so the lean is about a forward tip, and a third less of
        # it at the back of the circle than at the front)
        "pitch": lambda t: base["pitch"](t) + 9.5 * (c(t) + 0.35 * min(0.0, c(t)) ** 2), "roll": lambda t: base["roll"](t) + 18.0 * s(t),
        # (he goes where he leans: a circle a metre forward and back, 1.3 m side to side, lower at Mario's side of it)
        "ahead": lambda t: base["ahead"](t) + 75.0 * c(t), "aside": lambda t: base["aside"](t) - 100.0 * s(t), "rise": lambda t: base["rise"](t) - 22.0 * c(t),
        # (the arms see-saw: the one on the side he leans to goes down, the other up; both reach the way he leans)
        "arm_r": plus("arm_r", nil, lambda t: -0.6 * s(t), lambda t: 0.4 * c(t)), "arm_l": plus("arm_l", nil, lambda t: 0.6 * s(t), lambda t: 0.4 * c(t)),
        # (the tongue is the spoon: out at Mario at the front of the circle -- which also keeps it off the floor as he tips at him -- swung to each
        # side as he passes it, hanging at the back; it trails the lean by a twelfth of a turn, as the tail does on his other side)
        "tongue_side": lambda t: base["tongue_side"](t) + 45.0 * s(t, 30.0),
        "tongue": plus("tongue", lambda t: 14.0 * c(t, 30.0), lambda t: 9.0 * c(t, 30.0), lambda t: 3.0 * c(t, 30.0), nil),
        "tail_side": lambda t: base["tail_side"](t) - 26.0 * s(t, 30.0), "crown_tip": lambda t: base["crown_tip"](t) + 6.0 * c(t, 30.0),
    }
    return dict(name="btelesa_ring_stir", length=length, score=score, markers={"ring": t_ring}, curves=swing, fps=60)


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 306 -- THE FREEZE BREATH: he fills himself to bursting, and BLOWS himself empty.
#   0       .. "blow"   0.70  the tell: he rears back and up, swelling as he draws it in -- jaws wide, his tongue sucked up into his mouth with
#                             the air, then the mouth clamped shut on it, cheeks full (the casino spit's own drawn breath, on a bigger bag) --
#                             and lunges, tipped at the floor before him, the mouth bursting open: landing on "blow" as the cold leaves it,
#                             and the cold blows his tongue back out of him
#   "blow"  .. "spent"  1.60  the sweep: his cheeks go down as it leaves him (1.28 wide to 0.86), and he TREMBLES with the strain of it, harder as
#                             he empties (11 times a second) -- arms thrown back, the crown rattling, the tongue streaming out along the cold
#                             and fluttering in it
#   "spent" .. end      0.30  his watch: spent, he sags, and comes up into his wait's pose
# HIS MOUTH IS THE ATTACK'S REACH: the cold leaves from his mouth (the tongue's root) every frame, and is aimed by its height as it starts. So from
# "blow" to "spent" the mouth is KEPT where the old pose (the casino's spit, held at its 50th frame) had it -- his body moves under it as it empties
# -- and the breath sweeps the floor it always swept.
MOUTH = (158.5, 17.3)         # his mouth from his body joint as he blows (jaws wide), rig units: ahead of it (the rig's rest), above it (read off
#                               the drive: with the rest's 85.6 the mouth rose 0.10 m through the blow as his height went down under it)


def mouth_at(v):
    """Where a pose's parts put his mouth: (ahead, up) of where his body joint hangs in his wait, rig units."""
    p = math.radians(v["pitch"])
    return (v["ahead"] + v["front"] * MOUTH[0] * math.cos(p) + v["tall"] * MOUTH[1] * math.sin(p),
            v["rise"] + v["tall"] * MOUTH[1] * math.cos(p) - v["front"] * MOUTH[0] * math.sin(p))


def breath_blow():
    # (he gasps: the jaws wider, the tongue starting up into his mouth with the air, the arms out -- gently: the game is still fading in from his wait)
    DRAW = pose(wide=1.10, tall=1.05, front=1.06, pitch=-3, rise=16, ahead=-22, len_r=1.2, len_l=1.2, jaw_up=10, jaw_low=4,
                tongue=(8, 6, 2, 0), tongue_len=0.86, tail=6, **both((0.9, 0.3, 0.35)))
    # (FULL is the casino spit's own drawn breath -- the mouth SHUT on it, 50 degrees up from where his wait hangs it, the tongue drawn right in --
    # on a bigger bag, risen, the arms flung up and back. The tongue's root is turned so that it comes out along the cold as the jaw drops under it)
    FULL = pose(wide=1.30, tall=1.12, front=1.14, pitch=-5, rise=42, ahead=-58, len_r=1.3, len_l=1.3, hand_r=1.2, hand_l=1.2, jaw_up=-2, jaw_low=-50,
                tongue=(-30, 16, 6, 0), tongue_len=0.05, tail=12, crown_hop=8, **both((0.85, 0.5, -0.4)))
    BRIM = mix(FULL, FULL, 0.0, wide=1.34, tall=1.13, front=1.16, rise=46)    # (the held beat: still filling, to the brim)
    # (tipped at the floor before him, where the cold goes; the tongue lies out along the cold, clear of the floor)
    # (rise, ahead and aside here are what puts his mouth where the old pose had it -- read off the drive, attack300.gd's breath line)
    BLOW = pose(wide=1.28, tall=1.06, front=1.10, pitch=14, rise=9.2, ahead=34.7, aside=-14, len_r=1.45, len_l=1.45, hand_r=1.25, hand_l=1.25,
                jaw_up=16, jaw_low=20, tongue=(46, 16, 6, 0), tail=-12, crown_tip=6, **both((0.8, -0.1, -0.8)))
    # (the lower jaw carries the tongue's root -- the mouth -- so it stays as it is through the blow: the upper one sinks. Emptied and still tipped
    # at the floor, his tongue would swing down at it: it stays out)
    SPENT = mix(BLOW, BLOW, 0.0, wide=0.86, tall=0.95, len_r=1.1, len_l=1.1, hand_r=1.0, hand_l=1.0, jaw_up=8,
                tongue=(32, 12, 4, 0), tail=6, crown_tip=12, **both((0.9, -0.4, 0.2)))
    R = pose()
    t_draw, t_full, t_brim, t_blow, t_spent, length = 0.26, 0.46, 0.54, 0.70, 2.30, 2.60
    score = [
        (0.00, pose(lap=1.0)), (0.06, pose(lap=1.0)),
        (t_draw, mix(R, DRAW, 1.0, lap=0.25)),
        (t_full, FULL), (t_brim, BRIM),                                       # full, the mouth shut on it: a held beat, still filling ...
        (t_blow - 0.08, mix(BRIM, BLOW, 0.30, tongue_len=0.16)),
        (t_blow, mix(BLOW, BLOW, 0.0, tongue_len=0.45)),                      # ... and the lunge, the mouth bursting open: landing as the cold leaves
        (t_blow + 0.05, mix(BLOW, BLOW, 0.0, tongue_len=0.62)),               # (the cold blows his tongue out of him: it is still coming as the cold starts)
        (t_blow + 0.25, mix(BLOW, SPENT, 0.10)),
        (t_blow + 0.55, mix(BLOW, SPENT, 0.30)),                              # (he empties slowly at first, as a full bag does, then faster)
        (t_blow + 1.10, mix(BLOW, SPENT, 0.68)),
        (t_spent, SPENT),
        (t_spent + 0.10, mix(SPENT, R, 0.10, rise=-10, tongue=(32, 12, 4, 0))),   # spent: he sags (the tongue still out, off the floor) ...
        (t_spent + 0.24, mix(SPENT, R, 0.90)), (length, R),                   # ... and comes up into his wait
    ]
    base = curves(score)
    parts = lambda t: {k: base[k](t) for k in ("pitch", "ahead", "rise", "front", "tall")}
    target = mouth_at(parts(t_blow))

    def keep(i):    # how far the mouth has strayed (0: ahead, 1: up) from where it was at "blow" -- made up through the blow, and let go after it
        def f(t):
            if t <= t_blow: return 0.0
            k = 1.0 if t <= t_spent else max(0.0, 1.0 - (t - t_spent) / 0.2)
            return (target[i] - mouth_at(parts(min(t, t_spent)))[i]) * k * k * (3.0 - 2.0 * k)
        return f

    # the strain: how much he trembles (none as the cold starts, most as he empties), and the tongue's flutter in the cold (most as it starts)
    strain = pchip([(0.0, 0), (t_blow, 0), (t_blow + 0.2, 0.45), (t_spent - 0.15, 1.0), (t_spent, 0.7), (t_spent + 0.1, 0), (length, 0)])
    gale = pchip([(0.0, 0), (t_blow - 0.03, 0), (t_blow + 0.12, 1.0), (t_spent - 0.3, 0.55), (t_spent + 0.05, 0), (length, 0)])

    def shake(amount, hz, phase=0.0, of=strain): return lambda t: amount * of(t) * math.sin(2.0 * math.pi * hz * (t - t_blow) + phase)

    def plus(part, *offsets): return lambda t: tuple(a + f(t) for a, f in zip(base[part](t), offsets))

    def add(part, f): return lambda t: base[part](t) + f(t)

    nil = lambda t: 0.0
    blow = {
        "ahead": add("ahead", keep(0)), "rise": add("rise", keep(1)),
        "roll": add("roll", shake(1.3, 11.0)), "crown_tip": add("crown_tip", shake(4.0, 11.0, 1.3)), "tail": add("tail", shake(4.0, 11.0, 2.1)),
        "arm_r": plus("arm_r", nil, shake(0.05, 11.0, 0.6), nil), "arm_l": plus("arm_l", nil, shake(0.05, 11.0, 0.6), nil),
        "tongue_side": add("tongue_side", shake(5.0, 6.0, 0.0, gale)),
        "tongue": plus("tongue", shake(3.0, 6.0, 1.0, gale), shake(4.0, 6.0, -0.8, gale), shake(4.0, 6.0, -2.4, gale), nil),
    }
    return dict(name="btelesa_breath_blow", length=length, score=score, markers={"blow": t_blow, "spent": t_spent}, curves=blow, fps=60)


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 314 -- THE STAR's RAM: he coils, and hurls himself along the floor like a shell.
#   0      .. "wind"   0.50  the tell (the lane lights): he draws back and up, coiling -- squat and wide, the arms flung up, the jaws opening
#   "wind" .. "ram"    0.32  he is off: the whole body thrown long and narrow (in a fifth of a second), tipped at where he goes, the jaws wide,
#                            the arms swept back along his sides, the tail straight out behind -- and the tongue blown back along his left cheek
#                            a little after the rest of him
#   "ram"  .. "again"  0.60  the run (a loop: "again" is "ram"'s pose): he shudders with the speed -- the tongue, the tail and the arms fluttering
#                            in the wind of it (two beats of the flutter to the loop, so it joins itself)
#   "again" .. end     0.60  the run goes on a fifth of a second more (the loop's seam is never at its end), then out of it: up into his wait's pose
# HE RAMS LOW -- the game hangs him with his underside just over the floor -- so nothing of him may hang under his body: the tongue never drops
# (his wait's own hangs 7 m), and the tail stays up.
def ram():
    # (gently at first: the game is still fading in from his wait. The tongue starts up out of its hang at once -- he is low over the floor)
    # (coiled, the tongue is up out of its hang and out to his LEFT, its end curled up -- out at Mario it stood before his eyes, seen from the floor)
    COIL = pose(wide=1.16, tall=1.10, front=0.84, pitch=-4, rise=22, ahead=-70, len_r=1.25, len_l=1.25, hand_r=1.2, hand_l=1.2, jaw_up=8, jaw_low=6,
                tongue_to=(0.85, -0.25, 0.60, 1.0, -0.10, 0.25, 0.95, 0.20, -0.10, 0.70, 0.45, -0.25), tail=16, crown_tip=-6, **both((0.75, 0.75, 0.1)))
    # (the run: the tongue out of the left of his mouth and blown back, standing off his cheek like a scarf -- level, a little over his mouth)
    RAM = pose(wide=0.86, tall=0.88, front=1.36, pitch=9, rise=0, ahead=45, len_r=1.5, len_l=1.5, hand_r=1.15, hand_l=1.15, jaw_up=20, jaw_low=16,
               tongue_to=(1.0, 0.0, 0.30, 1.0, 0.10, -0.20, 0.80, 0.15, -0.75, 0.60, 0.10, -1.0), tail=14, crown_tip=-14, **both((0.45, 0.12, -0.9)))
    R = pose(tongue_to=HANG)
    # (the run goes on as it is for a fifth of a second past "again": the game carries him back from wherever he is past it by the loop's own
    # length, so the loop joins itself exactly -- nothing of the way out of it is ever shown in the run)
    t_wind, t_long, t_ram, t_again, t_out, length = 0.50, 0.70, 0.82, 1.42, 1.62, 2.02
    # (his body is long a fifth of a second after he is off; his tongue is blown back a little after it -- "ram" is where it has come to rest)
    late = lambda k: mix(COIL, RAM, k)["tongue_to"]
    score = [
        (0.00, mix(R, R, 0.0, lap=1.0)), (0.06, mix(R, COIL, 0.04, lap=1.0)),
        (0.26, mix(R, COIL, 0.62, lap=0.2)),
        (t_wind - 0.08, COIL), (t_wind, mix(COIL, COIL, 0.0, rise=26, ahead=-78)),                 # coiled: a held beat, still drawing back ...
        (t_wind + 0.08, mix(COIL, RAM, 0.30, tongue_to=late(0.12))),
        (t_long - 0.04, mix(COIL, RAM, 0.94, front=1.44, wide=0.82, tongue_to=late(0.50))),         # ... and off: a hair past long ...
        (t_long, mix(RAM, RAM, 0.0, tongue_to=late(0.66))),
        (t_ram, RAM), (t_again, RAM), (t_out, RAM),                                                 # ... into the run
        (t_out + 0.12, mix(RAM, R, 0.30)),
        (t_out + 0.30, mix(RAM, R, 0.90)), (length, R),
    ]
    base = curves(score)
    # the wind of it: none before he is off, all of it through the run, none as he comes out of it. Two beats to the loop: it joins itself.
    wind = pchip([(0.0, 0), (t_wind + 0.06, 0), (t_ram, 1.0), (t_out, 1.0), (t_out + 0.15, 0), (length, 0)])
    hz = 2.0 / (t_again - t_ram)

    def flutter(amount, phase=0.0, k=1.0): return lambda t: amount * wind(t) * math.sin(2.0 * math.pi * hz * k * (t - t_ram) + phase)

    def plus(part, *offsets): return lambda t: tuple(a + f(t) for a, f in zip(base[part](t), offsets))

    def add(part, f): return lambda t: base[part](t) + f(t)

    nil = lambda t: 0.0
    run = {
        # (the tongue's flutter: a wave running down it -- each joint a little later than the one before, more of it toward the tip -- up and down)
        "tongue_to": plus("tongue_to", nil, flutter(0.03, 0.0), nil, nil, flutter(0.06, -1.0), nil, nil, flutter(0.10, -2.0), flutter(0.04, -2.0),
                          nil, flutter(0.13, -3.0), flutter(0.05, -3.0)),
        "tail": add("tail", flutter(4.0, 1.4)), "tail_side": add("tail_side", flutter(6.0, 0.3)),
        "arm_r": plus("arm_r", nil, flutter(0.06, 0.5), nil), "arm_l": plus("arm_l", nil, flutter(0.06, 2.1), nil),
        # (his body rocks once to the loop, and breathes twice)
        "crown_tip": add("crown_tip", flutter(3.0, 1.0)), "roll": add("roll", flutter(1.6, 0.0, 0.5)),
        "tall": add("tall", flutter(0.012, 0.0, 1.0)),
    }
    return dict(name="btelesa_ram", length=length, score=score, markers={"wind": t_wind, "ram": t_ram, "again": t_again}, curves=run, fps=60)


# ------------------------------------------------------------------------------------------------------------------------------------------------
# 315 -- THE GIANT's TONGUE: he rears it up like a whip, and SLAMS it down flat across the floor.
#   0      .. "rear"   0.60  he rears: drawn back and up, swelling tall, the jaws opening, the tongue lifted out of its hang and held up like a
#                            whip, off to his left (to his left: straight up it stood before his eyes, seen from the floor)
#   "rear" .. "down"   0.16  the slam: he throws himself at the floor, the jaws wide, the arms flung out, and the tongue comes over the top and
#                            down -- its first joint climbing from his mouth to the floor, the rest of it laid dead level along the floor before him
#   "down" .. "again"  0.44  he lifts it: back up into the rear ("again" is "rear"'s pose: the next slam starts from it)
#   "again" .. end     0.40  out of it: down into his wait's pose
# The game holds him on "down" while the tongue lies (and turns him, for the sweep), and it is the game that makes the tongue LONG as it comes
# down (SmsTongueStretch) -- here it is its own length. Level means level: the tongue's joints are pointed in his own upright frame (tongue_to),
# whatever his body's tip does over them, so the game can lay it on the floor by how high it hangs him.
GIANT_SLANT = -24.0           # degrees under level the first joint of the lying tongue slants, from his mouth to the floor: UNDER none -- it
#                               climbs. He hangs LOW beside the rock, his mouth under the level of the floor, and looks over its edge: the fight's
#                               camera looks down at the floor from high behind Mario, and a giant hung over the floor (as this clip first had him,
#                               the tongue slanting 38 degrees DOWN to it) had everything but his chin above the picture's top edge


GIANT_MOUTH_OUT = 0.75                      # 315b: how far the reared tongue's root is turned from straight up to straight out of his mouth (0 to 1)
GIANT_MOUTH_FALLOFF = (1.0, 0.6, 0.2, 0.0)  # ...and how much of that each of its four joints takes, root first (the tip still climbs)


def under_body(d, wide, tall, front, pitch):
    """A direction (to his left, up, forward) as it must be AIMED to come out as `d` on him: his body's squash and stretch (its girth, height and
    depth, along its own tipped axes) lies over everything it carries, his tongue with it -- a tongue aimed level under a squashed, tipped body
    comes out drooping. (His roll is taken as none.)"""
    p = math.radians(pitch)
    f = (-math.sin(p), math.cos(p)); u = (math.cos(p), math.sin(p))          # his body's own forward and up, as (up, forward)
    a = (d[1] * f[0] + d[2] * f[1]) / front; b = (d[1] * u[0] + d[2] * u[1]) / tall
    return (d[0] / wide, a * f[0] + b * u[0], a * f[1] + b * u[1])


def giant_tongue():
    s, c = math.sin(math.radians(GIANT_SLANT)), math.cos(math.radians(GIANT_SLANT))
    UP0 = (0.55, 0.80, 0.35, 0.35, 1.0, 0.0, 0.12, 1.0, -0.15, -0.08, 0.95, 0.15)
    # (315b: the reared tongue came up straight across his face and eye. Its first joints are now turned toward straight OUT of his mouth, the
    # root most, so it leaves the mouth forward and only then climbs. GIANT_MOUTH_OUT 0 = as 315 had it)
    OUT_OF_MOUTH = (0.20, 0.10, 1.0)
    UP = ()
    for j in range(4):
        w = GIANT_MOUTH_OUT * GIANT_MOUTH_FALLOFF[j]
        v = [UP0[3 * j + i] * (1.0 - w) + OUT_OF_MOUTH[i] * w for i in range(3)]
        n = math.sqrt(sum(x * x for x in v)) or 1.0
        UP += tuple(x / n for x in v)
    # (he LEANS over the arena all through it, looking down at Mario: tipped forward his eyes are lower on him, and in the picture)
    down = dict(wide=1.10, tall=0.90, front=1.12, pitch=22)
    # (the lying part is aimed a hair under level, 0.74 degrees: thinned to half across itself -- tongue_out_thick -- about its second joint's own
    # line, which is a degree and a half off the line to the next joint, it comes out that much over where it is aimed. Read off the baked clip)
    lie = (0.0, -math.tan(math.radians(0.74)), 1.0)
    FLAT = sum((under_body(d, **down) for d in ((0.0, -s, c), lie, lie, lie)), ())
    REAR = pose(wide=1.06, tall=1.08, front=0.96, pitch=14, rise=12, ahead=-40, len_r=1.3, len_l=1.3, hand_r=1.2, hand_l=1.2, jaw_up=14, jaw_low=10,
                tongue_to=UP, tail=12, crown_tip=-6, **both((0.8, 0.8, 0.0)))
    HELD = mix(REAR, REAR, 0.0, rise=16, ahead=-48)                           # (the held beat: still drawing back)
    # (the arms flung out and UP: he hangs low beside the rock, and thrown down his hands would be in it when he turns far to a side. The
    # tongue's outer part, which the game stretches across the arena, is half as thick and half as wide: stretched, a thing thins)
    DOWN = pose(rise=-6, ahead=40, len_r=1.3, len_l=1.3, hand_r=1.2, hand_l=1.2, jaw_up=18, jaw_low=24,
                tongue_to=FLAT, tongue_out_thick=0.5, tongue_out_wide=0.5, tail=-10, crown_tip=10, **down, **both((0.7, 0.9, 0.0)))
    R = pose(tongue_to=HANG)
    # (the tongue out before him, on its way up into the rear and down out of it: hung, it points down, and reared, up -- drawn straight from
    # the one to the other its joints' lines pass through nothing at all halfway, and the tongue flips over in a frame)
    OUT = (0.20, 0.30, 1.0, 0.15, 0.20, 1.0, 0.10, 0.15, 1.0, 0.0, 0.25, 1.0)
    t_rear, t_down, t_again, length = 0.60, 0.76, 1.20, 1.60
    score = [
        # (he hardly moves for the first quarter second: the game is still fading in from his wait, and a tongue far from its hang as that
        # ends is caught up with and then let go -- a jolt in its speed)
        (0.00, mix(R, R, 0.0, lap=1.0)), (0.10, mix(R, REAR, 0.04, lap=1.0)),
        (0.26, mix(R, REAR, 0.22, lap=0.3, tongue_to=mix(R, pose(tongue_to=OUT), 0.22)["tongue_to"])),
        (0.41, mix(R, REAR, 0.72, tongue_to=OUT)), (0.55, REAR), (t_rear, HELD),
        (t_rear + 0.06, mix(HELD, DOWN, 0.28)), (t_down - 0.03, mix(HELD, DOWN, 0.90)), (t_down, DOWN),
        (t_down + 0.14, mix(DOWN, HELD, 0.25)), (t_down + 0.32, mix(DOWN, HELD, 0.86)), (t_again, HELD),
        (t_again + 0.17, mix(HELD, R, 0.45, tongue_to=OUT)), (t_again + 0.34, mix(HELD, R, 0.93)), (length, R),
    ]
    return dict(name="btelesa_giant_tongue", length=length, score=score, markers={"rear": t_rear, "down": t_down, "again": t_again}, fps=60)


CLIPS = [walls_clap, walls_chomp, walls_jolt, smash_call, wind_whirl, fire_pop, boo_spit, ring_stir, breath_blow, ram, giant_tongue]


def write(make):
    d = make()
    c = curves(d["score"])
    c.update(d.get("curves", {}))                                             # (302: a part drawn some other way than through the score's poses)
    fps = d.get("fps", FPS)                                                   # (303: a clip with a blow in it -- a tenth of a second long -- is keyed twice as fine)
    n = int(round(d["length"] * fps))
    keys = [key_at(i / fps, c) for i in range(n + 1)]
    script = {"name": d["name"], "length": d["length"], "fps": fps, "loop": False, "base_clip": WAIT_CLIP, "base_frame": 0, "quiet_readback": True,
              "markers": d["markers"], "keys": keys}
    out = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "assets", "Sms", "Rematch", "Anims", d["name"] + ".pose.json"))
    os.makedirs(os.path.dirname(out), exist_ok=True)
    with open(out, "w", newline="\n") as f:
        json.dump(script, f, separators=(",", ":"))
        f.write("\n")
    print("%s: %d keys over %.2f s, markers %s -> %s" % (d["name"], len(keys), d["length"], d["markers"], out))


def main():
    want = sys.argv[1:]
    made = 0
    for make in CLIPS:
        name = make()["name"]
        if want and name not in want: continue
        write(make); made += 1
    if made == 0: sys.exit("no clip named %s (there are: %s)" % (want, ", ".join(m()["name"] for m in CLIPS)))


if __name__ == "__main__":
    main()
