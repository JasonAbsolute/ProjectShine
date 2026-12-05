"""fluddtaken_curves.py -- SMS 292 / 294: Mario's FLUDD-TAKEN clip (the rematch intro's ma_fludd_taken) written as MOTION CURVES, as the look-about is (lookabout_curves.py).

King Boo's Boos tug the pack on his back for 0.45 s (SmsFluddSnatch.GrabSeconds: the clip starts with the tug), it TEARS OFF at TEAR, and they fly up and away
behind him. 294 (Jaysonn: "when the boos take fludd he turns to them reaching out for fludd and then hears king boo and turns around to him ... so when king boo
laughs mario turns back around"): the clip is the UPPER BODY of that; his BODY'S two turns are SmsFluddSnatch's (TurnMario, SmsDemoFace each frame: round to his
right to face the swarm from TurnAt 0.12 s into the flight over TurnSeconds 0.5, and on round to his right again, back to King Boo's spot, from LaughAt 1.0 +
TurnBackDelay 0.2 over TurnBackSeconds 0.55) -- the curves below are TIMED TO THOSE DEFAULTS (the flight's clock + TEAR). The clip: pulled back a little through
the tug (the chest and head lean back, the arms drift forward), the JOLT forward as it comes free (the chest tips 14, the head nods, both arms fly back), then
as the body turns round the HEAD LEADS it over his right shoulder and unwinds as the body catches up, the LEFT ARM comes OUT in a REACH after the rising pack
(swung forward and up 100 deg and drawn in 40 -- straight out ahead at chin height, the glove clear of his face; raised steeper this rig's short arm sat the
glove against his head -- the elbow near straight, the chest lunging after it 12, the face turned UP to the pack 1-3 m over him, the right arm back for
balance; the left arm because after his half turn to the right it is the one on the side camera's side), the hold; King Boo's laugh (1.45 s): the STARTLE -- the head snaps round over his right shoulder toward the laugh, the chest a little with it, the
arm drops -- and as the body turns on round the head unwinds onto King Boo's spot; everything back to the idle for the look-about that follows. One-shot,
2.85 s (the flight's end). No pats (293's hand-on-the-back is gone with the turn), no shrug, no head cock.

Edit the numbers, run this file from the project root (python tools/anim/fluddtaken_curves.py), then bake:
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Mario/Anims/ma_fludd_taken.pose.json res://assets/Mario/Anims/ma_fludd_taken.tres
A key every frame (30 a second) so the baker's cubic has nothing to overshoot. Angles in degrees. Axes (the body's, at the joint): "up" + = turn to HIS left;
"left" + = nod / tip forward (- = look up / lean back), and on an arm + swings it BACK (- = forward and up); "up" on an arm twists it about the vertical;
"forward" + = roll toward his left shoulder (on the right upper arm: drawn in toward vertical). 293's joint-own axes (bake_anim.gd): "along" = a turn
about the bone's own length (- on the right arm = turned IN), "hinge" = the joint's own hinge in the idle, carried by the turns above (+ = flexion).
The head's yaw is its yaw against the BODY (the chest's turn is taken out of it for the head's own key); the body's own turning is the node's, not here.
"""
import json, math, os

LENGTH = 2.85      # s: the tug (TEAR) + the flight (SmsFluddSnatch.FlyOffSeconds 2.4)
FPS = 30
TEAR = 0.45        # s: the tug's end -- the pack comes away (SmsFluddSnatch.GrabSeconds)
LAUGH = TEAR + 1.0  # s: King Boo's short laugh (SmsFluddSnatch.LaughAt 1.0 into the flight) -- the startle
# the body's turns (SmsFluddSnatch, for reference: TurnAt 0.12 / TurnSeconds 0.5; LaughAt 1.0 + TurnBackDelay 0.2 / TurnBackSeconds 0.55):
TURN_A, TURN_B = TEAR + 0.12, TEAR + 0.62          # 0.57 .. 1.07: round to face the swarm
BACK_A, BACK_B = LAUGH + 0.2, LAUGH + 0.75          # 1.65 .. 2.20: on round to King Boo's spot

