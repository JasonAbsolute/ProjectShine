extends SceneTree
# gen_petey_buried_clips.gd -- BUILDS the clips Petey plays while he is BURIED in his cave's sand (349: the remade fight; the game has
# none -- its Petey never digs). Jaysonn: "i think we need to make new animations when petey is in the ground". They are new clips on
# his own skeleton, saved as one AnimationLibrary beside his scenes:
#   res://assets/Sms/Enemy/BossPakkun/PeteyCaveClips.res
# SmsPeteyCaveBoss adds it to his AnimationPlayer as the library "cave" (the clips are then "cave/dazed", "cave/idle" ...). His model
# and its 24 game clips are not touched. Run it from the project's root, headless; the file is written again from the numbers below:
#   <Godot> --headless --path . --script tools/cave/gen_petey_buried_clips.gd
# Nothing here runs in the game.
#
# HOW A CLIP IS WRITTEN. Every clip starts from his model's REST pose (upright, his mouth level and shut, his leaves out to his sides
# and so under the sand). A clip is a function of time that gives a few NUMBERS (below); the generator turns them into bone rotations
# and writes a key for every bone 30 times a second. Angles are degrees in his own axes: x = his left, y = up, z = his front. A
# PITCH is about x (+ = he nods forward), a YAW about y (+ = to his left), a ROLL about z (+ = his left side up).
#   root        Vector3, metres: his whole body moved (y = up out of the sand, z = forward)
#   twist       degrees: his whole body turned about the upright axis
#   spine       Vector3(pitch, yaw, roll): the bend a metre under the sand (jnt_Bbone3)
#   neck        Vector3(pitch, yaw, roll): the bend at the sand's own level (jnt_Bbone4) -- what throws his head forward and back
#   head        Vector3(pitch, yaw, roll): his head on his neck (jnt_head)
#   jaw_u jaw_l degrees his upper jaw opens up and his lower jaw opens down (0 = shut)
#   stretch     Vector3(up, depth, side): his head's size along its own axes (1 = as it is): squash and stretch
#   reach       Vector3, metres in his own axes (359): his head moved that far from where his neck holds it -- thrown out over
#               the sand. His head is a piece of its own (nothing of his skin stretches after it): the game draws the long neck
#               between (SmsPeteyCaveBoss, the swinging head)
#   fold        degrees every petal lies BACK from his face (+) or flares FORWARD round it (-)
#   wave        Vector3(degrees, cycles, lag): a ripple running round the petals on top of fold: its size, where it is in its cycle
#               (0..1, a clip gives time x rate), and how far it lags from petal to petal (0 = all together, 1 = once round)
#   leaf_l leaf_r   Vector3(down, back, 0) degrees (352): each of his two leaves, at its foot (jnt_Lhand1, jnt_Rhand1), LOWERED (its tip
#               toward the sand) and swept BACK (- = forward). Buried they are under the sand; on his feet (the spin) they are seen
# WHAT THE GAME READS FROM A CLIP is its name and its length; the moments inside it that matter to the fight (when the bite shuts, how
# long the mouth is open) are the constants named MARKS below and are copied by hand into SmsPeteyCaveBoss (CaveClipMarks).

const MODEL := "res://models/Eniemes/BossPakkun/bosspaku_model.glb"
const OUT := "res://assets/Sms/Enemy/BossPakkun/PeteyCaveClips.res"
const FPS := 30.0
const U := 74.44                      # the model's units a metre
const PETALS := ["jnt_petal0", "jnt_petal1", "jnt_petal2", "jnt_petal3", "jnt_petal4", "jnt_petal5", "jnt_petal6", "jnt_petal7", "jnt_petal8", "jnt_petal9", "jnt_petal10", "jnt_petal11"]
# bones that carry no skin but something of the fight (the game's hit bodies follow col_head and col_body): the game's clips hold them
# away from their rest, and these clips hold them where the game's wait clip does
const HELD := ["bosspaku_1_3", "col_head", "col_body"]
const HELD_FROM := "bosspaku_wait"

# ---- MARKS: seconds into a clip (kept in step with SmsPeteyCaveBoss.CaveClipMarks by hand) ----
const SNAP_SHUT := 0.40               # snap: his jaws shut on the sand in front of him
const SNAPUP_SHUT := 0.31             # snapup: his jaws shut over his head
const ROAR_OPEN_FROM := 0.40          # roar: his mouth is wide open from here ...
const ROAR_OPEN_TO := 1.75            # ... to here
const WAKE_UP_FROM := 0.15            # wake: he comes up out of the sand from here ...
const WAKE_UP_TO := 0.60              # ... to here (the game moves him; the clip only shakes him)
const CHOKE_SINK_FROM := 0.95         # choke: he sinks back from here to the clip's end
const SQUASH_HIT := 0.05              # squash: the cap is at its flattest from here (and held so until 0.15)
const SPIT_FIRST := 0.50              # spit (351): the first seed leaves his mouth here ...
const SPIT_EVERY := 0.42              # ... and the second and third this long after the one before
const SPIT_COUNT := 3
const GULP_SHUT := 0.10               # gulp (352): his jaws are shut over Mario from here ...
const GULP_SPIT := 1.45               # ... and here he spits him out
# (353, the cages: CAGE_HAUL_UP, CAGE_WIND, CAGE_SWEEP, CAGE_SWEEP_FROM / CAGE_SWEEP_TO, CAGE_LIFT and CAGE_FALL stand with their
# clips below, and are copied into CaveClipMarks as these are)

var _skel: Skeleton3D
var _rest: Array = []                 # each bone's rest in its parent
var _grest: Array = []                # each bone's rest in the skeleton
var _petal_dir: Array = []            # each petal's own direction (its bone's x), in his axes
var _petal_turn: Array = []           # where each petal is round his face, 0..1
var _held := {}                       # bones the GAME's clips hold somewhere other than their rest (HELD): bone -> that place

func _initialize() -> void:
	call_deferred("_run")

# ------------------------------------------------------------------------------------------------ small helpers for the clips
func _ss(a: float, b: float, t: float) -> float:                 # 0 before a, 1 after b, eased both ways
	if b <= a: return 1.0 if t >= b else 0.0
	var k := clampf((t - a) / (b - a), 0.0, 1.0)
	return k * k * (3.0 - 2.0 * k)
func _ein(a: float, b: float, t: float) -> float:                 # eased only at its start: it ends at full speed (a blow)
	var k := clampf((t - a) / (b - a), 0.0, 1.0)
	return k * k * k
func _eout(a: float, b: float, t: float) -> float:                # eased only at its end: it starts at full speed
	var k := 1.0 - clampf((t - a) / (b - a), 0.0, 1.0)
	return 1.0 - k * k * k
func _bump(a: float, b: float, t: float) -> float:                # 0 outside a..b, 1 at their middle
	if t <= a or t >= b: return 0.0
	var s := sin(PI * (t - a) / (b - a))
	return s * s
func _ring(t0: float, t: float, hz: float, decay: float) -> float:   # a shake that starts at t0 and dies away
	if t < t0: return 0.0
	return exp(-decay * (t - t0)) * sin(TAU * hz * (t - t0))
func _mix(a: Dictionary, b: Dictionary, k: float) -> Dictionary:  # pose a on its way to pose b
	var out := {}
	var keys := {}
	for n in a: keys[n] = true
	for n in b: keys[n] = true
	for n in keys:
		var va = a.get(n, _zero(n))
		var vb = b.get(n, _zero(n))
		out[n] = va + (vb - va) * k
	return out
func _zero(n: String):
	if n == "stretch": return Vector3.ONE
	if n in ["root", "spine", "neck", "head", "wave", "leaf_l", "leaf_r", "reach"]: return Vector3.ZERO
	return 0.0

