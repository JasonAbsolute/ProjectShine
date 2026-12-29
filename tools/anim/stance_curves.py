"""stance_curves.py -- SMS 176 / 262 / 296: Mario's BATTLE STANCE for the rematch intro (ma_battle_stance_in: the drop into it on the cut to the stand-off;
ma_battle_stance: the stance itself, looping until the fight starts and on until the player's first input), written as MOTION CURVES.

The POSE is 262d's, fitted to Jaysonn's sprite sheets and left as it was: a deep lunge with the RIGHT foot forward, the hips low, the body turned 18 degrees
to his left and leaning well in so the right shoulder leads, the RIGHT fist up in front of his face (its fingers to him, the knuckles to the enemy), the LEFT
arm bent and chambered at the chest's side, the head up on the enemy. 262 held it with a 2-unit bob and reached it through one in-between pose.
296 (Jaysonn, of 295's snatch: "that looks so good ... give that expression to the look around and battle stance animations also"): it MOVES now, with 295's
baker tools (tools/anim/bake_anim.gd: the legs solved onto the floor under a centre that sinks, rocks and hops).

  ma_battle_stance (the loop, 2.0 s: a fighter's bounce in four beats -- the pose above is the TOP of each). 297 (Jaysonn: "when mario is in his battle
  stance lets not make him bob up and down so much"): 296's loop took his hips through 14.5 units a round -- 9.5 under the pose, 5 over it in a hop with
  both feet off the floor, four dips every two seconds -- which at the stand-off's distance is all that reads of it. Now it is 262's own measure again
  (262: 3 units every 0.9 s, both feet planted -- the "subtle looping bounce" he had settled on) with 296's manner kept: the FEET STAY ON THE FLOOR, he
  sinks TWICE a round, slowly, and the hips go 3.4 units at the most:
    0.00  the pose; he sinks into the lead knee and at the enemy (3.4 units at 0.46 s: he stands 145 to the cap's top) and comes back up to it
    1.00  the pose; a lighter one (2.6 at 1.46), the lead fist tightening as he rises -- a quick shake -- and round again
    Through all of it: the chest leans in with each sink a beat after the hips and its right shoulder comes forward; the rear heel lifts a little as the
    rear knee gives; the lead fist ROLLS (pushed forward at the enemy on the sink, back to the chin on the rise -- no nearer his face than the pose has
    it) and the rear elbow pumps back against it; the head stays on the enemy. The life is in the fists and the shoulders, not in the hips.
    BOB below scales the whole loop's motion (1 = as written; 0 = the pose held still).
  ma_battle_stance_in (the drop-in, 0.90 s):
    0.00 a quick dip (the wind-up, wound a little the other way), 0.15 he JUMPS (the centre 18 units over the idle's at 0.29 s, the feet tucked 26 and
    31 off the floor) -- the fists whipping up, the right first, the legs tucked and scissoring under him (the right foot forward, the left back) as he
    turns -- 0.44 he LANDS in the lunge, heel first in front, on the ball of the rear foot, sinks through the pose (17.5 under the idle's at 0.57 s: the
    pose is 9.95 under; the chest and the fists a beat after the hips) and comes back up to it; the loop's own motion is faded in under the settle:
    the last frame IS the loop's first, moving as it moves.

Edit the numbers, run this file from the project root (python tools/anim/stance_curves.py), then bake both:
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Mario/Anims/ma_battle_stance_in.pose.json res://assets/Mario/Anims/ma_battle_stance_in.tres
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Mario/Anims/ma_battle_stance.pose.json res://assets/Mario/Anims/ma_battle_stance.tres
What goes WITH these: the clips OWN his feet (SmsRematchIntro.ClipsOwnFeet sets Mario.SmsDemoOwnFeet: the idle's foot IK would lay the rear heel flat and
hold the drop-in's jump down); the drop-in's SOUNDS -- the push-off, the jump's call (SmsRematchIntro.StanceVoice), the two feet landing -- in
SmsMarioSound.PortClips["ma_battle_stance_in"] (a frame there = a time here x 60; the loop has none since 297: its feet do not leave the floor); the
fists are the hand table's (Mario.cs, by the clips' names). Neither length times anything in the intro: the stand-off lasts as long
as King Boo's rise, laugh and dive do, and the fight starts SmsRematchIntro.FightCueSeconds after the music's start.
A key every frame (30 a second) so the baker's cubic has nothing to overshoot. Angles in degrees, lengths in the rig's units. Axes: "up" + = turn to HIS
left; "left" + = nod / tip forward; "forward" + = roll toward his left shoulder. A foot is where its ankle is from the idle's place -- (to his left, up,
forward) -- its toes turned (yaw, + = to his left) and tipped (pitch, + = toes down / the heel up).
"""
import json, math, os, sys