# the chest about the body's lateral axis: pulled BACK a little through the tug (negative = lean back), the JOLT forward as it tears off, the LUNGE into the reach (12,
# held), a small recoil at the startle, and upright
CHEST_TIP = [(0.00, 0), (0.15, -6), (0.42, -9), (0.55, 14), (0.75, 4), (0.95, 8), (1.20, 12), (1.45, 12), (1.60, 4), (1.75, -3), (2.30, 0), (2.85, 0)]
# the head's pitch, + = UP (against the chest: the lunge takes 12 of it): back with the chest, the nod of the jolt, then UP after the rising pack through the reach (50,
# 38 in the world: it is nearly overhead), levelled at the laugh (it comes from the floor)
HEAD_UP = [(0.00, 0), (0.20, -3), (0.42, -4), (0.55, -8), (0.80, 0), (1.05, 28), (1.40, 50), (1.50, 44), (1.65, 8), (1.80, 0), (2.85, 0)]
# the head's yaw against the body (- = to his right): square through the tug and the jolt; LEADS the body's turn over his right shoulder (-45 as the body starts) and
# unwinds as the body comes round under it (locked on the swarm); at the laugh the SNAP over his right shoulder toward it (-70), and the unwind as the body turns on
HEAD_YAW = [(0.00, 0), (0.50, 0), (0.62, -45), (0.85, -25), (1.05, 0), (1.45, 0), (1.58, -65), (1.65, -70), (1.90, -40), (2.20, 0), (2.85, 0)]
# the chest's yaw: a little of each lead, later
CHEST_YAW = [(0.00, 0), (0.55, 0), (0.70, -12), (1.05, 0), (1.50, 0), (1.70, -18), (2.25, 0), (2.85, 0)]
# the hips: no dip (a centre drop sinks the feet into the floor without the legs solved; the jolt is the chest's and the arms')
HIP_DROP = [(0.00, 0), (2.85, 0)]
# THE REACH IS THE LEFT ARM'S (after his half turn to the right, the left is the side camera's side; a raised right arm hid behind his head). Found by the
# bake's read-back grid (probe294_grid.py / rank294.sh, the chest lunging 12): drawn in 40 ("forward" -, on the left), twisted -25 and swung forward and up 100
# puts the left wrist at (20, 90, 17) -- the arm OUT ahead of him at chin height, the glove clear of his face from the side (this rig's arm is short: raised
# steeper the glove sat against his head and read as a hand to the face); the elbow's hinge is NEGATIVE for flexion on this arm (the mirror of the right's).
# He reaches OUT after it, his face turned up to it.
# The LEFT arm about the lateral axis (+ = back, - = forward and up): forward a touch in the tug, flung back at the jolt, settles, then the REACH -- swung forward
# and UP after the pack, held; from the laugh it comes down, home by 2.4
L_UP = -100
L_BACK = [(0.00, 0), (0.20, -6), (0.42, -8), (0.55, 16), (0.75, 6), (0.95, -35), (1.20, -90), (1.40, L_UP), (1.55, L_UP), (1.80, -50), (2.10, -8), (2.40, 0), (2.85, 0)]
# drawn in toward vertical (- on the left) for the reach so the raised arm stands up beside his head, not out to his side (the idle hangs it 45 deg out)
L_IN = [(0.00, 0), (0.80, 0), (1.20, -40), (1.55, -40), (1.85, -20), (2.20, 0), (2.85, 0)]
# turned a little about its own length: the open glove's palm toward them
L_TWIST = [(0.00, 0), (0.80, 0), (1.20, -25), (1.55, -25), (2.10, 0), (2.85, 0)]
# the forearm at the elbow's own hinge (- = flexion on the left arm): flung a little at the jolt, near straight in the reach (-8), a bend as it drops, home
L_BEND = [(0.00, 0), (0.42, 0), (0.55, -8), (0.80, 0), (1.20, -8), (1.55, -8), (1.90, -22), (2.40, 0), (2.85, 0)]
# the RIGHT upper arm: the tug and the jolt, then BACK a little for balance through the reach (+20), and home with the chest's swing as the idle's arms do
R_BACK = [(0.00, 0), (0.20, -6), (0.42, -8), (0.55, 18), (0.75, 10), (0.95, 4), (1.20, 20), (1.55, 20), (1.85, 8), (2.15, 0), (2.85, 0)]
ARM_SWING = 0.2
ARM_LAG = 0.05

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, "..", "..", "assets", "Mario", "Anims", "ma_fludd_taken.pose.json"))


def pchip(points):
    """A monotone cubic through (x, y) points -- Fritsch-Carlson tangents, zero tangents at the ends (the motion starts and stops at rest). Returns f(x)."""
    xs = [float(p[0]) for p in points]; ys = [float(p[1]) for p in points]; n = len(xs)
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


