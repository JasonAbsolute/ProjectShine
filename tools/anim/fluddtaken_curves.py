"""fluddtaken_curves.py -- SMS 292: Mario's FLUDD-TAKEN clip (the rematch intro's ma_fludd_taken) written as MOTION CURVES, as the look-about is (lookabout_curves.py).

King Boo's Boos tug the pack on his back for 0.45 s (SmsFluddSnatch.GrabSeconds: the clip starts with the tug), it TEARS OFF at TEAR, and they fly up and away
behind him. The clip: pulled back a little through the tug (the chest and head lean back, the arms drift forward), the JOLT forward as it comes free (the chest
tips 14, the head nods, both arms fly back, a knee dip), the recovery, then the LOOK BACK over his RIGHT shoulder and UP after them (head -75 world yaw, 22 up;
the chest follows with -26), the right hand reaching round onto his back where the pack was and PATTING it twice (the upper arm turned in and swung back, the forearm bent at its hinge across the back), and
everything back to the idle for the look-about that follows. One-shot, 2.75 s. No shrug, no head cock.

Edit the numbers, run this file from the project root (python tools/anim/fluddtaken_curves.py), then bake:
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Mario/Anims/ma_fludd_taken.pose.json res://assets/Mario/Anims/ma_fludd_taken.tres
A key every frame (30 a second) so the baker's cubic has nothing to overshoot. Angles in degrees. Axes (the body's, at the joint): "up" + = turn to HIS left;
"left" + = nod / tip forward (- = look up / lean back), and on an arm + swings it BACK; "up" on an arm twists it about the vertical (- = clockwise from above);
"forward" + = roll toward his left shoulder (on the right upper arm: drawn in toward vertical). 293's joint-own axes (bake_anim.gd): "along" = a turn
about the bone's own length (- on the right arm = turned IN), "hinge" = the joint's own hinge in the idle, carried by the turns above (+ = flexion).
The head's yaw is its WORLD yaw (the chest's turn is taken out of it for the head's own key).
"""
import json, math, os

LENGTH = 2.75      # s
FPS = 30
TEAR = 0.45        # s: the tug's end -- the pack comes away (SmsFluddSnatch.GrabSeconds)

# the chest about the body's lateral axis: pulled BACK a little through the tug (negative = lean back), the JOLT forward as it tears off, a lean back as he looks up
CHEST_TIP = [(0.00, 0), (0.15, -6), (0.42, -9), (0.55, 14), (0.75, 6), (0.95, -3), (1.35, -5), (2.05, -4), (2.55, 0), (2.75, 0)]
# the head's pitch, + = UP: back with the chest, the nod of the jolt, then up after the rising swarm, and down to level at the end
HEAD_UP = [(0.00, 0), (0.20, -3), (0.42, -4), (0.55, -8), (0.90, 0), (1.30, 14), (1.80, 22), (2.20, 20), (2.60, 2), (2.75, 0)]
# the head's world yaw: a flick the way the tug came from... no -- square through the tug and the jolt, then the LOOK BACK over his RIGHT shoulder (-), held, and home
HEAD_YAW = [(0.00, 0), (0.45, 0), (0.57, 8), (0.90, 5), (1.30, -72), (1.80, -75), (2.20, -62), (2.60, 0), (2.75, 0)]
# the chest's yaw follows the head's look back with a third of the turn, later
CHEST_YAW = [(0.00, 0), (0.65, 0), (1.40, -24), (1.95, -26), (2.35, -18), (2.75, 0)]
# the hips: no dip (a centre drop sinks the feet into the floor without the legs solved; the jolt is the chest's and the arms')
HIP_DROP = [(0.00, 0), (2.75, 0)]
# the RIGHT arm. 293 (Jaysonn: the arm "looks like he's bending it the wrong way"): 292 twisted the arm OUT about the world's vertical (the arm's front
# facing away from him) and bent the forearm toward the spine about a body axis -- the ELBOW BENT BACKWARD and SIDEWAYS. Now the arm reaches the way a
# real one does, with the baker's 293 axes: the upper arm is drawn in a little toward vertical ("forward" +: the idle hangs it 45 deg out), TURNED IN
# about its OWN length ("along" -: its front comes round to face his back), and swung BACK ("left" +); the forearm bends about the ELBOW'S OWN HINGE
# ("hinge" +: flexion, toward the arm's front -- across the back). Found by the bake's read-back grid (probe293_grid.py) with the chest turned -26:
# in 8 + turn -95 + back 38 + bend 70 puts the hand at x -10, y 73.5, z -17 -- ON the back's surface (the mesh's shirt is z -17..-20 there, the
# overalls' bib -16; 292's hand at z -14 was inside him), on the right half of the upper back, the elbow behind him at (-21.5, 75, -19).
# About the lateral axis (+ = back): forward a touch in the tug, flung back at the jolt, settles, then BACK (R_REACH) for the reach; the two PATS are the
# whole arm swinging back a few degrees more (the hand lifts straight off the back) and down onto it again; then down.
R_REACH = 38
R_BACK = [(0.00, 0), (0.20, -6), (0.42, -8), (0.55, 18), (0.75, 10), (1.20, 8), (1.55, R_REACH), (1.65, R_REACH), (1.72, R_REACH + 16), (1.80, R_REACH),
          (1.90, R_REACH + 16), (2.00, R_REACH), (2.05, R_REACH), (2.40, 10), (2.65, 0), (2.75, 0)]