FPS = 30
LOOP_LEN = 2.0     # s: four beats
IN_LEN = 0.90      # s: the drop-in
HOP = (0.15, 0.44, 18.0)   # the drop-in's jump: leaves the floor, lands, how high the centre goes over the idle's (its top, at 0.29 s)
BOB = 1.0                  # 297: how much the LOOP moves -- every curve of it below is scaled by this (1 = as written: the hips 3.4 units at the most; 0 = the pose held still; 2 = twice as much)

# ---------------------------------------------------------------------------------------------------------------- the pose (262d's; the bounce's TOP)
DROP = -9.95           # the centre under the idle's
BODY_YAW = 18          # the centre turned to his LEFT: the right shoulder leads
LEAN = 31              # the chest tipped forward
CHEST_YAW = 18         # ...and turned more the same way
HEAD_PITCH = -40       # the head back up on the enemy against the lean
HEAD_YAW = -32         # ...and back round against the two turns
SLDR = 3               # the shoulders: the right a little back-rolled, the left forward ("forward" -3 / +3)
R1 = (-70.0, 30.0)     # the lead upper arm: swung forward ("left" -), yawed in across him ("up" +)
R2 = -45.0             # the lead forearm folded up ("left")
HAND_R = (55.69, 16.6, 81.44)      # the lead fist turned about its forearm, knuckles to the enemy ("left", "up", "forward")
HAND_R_6 = (62.83, 23.88, 80.45)   # ...the same turn re-fitted with the forearm folded 6 more (262's bounce): the fist's turn follows the fold along the line through the two
L1 = (35.0, -40.0)     # the rear upper arm: swung back ("left" +), in against the body ("forward" -)
L2 = -105.0            # the rear forearm folded: the fist chambered at the chest's side
FOOT_R = (-1.6, 20.9)  # the lead ankle from the idle's place: (to his left, forward)
FOOT_L = (0.6, -35.6)  # the rear ankle
FOOT_YAW = 18          # both feet turned with the body
HEEL = 10              # the rear heel up (the foot's pitch) at the bounce's top


def clamp01(u): return 0.0 if u < 0.0 else 1.0 if u > 1.0 else u
def smooth(u): u = clamp01(u); return u * u * (3.0 - 2.0 * u)
def ramp(t, a, b): return smooth((t - a) / (b - a)) if b > a else (1.0 if t >= a else 0.0)
def arc(t, s): u = (t - s[0]) / (s[1] - s[0]); return math.sin(math.pi * u) if 0.0 < u < 1.0 else 0.0


def pchip(points):
    """A monotone cubic through (x, y) points -- Fritsch-Carlson tangents, zero tangents at the ends. Returns f(x)."""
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


def ploop(points, length=LOOP_LEN):
    """The same curve, PERIODIC: the keys (times in [0, length)) repeated a loop before and after, so the curve and its speed meet across the seam."""
    pts = sorted(points)
    ext = [(x - length, y) for x, y in pts] + pts + [(x + length, y) for x, y in pts]
    f = pchip(ext)
    return lambda t: f(t % length)