def build():
    chest_tip = pchip(CHEST_TIP); head_up = pchip(HEAD_UP); head_yaw = pchip(HEAD_YAW); chest_yaw = pchip(CHEST_YAW); hip = pchip(HIP_DROP)
    l_back = pchip(L_BACK); l_in = pchip(L_IN); l_twist = pchip(L_TWIST); l_bend = pchip(L_BEND); r_back = pchip(R_BACK)
    keys = []
    n = int(round(LENGTH * FPS))
    for i in range(n + 1):
        t = i / FPS
        c = chest_yaw(t); y = head_yaw(t); p = head_up(t); tip = chest_tip(t)
        swing = ARM_SWING * chest_yaw(t - ARM_LAG)
        pose = {
            # the chest: the tip about the lateral axis, then its turn about the vertical
            "jnt_chest": [["left", round(tip, 2)], ["up", round(c, 2)]],
            # the head rides on the chest (at yaw c, and tipped with it: the jolt carries the head too): undo the yaw, pitch about its own lateral axis, then yaw
            # to its heading y against the body
            "jnt_head": [["up", round(-c, 2)], ["left", round(-p, 2)], ["up", round(y, 2)]],
            # the LEFT arm (293's axes; 294: the reach): drawn in toward vertical, turned a little about its own length, swung forward and up; the forearm at the elbow's own hinge
            "jnt_arm_L1": [["forward", round(l_in(t), 2)], ["along", round(l_twist(t), 2)], ["left", round(l_back(t) + swing, 2)]],
            "jnt_arm_L2": [["hinge", round(l_bend(t), 2)]],
            # the right arm: the tug, the jolt, back for balance, the idle's swing with the chest
            "jnt_arm_R1": [["left", round(r_back(t) - swing, 2)]],
        }
        h = hip(t)
        if abs(h) > 0.01: pose["center"] = [["move_up", round(h, 2)]]
        if i == 0: pose = {}                                                        # the first frame IS the idle's pose
        keys.append({"t": round(t, 4), "pose": pose})
    return {
        "name": "ma_fludd_taken",
        "comment": "SMS 292 / 293 / 294 -- GENERATED by tools/anim/fluddtaken_curves.py (edit the curves THERE, run it, re-bake): King Boo's Boos take the FLUDD off Mario's back in the rematch intro (SmsFluddSnatch). The tug for 0.45 s (pulled back a little), the JOLT forward as it tears off (the chest 14, a nod, the arms flung back); 294: as his body turns round to face them (the node's turn, SmsDemoFace) the head leads over his right shoulder and unwinds, the LEFT arm comes out in a REACH after the rising pack (forward and up 100, drawn in 40, twisted 25, the elbow near straight, the chest lunging 12, the head up 50, the right arm back 20); King Boo's laugh at 1.45 s: the startle (the head snaps round over his right shoulder -70, the chest -18, the arm drops) and the unwind as the body turns on round to King Boo's spot; back to the idle for the look-about. One-shot, 2.85 s, a key every frame. Axes: up (+ = his left), left (+ = nod / tip forward, on an arm + = back), forward (+ = roll to his left shoulder), along (the bone's length), hinge (the joint's own). Degrees.",
        "base_clip": "ma_wait",
        "base_frame": 0,
        "fps": FPS,
        "length": LENGTH,
        "loop": False,
        "keys": keys,
    }


def write(script, path):
    lines = ["{"]
    for k in ("name", "comment", "base_clip", "base_frame", "fps", "length", "loop"):
        lines.append(f' "{k}": {json.dumps(script[k])},')
    lines.append(' "keys": [')
    ks = script["keys"]
    for i, k in enumerate(ks):
        lines.append("  " + json.dumps(k, separators=(", ", ": ")) + ("," if i < len(ks) - 1 else ""))
    lines.append(" ]")
    lines.append("}")
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")


if __name__ == "__main__":
    script = build()
    write(script, OUT)
    f = pchip(HEAD_YAW); g = pchip(L_BACK); u = pchip(HEAD_UP)
    print(f"wrote {OUT}: {len(script['keys'])} keys over {LENGTH} s; the head's snap peaks at {min(f(t / 100) for t in range(int(LENGTH * 100))):.0f} deg, the reach {min(g(t / 100) for t in range(int(LENGTH * 100))):.0f} deg (forward and up), the head up {max(u(t / 100) for t in range(int(LENGTH * 100))):.0f} deg")
