"""lookabout_curves.py -- SMS 207 / 296: Mario's "where am I?" look-about (the rematch intro's ma_lookabout) written as MOTION CURVES.

King Boo's laugh rings out from nowhere and Mario looks about for it, 2.0 s, before King Boo surfaces (SmsRematchIntro: the look-about's slot is the clip's
length, and the music's cue is counted from its first frame -- LENGTH is not free). 207 built it from curves after the game's idle: the head leads, the
chest follows, the arms swing -- on a body that never moved. 296 (Jaysonn, of 295's snatch: "that looks so good ... give that expression to the look
around and battle stance animations also"): the WHOLE BODY looks about now, all of it in the clip, with 295's baker tools (tools/anim/bake_anim.gd: the
legs solved onto the floor under a centre that crouches and shifts, the head's gaze held in the world, the upper arms pointed). The beats:

  0.00  the START    the laugh: he jolts -- a quick duck, the shoulders hunched, the hands snatched up in front of him
  0.16  RIGHT!       the head WHIPS round to his right and up (the body has not caught up), the chest and the hips after it; he steps the RIGHT foot out
                     and back onto it, pulled away from the sound, the left heel peeling; the left forearm up across him, the right arm out behind for balance
  0.52  ...          a beat: a second look that way, higher (the head back a little, and round and up again)
  0.78  LEFT         slower, searching: the head sweeps through the front (dipping) and round to his left, the weight rolls across onto the left leg --
                     the LEFT foot steps out, the right heel peels and its toe turns in -- and he PEERS, leaning into it, the right forearm up now
  1.30  ...          a beat: he peers down and out that way, and up off it
  1.52  the FRONT    he straightens and backs off it, the head coming round to the front and up -- where? -- the feet stepping back in under him (left,
                     then right), the hands dropping: the idle again by the last frame, so the stance's drop-in starts from it on the cut

RIGHT first, because of where the camera is: after the snatch its side camera is 7 m off his RIGHT and glides round that side onto the look-about's camera in
front of him through the first 0.9 s (SmsFluddSnatch.HandoverSeconds) -- his face turns TO it as it comes in, and the look to his left plays to the camera in
front. (The other way round the first look showed the back of his head.)

No whole-body spin (199 / 207, Jaysonn: no shrug, no head cock): the heading stays put -- the head leads every turn, the chest follows a beat later with
less of it, the hips with less still, and the FEET do the rest by stepping. No roll on the head (the gaze is a yaw and a pitch in the world). The two arms
are keyed apart: never the same pose on the same frame.

Edit the numbers, run this file from the project root (python tools/anim/lookabout_curves.py), then bake:
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Mario/Anims/ma_lookabout.pose.json res://assets/Mario/Anims/ma_lookabout.tres
What goes WITH these times: the clip's SOUNDS -- his four steps -- in SmsMarioSound.PortClips["ma_lookabout"] (a frame there = a time here x 60); the clip
owns his feet while it plays (SmsRematchIntro.ClipsOwnFeet sets Mario.SmsDemoOwnFeet: the idle's foot IK would lay a peeled heel flat).
A key every frame (30 a second) so the baker's cubic has nothing to overshoot. Angles in degrees, lengths in the rig's units (he stands 145 to the cap's
top; his ankles are 36 apart). Axes: "up" + = turn to HIS left; "left" + = nod / tip forward (- = look up / lean back); "forward" + = roll toward his left
shoulder. An arm is a DIRECTION for the upper arm -- (out from his middle, up, forward) -- and an elbow bend on top of the idle's (+ = more bent, on either
arm). A foot is where its ankle is from the idle's place -- (to his left, up, forward) -- its toes turned (yaw, + = to his left) and tipped (pitch, + =
toes down / the heel up).
"""
import json, math, os, sys

LENGTH = 2.0       # s -- SmsRematchIntro plays the clip at its own pace (LookKeepsPace) and takes the music cue's trim out of King Boo's laugh first
FPS = 30
# the steps: (the foot leaves the floor, lands)
R_OUT = (0.24, 0.40)    # the right foot out and back, onto it
L_OUT = (0.98, 1.13)    # the left foot out as the weight comes across
L_IN = (1.54, 1.68)     # ...and back in under him
R_IN = (1.70, 1.84)     # the right after it


def clamp01(u): return 0.0 if u < 0.0 else 1.0 if u > 1.0 else u
def smooth(u): u = clamp01(u); return u * u * (3.0 - 2.0 * u)
def ramp(t, a, b): return smooth((t - a) / (b - a)) if b > a else (1.0 if t >= a else 0.0)
def arc(t, s): u = (t - s[0]) / (s[1] - s[0]); return math.sin(math.pi * u) if 0.0 < u < 1.0 else 0.0        # a step's lift: 0 on the floor, 1 at its top