# ------------------------------------------------------------------------------------------------ THE CLIPS
# AWAKE, buried to his neck: he glares, growls and tries to pull himself free. A loop of 3.2 s.
const IDLE_LEN := 3.2
func _idle(t: float) -> Dictionary:
	var c := t / IDLE_LEN                                      # once round the loop
	var heave := _bump(1.9, 3.0, t)                            # one hard pull at the sand in every loop
	return {
		"root": Vector3(0.0, 0.10 * sin(TAU * 2.0 * c) + 0.42 * heave, 0.0),
		"twist": 6.0 * sin(TAU * c) + 11.0 * heave * sin(TAU * 3.0 * (t - 1.9)),
		"spine": Vector3(0.0, 0.0, 2.0 * sin(TAU * c + 0.6)),
		"neck": Vector3(-6.0 - 7.0 * heave, 0.0, 4.0 * sin(TAU * c)),
		"head": Vector3(4.0 + 3.0 * sin(TAU * 2.0 * c + 0.9) - 8.0 * heave, 5.0 * sin(TAU * c + 1.7), -3.0 * sin(TAU * c)),
		"jaw_l": 3.5 + 2.5 * sin(TAU * 2.0 * c) + 9.0 * heave,          # (his jaws are five metres long: a degree is nine centimetres at his lips)
		"jaw_u": 2.0 + 1.5 * sin(TAU * 2.0 * c) + 6.0 * heave,
		"fold": -8.0 - 14.0 * heave,
		"wave": Vector3(7.0, 4.0 * c, 1.0),
	}

# OUT COLD, buried to the top of his head: only the red cap and its crest show. His head rolls slowly round; his petals lie limp.
const DAZED_LEN := 2.4
func _dazed(t: float) -> Dictionary:
	var c := t / DAZED_LEN
	return {
		"root": Vector3(0.0, 0.05 * sin(TAU * 2.0 * c), 0.0),
		"neck": Vector3(0.0, 0.0, 3.0 * sin(TAU * c)),
		"head": Vector3(12.0 + 5.0 * cos(TAU * c), 0.0, 7.0 * sin(TAU * c)),
		"fold": 58.0,
		"wave": Vector3(5.0, c, 0.5),
	}

# HE COMES TO: the cap dips, then he bursts up out of the sand shaking his head and bellows. Ends as the idle begins.
const WAKE_LEN := 1.15
func _wake(t: float) -> Dictionary:
	var dip := _bump(0.0, 0.3, t)
	var up := _eout(WAKE_UP_FROM, WAKE_UP_TO, t)
	var bellow := _bump(0.2, 1.0, t)
	var p := {
		"root": Vector3(0.0, -0.25 * dip + 0.35 * _bump(WAKE_UP_FROM, 0.85, t), 0.0),
		"neck": Vector3(-16.0 * bellow, 0.0, 0.0),
		"head": Vector3(12.0 - 34.0 * up + 10.0 * _ss(0.6, 0.9, t), 30.0 * _ring(WAKE_UP_FROM, t, 5.5, 3.6), 9.0 * _ring(WAKE_UP_FROM, t, 5.5, 4.0)),
		"jaw_l": 42.0 * bellow,
		"jaw_u": 24.0 * bellow,
		"fold": 58.0 - 88.0 * _eout(0.05, 0.4, t),
		"wave": Vector3(9.0 * up, 5.0 * t, 1.0),
	}
	return _mix(p, _idle(0.0), _ss(0.8, WAKE_LEN, t))

# THE BITE: he rears back with his mouth wide, throws his head forward onto the sand in front of him, and his jaws shut there.
const SNAP_LEN := 1.3
func _snap(t: float) -> Dictionary:
	var rear := _eout(0.0, 0.26, t)
	var lunge := _ein(0.27, SNAP_SHUT, t)
	var shut := _ss(SNAP_SHUT - 0.045, SNAP_SHUT + 0.01, t)
	var worry := _ring(SNAP_SHUT, t, 9.0, 6.0)
	# (the lunge is mostly a throw FORWARD: his neck runs out under the sand, where it is not seen. A deep nod instead buries his face,
	# and the bite reads as a dive)
	var p := {
		"root": Vector3(0.0, 0.5 * rear - 1.25 * lunge, -0.5 * rear + 3.3 * lunge),
		"spine": Vector3(-6.0 * rear + 10.0 * lunge, 0.0, 0.0),
		"neck": Vector3(-26.0 * rear + 44.0 * lunge, 0.0, 5.0 * worry),
		"head": Vector3(-20.0 * rear + 28.0 * lunge, 0.0, 7.0 * worry),
		"jaw_l": 50.0 * rear * (1.0 - shut),
		"jaw_u": 32.0 * rear * (1.0 - shut),
		"stretch": Vector3(1.0 + 0.10 * _bump(0.27, SNAP_SHUT + 0.02, t) - 0.10 * _bump(SNAP_SHUT - 0.01, SNAP_SHUT + 0.16, t), 1.0, 1.0 + 0.07 * _bump(SNAP_SHUT - 0.01, SNAP_SHUT + 0.16, t)),
		"fold": -30.0 * rear + 62.0 * lunge,
		"wave": Vector3(5.0, 5.0 * t, 1.0),
	}
	return _mix(p, _idle(0.0), _ss(0.78, SNAP_LEN, t))

# THE BITE OVERHEAD: he tips his head back until his mouth is to the roof, sinks, and shoots up on his neck with his jaws shutting
# over himself. (He comes up 2.6 m: a Mario hanging over him at the start of a ground pound is a metre or two over the top of his
# head, and at 1.5 m the jaws shut under him.)
const SNAPUP_LEN := 1.2
func _snapup(t: float) -> Dictionary:
	var back := _eout(0.0, 0.2, t)
	var thrust := _ein(0.2, SNAPUP_SHUT, t)
	var shut := _ss(SNAPUP_SHUT - 0.04, SNAPUP_SHUT + 0.01, t)
	var worry := _ring(SNAPUP_SHUT, t, 9.0, 6.0)
	var p := {
		# (tipped back, his mouth is 3 m behind where his head was: he comes FORWARD as he comes up, and the jaws shut over that spot)
		"root": Vector3(0.0, -0.45 * back + 2.6 * thrust, -0.5 * back + 3.3 * thrust),
		"neck": Vector3(-34.0 * back, 0.0, 4.0 * worry),
		"head": Vector3(-50.0 * back, 0.0, 6.0 * worry),
		"jaw_l": 58.0 * back * (1.0 - shut),
		"jaw_u": 40.0 * back * (1.0 - shut),
		"stretch": Vector3(1.0 + 0.12 * _bump(0.2, SNAPUP_SHUT + 0.03, t) - 0.08 * _bump(SNAPUP_SHUT, SNAPUP_SHUT + 0.18, t), 1.0, 1.0),
		"fold": -34.0 * back + 50.0 * thrust,
		"wave": Vector3(5.0, 5.0 * t, 1.0),
	}
	return _mix(p, _idle(0.0), _ss(0.68, SNAPUP_LEN, t))

# THE BELLOW: he fills himself, then roars at Mario with his mouth as wide as it goes -- the moment water can go down his throat.
const ROAR_LEN := 2.35
func _roar(t: float) -> Dictionary:
	var fill := _bump(0.0, 0.55, t)
	var open := _ss(0.12, ROAR_OPEN_FROM, t) * (1.0 - _ss(ROAR_OPEN_TO, ROAR_OPEN_TO + 0.3, t))
	var loud := _ss(ROAR_OPEN_FROM - 0.05, ROAR_OPEN_FROM + 0.1, t) * (1.0 - _ss(ROAR_OPEN_TO - 0.15, ROAR_OPEN_TO + 0.1, t))
	var shiver := sin(TAU * 13.0 * t)
	var p := {
		"root": Vector3(0.0, 0.3 * fill + 0.22 * loud, -0.3 * fill + 0.35 * loud),
		"twist": 7.0 * loud * sin(TAU * 0.7 * (t - ROAR_OPEN_FROM)),
		"neck": Vector3(-18.0 * fill + 9.0 * loud, 0.0, 1.5 * loud * shiver),
		"head": Vector3(-10.0 * fill + 3.0 * loud, 0.0, 2.5 * loud * shiver),
		"jaw_l": 52.0 * open + 3.0 * loud * shiver,
		"jaw_u": 36.0 * open + 2.0 * loud * shiver,
		"stretch": Vector3(1.0 + 0.04 * loud, 1.0 + 0.03 * loud, 1.0 - 0.03 * loud),
		"fold": -12.0 * fill - 36.0 * loud,
		"wave": Vector3(3.0 + 4.0 * loud, 9.0 * t, 0.3),
	}
	return _mix(p, _idle(0.0), _ss(ROAR_OPEN_TO + 0.2, ROAR_LEN, t))