# ---------------------------------------------------------------------------------------------------------------- the loop: what moves, off the pose
# (seconds of the 2.0 s loop). The pose is the TOP of each bounce: everything sinks from it and comes back. 297 (Jaysonn: "lets not make him bob up and
# down so much"): TWO slow sinks a round -- the tops at 0.00 and 1.00, the bottoms at 0.46 and 1.46 -- where 296 had four quick ones and a hop; the feet
# stay on the floor; the hips' sizes are a third of 296's, the fists' and the chest's about two thirds (they carry the life now).
# the centre DOWN: eased out of the top, through the bottom, and back
SINK = ploop([(0.00, 0), (0.14, 0.25), (0.28, 1.5), (0.38, 2.9), (0.46, 3.4), (0.56, 2.7), (0.68, 1.2), (0.82, 0.25),
              (1.00, 0), (1.14, 0.2), (1.28, 1.1), (1.38, 2.2), (1.46, 2.6), (1.56, 2.1), (1.68, 0.9), (1.82, 0.2)])
FWD = ploop([(0.02, -0.3), (0.48, 1.8), (1.02, -0.3), (1.48, 1.4)])                # ...and forward at the enemy with each sink, back with the rise
LEAN_X = ploop([(0.08, -0.8), (0.56, 3.0), (1.08, -0.8), (1.56, 2.2)])              # the chest leans in, a beat after the hips
CYAW_X = ploop([(0.07, -1.2), (0.55, 2.6), (1.07, -1.2), (1.55, 2.0)])              # ...its right shoulder forward on the sink
# the lead forearm's extra fold: - = it OPENS, the fist pushed forward at the enemy (on each sink, a beat late), + = folded up to the chin (the pose is as
# near his face as it goes)
PUMP = ploop([(0.07, 0.5), (0.56, -6.5), (1.07, 0.5), (1.56, -5.0)])
R_SWING_X = ploop([(0.00, 0.5), (0.44, -4.0), (1.00, 0.5), (1.44, -3.0)])           # the lead upper arm: lifted forward ahead of the fist's push (the fist rolls)
L_SWING = ploop([(0.08, 0), (0.58, 6.0), (1.08, 0), (1.58, 4.5)])                   # the rear elbow pumps back against it
L_FOLD = ploop([(0.10, 0), (0.60, -3.8), (1.10, 0), (1.60, -2.8)])                  # ...its forearm folding
HEEL_X = ploop([(0.00, 0), (0.46, 6.0), (1.00, 0), (1.46, 4.5)])                    # the rear heel lifts as the rear knee gives (the ball of the foot stays down)
SHRUG = ploop([(0.06, 0), (0.54, 1.2), (1.06, 0), (1.54, 0.9)])                     # the shoulders ride up a touch on each sink
SHAKE_AT = (1.50, 1.92); SHAKE_HZ = 6.0; SHAKE_DEG = 2.6                           # the second rise: he tightens the lead fist -- a quick shake


def shake(tau):
    u = (tau - SHAKE_AT[0]) / (SHAKE_AT[1] - SHAKE_AT[0])
    return SHAKE_DEG * math.sin(math.pi * u) ** 2 * math.sin(2.0 * math.pi * SHAKE_HZ * (tau - SHAKE_AT[0])) if 0.0 < u < 1.0 else 0.0


def extras(tau, with_shake=True):
    tau %= LOOP_LEN
    e = dict(sink=SINK(tau), fwd=FWD(tau), lean=LEAN_X(tau), cyaw=CYAW_X(tau), pump=PUMP(tau) + (shake(tau) if with_shake else 0.0), r_swing=R_SWING_X(tau),
             l_swing=L_SWING(tau), l_fold=L_FOLD(tau), heel=HEEL_X(tau), shrug=SHRUG(tau))
    return {k: BOB * v for k, v in e.items()}                                                                                      # 297: the one knob for all of it


def toes_need(p):                                                                             # how far the ankle must be up for a foot pitched p not to dip under the floor
    return max(0.0, (23.0 if p > 0.0 else 16.0) * math.sin(math.radians(abs(p))) - 9.2 * (1.0 - math.cos(math.radians(p))))   # the shoe: its toe 23 ahead of the ankle, its heel 16 behind, the sole 9 under