def pchip(points):
    """A monotone cubic through (x, y) points -- Fritsch-Carlson tangents, zero tangents at the ends (the motion starts and stops at rest). Returns f(x)."""
    xs = [float(p[0]) for p in points]; ys = [float(p[1]) for p in points]; n = len(xs)
    for i in range(n - 1): assert xs[i + 1] > xs[i], ("keys out of order", points[i], points[i + 1])
    h = [xs[i + 1] - xs[i] for i in range(n - 1)]; d = [(ys[i + 1] - ys[i]) / h[i] for i in range(n - 1)]
    m = [0.0] * n
    for i in range(1, n - 1):
        if d[i - 1] * d[i] <= 0: m[i] = 0.0
        else:
            w1 = 2 * h[i] + h[i - 1]; w2 = h[i] + 2 * h[i - 1]
            m[i] = (w1 + w2) / (w1 / d[i - 1] + w2 / d[i])
    def f(x):
        if x <= xs[0]: return ys[0]
        if x >= xs[-1]: return ys[-1]
        i = 0
        while x > xs[i + 1]: i += 1
        t = (x - xs[i]) / h[i]; t2 = t * t; t3 = t2 * t
        return (2 * t3 - 3 * t2 + 1) * ys[i] + (t3 - 2 * t2 + t) * h[i] * m[i] + (-2 * t3 + 3 * t2) * ys[i + 1] + (t3 - t2) * h[i] * m[i + 1]
    return f


E = LENGTH
# ---------------------------------------------------------------------------------------------------------------- the gaze (the head, in the world)
# the yaw (+ = to his left): a beat while the laugh registers, WHIPPED to his right (past it, and back), a second look that way; the slower sweep round to
# his left (past it, and back), a drift; the front, a hair past it
LOOK_YAW = pchip([(0.00, 0), (0.16, 0), (0.40, -78), (0.52, -69), (0.63, -75), (0.76, -64), (1.26, 80), (1.38, 73), (1.52, 68), (1.80, -3), (1.90, 0), (E, 0)])
# the pitch, + = UP: ducked by the laugh, up to his right (it seems to come from above) and up again in the beat there -- a second look, higher --,
# dipping as the head sweeps through the front, level to his left and PEERING down and out in the beat there, and UP at the front -- where is it?
LOOK_PITCH = pchip([(0.00, 0), (0.09, -12), (0.40, 11), (0.52, 6), (0.64, 14), (0.76, 7), (1.00, -7), (1.26, 3), (1.37, -4), (1.50, 3), (1.76, 10), (1.92, 0), (E, 0)])

# ---------------------------------------------------------------------------------------------------------------- the body
# the chest's turn: after the head by about 0.15 s, 40 % of its turn; the hips' (the waist over the planted feet) after that with less
CHEST_YAW = pchip([(0.00, 0), (0.22, 0), (0.58, -30), (0.80, -26), (1.38, 32), (1.54, 28), (1.88, 0), (E, 0)])
WAIST_YAW = pchip([(0.00, 0), (0.28, 0), (0.62, -12), (0.82, -10), (1.40, 14), (1.56, 12), (1.88, 0), (E, 0)])
# the chest about the lateral axis (+ = tipped forward): hunched by the laugh, pulled BACK off his right (startled), leaning INTO the look to his left
# (searching), straightening past upright as he backs off it, and home
CHEST_TIP = pchip([(0.00, 0), (0.09, 11), (0.22, 3), (0.46, -7), (0.74, -4), (1.00, 4), (1.24, 12), (1.48, 9), (1.72, -5), (1.94, 0), (E, 0)])
# the chest's roll (+ = toward his left shoulder): leaning the way he looks
CHEST_ROLL = pchip([(0.00, 0), (0.24, 0), (0.52, -4), (0.78, -3), (1.26, 5), (1.50, 4), (1.86, 0), (E, 0)])
# the centre (the hips), from the idle's place. To his LEFT (+): over the right foot once it has stepped out (-), rolled across onto the left, home
CENTRE_LEFT = pchip([(0.00, 0), (0.18, 0), (0.50, -6.5), (0.78, -5.0), (1.24, 7.5), (1.48, 6.0), (1.86, 0), (E, 0)])
# UP (- = a crouch): the jolt's duck; down into each foot as it takes the weight, up between; lowest as the weight rolls across; up to the idle
CENTRE_UP = pchip([(0.00, 0), (0.09, -7.5), (0.20, -2.5), (0.43, -7), (0.60, -4), (0.78, -4.5), (1.08, -9.5), (1.32, -5), (1.50, -5.5), (1.60, -3.5), (1.70, -5.5),
                   (1.78, -3), (1.86, -4.5), (1.96, 0), (E, 0)])