# WATER DOWN HIS THROAT: three coughs, each throwing his head forward, then he goes limp and sinks. Starts as the roar's open mouth,
# ends as the dazed loop begins.
const CHOKE_LEN := 1.5
func _choke(t: float) -> Dictionary:
	var c1 := _bump(0.02, 0.34, t)
	var c2 := _bump(0.34, 0.64, t)
	var c3 := _bump(0.64, 0.94, t)
	var cough := maxf(c1, maxf(c2, c3))
	var limp := _ss(CHOKE_SINK_FROM - 0.05, CHOKE_LEN, t)
	var p := {
		"root": Vector3(0.0, 0.22 - 0.3 * cough, 0.35 - 0.2 * cough),
		"neck": Vector3(9.0 + 20.0 * cough, 0.0, 4.0 * sin(TAU * 2.2 * t)),
		"head": Vector3(3.0 + 16.0 * cough, 6.0 * sin(TAU * 2.2 * t + 1.0), 0.0),
		"jaw_l": 46.0 - 34.0 * cough,
		"jaw_u": 30.0 - 22.0 * cough,
		"stretch": Vector3(1.0 - 0.05 * cough, 1.0, 1.0 + 0.04 * cough),
		"fold": -30.0 + 34.0 * cough,
		"wave": Vector3(6.0, 6.0 * t, 1.0),
	}
	return _mix(p, _dazed(0.0), limp)

# THE POUND ON HIS HEAD: the cap is flattened under Mario -- lower and wider, and held so a moment -- then it springs back taller than
# it was, rings like a bell, and he throws his head back with a yell. Starts as the dazed loop.
# (His head's size is set about the joint under it, 4.6 m below its top and 2.4 m under the sand: 15 % off its height takes 0.7 m off
# the cap, and with it driven 0.3 m in, the 2.2 m of cap that shows is 1.2 m. Twice that much and nothing is left over the sand.)
const SQUASH_LEN := 0.9
func _squash(t: float) -> Dictionary:
	var hit := _eout(0.0, SQUASH_HIT, t) * (1.0 - _ss(0.15, 0.30, t))
	var spring := _ring(0.24, t, 3.4, 4.2)
	var yell := _ss(0.38, 0.64, t)
	var d := _dazed(0.0)
	var p := {
		"root": Vector3(0.0, -0.31 * hit + 0.40 * spring, 0.0),
		"neck": Vector3(-14.0 * yell, 0.0, 5.0 * spring),
		"head": Vector3(12.0 * (1.0 - yell) - 30.0 * yell, 0.0, 9.0 * spring),
		"jaw_l": 44.0 * yell,
		"jaw_u": 26.0 * yell,
		"stretch": Vector3(1.0 - 0.15 * hit + 0.10 * spring, 1.0 + 0.18 * hit - 0.06 * spring, 1.0 + 0.18 * hit - 0.06 * spring),
		"fold": 58.0 + 26.0 * hit - 96.0 * _eout(0.2, 0.42, t),
		"wave": Vector3(8.0 * _ss(0.2, 0.4, t), 7.0 * t, 1.0),
	}
	return _mix(d, p, _ss(0.0, 0.02, t))

# THE LAST POUND: his head thrown back and his mouth to the roof, as the squash leaves him, he shudders -- the game swells him until he
# bursts. A loop of half a second (every term goes round a whole number of times in it).
const SWELL_LEN := 0.5
func _swell(t: float) -> Dictionary:
	var c := t / SWELL_LEN
	return {
		"root": Vector3(0.0, 0.06 * sin(TAU * 2.0 * c), 0.0),
		"twist": 5.0 * sin(TAU * 2.0 * c),
		"neck": Vector3(-14.0 + 3.0 * sin(TAU * c), 0.0, 3.0 * sin(TAU * 2.0 * c)),
		"head": Vector3(-30.0 + 4.0 * sin(TAU * c), 4.0 * sin(TAU * 2.0 * c), 3.0 * sin(TAU * 2.0 * c + 0.5)),
		"jaw_l": 44.0 + 5.0 * sin(TAU * 3.0 * c),
		"jaw_u": 26.0 + 3.0 * sin(TAU * 3.0 * c),
		"stretch": Vector3(1.0 + 0.03 * sin(TAU * 2.0 * c), 1.0 - 0.02 * sin(TAU * 2.0 * c), 1.0 - 0.02 * sin(TAU * 2.0 * c)),
		"fold": -38.0 + 8.0 * sin(TAU * 2.0 * c),
		"wave": Vector3(10.0, 4.0 * c, 1.0),
	}

# HE PULLS HIMSELF OUT: he twists harder and harder, pumping up, then coils down -- the game takes him up out of the sand from there.
const DIGOUT_LEN := 0.95
func _digout(t: float) -> Dictionary:
	var grow := _ss(0.0, 0.7, t)
	var coil := _ss(0.72, DIGOUT_LEN, t)
	var p := {
		"root": Vector3(0.0, 0.5 * grow * absf(sin(TAU * 2.2 * t)) - 0.7 * coil, 0.0),
		"twist": 20.0 * grow * sin(TAU * 4.4 * t) * (1.0 - coil),
		"neck": Vector3(-10.0 * grow + 16.0 * coil, 0.0, 6.0 * grow * sin(TAU * 4.4 * t + 0.8)),
		"head": Vector3(-8.0 * grow + 14.0 * coil, 0.0, 0.0),
		"jaw_l": 30.0 * grow * (1.0 - coil),
		"jaw_u": 18.0 * grow * (1.0 - coil),
		"fold": -22.0 * grow + 50.0 * coil,
		"wave": Vector3(8.0, 6.0 * t, 1.0),
	}
	return _mix(_idle(0.0), p, _ss(0.0, 0.12, t))

# 351, THE SEEDS: awake, he tips his head back, fills his cheeks, and SPITS three times up and out over the sand -- each a jerk of his
# head with his jaws flung open and shut again. Starts and ends as the idle begins.
const SPIT_LEN := 2.2
func _spit(t: float) -> Dictionary:
	var back := _ss(0.0, 0.34, t) * (1.0 - _ss(SPIT_FIRST + SPIT_EVERY * (SPIT_COUNT - 1) + 0.22, SPIT_LEN - 0.12, t))
	var fill := _bump(0.0, 0.5, t)
	var pop := 0.0                                             # each spit: a blow that is over in a quarter of a second
	var kick := 0.0                                            # and the jerk of his head with it: back, then thrown forward
	for i in SPIT_COUNT:
		var t0 := SPIT_FIRST + SPIT_EVERY * i
		pop = maxf(pop, _eout(t0 - 0.05, t0, t) * (1.0 - _ss(t0 + 0.02, t0 + 0.24, t)))
		kick += _ring(t0 - 0.05, t, 2.6, 7.0) if t < t0 + SPIT_EVERY else 0.0
	var p := {
		"root": Vector3(0.0, 0.30 * back + 0.16 * pop, -0.35 * back + 0.30 * pop),
		"twist": 4.0 * kick,
		"neck": Vector3(-20.0 * back + 9.0 * pop, 0.0, 2.0 * kick),
		"head": Vector3(-30.0 * back - 6.0 * fill + 12.0 * pop, 0.0, 3.0 * kick),
		"jaw_l": 6.0 * back + 30.0 * pop,
		"jaw_u": 4.0 * back + 20.0 * pop,
		"stretch": Vector3(1.0 + 0.05 * fill - 0.05 * pop, 1.0 + 0.10 * pop, 1.0 + 0.07 * fill - 0.06 * pop),
		"fold": -10.0 * back - 30.0 * pop + 14.0 * fill,
		"wave": Vector3(4.0 + 5.0 * pop, 7.0 * t, 1.0),
	}
	return _mix(p, _idle(0.0), _ss(SPIT_LEN - 0.3, SPIT_LEN, t))