# drawn in toward vertical (+) for the reach
R_IN = [(0.00, 0), (1.20, 0), (1.55, 8), (2.05, 8), (2.45, 2), (2.75, 0)]
# turned in about its own length (- = the right arm's front comes round to face his back)
R_TWIST = [(0.00, 0), (1.20, 0), (1.55, -95), (2.05, -95), (2.45, -25), (2.75, 0)]
# the forearm bent at the elbow's own hinge (+ = flexion); a touch less at each pat so the hand comes off the back with the swing
R_BEND = [(0.00, 0), (1.20, 0), (1.55, 70), (1.65, 70), (1.72, 58), (1.80, 70), (1.90, 58), (2.00, 70), (2.05, 70), (2.40, 25), (2.70, 0), (2.75, 0)]
# the LEFT upper arm: the tug and the jolt only, then it swings with the chest's turn as the idle's arms do
L_BACK = [(0.00, 0), (0.20, -6), (0.42, -8), (0.55, 16), (0.75, 6), (1.05, 0), (2.75, 0)]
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
    r_back = pchip(R_BACK); r_in = pchip(R_IN); r_twist = pchip(R_TWIST); r_bend = pchip(R_BEND); l_back = pchip(L_BACK)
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
            # to its world heading y
            "jnt_head": [["up", round(-c, 2)], ["left", round(-p, 2)], ["up", round(y, 2)]],
            # the right arm (293): drawn in toward vertical, turned in about its own length, swung back; the forearm bent at the elbow's own hinge
            "jnt_arm_R1": [["forward", round(r_in(t), 2)], ["along", round(r_twist(t), 2)], ["left", round(r_back(t) - swing, 2)]],
            "jnt_arm_R2": [["hinge", round(r_bend(t), 2)]],
            # the left arm: the tug, the jolt, the idle's swing with the chest
            "jnt_arm_L1": [["left", round(l_back(t) + swing, 2)]],
        }
        h = hip(t)
        if abs(h) > 0.01: pose["center"] = [["move_up", round(h, 2)]]
        if i == 0: pose = {}                                                        # the first frame IS the idle's pose
        keys.append({"t": round(t, 4), "pose": pose})
    return {
        "name": "ma_fludd_taken",
        "comment": "SMS 292 / 293 -- GENERATED by tools/anim/fluddtaken_curves.py (edit the curves THERE, run it, re-bake): King Boo's Boos take the FLUDD off Mario's back in the rematch intro (SmsFluddSnatch). The tug for 0.45 s (pulled back a little), the JOLT forward as it tears off (the chest 14, a nod, the arms flung back, a knee dip), the LOOK BACK over his right shoulder and up after them (head -75 world yaw, 22 up, the chest -26), the right hand round onto his back where the pack was (293: the arm turned in about its own length and the elbow bent on its own hinge, the hand on the back's surface), two pats, and back to the idle for the look-about. One-shot, 2.75 s, a key every frame. Axes: up (+ = his left), left (+ = nod / tip forward, on an arm + = back), forward (+ = roll to his left shoulder), along (the bone's length), hinge (the joint's own). Degrees.",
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
    f = pchip(HEAD_YAW); g = pchip(R_BACK)
    print(f"wrote {OUT}: {len(script['keys'])} keys over {LENGTH} s; the look back peaks at {min(f(t / 100) for t in range(int(LENGTH * 100))):.0f} deg, the arm back {max(g(t / 100) for t in range(int(LENGTH * 100))):.0f} deg")
