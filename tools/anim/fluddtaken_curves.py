"""fluddtaken_curves.py -- SMS 292 / 295: Mario's FLUDD-TAKEN clip (the rematch intro's ma_fludd_taken) written as MOTION CURVES, as the look-about is (lookabout_curves.py).

King Boo's Boos tug the pack on his back for 0.45 s (SmsFluddSnatch.GrabSeconds: the clip starts with the tug), it TEARS OFF at TEAR, and they fly up and away
behind him. 294's choreography (Jaysonn: "when the boos take fludd he turns to them reaching out for fludd and then hears king boo and turns around to him")
-- 295 (Jaysonn: "mario looks so robotic. its the right idea but we need mario to move more naturally ... give mario more character"): the WHOLE BODY acts now,
all of it IN THE CLIP (294 turned him by code like a turntable on frozen legs, only the chest, the head and two arms moving). The baker's 295 tools do it
(tools/anim/bake_anim.gd): "heading" turns the whole body, the LEGS ARE SOLVED onto the floor under a centre that crouches, travels and jumps ("legs": "ik",
"feet"), the head holds a GAZE in the world while the body turns under it ("look"), the upper arms are POINTED at things ("aim"), and the legs borrow THE
GAME'S OWN MOTION where it has one ("from": ma_push's driving legs, ma_jump's jump legs). The beats (seconds of the clip; the flight's clock is this minus TEAR):

  0.00  the YANK    hauled back by the pack: the chest arched, the arms thrown up in front of him
  0.10  the STRAIN  he leans into it and RUNS ON THE SPOT against them (the game's own pushing legs, quick), the arms pumping, the head down
  0.45  the TEAR    the pack lets go and he pitches forward off the pull -- two stumbling steps, the arms thrown back, then out for balance
  0.62  "huh?"      the head comes round over his right shoulder and up -- he sees them -- the chest twisting after it
  0.92  HOP-TURN    a quick hop round to his right to face them (wound up to the left first; arms flung wide; the head already there), back toward them
  1.32  REACH 1     ...straight out of the landing into a JUMP after the pack, the left arm stretched up and out at it, the face turned up to it
  1.80  REACH 2     a bigger one, BOTH arms up, arched, the heels kicked up behind -- and down
  2.30  the YEARN   up on his toes, one arm still stretched after it ... and it SINKS: the shoulders go, the arms hang, still watching it leave
  2.70  the LAUGH   (SmsFluddSnatch.LaughAt 2.25 into the flight) the FLINCH: ducked, hunched, the hands snatched in
  2.86  SCARED HOP  he jumps out of his skin -- knees up, arms and legs flung wide -- spinning on round to his right to King Boo's spot
  3.14  the GUARD   lands low and wide, arms out, frozen; then eases up, the feet stepping back in, into the idle for the look-about (3.75)

Every jump is ballistic (a parabola: about the game's own gravity), with a crouch before it and a squash after, off the toes and onto them; he TRAVELS (the
stumble carries him forward, the hop and the first jump bring him back), so the feet step and plant; the waist winds up against each turn and overshoots
after it; the two arms never move alike. The body ends turned -360: the way it began, so nothing outside the clip has to turn him (SmsFluddSnatch.TurnToBoos
stays off).

Edit the numbers, run this file from the project root (python tools/anim/fluddtaken_curves.py), then bake:
    godot --headless -s tools/anim/bake_anim.gd -- res://assets/Mario/Anims/ma_fludd_taken.pose.json res://assets/Mario/Anims/ma_fludd_taken.tres
What goes WITH these times (move a beat here, move it there): SmsFluddSnatch.GrabSeconds (TEAR), FlyOffSeconds (LENGTH - TEAR) and LaughAt (LAUGH - TEAR);
the Boos' flight (SnatchShare / DangleShare: they whip the pack up clear of his head before he straightens, and dangle it over his jumps); and the clip's
SOUNDS -- his steps and landings and his voice -- in SmsMarioSound.PortClips["ma_fludd_taken"] (a frame there = a time here x 60).
A key every frame (30 a second) so the baker's cubic has nothing to overshoot. Angles in degrees, lengths in the rig's units (he stands 145 to the cap's
top). Axes (the body's, carried by the heading): "up" + = turn to HIS left; "left" + = nod / tip forward (- = look up / lean back); "forward" + = roll toward
his left shoulder. An arm is a DIRECTION for the upper arm -- (out from his middle, up, forward) -- and an elbow bend on top of the idle's (+ = more bent,
on either arm: the baker's "hinge" is flexion, not mirrored). His head is as tall as his arm is long and wider than his shoulders: a raised arm cannot
get over it. A REACH goes forward of his face (about 45 degrees up) with the body arched back under it -- straighter up and, from the side, the glove
sits over his face. A big swing is keyed THROUGH THE FRONT (down, forward, up): two far-apart directions blend through the side, fast, like a wing.
"""
import json, math, os