# 352, THE PIT: awake, he throws his head back and lays his LOWER JAW OUT FLAT on the sand in front of him, his upper jaw standing over
# it like a lid: a scoop the sand runs into, and Mario with it. (His head back by as much as his lower jaw opens: the jaw lies level.)
# He breathes in -- his jaws working, his petals rippling inward. A loop of 1.6 s; the game sinks him until the jaw is on the sand.
const GAPE_LEN := 1.6
func _gape(t: float) -> Dictionary:
	var c := t / GAPE_LEN
	return {
		"root": Vector3(0.0, 0.05 * sin(TAU * 2.0 * c), 0.0),
		"twist": 3.0 * sin(TAU * c),
		"neck": Vector3(-22.0 + 1.5 * sin(TAU * c), 0.0, 2.0 * sin(TAU * c + 0.7)),
		"head": Vector3(-34.0 + 2.0 * sin(TAU * 2.0 * c), 0.0, 2.0 * sin(TAU * c)),
		"jaw_l": 56.0 + 2.0 * sin(TAU * 2.0 * c),
		"jaw_u": 40.0 + 3.0 * sin(TAU * 2.0 * c + 0.8),
		"stretch": Vector3(1.0 + 0.02 * sin(TAU * 2.0 * c), 1.0, 1.0 + 0.03 * sin(TAU * 2.0 * c + 1.0)),
		# (his petals lie BACK: flared forward, those of his lower jaw stood up out of the sand in front of his lip, one by one, as blocks)
		"fold": 24.0 + 5.0 * sin(TAU * 2.0 * c),
		"wave": Vector3(6.0, 3.0 * c, 1.0),
	}

# 352, THE GULP: his jaws SHUT over Mario -- out of the gape, or on his feet at the end of his spin -- and his head comes level; he
# chews three times with his cheeks out; then he rears back and SPITS him out in front of him. Starts as the gape, ends as the idle
# begins. (The game hides Mario from GULP_SHUT and throws him at GULP_SPIT.)
const GULP_LEN := 2.2
func _gulp(t: float) -> Dictionary:
	var shut := _eout(0.0, GULP_SHUT, t)
	var level := _ss(0.04, 0.36, t)
	var chew := 0.0
	for i in 3:
		chew = maxf(chew, _bump(0.42 + 0.30 * i, 0.68 + 0.30 * i, t))
	var rear := _ss(1.22, GULP_SPIT - 0.04, t) * (1.0 - _ss(GULP_SPIT, GULP_SPIT + 0.12, t))
	var spit := _eout(GULP_SPIT - 0.04, GULP_SPIT + 0.02, t) * (1.0 - _ss(GULP_SPIT + 0.10, GULP_SPIT + 0.42, t))
	var g := _gape(0.0)
	var p := {
		"root": Vector3(0.0, 0.12 * chew - 0.25 * rear + 0.30 * spit, -0.35 * rear + 0.55 * spit),
		"neck": Vector3(4.0 * chew - 14.0 * rear + 16.0 * spit, 0.0, 3.0 * sin(TAU * 3.3 * t) * (1.0 - spit)),
		"head": Vector3(6.0 * chew - 22.0 * rear + 20.0 * spit, 0.0, 5.0 * sin(TAU * 3.3 * t + 0.6) * (1.0 - rear)),
		"jaw_l": 9.0 * chew + 44.0 * spit,
		"jaw_u": 5.0 * chew + 28.0 * spit,
		"stretch": Vector3(1.0 - 0.05 * chew + 0.06 * spit, 1.0 + 0.04 * chew, 1.0 + 0.10 * chew - 0.05 * spit),
		"fold": 16.0 - 10.0 * chew - 30.0 * rear - 44.0 * spit,
		"wave": Vector3(5.0 + 4.0 * chew, 6.0 * t, 1.0),
	}
	# (his jaws shut at once; his head comes level after them)
	var q := _mix(g, p, level)
	q["jaw_l"] = float(g["jaw_l"]) * (1.0 - shut) + float(p["jaw_l"]) * shut
	q["jaw_u"] = float(g["jaw_u"]) * (1.0 - shut) + float(p["jaw_u"]) * shut
	return _mix(q, _idle(0.0), _ss(GULP_LEN - 0.35, GULP_LEN, t))

# 352, THE SPIN: on his feet on the sand, his two leaves held out low so that their tips sweep the sand round him -- each bent back
# from the way it goes, as a pinwheel's arms are (he turns to his LEFT: his left leaf trails toward his front, his right toward his
# back) -- his head thrown back, his mouth open, his petals blown flat, rocking as a top rocks. The GAME turns him round; the clip is
# what does not turn. A loop of 0.8 s.
# (His leaves at their rest hang down his sides. Looked at from the front: -25 holds them level, 3.4 m up, over Mario's head; 6 puts
# their tips as high as his head, 3.8 m out; 14 a metre over the sand -- across his body.)
const SPIN_LEN := 0.8
const SPIN_LEAF_DOWN := 14.0
const SPIN_LEAF_TRAIL := 22.0
func _spin(t: float) -> Dictionary:
	var c := t / SPIN_LEN
	return {
		"root": Vector3(0.0, 0.10 * absf(sin(TAU * c)), 0.0),
		"spine": Vector3(5.0 + 2.0 * sin(TAU * 2.0 * c), 0.0, 3.0 * sin(TAU * c)),
		"neck": Vector3(-8.0, 0.0, 4.0 * sin(TAU * c + 0.5)),
		"head": Vector3(-16.0 + 3.0 * sin(TAU * 2.0 * c), 0.0, 5.0 * sin(TAU * c + 1.0)),
		"jaw_l": 26.0 + 5.0 * sin(TAU * 2.0 * c),
		"jaw_u": 15.0 + 3.0 * sin(TAU * 2.0 * c),
		"fold": 30.0 + 6.0 * sin(TAU * 2.0 * c),
		"wave": Vector3(9.0, 2.0 * c, 0.4),
		"leaf_l": Vector3(SPIN_LEAF_DOWN + 4.0 * sin(TAU * 2.0 * c), -SPIN_LEAF_TRAIL, 0.0),
		"leaf_r": Vector3(SPIN_LEAF_DOWN + 4.0 * sin(TAU * 2.0 * c + 1.3), SPIN_LEAF_TRAIL, 0.0),
	}

# ---- 353, THE CAGES: on his feet on the sand, a cage of his own vines hanging on a vine from the tip of each leaf. The GAME hangs the
# cages there and swings them (SmsPeteyCaveBoss, SmsPeteyCage); a clip is his body and his two leaves. A leaf's foot is 3.5 m up and
# its tip 4.6 m from it: -40 holds the tip 5.7 m up and 4.6 m out to his side (a cage 4.2 m tall hangs under it clear of the sand and
# of him), 36 puts it into the sand 3.8 m out, 20 holds it a metre over the sand.
# A clip for a cage is written for his RIGHT one (s = 1) and mirrored for his left (s = -1).
const CAGE_LEAF_HOLD := -40.0
const CAGE_LEAF_REACH := 36.0
const CAGE_LEAF_LOW := 20.0