def r2(x): return round(float(x), 2)


def key_for(t, c, feet):
    """One key from its channels c: the centre, the chest, the head, the shoulders, the two arms as turns; the feet for the leg solve."""
    pump = c["pump"]
    hand = [HAND_R[i] + (HAND_R_6[i] - HAND_R[i]) * pump / 6.0 for i in range(3)]
    w = c["hand_w"]
    pose = {
        "center": [["move_up", r2(c["up"])], ["move_forward", r2(c["fwd"])], ["up", r2(c["byaw"])]],
        "jnt_chest": [["left", r2(c["lean"])], ["up", r2(c["cyaw"])]],
        "jnt_head": [["left", r2(c["hpitch"])], ["up", r2(c["hyaw"])]],
        "jnt_sldr_R": [["forward", r2(-c["sldr"])]],
        "jnt_sldr_L": [["forward", r2(c["sldr"])]],
        "jnt_arm_R1": [["left", r2(c["r1_left"])], ["up", r2(c["r1_up"])]],
        "jnt_arm_R2": [["left", r2(c["r2_left"])]],
        "jnt_arm_L1": [["left", r2(c["l1_left"])], ["forward", r2(c["l1_fwd"])]],
        "jnt_arm_L2": [["left", r2(c["l2_left"])]],
        "jnt_hand_R": [["left", r2(hand[0] * w)], ["up", r2(hand[1] * w)], ["forward", r2(hand[2] * w)]],
    }
    return {"t": round(t, 4), "pose": pose, "feet": feet, "knees": r2(c.get("knees", 0.0))}


def loop_channels(tau, with_shake=True, k=1.0):
    """The stance's channels at a time of the loop; k scales the loop's motion (the drop-in fades it in)."""
    e = extras(tau, with_shake)
    lean_x = k * e["lean"]; cyaw_x = k * e["cyaw"]; pump = k * e["pump"]
    return dict(up=DROP - k * e["sink"], fwd=k * e["fwd"], byaw=BODY_YAW, lean=LEAN + lean_x, cyaw=CHEST_YAW + cyaw_x,
                hpitch=HEAD_PITCH - 0.8 * lean_x, hyaw=HEAD_YAW - cyaw_x, sldr=SLDR + k * e["shrug"],
                r1_left=R1[0] + k * e["r_swing"], r1_up=R1[1], r2_left=R2 - pump, pump=pump, hand_w=1.0,
                l1_left=L1[0] + k * e["l_swing"], l1_fwd=L1[1], l2_left=L2 + k * e["l_fold"], heel=HEEL + k * e["heel"])


def loop_feet(c):
    """The loop's feet: both on the floor (297: no hop) -- the rear one on its ball, its heel up as far as the channel says; the lead one flat."""
    return {"L": {"at": [r2(FOOT_L[0]), r2(toes_need(c["heel"])), r2(FOOT_L[1])], "pitch": r2(c["heel"]), "yaw": FOOT_YAW},
            "R": {"at": [r2(FOOT_R[0]), 0.0, r2(FOOT_R[1])], "pitch": 0.0, "yaw": FOOT_YAW}}