FPS = 30
TEAR = 0.45        # s: the tug's end -- the pack comes away (SmsFluddSnatch.GrabSeconds)
LAUGH = 2.70       # s: King Boo's short laugh (TEAR + SmsFluddSnatch.LaughAt 2.25) -- the flinch answers it
LENGTH = 3.75      # s: TEAR + the flight (SmsFluddSnatch.FlyOffSeconds 3.30)
# the jumps: (leaves the floor, lands, height). The game's gravity near enough: 8 h / T^2 = 1900..2900 units/s^2
T1 = (0.92, 1.18, 16.0)    # the hop-turn to the Boos
RA = (1.32, 1.68, 40.0)    # the first reach
RB = (1.80, 2.22, 56.0)    # the second, bigger
T2 = (2.86, 3.14, 28.0)    # the scared hop-turn back
HOPS = (T1, RA, RB, T2)
# the strain's legs: the game's ma_push (0.88 s a cycle), played PUSH_SPEED times as fast from PUSH_FROM (the right foot kicked back, the left under him)
PUSH_LEN = 0.88; PUSH_SPEED = 2.5; PUSH_FROM = 0.495; PUSH_AT = 0.10


def clamp01(u): return 0.0 if u < 0.0 else 1.0 if u > 1.0 else u
def smooth(u): u = clamp01(u); return u * u * (3.0 - 2.0 * u)
def ramp(t, a, b): return smooth((t - a) / (b - a)) if b > a else (1.0 if t >= a else 0.0)
def bump(t, a, b, c, d): return min(ramp(t, a, b), 1.0 - ramp(t, c, d))          # up over a..b, held, down over c..d
def hop(t, h): u = (t - h[0]) / (h[1] - h[0]); return 4.0 * h[2] * u * (1.0 - u) if 0.0 < u < 1.0 else 0.0   # the ballistic arc
def arc(t, h): u = (t - h[0]) / (h[1] - h[0]); return math.sin(math.pi * u) if 0.0 < u < 1.0 else 0.0        # 0 at the floor, 1 at the top
def turn(t, h): u = clamp01((t - (h[0] - 0.03)) / ((h[1] + 0.03) - (h[0] - 0.03))); return 0.55 * u + 0.45 * smooth(u)   # the spin: begun as he pushes off, near steady in the air
def air(h, v0, v1, n=6): return [(h[0] + (h[1] - h[0]) * i / n, v0 + (v1 - v0) * i / n) for i in range(n + 1)]             # a straight line through a jump (nothing pushes him in the air)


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