# FORWARD (+): rocked back by the laugh and off his right, forward into the search to his left, back as he straightens
CENTRE_FWD = pchip([(0.00, 0), (0.10, -2.5), (0.46, -4), (0.78, -2.5), (1.26, 4), (1.50, 3), (1.74, -1.5), (1.95, 0), (E, 0)])

# ---------------------------------------------------------------------------------------------------------------- the feet
# each ankle from the idle's place: (to his left, forward), its toes' turn (yaw, + = to his left), its lift in a step, its pitch (+ = the heel up)
FR_LEFT = pchip([(0.00, 0), (R_OUT[0], 0), (R_OUT[1], -9), (R_IN[0], -9), (R_IN[1], 0), (E, 0)])
FR_FWD = pchip([(0.00, 0), (R_OUT[0], 0), (R_OUT[1], -4), (R_IN[0], -4), (R_IN[1], 0), (E, 0)])
FR_YAW = pchip([(0.00, 0), (R_OUT[0], 0), (R_OUT[1], -20), (0.90, -20), (1.22, -8), (R_IN[0], -8), (R_IN[1], 0), (E, 0)])       # turned out with the step; its toe turns in on the ball as he looks left
FR_PITCH = pchip([(0.00, 0), (R_OUT[0] - 0.03, 0), (R_OUT[0] + 0.05, 14), (R_OUT[1] - 0.04, -8), (R_OUT[1] + 0.05, 0), (0.92, 0), (1.16, 17), (1.48, 15),
                  (R_IN[0] + 0.05, 12), (R_IN[1] - 0.04, -6), (R_IN[1] + 0.05, 0), (E, 0)])                                       # off its toes, heel first down; the heel peeled while the weight is on the left
FL_LEFT = pchip([(0.00, 0), (L_OUT[0], 0), (L_OUT[1], 10), (L_IN[0], 10), (L_IN[1], 0), (E, 0)])
FL_FWD = pchip([(0.00, 0), (L_OUT[0], 0), (L_OUT[1], 4), (L_IN[0], 4), (L_IN[1], 0), (E, 0)])
FL_YAW = pchip([(0.00, 0), (0.30, 0), (0.56, -7), (0.90, -7), (L_OUT[1], 22), (L_IN[0], 22), (L_IN[1], 0), (E, 0)])               # its toe turns in a little on the ball as he looks right; turned out with its step
FL_PITCH = pchip([(0.00, 0), (0.28, 0), (0.50, 15), (0.80, 13), (L_OUT[0] + 0.05, 15), (L_OUT[1] - 0.04, -8), (L_OUT[1] + 0.05, 0), (L_IN[0] - 0.03, 0),
                  (L_IN[0] + 0.05, 13), (L_IN[1] - 0.04, -6), (L_IN[1] + 0.05, 0), (E, 0)])                                       # the heel peeled while the weight is on the right; its steps
STEP_UP = {"R": ((R_OUT, 5.5), (R_IN, 4.0)), "L": ((L_OUT, 5.5), (L_IN, 4.0))}                                                     # how high each step lifts the ankle

# ---------------------------------------------------------------------------------------------------------------- the arms
# the upper arm's DIRECTION (out from his middle, up, forward) and the elbow's bend on top of the idle's (+ = more bent). None = the idle's (hanging).
# The directions are in the CHEST's frame: its turn (CHEST_YAW) carries them, so a guard stays in front of the chest as he turns. The 4th number TWISTS
# the upper arm about its own length, swinging a bent forearm round it: 0 = across his belly (the idle's way), + = lifted toward upright (60: straight up).
# His head is as wide as his shoulders and hangs down to them, and his hands are as big as his forearms are long: a hand raised over about chest height
# in front of him is IN his face -- so a guard is a fist held out in front of the chest (its middle about 67 up, 32 forward), under the moustache.
# (tools: armsolve296.py finds the numbers for a hand's place; clipprobe295 measures the result.)
ARM_R = [(0.00, None, 0, 0),
         (0.10, (0.50, -0.85, 0.15), 42, 12),  # the jolt: both hands snatched up in front of his chest
         (0.24, (0.82, -0.52, 0.24), 20, 4),
         (0.50, (0.90, -0.36, -0.25), 12, 0),  # RIGHT: thrown out behind him for balance as he pulls away
         (0.76, (0.88, -0.42, -0.20), 12, 0),
         (1.02, (0.70, -0.66, 0.26), 24, 6),   # swung forward through the sweep (after the left)
         (1.26, (0.57, -0.75, 0.33), 36, 12),  # LEFT: the fist up in front of his chest, held out -- feeling ahead
         (1.50, (0.56, -0.78, 0.28), 34, 10),
         (1.70, (0.68, -0.72, 0.14), 30, 0),   # the front: half lowered, wary (clear of his side)
         (1.94, None, 0, 0), (E, None, 0, 0)]