# HE HOLDS THEM: a cage hanging from each leaf, held out to his sides; he sways under their weight and snarls. A loop of 1.2 s.
const CAGEHOLD_LEN := 1.2
func _cagehold(t: float) -> Dictionary:
	var c := t / CAGEHOLD_LEN
	return {
		"root": Vector3(0.0, 0.08 * sin(TAU * c), 0.0),
		"spine": Vector3(3.0, 0.0, 2.0 * sin(TAU * c)),
		"neck": Vector3(-4.0, 0.0, 0.0),
		"head": Vector3(-6.0 + 2.0 * sin(TAU * 2.0 * c), 4.0 * sin(TAU * c), 0.0),
		"jaw_l": 12.0 + 3.0 * sin(TAU * 2.0 * c),
		"jaw_u": 7.0 + 2.0 * sin(TAU * 2.0 * c),
		"fold": -6.0,
		"wave": Vector3(6.0, 2.0 * c, 0.6),
		"leaf_l": Vector3(CAGE_LEAF_HOLD + 3.0 * sin(TAU * c), 0.0, 0.0),
		"leaf_r": Vector3(CAGE_LEAF_HOLD + 3.0 * sin(TAU * c + 1.2), 0.0, 0.0),
	}

# HE HAULS THEM UP: he bends and drives both leaves into the sand at his sides, strains, and heaves them up and out with a bellow --
# the game brings a cage up out of the sand under each leaf from CAGE_HAUL_UP. Ends as the hold begins.
const CAGEHAUL_LEN := 1.3
const CAGE_HAUL_UP := 0.74
func _cagehaul(t: float) -> Dictionary:
	var reach := _ss(0.0, 0.42, t)
	var up := _eout(CAGE_HAUL_UP, 1.12, t)
	var bent := reach * (1.0 - up)
	var strain := _bump(0.36, 0.86, t)
	var bellow := _bump(CAGE_HAUL_UP, 1.26, t)
	var down := CAGE_LEAF_REACH * reach + (CAGE_LEAF_HOLD - CAGE_LEAF_REACH) * up
	var p := {
		"root": Vector3(0.0, -0.55 * bent + 0.22 * bellow, 0.0),
		"spine": Vector3(24.0 * bent - 9.0 * bellow, 0.0, 3.0 * strain * sin(TAU * 6.0 * t)),
		"neck": Vector3(8.0 * bent - 10.0 * bellow, 0.0, 0.0),
		"head": Vector3(12.0 * bent - 14.0 * bellow, 0.0, 4.0 * strain * sin(TAU * 6.0 * t + 0.7)),
		"jaw_l": 5.0 + 30.0 * bellow,
		"jaw_u": 3.0 + 18.0 * bellow,
		"fold": -4.0 - 22.0 * bellow,
		"wave": Vector3(6.0, 4.0 * t, 1.0),
		"leaf_l": Vector3(down, 6.0 * bent, 0.0),
		"leaf_r": Vector3(down, 6.0 * bent, 0.0),
	}
	return _mix(p, _cagehold(0.0), _ss(CAGEHAUL_LEN - 0.2, CAGEHAUL_LEN, t))

# THE SWEEP: he twists away and draws one cage back (the wind-up: CAGE_WIND), then turns and flings his leaf across his front, low --
# the game runs the cage along the sand round him from CAGE_SWEEP_FROM to CAGE_SWEEP_TO, as far round as the leaf's tip is (its
# bearing from his front is his twist - 90 - the leaf's sweep back: it goes evenly with the same ease as the game's) -- and gathers
# himself again. Ends as the hold begins.
const CAGESWING_LEN := 1.75
const CAGE_WIND := 0.70
const CAGE_SWEEP := 0.60
const CAGE_SWEEP_FROM := -115.0       # where the cage is round him as the sweep begins, degrees from his front (+ = to his left) ...
const CAGE_SWEEP_TO := 50.0           # ... and as it ends (his left cage: the mirror of both)
func _cageswing(t: float, s: float) -> Dictionary:
	var w := _ss(0.0, CAGE_WIND * 0.85, t)
	var k := _ss(CAGE_WIND, CAGE_WIND + CAGE_SWEEP, t)
	var r := _ss(CAGE_WIND + CAGE_SWEEP + 0.08, CAGESWING_LEN, t)
	var low := _ss(CAGE_WIND - 0.08, CAGE_WIND + 0.12, t)
	var roar := _bump(CAGE_WIND - 0.1, CAGE_WIND + CAGE_SWEEP + 0.25, t)
	# his twist and the leaf's sweep back, wound up (-30, -5: the tip at -115) and at the sweep's end (55, -85: the tip at 50)
	var twist := (-30.0 * w * (1.0 - k) + 55.0 * k) * (1.0 - r)
	var back := (-5.0 * w * (1.0 - k) - 85.0 * k) * (1.0 - r)
	var down := CAGE_LEAF_HOLD + 15.0 * w + (CAGE_LEAF_LOW - CAGE_LEAF_HOLD - 15.0) * low - (CAGE_LEAF_LOW - CAGE_LEAF_HOLD) * r
	var swing := Vector3(down, back, 0.0)
	var other := Vector3(CAGE_LEAF_HOLD + 6.0 * k * (1.0 - r), 14.0 * w * (1.0 - r), 0.0)
	var p := {
		"root": Vector3(0.0, -0.15 * w * (1.0 - k) + 0.18 * roar, 0.0),
		"twist": s * twist,
		"spine": Vector3(4.0 + 7.0 * k * (1.0 - r), 0.0, s * (6.0 * w * (1.0 - k) - 9.0 * k) * (1.0 - r)),
		"neck": Vector3(-4.0, 0.0, 0.0),
		"head": Vector3(-6.0 - 6.0 * roar, s * (-12.0 * w * (1.0 - k) + 14.0 * k) * (1.0 - r), 0.0),
		"jaw_l": 12.0 + 24.0 * roar,
		"jaw_u": 7.0 + 14.0 * roar,
		"fold": -6.0 - 20.0 * roar,
		"wave": Vector3(6.0, 4.0 * t, 1.0),
		"leaf_l": other if s > 0.0 else swing,
		"leaf_r": swing if s > 0.0 else other,
	}
	return _mix(p, _cagehold(0.0), _ss(CAGESWING_LEN - 0.22, CAGESWING_LEN, t))

# THE SMASH: he rears back and swings one cage up over his shoulder (CAGE_LIFT: the game takes the cage up over him), then throws
# his leaf forward and down with all of him behind it (CAGE_FALL: the cage comes down on the sand in front of him). Ends as the tug
# begins: bent forward over the vine.
const CAGESMASH_LEN := 1.55
const CAGE_LIFT := 0.90
const CAGE_FALL := 0.32
func _cagesmash(t: float, s: float) -> Dictionary:
	var a := _ss(0.0, CAGE_LIFT * 0.8, t)
	var f := _ein(CAGE_LIFT, CAGE_LIFT + CAGE_FALL, t)
	var up := a * (1.0 - f)
	# (pointing straight up, which way a leaf points round him does not show: it is turned to his front there)
	var turn := _ss(CAGE_LIFT * 0.7, CAGE_LIFT, t)
	var roar := _bump(CAGE_LIFT - 0.15, CAGESMASH_LEN - 0.1, t)
	var swing := Vector3(CAGE_LEAF_HOLD - 62.0 * a + 100.0 * f, -80.0 * turn, 0.0)
	var other := Vector3(CAGE_LEAF_HOLD + 8.0 * f, 16.0 * up - 10.0 * f, 0.0)
	var p := {
		"root": Vector3(0.0, 0.30 * up - 0.30 * f, -0.25 * up + 0.45 * f),
		"twist": s * (-14.0 * up + 6.0 * f),
		"spine": Vector3(-13.0 * up + 22.0 * f, 0.0, s * 4.0 * up),
		"neck": Vector3(-8.0 * up + 8.0 * f, 0.0, 0.0),
		"head": Vector3(-14.0 * up + 12.0 * f, 0.0, 0.0),
		"jaw_l": 12.0 + 30.0 * roar,
		"jaw_u": 7.0 + 18.0 * roar,
		"fold": -6.0 - 26.0 * roar,
		"wave": Vector3(6.0, 5.0 * t, 1.0),
		"leaf_l": other if s > 0.0 else swing,
		"leaf_r": swing if s > 0.0 else other,
	}
	return _mix(p, _cagetug(0.0, s), _ss(CAGE_LIFT + CAGE_FALL + 0.06, CAGESMASH_LEN, t))