# ---------------------------------------------------------------------------------------------------------------- the body
# WHERE HE IS, forward (+) of where he began, in the world (the way he faced at the start): hauled back by the yank, a little gained in the strain, the
# stumble forward off the tear (well clear of the pack lifting behind him: the Boos whip it up over the spot he left, SmsFluddSnatch.SnatchShare); the
# hop-turn and the two jumps carry him back toward it (straight lines through the air: nothing pushes him there), ending where he began
AFTER_T1 = [(1.25, 12.8)] + air(RA, 12.5, 6.0) + [(1.74, 5.8)] + air(RB, 5.6, 0.0) + [(LENGTH, 0)]      # from the hop-turn's landing on: under him, each reach a little nearer the pack
CX = pchip([(0.00, 0), (0.08, -5), (0.20, -2), (0.45, 2), (0.56, 17), (0.70, 18), (0.86, 17.5)] + air(T1, 17, 13) + AFTER_T1)
# the feet, forward in the world. The strain's legs are the game's (the solve is under them); from the tear: the RIGHT foot swings through from behind into
# the catch-step, the LEFT follows a beat later; from the hop-turn on they come down under him
FXR = pchip([(0.00, 0), (0.05, 0), (0.13, -10), (0.40, -10), (0.45, -16), (0.50, 0), (0.57, 22), (0.92, 22)] + air(T1, 22, 13)[1:] + AFTER_T1)
FXL = pchip([(0.00, 0), (0.40, 0), (0.45, 7), (0.60, 7), (0.74, 16), (0.92, 16)] + air(T1, 16, 13)[1:] + AFTER_T1)
# ...and lifted in their steps (the jumps' arcs and tucks are added below): the right swinging through, the left's follow-up; the guard's feet stepping back in
STEP_R = pchip([(0.00, 0), (0.05, 0), (0.13, 10), (0.40, 10), (0.45, 18), (0.50, 12), (0.57, 0), (3.58, 0), (3.63, 3.5), (3.68, 0), (LENGTH, 0)])
STEP_L = pchip([(0.00, 0), (0.40, 0), (0.45, 4), (0.50, 3), (0.545, 0), (0.60, 0), (0.67, 7), (0.74, 0), (3.49, 0), (3.54, 3.5), (3.59, 0), (LENGTH, 0)])
# the feet apart (each out from his middle): flung wide in the scared hop, the guard's wide stance, stepped back in one after the other
WIDE_L = pchip([(0.00, 0), (T2[0], 0), (2.98, 11), (T2[1], 7), (3.49, 7), (3.59, 0), (LENGTH, 0)])
WIDE_R = pchip([(0.00, 0), (T2[0], 0), (3.00, 10), (T2[1], 7), (3.58, 7), (3.68, 0), (LENGTH, 0)])
# the feet's pitch on the floor (+ = toes down / the heel up, - = toes up): the swinging foot's toes down behind, heel first into the catch-step; the
# left's heel peeling as he goes over it; up on his toes in the yearn. (In the air and off the toes: added below.)
PITCH_R = pchip([(0.00, 0), (0.05, 0), (0.13, 30), (0.40, 30), (0.45, 35), (0.52, -8), (0.60, 0), (2.33, 0), (2.41, 22), (2.48, 22), (2.58, 0), (LENGTH, 0)])
PITCH_L = pchip([(0.00, 0), (0.48, 0), (0.58, 24), (0.66, 12), (0.74, 0), (2.33, 0), (2.41, 22), (2.48, 22), (2.58, 0), (LENGTH, 0)])
# the centre's height off the idle's (the jumps' arcs are added on top): hauled up by the yank; (the strain's height is ma_push's own, plus a bob over the left foot's push that keeps its sole on the floor); the lurch and the
# catch; the crouch before each jump -- the squash of one landing is the wind-up of the next; up through the toes as he leaves and meets the floor; the
# stretch of the yearn, the sag; the flinch's duck; the guard, and up
CENTRE_UP = pchip([(0.00, 0), (0.06, 2.5), (0.14, 2), (0.18, 2.6), (0.23, 4.9), (0.28, 2), (0.45, 2), (0.54, -10), (0.60, -12), (0.72, -5), (0.80, -4), (0.885, -11),
                   (T1[0], 3), (T1[0] + 0.03, 4), (T1[1] - 0.03, 4), (T1[1], 2), (1.23, -11), (1.285, -13),
                   (RA[0], 3), (RA[0] + 0.03, 4), (RA[1] - 0.03, 4), (RA[1], 2), (1.73, -12), (1.765, -14),
                   (RB[0], 3), (RB[0] + 0.03, 4), (RB[1] - 0.03, 4), (RB[1], 2), (2.27, -13), (2.33, -6), (2.41, 7), (2.48, 6.5), (2.62, -9), (2.72, -10.5), (2.76, -10.5), (2.83, -14),
                   (T2[0], 3), (T2[0] + 0.03, 4), (T2[1] - 0.03, 4), (T2[1], 2), (3.19, -13), (3.27, -9), (3.36, -10.5), (3.50, -9), (3.70, -1), (LENGTH, 0)])
# the waist's own turn over the feet: wound up to his LEFT before each hop to the right, thrown ahead of the spin, past it at the landing and back
WAIST_YAW = pchip([(0.00, 0), (0.62, 0), (0.76, -6), (0.82, -4), (0.89, 10), (0.95, -12), (T1[1], -14), (1.26, 4), (1.34, 0),
                   (2.74, 0), (2.83, 8), (2.89, -12), (T2[1], -15), (3.24, 5), (3.36, 0), (LENGTH, 0)])
# the chest about the lateral axis (+ = tipped forward): arched back by the yank, leaning into the strain, pitched right over off the tear, into each
# crouch, arched back up each jump, the yearn's stretch, the sag, hunched in the flinch, the guard
CHEST_TIP = pchip([(0.00, 0), (0.07, -16), (0.16, 8), (0.30, 22), (0.44, 27), (0.53, 42), (0.60, 30), (0.72, 8), (0.80, 4), (0.885, 14), (0.97, -4), (T1[1] - 0.03, 2), (1.23, 14), (1.285, 16),
                   (1.38, -14), (1.50, -24), (1.62, -14), (1.73, 14), (1.765, 16), (1.87, -18), (2.01, -30), (2.17, -14), (2.27, 16), (2.33, 8), (2.41, -16), (2.48, -16), (2.62, 24), (2.72, 27), (2.76, 27), (2.82, 26),
                   (2.92, -4), (3.10, 2), (3.19, 16), (3.28, 10), (3.50, 9), (3.72, 0.5), (LENGTH, 0)])