ARM_L = [(0.00, None, 0, 0),
         (0.09, (0.56, -0.80, 0.21), 42, 10),  # the jolt (a frame ahead of the right, and higher)
         (0.26, (0.52, -0.80, 0.30), 30, 20),
         (0.46, (0.52, -0.80, 0.30), 30, 22),  # RIGHT: the fist up in front of his chest, a guard held off him
         (0.74, (0.54, -0.80, 0.26), 28, 18),
         (0.96, (0.70, -0.68, 0.22), 18, 8),   # dropped and swung out by the sweep (leading it: the right follows)
         (1.22, (0.88, -0.40, -0.26), 6, 0),   # LEFT: out and back, open
         (1.48, (0.86, -0.46, -0.22), 8, 0),
         (1.66, (0.29, -0.95, 0.11), 36, 20),  # the front: up again, wary (higher than the right)
         (1.92, None, 0, 0), (E, None, 0, 0)]
# the idle's own upper arms (ma_wait at 0: the shoulder to the elbow), as (out, up, forward)
IDLE_L = (0.692, -0.720, -0.047); IDLE_R = (0.741, -0.627, -0.242)
# the shoulders: hunched by the laugh ("forward" on a shoulder lifts that arm out; here both a little -- a flinch, not a shrug: 0.15 s and gone)
HUNCH = pchip([(0.00, 0), (0.08, 5), (0.22, 0), (E, 0)])


def arm_curves(keys, idle):
    comps = [pchip([(k[0], (k[1] or idle)[i]) for k in keys]) for i in range(3)]
    elbow = pchip([(k[0], k[2]) for k in keys])
    twist = pchip([(k[0], k[3] if len(k) > 3 else 0.0) for k in keys])        # the upper arm turned about its own length (the forearm swung round it)
    def f(t):
        v = [c(t) for c in comps]; n = math.sqrt(sum(x * x for x in v)) or 1.0
        return [x / n for x in v], elbow(t), twist(t)
    return f


ARM_L_AT = arm_curves(ARM_L, IDLE_L); ARM_R_AT = arm_curves(ARM_R, IDLE_R)


def toes_need(p):                                                                             # how far the ankle must be up for a foot pitched p not to dip under the floor
    return max(0.0, (23.0 if p > 0.0 else 16.0) * math.sin(math.radians(abs(p))) - 9.2 * (1.0 - math.cos(math.radians(p))))   # the shoe: its toe 23 ahead of the ankle, its heel 16 behind, the sole 9 under


HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, "..", "..", "assets", "Mario", "Anims", "ma_lookabout.pose.json"))


def r2(x): return round(float(x), 2)
def r3(x): return round(float(x), 3)