def build_loop():
    keys = []
    n = int(round(LOOP_LEN * FPS))
    for i in range(n + 1):
        t = i / FPS
        c = loop_channels(t)
        keys.append(key_for(t, c, loop_feet(c)))
    return {
        "name": "ma_battle_stance",
        "comment": "SMS 262 / 296 / 297 -- GENERATED by tools/anim/stance_curves.py (edit the curves THERE, run it, re-bake): Mario's BATTLE STANCE, the loop. The pose is 262d's (Jaysonn's sprite sheets): a deep lunge, the RIGHT foot forward, the hips low, the body turned 18 to his left and leaning in so the right shoulder leads, the RIGHT fist up in front of his face, the LEFT arm chambered at the chest's side, the head up on the enemy. 296: it moves -- a fighter's bounce in four beats over 2.0 s, the pose the top of each. 297 (Jaysonn: 'lets not make him bob up and down so much'): a LIGHT, SLOW bounce -- the feet stay on the floor (296's hop is gone), he sinks twice a round where 296 dipped four times, and the hips go 3.4 units at the most (296: 9.5 under the pose and 5 over it; 262: 3): a sink into the lead knee and back, a lighter one with a quick tightening shake of the lead fist as he rises. The chest and the fists a beat after the hips, the rear heel lifting a little, the lead fist rolling forward at the enemy on each sink and the rear elbow pumping back against it. The first and the last frame are the same pose moving the same way: it loops. The legs solved onto the floor. ma_battle_stance_in drops him into it. Axes: up (+ = his left), left (+ = nod / tip forward), forward (+ = roll to his left shoulder). Degrees; the rig's units.",
        "base_clip": "ma_wait", "base_frame": 0, "fps": FPS, "length": LOOP_LEN, "loop": True, "legs": "ik", "quiet_readback": True, "keys": keys,
    }


# ---------------------------------------------------------------------------------------------------------------- the drop-in
T0, T1 = HOP[0], HOP[1]
# how far into the stance each part is (0 = the idle, 1 = the pose); the hips lead, the chest and the head after them
IN_BYAW = pchip([(0.00, 0), (0.09, -4), (T0, -1), (T1, 17), (0.56, 20), (0.72, 18), (IN_LEN, 18)])                           # wound up a little the other way first
IN_LEAN = pchip([(0.00, 0), (0.10, 11), (T0 + 0.04, 3), (0.32, 10), (T1 + 0.03, 30), (0.58, 39), (0.74, 30), (IN_LEN, 31)])   # the dip, upright through the jump, pitched in by the landing (past the pose) and back
IN_CYAW = pchip([(0.00, 0), (0.11, -5), (T0 + 0.05, 1), (T1 + 0.02, 15), (0.59, 22), (0.75, 17.5), (IN_LEN, 18)])
# the centre's height off the idle's, ONE curve (no corner in its speed where the feet leave or meet the floor): the wind-up's dip, up through the
# take-off, the jump's top, down through the landing INTO the lunge -- well past the pose (the squash) -- back up over it, and onto it
IN_UP = pchip([(0.00, 0), (0.09, -9.0), (T0, 1.0), (0.21, 12.0), (0.29, HOP[2]), (0.37, 11.0), (T1, -7.5), (0.51, -16.0), (0.57, -17.5), (0.66, -11.8), (0.74, -9.3),
               (0.84, DROP), (IN_LEN, DROP)])                                                    # 297: the landing's sink a little shallower (17.5: was 19) and no bounce back up past the pose (was 1.5 over it)