# the chest's turn (- = to his right): after the head in the look back, ahead of the hips in each spin
CHEST_YAW = pchip([(0.00, 0), (0.62, 0), (0.76, -30), (0.84, -24), (0.89, -8), (0.95, -30), (T1[1], -8), (1.26, 0),
                   (2.74, 0), (2.83, -26), (2.90, -30), (T2[1], -8), (3.22, 4), (3.32, 0), (LENGTH, 0)])
# the chest's roll (- = toward his right shoulder: the LEFT shoulder up, under the reaching arm)
CHEST_ROLL = pchip([(0.00, 0), (1.32, 0), (1.42, -9), (1.60, -9), (1.70, 0), (2.33, 0), (2.41, -8), (2.48, -8), (2.60, 0), (LENGTH, 0)])
# the GAZE (the head, in the world; the same count as the heading: -180 = behind him the way a turn to his right gets there): ahead; round over his right
# shoulder at the Boos; held on the pack as it climbs through the hop-turn, both reaches and the yearn; SNAPPED on round toward the laugh; ahead
LOOK_YAW = pchip([(0.00, 0), (0.60, 0), (0.74, -150), (0.92, -172), (1.02, -180), (2.72, -180), (2.82, -300), (2.95, -350), (3.10, -360), (LENGTH, -360)])
LOOK_PITCH = pchip([(0.00, 0), (0.05, -14), (0.12, 6), (0.25, -14), (0.44, -10), (0.54, -25), (0.64, -5), (0.76, 25), (0.92, 35), (1.10, 50), (1.50, 62), (1.68, 55), (2.00, 68), (2.22, 58), (2.44, 60), (2.64, 42), (2.74, 40),
                    (2.80, 15), (2.95, 0), (3.20, -4), (3.40, 2), (LENGTH, 0)])

# ---------------------------------------------------------------------------------------------------------------- the arms
# the upper arm's DIRECTION (out from his middle, up, forward) and the elbow's bend on top of the idle's 58 degrees (+ = more bent, - = straighter). None =
# the idle's own direction (hanging). The two arms are keyed apart: never the same pose on the same frame.
ARM_L = [(0.00, None, 0),
         (0.09, (0.60, 0.26, 0.76), -26),      # thrown up in front of him by the yank
         (0.19, (0.42, -0.75, -0.51), 26),     # the strain: a runner's arms pumping -- back
         (0.32, (0.50, -0.40, 0.77), 18),      #   forward
         (0.45, (0.42, -0.72, -0.55), 24),     #   back, as it tears
         (0.56, (0.56, -0.32, -0.76), -16),    # left behind him by the lunge
         (0.70, (0.84, -0.22, 0.50), -14),     # out wide for balance (the right is up in front)
         (0.80, (0.60, -0.78, 0.10), -5),
         (0.89, (0.52, -0.58, -0.63), -12),    # the wind-up: back
         (1.03, (0.84, -0.16, 0.52), -14),     # swung out by the spin, loose, thrown round ahead of it (the right trails): not the scared hop's star
         (1.13, (0.86, -0.28, 0.42), -16),
         (1.24, (0.42, -0.90, -0.06), -4),     # down by his side: the jump's wind-up
         (1.35, (0.48, -0.05, 0.88), -30),     #   ...swung up through the front as he pushes off (the arm leads the legs)
         (1.46, (0.40, 0.56, 0.73), -50),      # REACH 1: stretched out and UP after the pack, the elbow straight -- 297: UNDER his chin's line, the glove (HAND_L) turning up at the pack from there
         (1.60, (0.40, 0.58, 0.71), -52),
         (1.72, (0.46, 0.40, 0.79), -28),      # the landing: it dips -- he never takes it off the pack
         (1.80, (0.44, 0.50, 0.75), -36),
         (1.93, (0.40, 0.58, 0.71), -48),      # REACH 2
         (2.04, (0.38, 0.60, 0.70), -53),      #   the stretch at the top
         (2.16, (0.42, 0.54, 0.73), -44),      #   falling: still up at it
         (2.27, (0.48, 0.22, 0.85), -18),      # the landing's dip
         (2.40, (0.40, 0.57, 0.72), -50),      # the YEARN: still reaching, on his toes
         (2.48, (0.40, 0.56, 0.73), -48),
         (2.58, (0.44, -0.10, 0.89), -32),     # ...and it SINKS, down through the front
         (2.68, (0.30, -0.90, 0.30), -24),     #   limp (a beat after the right)
         (2.76, (0.30, -0.91, 0.28), -24),
         (2.84, (0.80, -0.42, 0.43), 32),      # the FLINCH: snatched in, in front of his chest
         (2.96, (0.84, 0.44, 0.32), -34),      # the scared hop: flung out wide (higher than the right, thrown round ahead of the spin)
         (3.10, (0.88, 0.36, 0.30), -30),
         (3.21, (0.76, -0.40, 0.52), 22),      # the guard: half raised in front of him (the right lower and wider)
         (3.50, (0.74, -0.50, 0.45), 18),
         (3.72, None, 0), (LENGTH, None, 0)]