def build():
    keys = []
    n = int(round(LENGTH * FPS))
    for i in range(n + 1):
        t = i / FPS
        if i == 0 or i == n: keys.append({"t": r2(t), "pose": {}}); continue                         # the first and the last frame ARE the idle's pose
        pl = FL_PITCH(t); pr = FR_PITCH(t)
        ul = sum(h * arc(t, s) for s, h in STEP_UP["L"]); ur = sum(h * arc(t, s) for s, h in STEP_UP["R"])
        feet = {"L": {"at": [r2(FL_LEFT(t)), r2(max(ul, toes_need(pl))), r2(FL_FWD(t))], "pitch": r2(pl), "yaw": r2(FL_YAW(t))},
                "R": {"at": [r2(FR_LEFT(t)), r2(max(ur, toes_need(pr))), r2(FR_FWD(t))], "pitch": r2(pr), "yaw": r2(FR_YAW(t))}}
        (ld, le, lt) = ARM_L_AT(t); (rd, re, rt) = ARM_R_AT(t)
        cy = math.radians(CHEST_YAW(t)); cc = math.cos(cy); cs = math.sin(cy)
        def carried(left, up, fwd): return [r3(left * cc + fwd * cs), r3(up), r3(-left * cs + fwd * cc)]   # a direction in the chest's frame -> the body's (the chest's turn about the vertical)
        hu = HUNCH(t)
        pose = {
            "center": [["move_up", r2(CENTRE_UP(t))], ["move_forward", r2(CENTRE_FWD(t))], ["move_left", r2(CENTRE_LEFT(t))]],
            "jnt_waist": [["up", r2(WAIST_YAW(t))]],
            "jnt_chest": [["left", r2(CHEST_TIP(t))], ["up", r2(CHEST_YAW(t))], ["forward", r2(CHEST_ROLL(t))]],
            "jnt_sldr_L": [["forward", r2(hu)]],
            "jnt_sldr_R": [["forward", r2(-hu)]],
            "jnt_arm_L1": [["aim", carried(ld[0], ld[1], ld[2])], ["along", r2(-lt)]],              # the twist's sense is mirrored on the left arm
            "jnt_arm_L2": [["hinge", r2(le)]],                                                        # the baker's hinge is + = flexion on EITHER arm (no mirror)
            "jnt_arm_R1": [["aim", carried(-rd[0], rd[1], rd[2])], ["along", r2(rt)]],
            "jnt_arm_R2": [["hinge", r2(re)]],
        }
        keys.append({"t": round(t, 4), "pose": pose, "feet": feet,
                     "knees": r2(min(10.0, max(0.0, -0.9 * CENTRE_UP(t)))),
                     "look": {"yaw": r2(LOOK_YAW(t)), "pitch": r2(LOOK_PITCH(t)), "w": r2(min(ramp(t, 0.0, 0.08), 1.0 - ramp(t, LENGTH - 0.16, LENGTH - 0.03)))}})
    return {
        "name": "ma_lookabout",
        "comment": "SMS 207 / 296 -- GENERATED by tools/anim/lookabout_curves.py (edit the curves THERE, run it, re-bake): Mario's 'where am I?' look-about for the rematch intro. 296: the whole body looks about -- the laugh's jolt (a duck, the hands snatched up), the head WHIPPED to his right (where the camera comes in from) with the chest and hips after it and the right foot stepped out (pulled away from it, the left heel peeling), a second look that way, the slower searching sweep round to his left as the weight rolls across (the left foot steps out, the right heel peels, he peers into it), a beat, and back to the front and up as he straightens and the feet step back in: the idle again on the last frame. The heading never turns (no whole-body spin); no shrug, no head cock (199 / 207, Jaysonn). One-shot, 2.0 s, a key every frame; the legs solved onto the floor. Axes: up (+ = his left), left (+ = nod / tip forward), forward (+ = roll to his left shoulder), hinge (the joint's own), aim ([left, up, forward]: the bone pointed that way). Degrees; the rig's units.",
        "base_clip": "ma_wait",
        "base_frame": 0,
        "fps": FPS,
        "length": LENGTH,
        "loop": False,
        "legs": "ik",
        "quiet_readback": True,
        "keys": keys,
    }


def write(script, path):
    # one key a line: lines a reader can scan, and a diff that shows which frames moved
    lines = ["{"]
    for k in ("name", "comment", "base_clip", "base_frame", "fps", "length", "loop", "legs", "quiet_readback"):
        lines.append(f' "{k}": {json.dumps(script[k])},')
    lines.append(' "keys": [')
    ks = script["keys"]
    for i, k in enumerate(ks):
        lines.append("  " + json.dumps(k, separators=(", ", ": ")) + ("," if i < len(ks) - 1 else ""))
    lines.append(" ]"); lines.append("}")
    with open(path, "w", encoding="utf-8", newline="\n") as f: f.write("\n".join(lines) + "\n")


if __name__ == "__main__":
    out = sys.argv[1] if len(sys.argv) > 1 else OUT
    script = build()
    write(script, out)
    ys = [LOOK_YAW(i / 300) for i in range(int(LENGTH * 300) + 1)]
    peak = max(abs(ys[i] - ys[i - 1]) * 300 for i in range(1, len(ys)))
    cs = [CHEST_YAW(i / 100) for i in range(int(LENGTH * 100) + 1)]
    print(f"wrote {out}: {len(script['keys'])} keys over {LENGTH} s at {FPS} fps; the head's world yaw {min(ys):+.0f}..{max(ys):+.0f}, its quickest {peak:.0f} deg/s; "
          f"the chest {min(cs):+.0f}..{max(cs):+.0f}; the steps land at {R_OUT[1]} (right), {L_OUT[1]} (left), {L_IN[1]} (left), {R_IN[1]} (right) s")