IN_FWD = pchip([(0.00, 0), (0.09, -2), (T0, 0), (T1, 0), (0.57, 3.0), (0.72, 0.4), (IN_LEN, 0)])
# the feet: (to his left, forward) from the idle's places, eased through the air (under him as he leaves, apart by the top, set down where they stand);
# lifted with the jump and TUCKED up under him (the lead foot more: it kicks forward), pitched off the toes and onto the heel (the lead) or the ball (the rear)
def lerp_air(t, a, b): return a + (b - a) * smooth((t - T0) / (T1 - T0))
IN_LIFT = (26.0, 31.0)      # how high the rear and the lead ankle come off the floor at the jump's top (the centre rises HOP[2]: the difference is the tuck)
IN_PITCH_R = pchip([(0.00, 0), (T0 - 0.05, 0), (T0 + 0.04, 24), (0.32, 6), (T1 - 0.02, -14), (T1 + 0.07, 0), (IN_LEN, 0)])
IN_PITCH_L = pchip([(0.00, 0), (T0 - 0.05, 0), (T0 + 0.04, 28), (T1 - 0.02, 25), (T1 + 0.10, 21), (0.72, 11), (IN_LEN, HEEL)])
IN_YAW = pchip([(0.00, 0), (T0, 0), (T1, FOOT_YAW), (IN_LEN, FOOT_YAW)])
# the arms. The lead fist WHIPS up first (the forearm folded up at the jump's top), is left high as he drops and comes down into its place; the rear
# hand comes up in front of him too, then is snatched back into its chamber as he lands (past it, and back)
IN_R1_LEFT = pchip([(0.00, 0), (0.07, 10), (0.31, -82), (T1 + 0.03, -76), (0.58, -65), (0.74, -70.5), (IN_LEN, R1[0])])
IN_R1_UP = pchip([(0.00, 0), (0.10, 0), (0.31, 22), (T1 + 0.04, 33), (0.66, 29.5), (IN_LEN, R1[1])])
IN_R2 = pchip([(0.00, 0), (0.08, 8), (0.33, -70), (T1 + 0.03, -54), (0.58, -35), (0.74, -46.5), (IN_LEN, R2)])
IN_HAND_W = pchip([(0.00, 0), (0.12, 0), (0.38, 1), (IN_LEN, 1)])
IN_L1_LEFT = pchip([(0.00, 0), (0.10, 12), (0.30, -26), (T1 + 0.06, 30), (0.61, 44), (0.76, 34), (IN_LEN, L1[0])])
IN_L1_FWD = pchip([(0.00, 0), (0.11, 2), (0.30, 6), (T1 + 0.06, -34), (0.62, -45), (0.77, -39.5), (IN_LEN, L1[1])])
IN_L2 = pchip([(0.00, 0), (0.11, 0), (0.31, -60), (T1 + 0.06, -98), (0.62, -113), (0.77, -104), (IN_LEN, L2)])
IN_SLDR = pchip([(0.00, 0), (0.10, -1), (0.30, 5), (T1 + 0.05, 4), (0.70, 3), (IN_LEN, SLDR)])
LOOP_IN = (0.66, 0.88)      # the loop's own motion fades in over the settle


def build_in():
    keys = []
    n = int(round(IN_LEN * FPS))
    for i in range(n + 1):
        t = i / FPS
        if i == 0: keys.append({"t": 0.0, "pose": {}}); continue                                    # the first frame IS the idle's pose
        k = ramp(t, LOOP_IN[0], LOOP_IN[1])
        lc = loop_channels(t - IN_LEN, with_shake=False, k=k)                                        # the loop, as it will be moving when this hands over to it
        air = arc(t, (T0, T1))
        lean = IN_LEAN(t) + (lc["lean"] - LEAN); cyaw = IN_CYAW(t) + (lc["cyaw"] - CHEST_YAW)
        turn = (IN_BYAW(t) + IN_CYAW(t)) / (BODY_YAW + CHEST_YAW)                                    # how far round he is: the head comes back against it
        c = dict(up=IN_UP(t) + (lc["up"] - DROP), fwd=IN_FWD(t) + lc["fwd"], byaw=IN_BYAW(t), lean=lean, cyaw=cyaw,
                 hpitch=HEAD_PITCH * min(1.14, max(0.0, IN_LEAN(t) / LEAN)) - 0.8 * (lc["lean"] - LEAN),   # the head stays on the enemy as he leans in (the landing's overshoot nods it a little: the rest it gives back, off the fist)
                 hyaw=HEAD_YAW * turn - (lc["cyaw"] - CHEST_YAW),
                 sldr=IN_SLDR(t) + (lc["sldr"] - SLDR), r1_left=IN_R1_LEFT(t) + (lc["r1_left"] - R1[0]), r1_up=IN_R1_UP(t), r2_left=IN_R2(t) - lc["pump"],
                 pump=lc["pump"], hand_w=IN_HAND_W(t), l1_left=IN_L1_LEFT(t) + (lc["l1_left"] - L1[0]), l1_fwd=IN_L1_FWD(t), l2_left=IN_L2(t) + (lc["l2_left"] - L2),
                 knees=6.0 * air)
        pr = IN_PITCH_R(t); pl = IN_PITCH_L(t) + (lc["heel"] - HEEL)
        lift_l = IN_LIFT[0] * air; lift_r = IN_LIFT[1] * air
        feet = {"L": {"at": [r2(lerp_air(t, 0.0, FOOT_L[0])), r2(max(lift_l, toes_need(pl))), r2(lerp_air(t, 0.0, FOOT_L[1]))], "pitch": r2(pl), "yaw": r2(IN_YAW(t))},
                "R": {"at": [r2(lerp_air(t, 0.0, FOOT_R[0])), r2(max(lift_r, toes_need(pr))), r2(lerp_air(t, 0.0, FOOT_R[1]))], "pitch": r2(pr), "yaw": r2(IN_YAW(t))}}
        keys.append(key_for(t, c, feet))
    return {
        "name": "ma_battle_stance_in",
        "comment": "SMS 262 / 296 -- GENERATED by tools/anim/stance_curves.py (edit the curves THERE, run it, re-bake): Mario DROPS INTO the battle stance. 296: from the idle a quick dip, a JUMP -- the fists whipping up, the right first, the legs tucked and scissoring under him (the right foot forward, the left back) as he turns -- and he LANDS in the lunge at 0.44 s, heel first in front, on the ball of the rear foot, sinks through the pose (the chest and the fists a beat after the hips) and springs back up to it; the loop's own motion is faded in under the settle, so the last frame is ma_battle_stance's first, moving as it moves (play that loop next). One-shot, 0.90 s, a key every frame; the legs solved onto the floor.",
        "base_clip": "ma_wait", "base_frame": 0, "fps": FPS, "length": IN_LEN, "loop": False, "legs": "ik", "quiet_readback": True, "keys": keys,
    }