ARM_R = [(0.00, None, 0),
         (0.08, (0.62, 0.18, 0.76), -30),
         (0.20, (0.50, -0.42, 0.76), 18),      # the strain: forward while the left is back
         (0.33, (0.52, -0.70, -0.49), 22),
         (0.45, (0.50, -0.38, 0.78), 18),      # forward as it tears
         (0.55, (0.50, -0.25, -0.83), -22),
         (0.68, (0.70, 0.00, 0.71), -24),
         (0.80, (0.62, -0.75, 0.00), -5),
         (0.89, (0.15, -0.70, 0.70), 8),       # the wind-up: forward and across
         (1.02, (0.94, -0.30, 0.08), -18),     # swung out, trailing the spin
         (1.14, (0.92, -0.36, 0.14), -16),
         (1.28, (0.38, -0.66, -0.65), -8),
         (1.42, (0.62, -0.42, -0.66), -12),    # REACH 1: back and out for balance
         (1.60, (0.62, -0.45, -0.64), -10),
         (1.70, (0.38, -0.66, -0.65), -8),     # the wind-up: down and back
         (1.78, (0.40, -0.90, 0.12), -8),      #   ...swung through under the shoulder as he pushes off
         (1.86, (0.48, -0.12, 0.87), -28),     #   up the front
         (1.94, (0.46, 0.66, 0.60), -44),      # REACH 2: both -- 297: the right the HIGHER (it is the far one from the snatch's camera: behind his face, it cannot hide it, and its glove shows past his nose)
         (2.04, (0.44, 0.72, 0.53), -50),
         (2.15, (0.54, 0.48, 0.69), -38),
         (2.265, (0.45, -0.40, 0.80), 5),      # the landing: down in front of him for balance (the left still held out)
         (2.41, (0.60, 0.40, 0.69), -30),      # the yearn: the right up too, lower and wider
         (2.49, (0.60, 0.36, 0.71), -28),
         (2.62, (0.32, -0.90, 0.30), -24),
         (2.76, (0.33, -0.90, 0.28), -24),
         (2.83, (0.80, -0.50, 0.34), 30),
         (2.95, (0.96, 0.26, 0.05), -38),      # the scared hop: flung wide, trailing the spin
         (3.10, (0.95, 0.22, 0.18), -34),
         (3.20, (0.78, -0.55, 0.30), 18),
         (3.50, (0.76, -0.58, 0.29), 16),
         (3.72, None, 0), (LENGTH, None, 0)]
# the idle's own upper arms (ma_wait at 0: the shoulder to the elbow), as (out, up, forward)
IDLE_L = (0.692, -0.720, -0.047); IDLE_R = (0.741, -0.627, -0.242)


def arm_curves(keys, idle):
    comps = [pchip([(k[0], (k[1] or idle)[i]) for k in keys]) for i in range(3)]
    elbow = pchip([(k[0], k[2]) for k in keys])
    def f(t):
        v = [c(t) for c in comps]; n = math.sqrt(sum(x * x for x in v)) or 1.0
        return [x / n for x in v], elbow(t)
    return f


ARM_L_AT = arm_curves(ARM_L, IDLE_L); ARM_R_AT = arm_curves(ARM_R, IDLE_R)