# THE TUG: the cage is fast in the sand in front of him. Bent over the vine, he throws himself back and hauls at it, once in every
# loop of a second, and it does not come.
const CAGETUG_LEN := 1.0
func _cagetug(t: float, s: float) -> Dictionary:
	var c := t / CAGETUG_LEN
	var heave := _bump(0.12, 0.78, t)
	var swing := Vector3(-2.0 - 7.0 * heave, -80.0, 0.0)
	var other := Vector3(CAGE_LEAF_HOLD + 8.0 + 5.0 * heave, -10.0 + 14.0 * heave, 0.0)
	return {
		"root": Vector3(0.0, -0.30 + 0.05 * sin(TAU * 2.0 * c) + 0.10 * heave, 0.45 - 0.40 * heave),
		"twist": s * (6.0 - 5.0 * heave),
		"spine": Vector3(22.0 - 30.0 * heave, 0.0, s * 3.0 * sin(TAU * c)),
		"neck": Vector3(8.0 - 14.0 * heave, 0.0, 0.0),
		"head": Vector3(12.0 - 20.0 * heave, 0.0, 3.0 * sin(TAU * 2.0 * c)),
		"jaw_l": 12.0 + 16.0 * heave,
		"jaw_u": 7.0 + 9.0 * heave,
		"fold": -6.0 - 14.0 * heave,
		"wave": Vector3(6.0, 3.0 * c, 1.0),
		"leaf_l": other if s > 0.0 else swing,
		"leaf_r": swing if s > 0.0 else other,
	}

# ---- 358, THE BLOCKS AND THE TWO DIVES (Jaysonn: "the rock attack should be him spawning blocks for him to jump off of like in
# parthners in time and then depedning if he does a front flips going into the ground its a spread rock attack. if he sailor dives
# (stright dive) then it should be one rock targeted at mario"). The GAME moves him from block to block, throws him up and turns him
# head over heels (SmsPeteyCaveBoss); a clip is his body.

# HE COMES DOWN ON A BLOCK AND SPRINGS OFF IT: he sinks into his stem, his leaves thrown down for balance, and straightens with his
# leaves flung up. Once, 0.42 s (the game plays it faster in the later rounds).
const HOP_LEN := 0.42
func _hop(t: float) -> Dictionary:
	var k := t / HOP_LEN
	var dip := _bump(0.0, 0.72, k)                    # sunk, at its most a third of the way in
	var spring := _ss(0.5, 1.0, k)
	return {
		"root": Vector3(0.0, -0.5 * dip, 0.0),
		"spine": Vector3(11.0 * dip - 5.0 * spring, 0.0, 0.0),
		"neck": Vector3(9.0 * dip - 7.0 * spring, 0.0, 0.0),
		"head": Vector3(10.0 * dip - 9.0 * spring, 0.0, 0.0),
		"jaw_l": 5.0 + 12.0 * spring,
		"jaw_u": 3.0 + 7.0 * spring,
		"stretch": Vector3(1.0 - 0.08 * dip + 0.04 * spring, 1.0 + 0.05 * dip, 1.0 + 0.05 * dip),
		"fold": 12.0 * dip - 6.0 * spring,
		"wave": Vector3(5.0, 2.0 * k, 0.5),
		"leaf_l": Vector3(26.0 * dip - 34.0 * spring, 0.0, 0.0),
		"leaf_r": Vector3(26.0 * dip - 34.0 * spring, 0.0, 0.0),
	}

# THE FRONT FLIP: curled into a ball -- his stem bent over, his chin on his chest, his leaves wrapped forward round him, his petals
# laid back, his mouth shut. A loop of 0.3 s (he shivers with the speed). The game turns him head over heels.
const TUCK_LEN := 0.3
func _tuck(t: float) -> Dictionary:
	var c := t / TUCK_LEN
	return {
		"spine": Vector3(40.0 + 2.0 * sin(TAU * c), 0.0, 0.0),
		"neck": Vector3(32.0, 0.0, 0.0),
		"head": Vector3(30.0, 0.0, 0.0),
		"jaw_l": 2.0,
		"jaw_u": 1.0,
		"fold": 42.0,
		"wave": Vector3(4.0, c, 0.3),
		"leaf_l": Vector3(38.0, -72.0, 0.0),
		"leaf_r": Vector3(38.0, -72.0, 0.0),
	}

# THE SAILOR DIVE: stiff as a pole -- his stem and his neck in one line, his head tipped right back so that his shut mouth points
# along it (straight down at the sand once the game has tipped him over), his petals laid flat back, his leaves pinned down his
# sides. A loop of 0.5 s (a shiver). The game tips him over once and drops him.
const SAILOR_LEN := 0.5
func _sailor(t: float) -> Dictionary:
	var c := t / SAILOR_LEN
	return {
		"spine": Vector3(-2.0, 0.0, 1.0 * sin(TAU * c)),
		"neck": Vector3(-8.0, 0.0, 0.0),
		"head": Vector3(-62.0, 0.0, 0.0),
		"jaw_l": 0.0,
		"jaw_u": 0.0,
		"fold": 64.0,
		"wave": Vector3(3.0, 2.0 * c, 0.2),
		"leaf_l": Vector3(64.0, 6.0, 0.0),
		"leaf_r": Vector3(64.0, 6.0, 0.0),
	}

# ------------------------------------------------------------------------------------------------ 359: THE SWINGING HEAD
# Jaysonn: "an attack like in parthners in time where the prihanas head swings around ... in ours its just a obsticle t dodge".
# Stuck in the sand to his neck he throws his head out on a neck that STRETCHES, and the game turns him round where he is stuck:
# his head goes round the cave low over the sand, its jaws snapping. `reach` moves his head's bone out along his neck; his stem is
# bent right over so that the neck runs out level, and his head is tipped back again so that it sits upright on the neck's end,
# looking outward. Four clips: the tell, the throw, the loop the game turns him through, and his head coming home.
const LASH_REACH := 9.5               # MARK: how far out from where his neck holds it his head goes (its joint, at the back of it), metres
const LASH_UP := 1.0                  # how far he comes up out of the sand for it (the top of his neck clears the sand by 0.6 m)
const LASH_BEND := 70.0               # his stem and his neck bent over toward his head, between them (degrees; 90 = level)
const LASH_HEAD_UP := 0.0             # his head lifted (+) or let down (-) from where his neck would hold it: its joint is 1.2 m
                                      # over the sand there, and the underside of his head (a ball of 3.2 m, 2.1 m over the joint) skims it
const LASH_LEN := 0.5
func _lash_pose(c: float) -> Dictionary:
	var bite := 0.5 + 0.5 * sin(TAU * 2.0 * c)                 # his jaws snap twice a loop
	return {
		"root": Vector3(0.0, LASH_UP, 0.0),
		"spine": Vector3(0.35 * LASH_BEND, 0.0, 0.0),
		"neck": Vector3(0.65 * LASH_BEND, 0.0, 0.0),
		"head": Vector3(-LASH_BEND + 6.0 * sin(TAU * c), 0.0, 5.0 * sin(TAU * c + 0.8)),
		"jaw_l": 10.0 + 34.0 * bite,
		"jaw_u": 6.0 + 22.0 * bite,
		"reach": Vector3(0.0, LASH_HEAD_UP, LASH_REACH + 0.3 * sin(TAU * c)),
		"fold": 46.0,
		"wave": Vector3(9.0, 3.0 * c, 1.0),
	}