def write(script, path):
    lines = ["{"]
    for k in ("name", "comment", "base_clip", "base_frame", "fps", "length", "loop", "legs", "quiet_readback"):
        lines.append(f' "{k}": {json.dumps(script[k])},')
    lines.append(' "keys": [')
    ks = script["keys"]
    for i, k in enumerate(ks):
        lines.append("  " + json.dumps(k, separators=(", ", ": ")) + ("," if i < len(ks) - 1 else ""))
    lines.append(" ]"); lines.append("}")
    with open(path, "w", encoding="utf-8", newline="\n") as f: f.write("\n".join(lines) + "\n")


HERE = os.path.dirname(os.path.abspath(__file__))
ANIMS = os.path.normpath(os.path.join(HERE, "..", "..", "assets", "Mario", "Anims"))

if __name__ == "__main__":
    loop = build_loop(); drop_in = build_in()
    write(loop, os.path.join(ANIMS, "ma_battle_stance.pose.json")); write(drop_in, os.path.join(ANIMS, "ma_battle_stance_in.pose.json"))
    a, b = loop["keys"][0]["pose"], loop["keys"][-1]["pose"]
    seam = max(abs(x[1] - y[1]) for j in a for x, y in zip(a[j], b[j]))
    la, lb = drop_in["keys"][-1]["pose"], loop["keys"][0]["pose"]
    hand = max(abs(x[1] - y[1]) for j in la for x, y in zip(la[j], lb[j]))
    sinks = [SINK(i / 100) for i in range(int(LOOP_LEN * 100))]
    sinks = [BOB * s for s in sinks]
    print(f"wrote ma_battle_stance ({len(loop['keys'])} keys, {LOOP_LEN} s) and ma_battle_stance_in ({len(drop_in['keys'])} keys, {IN_LEN} s) into {ANIMS}: "
          f"the loop's centre goes {max(sinks):.1f} under the pose and {-min(sinks):.1f} over it (BOB {BOB}; the feet stay on the floor); "
          f"the loop's seam {seam:.3f} deg / units apart; the drop-in's last key to the loop's first {hand:.3f}; the drop-in's jump {T0}..{T1} s, {HOP[2]} high")