# ---------------------------------------------------------------------------------------------------------------- the hands (297)
# Jaysonn, of the two jumps: "have his hands positioned a little better, more like he's reaching for FLUDD -- they look kinda flat right now". His glove is 35
# long -- longer than his whole arm (13.7 + 12.0) -- so where the HAND points is most of what a reach reads as, and until now the wrists were nobody's: left
# as the idle has them (bent 32 degrees off the forearm) they were carried round by whatever swung the arm, and in the reaches the gloves lay flopped back
# beside his head with the fingers out sideways. Now the hands are keyed through the reaches (the baker's "hand" turn). A key: (time, the FINGERS' way, the
# PALM's way -- both (out from his middle, up, forward) --, how much of it over the hand as the arm carries it (0..1), a CURL in degrees: + = the fingers
# tipped toward the palm, the SNATCH at the pack at each jump's top; - = thrown back open, the stretch). None = whatever the next key says (at weight 0 it
# does not show). The fingers go a little steeper than the arm (up at the pack: the glove tops his cap); the palms face in and down at it, the left's more
# in, the right's more down -- never the same hand twice. On each swing up the hand DRAGS (it trails the arm, the fingers still down) and whips past.
HAND_L = [(0.00, None, None, 0.0, 0),
          (1.22, (0.30, -0.80, 0.52), (-0.80, -0.10, 0.58), 0.0, 0),      # hanging by his side in the wind-up: the idle's own
          (1.30, (0.30, -0.62, 0.72), (-0.60, -0.50, 0.62), 0.5, 0),      # the swing up: the hand trails the arm
          (1.38, (0.28, 0.10, 0.95), (-0.55, -0.75, 0.36), 1.0, -8),      #   ...whipped up after it
          (1.46, (0.22, 0.76, 0.61), (-0.58, -0.50, 0.64), 1.0, -10),     # REACH 1: past the arm's line, up at the pack, the fingers thrown open
          (1.52, (0.22, 0.73, 0.65), (-0.58, -0.52, 0.63), 1.0, 22),      #   the SNATCH at the top: closing on the air
          (1.60, (0.22, 0.72, 0.66), (-0.58, -0.53, 0.62), 1.0, 6),
          (1.72, (0.26, 0.50, 0.83), (-0.58, -0.66, 0.48), 1.0, 0),       # the landing: it dips with the arm, still out at it
          (1.80, (0.24, 0.62, 0.75), (-0.58, -0.60, 0.55), 1.0, -4),
          (1.93, (0.22, 0.76, 0.61), (-0.58, -0.50, 0.64), 1.0, -10),     # REACH 2: the stretch
          (2.03, (0.20, 0.75, 0.63), (-0.58, -0.50, 0.64), 1.0, 24),      #   the snatch -- the bigger one
          (2.13, (0.22, 0.72, 0.66), (-0.58, -0.53, 0.62), 1.0, 8),
          (2.27, (0.28, 0.36, 0.89), (-0.55, -0.76, 0.34), 1.0, 0),       # the landing's dip
          (2.40, (0.22, 0.75, 0.62), (-0.58, -0.51, 0.63), 1.0, -8),      # the YEARN: stretched after it, the fingers spread
          (2.48, (0.22, 0.74, 0.64), (-0.58, -0.52, 0.63), 1.0, 4),
          (2.58, (0.30, 0.30, 0.90), (-0.50, -0.78, 0.38), 0.8, 26),      # ...and it SINKS: the hand trails the arm down, the fingers folding
          (2.68, None, None, 0.0, 0), (LENGTH, None, None, 0.0, 0)]       #   limp: the idle's own again
HAND_R = [(0.00, None, None, 0.0, 0),
          (1.74, (0.30, -0.70, 0.64), (-0.50, -0.50, 0.70), 0.0, 0),      # (reach 1: back and out for balance, as the arm carries it)
          (1.82, (0.30, -0.50, 0.81), (-0.62, -0.60, 0.50), 0.6, 0),      # swung through under the shoulder: trailing
          (1.89, (0.34, 0.24, 0.91), (-0.66, -0.68, 0.32), 1.0, -8),
          (1.96, (0.26, 0.86, 0.44), (-0.76, -0.30, 0.57), 1.0, -8),      # REACH 2: steeper than the left, its open palm turned in (to the snatch's camera)
          (2.07, (0.24, 0.87, 0.43), (-0.76, -0.29, 0.58), 1.0, 20),      #   its snatch, a beat after the left's
          (2.15, (0.34, 0.66, 0.67), (-0.72, -0.44, 0.54), 1.0, 6),
          (2.265, (0.34, -0.22, 0.91), (-0.20, -0.95, 0.24), 1.0, 0),     # the landing: down in front of him for balance, the palm to the floor
          (2.41, (0.42, 0.62, 0.66), (-0.66, -0.48, 0.58), 1.0, -5),      # the yearn: up too, lower and wider
          (2.49, (0.42, 0.58, 0.70), (-0.66, -0.50, 0.56), 1.0, 5),
          (2.60, None, None, 0.0, 0), (LENGTH, None, None, 0.0, 0)]       # limp (a beat before the left)
HAND_MAX = 55      # the most the fingers bend off the forearm's line (the baker pulls them back toward it past this)