func _lash(t: float) -> Dictionary:
	return _lash_pose(t / LASH_LEN)

# THE TELL: he comes up to his neck's foot, rears his head back with his mouth wide, and his neck is already longer than it was.
const LASHTELL_LEN := 0.9
func _lashtell(t: float) -> Dictionary:
	var rear := _eout(0.0, 0.55, t)
	var shake := _ring(0.4, t, 8.0, 2.5)
	var p := {
		"root": Vector3(0.0, LASH_UP * _ss(0.0, 0.6, t), -0.5 * rear),
		"spine": Vector3(-8.0 * rear, 0.0, 0.0),
		"neck": Vector3(-24.0 * rear, 0.0, 5.0 * shake),
		"head": Vector3(-18.0 * rear, 16.0 * shake, 0.0),
		"jaw_l": 44.0 * rear,
		"jaw_u": 28.0 * rear,
		"reach": Vector3(0.0, 1.8 * rear, -0.5 * rear),          # (his neck is already longer: it is about to go)
		"fold": -30.0 * rear,
		"wave": Vector3(8.0, 5.0 * t, 1.0),
	}
	return _mix(_idle(0.0), p, _ss(0.0, 0.25, t))

# THE THROW: from the tell's last pose out to the loop's first, a blow (it ends at full speed), his head squeezed long by it.
const LASHOUT_LEN := 0.35             # MARK: his head is out at its reach when this clip ends
func _lashout(t: float) -> Dictionary:
	var p := _mix(_lashtell(LASHTELL_LEN), _lash_pose(0.0), _ein(0.0, LASHOUT_LEN, t))
	var squeeze := _bump(0.0, LASHOUT_LEN, t)
	p["stretch"] = Vector3(1.0 + 0.12 * squeeze, 1.0 - 0.06 * squeeze, 1.0 - 0.06 * squeeze)
	return p

# HIS HEAD COMES HOME: back along the neck in half a second, and it rolls giddily on his neck until the clip ends as the idle begins.
const LASHIN_LEN := 0.9
const LASH_HOME := 0.5                # MARK: his head is home (the neck its own length again) this long into the clip
func _lashin(t: float) -> Dictionary:
	var p := _mix(_lash_pose(0.0), _idle(0.0), _ss(0.0, LASH_HOME, t))
	var roll := _ring(0.3, t, 3.5, 2.2)
	p["head"] = (p["head"] as Vector3) + Vector3(0.0, 14.0 * roll, 11.0 * roll)
	return p

# ------------------------------------------------------------------------------------------------ the writer
func _b(n: String) -> int:
	return _skel.find_bone(n)

# a turn `r` given in his own axes, on bone b: that bone's rotation in its parent
func _turned(b: int, r: Basis) -> Quaternion:
	var parent := _skel.get_bone_parent(b)
	var pb := Basis.IDENTITY
	if parent >= 0: pb = (_grest[parent] as Transform3D).basis.orthonormalized()
	return (pb.inverse() * r * pb * (_rest[b] as Transform3D).basis.orthonormalized()).get_rotation_quaternion()

func _euler(v: Vector3) -> Basis:
	return Basis.from_euler(Vector3(deg_to_rad(v.x), deg_to_rad(v.y), deg_to_rad(v.z)), EULER_ORDER_YXZ)

# what a pose asks of each bone it moves: {bone: Quaternion}, and his root's place and his head's size
func _pose_rotations(p: Dictionary) -> Dictionary:
	var out := {}
	out[_b("jnt_kosi")] = _turned(_b("jnt_kosi"), _euler(Vector3(0.0, float(p.get("twist", 0.0)), 0.0)))
	out[_b("jnt_Bbone3")] = _turned(_b("jnt_Bbone3"), _euler(p.get("spine", Vector3.ZERO)))
	out[_b("jnt_Bbone4")] = _turned(_b("jnt_Bbone4"), _euler(p.get("neck", Vector3.ZERO)))
	out[_b("jnt_head")] = _turned(_b("jnt_head"), _euler(p.get("head", Vector3.ZERO)))
	out[_b("jnt_uwaago1")] = _turned(_b("jnt_uwaago1"), _euler(Vector3(-float(p.get("jaw_u", 0.0)), 0.0, 0.0)))
	out[_b("jnt_sitaago1")] = _turned(_b("jnt_sitaago1"), _euler(Vector3(float(p.get("jaw_l", 0.0)), 0.0, 0.0)))
	var fold := float(p.get("fold", 0.0))
	var wave: Vector3 = p.get("wave", Vector3.ZERO)
	for i in PETALS.size():
		var b := _b(PETALS[i])
		var d: Vector3 = _petal_dir[i]
		var axis := Vector3(0, 0, 1).cross(d)                   # a turn about it lays the petal back from his face
		if axis.length() < 0.05: continue
		var ang := fold + wave.x * sin(TAU * (wave.y - wave.z * float(_petal_turn[i])))
		out[b] = _turned(b, Basis(axis.normalized(), deg_to_rad(ang)))
	# 352: his leaves, each at its foot. In his own axes his left leaf points along +x: a turn about z by -down lowers its tip, a turn
	# about y by +back sweeps it behind him; his right leaf is the mirror of it
	if p.has("leaf_l"):
		var ll: Vector3 = p["leaf_l"]
		out[_b("jnt_Lhand1")] = _turned(_b("jnt_Lhand1"), _euler(Vector3(0.0, ll.y, -ll.x)))
	if p.has("leaf_r"):
		var lr: Vector3 = p["leaf_r"]
		out[_b("jnt_Rhand1")] = _turned(_b("jnt_Rhand1"), _euler(Vector3(0.0, -lr.y, lr.x)))
	return out

func _write(lib: AnimationLibrary, clip_name: String, length: float, loops: bool, fn: Callable) -> void:
	var anim := Animation.new()
	anim.length = length
	anim.loop_mode = Animation.LOOP_LINEAR if loops else Animation.LOOP_NONE
	anim.step = 1.0 / FPS
	var n := int(round(length * FPS))
	var rot_track := {}
	var kosi := _b("jnt_kosi")
	var head := _b("jnt_head")
	var pos_track := -1
	var scale_track := -1
	var head_pos_track := -1
	var head_rest: Transform3D = _held.get(head, _rest[head])
	var head_parent: Basis = (_grest[_skel.get_bone_parent(head)] as Transform3D).basis.orthonormalized()
	var reaches: Array = []
	# every bone gets its three tracks, so that nothing of the clip before is left standing in a bone this one does not move
	for b in _skel.get_bone_count():
		var path := NodePath("Skeleton3D:" + _skel.get_bone_name(b))
		var r: Transform3D = _held.get(b, _rest[b])
		var tp := anim.add_track(Animation.TYPE_POSITION_3D)
		anim.track_set_path(tp, path)
		var tr := anim.add_track(Animation.TYPE_ROTATION_3D)
		anim.track_set_path(tr, path)
		var ts := anim.add_track(Animation.TYPE_SCALE_3D)
		anim.track_set_path(ts, path)
		rot_track[b] = tr
		if b == kosi: pos_track = tp
		elif b == head: head_pos_track = tp
		else: anim.position_track_insert_key(tp, 0.0, r.origin)
		if b == head: scale_track = ts
		else: anim.scale_track_insert_key(ts, 0.0, r.basis.get_scale())
	var moved := {}
	var kosi_rest: Transform3D = _rest[kosi]
	for i in n + 1:
		var t := minf(i / FPS, length)
		var p: Dictionary = fn.call(0.0 if (loops and i == n) else t)
		var rots := _pose_rotations(p)
		for b in rots:
			anim.rotation_track_insert_key(rot_track[b], t, rots[b])
			moved[b] = true
		var root: Vector3 = p.get("root", Vector3.ZERO)
		anim.position_track_insert_key(pos_track, t, kosi_rest.origin + root * U)
		anim.scale_track_insert_key(scale_track, t, p.get("stretch", Vector3.ONE))
		# (his own axes, turned with his body's twist -> the frame his head's bone is placed in: its parent's, as his stem's two
		# bends have turned it)
		var reach: Vector3 = p.get("reach", Vector3.ZERO)
		var bent := _euler(p.get("spine", Vector3.ZERO)) * _euler(p.get("neck", Vector3.ZERO))
		reaches.append([t, (bent * head_parent).inverse() * (reach * U) if reach != Vector3.ZERO else Vector3.ZERO])
	# 359: his head's place -- `reach` metres from where his neck holds it. A clip that never asks for it gets the one key every
	# other bone has (his head where it rests)
	var stretched := false
	for r in reaches:
		if (r[1] as Vector3).length() > 0.0001: stretched = true
	if stretched:
		for r in reaches: anim.position_track_insert_key(head_pos_track, float(r[0]), head_rest.origin + (r[1] as Vector3))
	else: anim.position_track_insert_key(head_pos_track, 0.0, head_rest.origin)
	for b in _skel.get_bone_count():
		if not moved.has(b): anim.rotation_track_insert_key(rot_track[b], 0.0, (_held.get(b, _rest[b]) as Transform3D).basis.get_rotation_quaternion())
	lib.add_animation(clip_name, anim)
	print("[CLIPS] ", clip_name, ": ", "%.2f" % length, " s (", int(round(length * 60.0)), " bck frames), ", "a loop" if loops else "once", ", ", anim.get_track_count(), " tracks, ", n + 1, " keys on ", moved.size() + 2, " of them")