def hand_curves(keys):
    """A hand's curves from its keys: f(t) -> (the fingers' way, the palm's way, the weight) with the curl worked in (the fingers tipped toward the palm)."""
    filled = []
    for i, k in enumerate(keys):                                                              # a None borrows the nearest key that says a way (the next, else the last)
        if k[1] is not None: filled.append(k); continue
        j = next((x for x in keys[i:] if x[1] is not None), None) or next(x for x in reversed(keys[:i]) if x[1] is not None)
        filled.append((k[0], j[1], j[2], k[3], k[4]))
    fing = [pchip([(k[0], k[1][i]) for k in filled]) for i in range(3)]
    palm = [pchip([(k[0], k[2][i]) for k in filled]) for i in range(3)]
    wt = pchip([(k[0], k[3]) for k in filled]); curl = pchip([(k[0], k[4]) for k in filled])
    def f(t):
        fv = [c(t) for c in fing]; n = math.sqrt(sum(x * x for x in fv)) or 1.0; fv = [x / n for x in fv]
        pv = [c(t) for c in palm]; d = sum(a * b for a, b in zip(pv, fv)); pv = [a - d * b for a, b in zip(pv, fv)]      # square to the fingers
        n = math.sqrt(sum(x * x for x in pv)) or 1.0; pv = [x / n for x in pv]
        a = math.radians(curl(t)); ca = math.cos(a); sa = math.sin(a)
        return [ca * x + sa * y for x, y in zip(fv, pv)], [ca * y - sa * x for x, y in zip(fv, pv)], clamp01(wt(t))
    return f


HAND_L_AT = hand_curves(HAND_L); HAND_R_AT = hand_curves(HAND_R)


def heading(t): return -180.0 * turn(t, T1) - 180.0 * turn(t, T2)
def shake(t): return bump(t, 0.12, 0.18, 0.38, 0.45) * math.sin(2.0 * math.pi * 5.5 * t)     # the Boos' tugs, felt
def w_push(t): return bump(t, 0.06, 0.14, TEAR, TEAR + 0.08)                                  # the strain's legs: the game's ma_push
def w_jump(t): return bump(t, RA[0] + 0.03, RA[0] + 0.13, RA[1] - 0.13, RA[1] - 0.02)         # the first reach's legs: the game's jump (in once he is off the floor, out before he is back on it)
def toes_need(p):                                                                             # how far the ankle must be up for a foot pitched p not to dip under the floor
    return max(0.0, (23.0 if p > 0.0 else 16.0) * math.sin(math.radians(abs(p))) - 9.2 * (1.0 - math.cos(math.radians(p))))   # the shoe: its toe 23 ahead of the ankle, its heel 16 behind, the sole 9 under


HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, "..", "..", "assets", "Mario", "Anims", "ma_fludd_taken.pose.json"))


def r2(x): return round(float(x), 2)
def r3(x): return round(float(x), 3)


def build():
    keys = []
    n = int(round(LENGTH * FPS))
    for i in range(n + 1):
        t = i / FPS
        if i == 0: keys.append({"t": 0.0, "pose": {}}); continue                                      # the first frame IS the idle's pose
        if i == n: keys.append({"t": r2(LENGTH), "heading": -360.0, "pose": {}}); continue            # and the last: the idle again, turned full circle
        hd = heading(t); c = math.cos(math.radians(hd)); s = math.sin(math.radians(hd))
        def body(wf, bl=0.0, bf=0.0): return (bl - wf * s, bf + wf * c)                               # a place forward in the WORLD (+ his own left / forward) -> (left, forward) in his own frame, as turned
        up = sum(hop(t, h) for h in HOPS)                                                             # the feet off the floor
        cy = CENTRE_UP(t) + up
        # the feet in the air: tucked a little in the hop-turn; the heels kicked up behind in the second reach; knees up (the left higher) in the scared hop.
        # Off the toes and onto them: pitched as he leaves and lands, pointed in the air
        air_pitch = sum(32.0 * bump(t, h[0] - 0.05, h[0] + 0.04, h[1] - 0.06, h[1] + 0.05) for h in HOPS) + 14.0 * arc(t, RB)
        tuck_l = 6.0 * arc(t, T1) + 8.0 * arc(t, RB) + 18.0 * arc(t, T2); tuck_r = 4.0 * arc(t, T1) + 10.0 * arc(t, RB) + 12.0 * arc(t, T2)
        back = 13.0 * arc(t, RB)
        pl = PITCH_L(t) + air_pitch; pr = PITCH_R(t) + air_pitch
        ll, lf = body(FXL(t), WIDE_L(t), -back); rl, rf = body(FXR(t), -WIDE_R(t), -back * 0.8)
        feet = {"L": {"at": [r2(ll), r2(max(up + tuck_l + STEP_L(t), toes_need(pl))), r2(lf)], "pitch": r2(pl), "yaw": r2(1.6 * WIDE_L(t))},
                "R": {"at": [r2(rl), r2(max(up + tuck_r + STEP_R(t), toes_need(pr))), r2(rf)], "pitch": r2(pr), "yaw": r2(-1.6 * WIDE_R(t))}}
        sh = shake(t)
        cl, cf = body(CX(t), 0.0, -1.5 * sh)
        (ld, le) = ARM_L_AT(t); (rd, re) = ARM_R_AT(t)
        (lhf, lhp, lhw) = HAND_L_AT(t); (rhf, rhp, rhw) = HAND_R_AT(t)                                 # 297: the hands through the reaches
        pose = {
            "center": [["move_up", r2(cy)], ["move_forward", r2(cf)], ["move_left", r2(cl)]],
            "jnt_waist": [["up", r2(WAIST_YAW(t))]],
            "jnt_chest": [["left", r2(CHEST_TIP(t) - 2.5 * sh)], ["up", r2(CHEST_YAW(t))], ["forward", r2(CHEST_ROLL(t))]],
            "jnt_arm_L1": [["aim", [r3(ld[0]), r3(ld[1]), r3(ld[2])]]],
            "jnt_arm_L2": [["hinge", r2(le)]],                                                        # the baker's hinge is + = flexion on EITHER arm (no mirror)
            "jnt_arm_R1": [["aim", [r3(-rd[0]), r3(rd[1]), r3(rd[2])]]],
            "jnt_arm_R2": [["hinge", r2(re)]],
        }
        if lhw > 0.004: pose["jnt_hand_L"] = [["hand", {"fingers": [r3(lhf[0]), r3(lhf[1]), r3(lhf[2])], "palm": [r3(lhp[0]), r3(lhp[1]), r3(lhp[2])], "w": r3(lhw), "max": HAND_MAX}]]
        if rhw > 0.004: pose["jnt_hand_R"] = [["hand", {"fingers": [r3(-rhf[0]), r3(rhf[1]), r3(rhf[2])], "palm": [r3(-rhp[0]), r3(rhp[1]), r3(rhp[2])], "w": r3(rhw), "max": HAND_MAX}]]
        key = {"t": round(t, 4), "heading": r2(hd), "pose": pose, "feet": feet,
               "knees": r2(min(14.0, max(0.0, -0.9 * CENTRE_UP(t))) + 12.0 * arc(t, T2) + 4.0 * arc(t, T1) + 6.0 * bump(t, T2[1], T2[1] + 0.06, 3.45, 3.62)),
               "look": {"yaw": r2(LOOK_YAW(t)), "pitch": r2(LOOK_PITCH(t)), "w": r2(min(ramp(t, 0.0, 0.10), 1.0 - ramp(t, LENGTH - 0.25, LENGTH - 0.03))), "max_up": 55}}
        frm = []
        wp = w_push(t); wj = w_jump(t)
        if wp > 0.001: frm.append({"clip": "ma_push", "t": r3((PUSH_FROM + (t - PUSH_AT) * PUSH_SPEED) % PUSH_LEN), "w": r2(wp), "bones": ["legs", "waist", "center", "centerpos"]})
        if wj > 0.001: frm.append({"clip": "ma_jump", "t": 0.30, "w": r2(wj), "bones": ["legs"]})
        if frm: key["from"] = frm
        keys.append(key)
    return {
        "name": "ma_fludd_taken",
        "comment": "SMS 292 / 295 -- GENERATED by tools/anim/fluddtaken_curves.py (edit the curves THERE, run it, re-bake): King Boo's Boos take the FLUDD off Mario's back in the rematch intro (SmsFluddSnatch). 295: the whole body acts, in the clip -- the yank, the strain (running on the spot against them: ma_push's legs), the tear (pitched forward, two stumbling steps), the look back over his right shoulder, a HOP-TURN round to face them, two JUMPS reaching after the pack, the yearn on his toes and the sag; King Boo's laugh at 2.70 s: the flinch, a SCARED HOP spinning on round to King Boo's spot, the guard, and up into the idle. The heading ends at -360 (the way he began). One-shot, 3.75 s, a key every frame; the legs solved onto the floor. Axes: up (+ = his left), left (+ = nod / tip forward), forward (+ = roll to his left shoulder), hinge (the joint's own), aim ([left, up, forward]: the bone pointed that way). Degrees; the rig's units.",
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
    lines = ["{"]
    for k in ("name", "comment", "base_clip", "base_frame", "fps", "length", "loop", "legs", "quiet_readback"):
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
    tops = ", ".join(f"{h[2]:.0f} at {(h[0] + h[1]) / 2:.2f} s" for h in HOPS)
    print(f"wrote {OUT}: {len(script['keys'])} keys over {LENGTH} s; the jumps' tops {tops}; the heading {heading(1.25):.0f} after the first turn, {heading(3.3):.0f} after the second; the laugh's flinch from {LAUGH} s")