func _run() -> void:
	var model: Node3D = (load(MODEL) as PackedScene).instantiate()
	root.add_child(model)
	for nd in model.find_children("*", "Skeleton3D", true, false):
		_skel = nd as Skeleton3D
		break
	if _skel == null:
		print("[CLIPS] no skeleton in ", MODEL)
		quit(1)
		return
	for b in _skel.get_bone_count():
		_rest.append(_skel.get_bone_rest(b))
		_grest.append(_skel.get_bone_global_rest(b))
	# (said once: where the joints of his stem are at rest, metres from his feet -- left, up, forward -- and what each hangs from)
	for nm in ["jnt_kosi", "jnt_Bbone3", "jnt_Bbone4", "jnt_head"]:
		var jb := _b(nm)
		if jb < 0: continue
		var at: Vector3 = (_grest[jb] as Transform3D).origin / U
		var par := _skel.get_bone_parent(jb)
		print("[CLIPS] joint ", nm, " at rest (%.2f, %.2f, %.2f) m, on " % [at.x, at.y, at.z], _skel.get_bone_name(par) if par >= 0 else "nothing")
	# what the game's wait clip holds still (a track of one key) that is not the bone's rest: said, and kept for the HELD bones
	var ap: AnimationPlayer = null
	for nd in model.find_children("*", "AnimationPlayer", true, false):
		ap = nd as AnimationPlayer
		break
	if ap != null and ap.has_animation(HELD_FROM):
		var src := ap.get_animation(HELD_FROM)
		for tr in src.get_track_count():
			if src.track_get_key_count(tr) != 1: continue
			var bone_name := str(src.track_get_path(tr)).get_slice(":", 1)
			var b := _b(bone_name)
			if b < 0: continue
			var rest: Transform3D = _rest[b]
			var held: Transform3D = _held.get(b, rest)
			var v = src.track_get_key_value(tr, 0)
			var off := ""
			match src.track_get_type(tr):
				Animation.TYPE_POSITION_3D:
					if (v as Vector3).distance_to(rest.origin) > 0.05:
						off = "at %s, its rest %s" % [v, rest.origin]
						held.origin = v
				Animation.TYPE_ROTATION_3D:
					if (v as Quaternion).angle_to(rest.basis.get_rotation_quaternion()) > 0.01:
						off = "turned %.1f degrees from its rest" % rad_to_deg((v as Quaternion).angle_to(rest.basis.get_rotation_quaternion()))
						held.basis = Basis(v as Quaternion).scaled(held.basis.get_scale())
				Animation.TYPE_SCALE_3D:
					if (v as Vector3).distance_to(rest.basis.get_scale()) > 0.002:
						off = "scaled %s, its rest %s" % [v, rest.basis.get_scale()]
						held.basis = Basis(held.basis.get_rotation_quaternion()).scaled(v)
			if off == "": continue
			var keep := bone_name in HELD
			if keep: _held[b] = held
			print("[CLIPS] ", HELD_FROM, " holds ", bone_name, " ", off, ": ", "KEPT" if keep else "not kept (these clips use its rest)")
	# his petals: which way each points, and where it is round his face (0 = straight up, going round to his left)
	for pn in PETALS:
		var g: Transform3D = _grest[_b(pn)]
		var d: Vector3 = g.basis.x.normalized()
		_petal_dir.append(d)
		_petal_turn.append(fposmod(atan2(d.x, d.y) / TAU, 1.0))
	var lib := AnimationLibrary.new()
	_write(lib, "idle", IDLE_LEN, true, _idle)
	_write(lib, "dazed", DAZED_LEN, true, _dazed)
	_write(lib, "wake", WAKE_LEN, false, _wake)
	_write(lib, "snap", SNAP_LEN, false, _snap)
	_write(lib, "snapup", SNAPUP_LEN, false, _snapup)
	_write(lib, "roar", ROAR_LEN, false, _roar)
	_write(lib, "choke", CHOKE_LEN, false, _choke)
	_write(lib, "squash", SQUASH_LEN, false, _squash)
	_write(lib, "swell", SWELL_LEN, true, _swell)
	_write(lib, "digout", DIGOUT_LEN, false, _digout)
	_write(lib, "spit", SPIT_LEN, false, _spit)
	_write(lib, "gape", GAPE_LEN, true, _gape)
	_write(lib, "gulp", GULP_LEN, false, _gulp)
	_write(lib, "spin", SPIN_LEN, true, _spin)
	_write(lib, "cagehold", CAGEHOLD_LEN, true, _cagehold)
	_write(lib, "cagehaul", CAGEHAUL_LEN, false, _cagehaul)
	_write(lib, "cageswing_r", CAGESWING_LEN, false, func(t: float) -> Dictionary: return _cageswing(t, 1.0))
	_write(lib, "cageswing_l", CAGESWING_LEN, false, func(t: float) -> Dictionary: return _cageswing(t, -1.0))
	_write(lib, "cagesmash_r", CAGESMASH_LEN, false, func(t: float) -> Dictionary: return _cagesmash(t, 1.0))
	_write(lib, "cagesmash_l", CAGESMASH_LEN, false, func(t: float) -> Dictionary: return _cagesmash(t, -1.0))
	_write(lib, "cagetug_r", CAGETUG_LEN, true, func(t: float) -> Dictionary: return _cagetug(t, 1.0))
	_write(lib, "cagetug_l", CAGETUG_LEN, true, func(t: float) -> Dictionary: return _cagetug(t, -1.0))
	_write(lib, "hop", HOP_LEN, false, _hop)
	_write(lib, "tuck", TUCK_LEN, true, _tuck)
	_write(lib, "sailor", SAILOR_LEN, true, _sailor)
	_write(lib, "lashtell", LASHTELL_LEN, false, _lashtell)
	_write(lib, "lashout", LASHOUT_LEN, false, _lashout)
	_write(lib, "lash", LASH_LEN, true, _lash)
	_write(lib, "lashin", LASHIN_LEN, false, _lashin)
	var err := ResourceSaver.save(lib, OUT, ResourceSaver.FLAG_COMPRESS)
	print("[CLIPS] saved ", OUT, ": ", err, " (0 = ok), ", FileAccess.get_file_as_bytes(OUT).size(), " bytes")
	quit(0 if err == OK else 1)
