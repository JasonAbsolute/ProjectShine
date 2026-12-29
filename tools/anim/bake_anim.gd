## bake_anim.gd -- SMS 176: bake a POSE SCRIPT (JSON) into a real Godot Animation (.tres) on Mario's rig, so a custom clip can be made
## from a few hand-written key poses and then edited like any other clip in the editor's Animation panel.
##
## Run headless from the project root (Windows):
##   godot --headless -s tools/anim/bake_anim.gd -- res://assets/Mario/Anims/ma_lookabout.pose.json res://assets/Mario/Anims/ma_lookabout.tres
## Optional 3rd / 4th args: the Mario scene (default res://assets/Mario.tscn) and the base clip (default the script's base_clip, else ma_wait).
##
## The pose script: {"name", "length" (s), "fps", "loop", "base_clip", "keys": [{"t": seconds, "pose": {joint: [[axis, degrees], ...]}}]}.
## Each key poses joints by rotations about the BODY's axes in the skeleton's space -- "up" (+Y: positive = turn to his LEFT), "left" (+X:
## positive = tip forward / nod down, negative = look UP), "forward" (+Z: positive = roll toward his left shoulder) -- applied in order AT the
## joint, its children following (the parent's turn carries the child, then the child's own). Joints not named hold the base clip's pose at
## base_frame (default 0). Posed joints get a rotation key at every key time (cubic); every other bone gets one key at 0 so the clip is whole.
## 293: "hinge_left" / "hinge_up" / "hinge_forward" turn about the body axis AS THE JOINTS ABOVE HAVE TURNED IT in this key (the parents' own
## deltas composed) -- an elbow's bend about its real hinge once the upper arm is swung and twisted, where a plain body-axis turn bends it sideways.
## The baked clip is a normal Animation: edit, re-time or add keys in the editor, or re-bake from the script (the bake OVERWRITES the .tres).
##
## 295 -- the WHOLE BODY (a clip that turns him, hops him, crouches him), per key:
##   "heading": degrees -- the whole body turned about the vertical through the skeleton's origin (+ = to his LEFT), on the root bone. Every body axis
##       of the key ("up" / "left" / "forward", the moves, the hinge axes) is CARRIED by it: "left" stays his own lateral axis however he has turned.
##   "feet": {"L": {"at": [left, up, forward], "yaw": deg, "pitch": deg}, "R": {...}}, or "free". With the script's "legs": "ik" every key SOLVES the
##       legs: each ankle is put where the base pose has it (in the heading's frame) plus "at" (the rig's units), whatever the centre, the waist and the
##       chest do above it -- a lowered centre bends the knees, a raised one straightens them (never past straight: the ankle then hangs under the hip,
##       reported as "short"). The foot keeps the base pose's own attitude to the floor, turned "yaw" (+ = toes to his left) and tipped "pitch" (+ = toes
##       DOWN: a tiptoe, a foot in the air). "free" = no solve this key: the legs are the base's or a borrowed clip's (in the air).
##   "knees": degrees -- both knees turned OUT about their hip-ankle lines (a bow-legged crouch; - = knocked in).
##   "from": [{"clip": name, "t": seconds, "w": 0..1, "bones": [groups]}] -- the key's base pose BLENDED toward a clip of the player's at a time for the
##       named bone groups ("legs", "legL", "legR", "arms", "armL", "armR", "chest", "head", "waist", "center"), before the key's own turns: the game's
##       own jump pose under a hop, say. Rotations only (the bones keep their places).
##   a joint's turn ["aim", [left, up, forward]] POINTS the bone (the joint toward its first child) that way in the body's frame, by the shortest turn from
##       where the joints above have it: an upper arm reached up and out at a thing, hung straight down under a leaning chest. Follow it with "along"
##       (the twist about its own length) and the elbow's "hinge".
##   "look": {"yaw", "pitch", "w", ...} -- the head's gaze held in the world (see _look_head).
##
## 297 -- the HANDS. His glove is 35 units long -- longer than the upper arm and the forearm together (13.7 + 12.0) -- so WHERE THE HAND POINTS is most of
## what a reach reads as, and a wrist left as the idle has it (bent 32 degrees off the forearm, carried round by whatever swung the arm) points the glove
## anywhere: flopped back beside his head in a reach up. A wrist joint's turn (jnt_hand_L / jnt_hand_R)
##   ["hand", {"fingers": [left, up, forward], "palm": [left, up, forward], "w": 0..1, "max": degrees}]
## turns the hand so its FINGERS point that way in the body's frame and its PALM faces as near the second way as it can (square to the fingers): "w" blends
## it over the hand as the arm carries it (0 = the idle's wrist, 1 = this); "max" (default 60) is the most the fingers may bend off the forearm's line --
## past it they are pulled back toward the forearm (a wrist does not fold in half). Leave "fingers" or "palm" out to keep that one as it is.
##
## 299 -- ANOTHER RIG (King Boo's). Pass the rig's scene as the 3rd argument (a glb works: res://models/Eniemes/BossTelesa/btelesa.glb): its AnimationPlayer
## at the scene's root and its first Skeleton3D are used, and the track paths come from the base clip as before. "from" takes a bone's own NAME as well as
## a group (the groups are Mario's). A joint's pair ["scale", [x, y, z]] squashes or stretches it along its own axes, times the base pose's scale (a ghost's
## body: the joints under it follow), keyed at every key time. Mario's read-back lines mean nothing on another rig: set "quiet_readback": true.
## The script's "markers": {name: seconds} become the Animation's markers (the flags on the editor's timeline) -- beats the game reads off the clip by
## name, so re-timing one is dragging its flag.
extends SceneTree

const AXES := {"up": Vector3(0, 1, 0), "left": Vector3(1, 0, 0), "forward": Vector3(0, 0, 1)}
## 293: "along" turns about the BONE'S OWN LENGTH (this joint toward its first child, as posed by the joints above): an upper arm's twist in or out.
## "hinge" turns about the joint's OWN hinge in the base pose -- the axis square to the bone above (its parent toward this joint) and to this bone (this
## joint toward its first child), as the joints above have carried it: an elbow's bend (+ = flexion, the forearm folding toward the upper arm).
const HINGES := {"hinge_up": Vector3(0, 1, 0), "hinge_left": Vector3(1, 0, 0), "hinge_forward": Vector3(0, 0, 1), "along": Vector3.ZERO, "hinge": Vector3.ZERO}
## 297: the wrist joints' own axes on this rig (measured off the open hands' skin): the fingers lie along +X; the palm's normal is -Z on the left hand and
## +Z on the right (the two are mirror images); the thumb is on the -Y side of both. A "hand" turn poses by these.
const HANDS := {
	"jnt_hand_L": {"fingers": Vector3(1, 0, 0), "palm": Vector3(0, 0, -1)},
	"jnt_hand_R": {"fingers": Vector3(1, 0, 0), "palm": Vector3(0, 0, 1)},
}
## translations along the body's axes (a lowered centre for a crouch), in the rig's units (Mario stands 117 of them: the game's)
const MOVES := {"move_up": Vector3(0, 1, 0), "move_left": Vector3(1, 0, 0), "move_forward": Vector3(0, 0, 1)}
## 295: the bone groups a borrowed clip's pose is taken for ("from")
const GROUPS := {
	"legL": ["jnt_leg_L1", "jnt_leg_L2", "chn_foot_L", "jnt_foot_L"], "legR": ["jnt_leg_R1", "jnt_leg_R2", "chn_foot_R", "jnt_foot_R"],
	"legs": ["jnt_leg_L1", "jnt_leg_L2", "chn_foot_L", "jnt_foot_L", "jnt_leg_R1", "jnt_leg_R2", "chn_foot_R", "jnt_foot_R"],
	"armL": ["jnt_sldr_L", "jnt_arm_L1", "jnt_arm_L2", "jnt_hand_L"], "armR": ["jnt_sldr_R", "jnt_arm_R1", "jnt_arm_R2", "jnt_hand_R"],
	"arms": ["jnt_sldr_L", "jnt_arm_L1", "jnt_arm_L2", "jnt_hand_L", "jnt_sldr_R", "jnt_arm_R1", "jnt_arm_R2", "jnt_hand_R"],
	"chest": ["chn_chest", "jnt_chest"], "head": ["jnt_head"], "waist": ["jnt_waist"], "center": ["center"],
	"centerpos": [],   # the centre's PLACE as well (a borrowed landing's crouch: its feet stay on the floor it was made for)
}

func _initialize() -> void:
	var code := 1
	# everything inside one guarded call so a mistake still ends with quit() (a dangling headless tree never exits)
	code = _run()
	print("[BAKE] %s" % ("OK" if code == 0 else "FAILED (%d)" % code))
	quit(code)

func _run() -> int:
	var args := OS.get_cmdline_user_args()
	if args.size() < 2:
		push_error("usage: -- <pose.json> <out.tres> [mario.tscn] [base_clip]"); return 2
	var script_path: String = args[0]; var out_path: String = args[1]
	var scene_path: String = args[2] if args.size() > 2 else "res://assets/Mario.tscn"
	var text := FileAccess.get_file_as_string(script_path)
	if text == "":
		push_error("cannot read " + script_path); return 3
	var script = JSON.parse_string(text)
	if typeof(script) != TYPE_DICTIONARY:
		push_error("not a JSON object: " + script_path); return 3
	var base_clip: String = args[3] if args.size() > 3 else String(script.get("base_clip", "ma_wait"))
	var base_frame: int = int(script.get("base_frame", 0))
	var fps: float = float(script.get("fps", 30))
	var length: float = float(script.get("length", 0.0))
	var loop: bool = bool(script.get("loop", false))
	var legs_ik: bool = String(script.get("legs", "")) == "ik"   # 295

	var packed := load(scene_path) as PackedScene
	if packed == null:
		push_error("cannot load " + scene_path); return 4
	var mario := packed.instantiate()
	var ap := mario.get_node_or_null("AnimationPlayer") as AnimationPlayer
	var skel := mario.get_node_or_null("Armature/Skeleton3D") as Skeleton3D
	if skel == null:   # 299: another rig (King Boo's glb: Node/Skeleton3D) -- the scene's first skeleton
		var found := mario.find_children("*", "Skeleton3D", true, false)
		if not found.is_empty(): skel = found[0] as Skeleton3D
	if ap == null or skel == null:
		push_error("the scene has no AnimationPlayer / Skeleton3D"); mario.free(); return 5
	if not ap.has_animation(base_clip):
		push_error("no base clip " + base_clip + " in the player (" + str(ap.get_animation_list().size()) + " clips)"); mario.free(); return 6
	var base: Animation = ap.get_animation(base_clip)
	var t0 := base_frame / fps

	# the base pose per bone, and the track path each bone's tracks use
	var n := skel.get_bone_count()
	var pos := []; var rot := []; var scl := []; var path_of := []; var has_pos := []; var has_scl := []
	pos.resize(n); rot.resize(n); scl.resize(n); path_of.resize(n); has_pos.resize(n); has_scl.resize(n)
	var node_path := ""
	for b in n:
		var r := skel.get_bone_rest(b)
		pos[b] = r.origin; rot[b] = r.basis.get_rotation_quaternion(); scl[b] = r.basis.get_scale(); path_of[b] = ""; has_pos[b] = false; has_scl[b] = false
	for ti in base.get_track_count():
		var p := base.track_get_path(ti)
		var bone_name := String(p.get_concatenated_subnames())
		var b := skel.find_bone(bone_name)
		if b < 0: continue
		path_of[b] = String(p); node_path = String(p.get_concatenated_names())
		match base.track_get_type(ti):
			Animation.TYPE_POSITION_3D: pos[b] = base.position_track_interpolate(ti, t0); has_pos[b] = true
			Animation.TYPE_ROTATION_3D: rot[b] = base.rotation_track_interpolate(ti, t0)
			Animation.TYPE_SCALE_3D: scl[b] = base.scale_track_interpolate(ti, t0); has_scl[b] = true
	for b in n:
		if path_of[b] == "": path_of[b] = node_path + ":" + skel.get_bone_name(b)   # a bone the base clip never keys: its rest, on the same skeleton path
	var base_local := []; base_local.resize(n)
	for b in n: base_local[b] = Transform3D(Basis(rot[b]).scaled(scl[b]), pos[b])
	var base_g := _fk_locals(skel, base_local)   # 295: the base pose in the skeleton's space (the feet's places, the knees' way)

	# the keys
	var keys: Array = script.get("keys", [])
	keys.sort_custom(func(a, c): return float(a["t"]) < float(c["t"]))
	if keys.is_empty():
		push_error("no keys"); mario.free(); return 7
	if length <= 0.0: length = float(keys[-1]["t"])
	var key_locals := []   # per key: Array of local transforms per bone
	var short_notes := []  # 295: keys whose ankle could not reach its place
	var key_scales := []   # 299: per key: {bone: scale} for the joints a "scale" pair squashed or stretched
	var scaled := {}       # 299: the bones any key scaled
	for k in keys:
		var deltas := {}; var moves := {}; var key_scale := {}
		var pose: Dictionary = k.get("pose", {})
		for joint in pose.keys():
			var b := skel.find_bone(joint)
			if b < 0:
				push_error("no bone " + joint); mario.free(); return 8
			var turns := []; var mv := Vector3.ZERO
			for pair in pose[joint]:
				if AXES.has(pair[0]) or HINGES.has(pair[0]) or pair[0] == "aim" or pair[0] == "hand": turns.append(pair)   # turned down the chain, where the joints above are known (293: the hinge axes; 295: the aim; 297: the hand)
				elif MOVES.has(pair[0]): mv += MOVES[pair[0]] * float(pair[1])
				elif pair[0] == "scale":   # 299: a squash or stretch along the joint's own axes, times the base pose's scale
					var sv: Array = pair[1]
					if sv.size() < 3:
						push_error("'scale' needs [x, y, z] on " + joint); mario.free(); return 8
					key_scale[b] = Vector3(float(sv[0]), float(sv[1]), float(sv[2]))
				else:
					push_error("unknown axis " + str(pair[0]) + " on " + joint); mario.free(); return 8
			if not turns.is_empty(): deltas[b] = turns
			if mv != Vector3.ZERO: moves[b] = mv
		# 295: the key's base pose, blended toward a borrowed clip's for the named groups. With the legs solved, a borrowed LEG pose is blended in AFTER the
		# solve (the solved legs toward the clip's): the feet come off their places smoothly as its weight comes up (a jump's split legs in the air)
		var key_base: Array = base_local.duplicate()
		var post_legs := []
		var solve_this: bool = legs_ik and typeof(k.get("feet", {})) == TYPE_DICTIONARY
		for f in k.get("from", []):
			var cname := String(f.get("clip", ""))
			if not ap.has_animation(cname):
				push_error("no clip to borrow from: " + cname); mario.free(); return 8
			var w := clampf(float(f.get("w", 1.0)), 0.0, 1.0)
			if w <= 0.0: continue
			var cl := _clip_locals(ap.get_animation(cname), skel, float(f.get("t", 0.0)), base_local)
			for grp in f.get("bones", []):
				if not GROUPS.has(grp) and skel.find_bone(grp) >= 0:   # 299: a bone by its own name (another rig has no groups)
					var bone1 := skel.find_bone(grp)
					var qn0: Quaternion = key_base[bone1].basis.get_rotation_quaternion(); var qn1: Quaternion = cl[bone1].basis.get_rotation_quaternion()
					key_base[bone1] = Transform3D(Basis(qn0.slerp(qn1, w)).scaled(base_local[bone1].basis.get_scale()), key_base[bone1].origin)
					continue
				if not GROUPS.has(grp):
					push_error("unknown bone group " + str(grp)); mario.free(); return 8
				if grp == "centerpos":
					var cb := skel.find_bone("center")
					if cb >= 0: key_base[cb] = Transform3D(key_base[cb].basis, (key_base[cb].origin as Vector3).lerp(cl[cb].origin, w))
					continue
				if solve_this and (grp == "legs" or grp == "legL" or grp == "legR"):
					post_legs.append([cl, w, GROUPS[grp]]); continue
				for bn in GROUPS[grp]:
					var bb := skel.find_bone(bn)
					if bb < 0: continue
					var q0: Quaternion = key_base[bb].basis.get_rotation_quaternion(); var q1: Quaternion = cl[bb].basis.get_rotation_quaternion()
					key_base[bb] = Transform3D(Basis(q0.slerp(q1, w)).scaled(base_local[bb].basis.get_scale()), key_base[bb].origin)
		var heading := Basis(Vector3.UP, deg_to_rad(float(k.get("heading", 0.0))))   # 295
		var locals := []; locals.resize(n)
		for root in skel.get_parentless_bones():
			_pose_chain(skel, root, Transform3D.IDENTITY, heading, heading, true, key_base, deltas, moves, locals)
		# 295: the legs solved onto their places
		var feet = k.get("feet", {})
		if solve_this:
			var note := _solve_legs(skel, locals, base_g, heading, feet, float(k.get("knees", 0.0)))
			if note != "": short_notes.append("t=%.2f %s" % [float(k["t"]), note])
			for pl in post_legs:
				for bn in pl[2]:
					var bb := skel.find_bone(bn)
					if bb < 0: continue
					var qa: Quaternion = locals[bb].basis.get_rotation_quaternion(); var qb: Quaternion = pl[0][bb].basis.get_rotation_quaternion()
					locals[bb] = Transform3D(Basis(qa.slerp(qb, float(pl[1]))).scaled(locals[bb].basis.get_scale()), locals[bb].origin)
		# 295: the head turned to look a way in the world, whatever the body under it does
		if k.has("look"): _look_head(skel, locals, base_g, float(k.get("heading", 0.0)), k["look"])
		# 299: the squash and stretch, on the joint's own axes (rotation x scale, as a bone's pose composes them); the joints under it follow
		for sb in key_scale.keys():
			var st: Transform3D = locals[sb]
			locals[sb] = Transform3D(Basis(st.basis.get_rotation_quaternion()) * Basis.from_scale(scl[sb] * (key_scale[sb] as Vector3)), st.origin)
			scaled[sb] = true
		key_scales.append(key_scale)
		key_locals.append(locals)
	# which bones any key turned or moved off the base pose
	var posed := {}; var moved := {}
	var base_q := []; base_q.resize(n)
	for b in n: base_q[b] = base_local[b].basis.get_rotation_quaternion()   # as a key's local is read (a scaled bone's reads differently from its track's own value)
	for locals in key_locals:
		for b in n:
			var lt: Transform3D = locals[b]
			if not posed.has(b):
				# the turn off the base by its sine (angle_to's acos of a dot near 1 reads a third of a degree on equal values)
				var dq: Quaternion = (base_q[b] as Quaternion).inverse() * lt.basis.get_rotation_quaternion()
				if Vector3(dq.x, dq.y, dq.z).length() > 2e-5: posed[b] = true
			if not moved.has(b) and lt.origin.distance_to(pos[b]) > 1e-4: moved[b] = true

	# the animation
	var anim := Animation.new()
	anim.length = length
	anim.loop_mode = Animation.LOOP_LINEAR if loop else Animation.LOOP_NONE
	anim.step = 1.0 / fps
	var rot_keys := 0
	for b in n:
		var tr := anim.add_track(Animation.TYPE_ROTATION_3D)
		anim.track_set_path(tr, NodePath(path_of[b]))
		anim.track_set_interpolation_type(tr, Animation.INTERPOLATION_CUBIC)
		if posed.has(b):
			for ki in keys.size():
				anim.rotation_track_insert_key(tr, float(keys[ki]["t"]), key_locals[ki][b].basis.get_rotation_quaternion()); rot_keys += 1
		else:
			anim.rotation_track_insert_key(tr, 0.0, rot[b]); rot_keys += 1
		if moved.has(b):
			var tm := anim.add_track(Animation.TYPE_POSITION_3D); anim.track_set_path(tm, NodePath(path_of[b])); anim.track_set_interpolation_type(tm, Animation.INTERPOLATION_CUBIC)
			for ki in keys.size(): anim.position_track_insert_key(tm, float(keys[ki]["t"]), key_locals[ki][b].origin)
		elif has_pos[b]:
			var tp := anim.add_track(Animation.TYPE_POSITION_3D); anim.track_set_path(tp, NodePath(path_of[b])); anim.position_track_insert_key(tp, 0.0, pos[b])
		if scaled.has(b):   # 299: a scale key at every key time (the base pose's scale where a key leaves the joint alone)
			var tk := anim.add_track(Animation.TYPE_SCALE_3D); anim.track_set_path(tk, NodePath(path_of[b])); anim.track_set_interpolation_type(tk, Animation.INTERPOLATION_CUBIC)
			for ki in keys.size():
				var ks: Dictionary = key_scales[ki]
				anim.scale_track_insert_key(tk, float(keys[ki]["t"]), scl[b] * (ks[b] as Vector3) if ks.has(b) else scl[b])
		elif has_scl[b]:
			var ts := anim.add_track(Animation.TYPE_SCALE_3D); anim.track_set_path(ts, NodePath(path_of[b])); anim.scale_track_insert_key(ts, 0.0, scl[b])
	# 299: the script's "markers" {name: seconds} as the Animation's own markers (the flags on the editor's timeline): beats the game reads off the clip
	var marks: Dictionary = script.get("markers", {})
	for mname in marks.keys():
		anim.add_marker(StringName(mname), float(marks[mname]))
	anim.resource_name = String(script.get("name", out_path.get_file().get_basename()))
	DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path(out_path.get_base_dir()))
	var err := ResourceSaver.save(anim, out_path)
	if err != OK:
		push_error("save failed: " + str(err)); mario.free(); return 9
	var centre := skel.find_bone("center")
	print("[BAKE] %s: %d bones, %d rotation keys over %d key poses (%d bones turned, %d moved%s), %.2f s at %d fps, %s, base %s@%d -> %s; the centre bone at y %.2f in the base pose (the rig is in the game's units: he stands 117)" % [anim.resource_name, n, rot_keys, keys.size(), posed.size(), moved.size(), ", the legs solved" if legs_ik else "", length, int(fps), "a loop" if loop else "one-shot", base_clip, base_frame, out_path, pos[centre].y if centre >= 0 else -1.0])
	if not short_notes.is_empty():
		print("[BAKE] %d key(s) where an ankle could not reach its place (the leg is straight, the foot hangs short): %s%s" % [short_notes.size(), "; ".join(short_notes.slice(0, 12)), " ..." if short_notes.size() > 12 else ""])

	# a read-back: the head's forward (yaw from the body's forward, pitch) at each key, from the saved clip's own tracks
	var saved := ResourceLoader.load(out_path, "Animation", ResourceLoader.CACHE_MODE_IGNORE) as Animation   # the scene may hold the OLD clip at this path in the cache: read the file
	var head := skel.find_bone("jnt_head")
	var base_fk := _fk_at(null, skel, 0.0, base_local)   # the base pose itself
	var head_fwd0: Vector3 = base_fk[head].basis.inverse() * Vector3(0, 0, 1)
	var quiet: bool = bool(script.get("quiet_readback", false))   # 295: a long clip's per-key lines off (the summary lines stay)
	for ki in keys.size():
		if quiet: break
		var t := float(keys[ki]["t"])
		var fk := _fk_at(saved, skel, t, base_local)
		var fwd: Vector3 = (fk[head].basis * head_fwd0).normalized()
		var yaw := rad_to_deg(atan2(fwd.x, fwd.z)); var pitch := rad_to_deg(asin(clamp(fwd.y, -1.0, 1.0)))
		var hl := skel.find_bone("jnt_hand_L"); var hr := skel.find_bone("jnt_hand_R"); var fl := skel.find_bone("jnt_foot_L"); var fr := skel.find_bone("jnt_foot_R")
		var waist := skel.find_bone("jnt_waist"); var elr := skel.find_bone("jnt_arm_R2")
		print("[BAKE] t=%.2f head yaw %+.0f (+ = his left) pitch %+.0f (+ = up); hands y L %.1f R %.1f z L %.1f R %.1f x L %.1f R %.1f; feet y L %.1f R %.1f z L %.1f R %.1f; centre y %.1f; waist z %.1f; R elbow x %.1f y %.1f z %.1f" % [t, yaw, pitch, fk[hl].origin.y, fk[hr].origin.y, fk[hl].origin.z, fk[hr].origin.z, fk[hl].origin.x, fk[hr].origin.x, fk[fl].origin.y, fk[fr].origin.y, fk[fl].origin.z, fk[fr].origin.z, fk[centre].origin.y, fk[waist].origin.z if waist >= 0 else 0.0, fk[elr].origin.x if elr >= 0 else 0.0, fk[elr].origin.y if elr >= 0 else 0.0, fk[elr].origin.z if elr >= 0 else 0.0])   # 292: x too (a reach behind the back), the waist and the right elbow
	mario.free()
	return 0

## The key's pose down a chain: the bone under its posed parent, its own body-axis turn applied at its origin and its move added; the children under that.
## acc = the deltas of the joints above, composed (293: a "hinge_*" turn is about a body axis carried by acc -- the parent's swing and twist).
## 295: frame = the key's heading -- the body's axes and moves are carried by it, and the ROOT bone is turned by it about the skeleton's origin (acc
## starts as it, so the hinge axes are carried too).
func _pose_chain(skel: Skeleton3D, b: int, parent_g: Transform3D, acc: Basis, frame: Basis, is_root: bool, base_local: Array, deltas: Dictionary, moves: Dictionary, out: Array) -> void:
	var local: Transform3D = base_local[b]
	var g := parent_g * local
	if is_root:
		g = Transform3D(frame * g.basis, frame * g.origin)   # the whole body about the vertical through the skeleton's origin
		local = parent_g.affine_inverse() * g
	var acc_here := acc
	if deltas.has(b) or moves.has(b):
		# the joint's turns IN THE ORDER WRITTEN: a body axis is fixed (in the heading's frame); a hinge axis is the body axis as the joints above (acc)
		# and this joint's earlier turns (R so far) have carried it; "along" is the bone's own length as posed so far
		var R := Basis()
		if deltas.has(b):
			for pair in deltas[b]:
				var axis: Vector3
				if pair[0] == "aim":
					# 295: the bone POINTED a way in the body's frame ([left, up, forward], any length): the shortest turn from where it points now (as the
					# joints above and this joint's earlier turns have it) -- an upper arm reached out at a thing, whatever the chest under it is doing
					var kids_a := skel.get_bone_children(b)
					var want_a: Array = pair[1]
					if kids_a.is_empty() or want_a.size() < 3: push_error("'aim' needs a bone with a child and [left, up, forward]: " + skel.get_bone_name(b)); continue
					var now_a: Vector3 = (R * ((g * base_local[kids_a[0]]).origin - g.origin)).normalized()
					var to_a: Vector3 = (frame * Vector3(float(want_a[0]), float(want_a[1]), float(want_a[2]))).normalized()
					var cross_a := now_a.cross(to_a)
					if cross_a.length() > 1e-6: R = Basis(cross_a.normalized(), now_a.angle_to(to_a)) * R
					continue
				if pair[0] == "hand":
					# 297: a HAND turned to where it reaches -- its fingers pointed a way in the body's frame, its palm faced as near another as it can be,
					# blended over the hand as the arm carries it; the fingers no further than "max" off the forearm's own line
					var hn := skel.get_bone_name(b)
					if not HANDS.has(hn) or typeof(pair[1]) != TYPE_DICTIONARY: push_error("'hand' is a wrist joint's turn ({fingers, palm, w, max}): " + hn); continue
					var hs: Dictionary = pair[1]
					var hw := clampf(float(hs.get("w", 1.0)), 0.0, 1.0)
					if hw <= 0.0: continue
					var cur_h: Basis = (R * g.basis).orthonormalized()                               # the hand as the joints above and this joint's earlier turns have it
					var lf: Vector3 = HANDS[hn]["fingers"]; var lp: Vector3 = HANDS[hn]["palm"]
					var fa: Vector3 = (g.origin - parent_g.origin).normalized()                      # the forearm's line: the elbow to the wrist, as posed
					var f_a: Array = hs.get("fingers", []); var p_a: Array = hs.get("palm", [])
					var f_h: Vector3 = (frame * Vector3(float(f_a[0]), float(f_a[1]), float(f_a[2]))).normalized() if f_a.size() >= 3 else (cur_h * lf).normalized()
					var lim := deg_to_rad(float(hs.get("max", 60.0))); var bend := fa.angle_to(f_h)
					if bend > lim and bend > 1e-4: f_h = fa.slerp(f_h, lim / bend).normalized()
					var p_h: Vector3 = (frame * Vector3(float(p_a[0]), float(p_a[1]), float(p_a[2]))) if p_a.size() >= 3 else (cur_h * lp)
					p_h -= f_h * p_h.dot(f_h)                                                         # square to the fingers
					if p_h.length() < 1e-4: p_h = (cur_h * lp) - f_h * (cur_h * lp).dot(f_h)          # asked to face along its own fingers: the palm as it is
					if p_h.length() < 1e-4: continue
					p_h = p_h.normalized()
					var want_h: Basis = Basis(f_h, p_h, f_h.cross(p_h)) * Basis(lf, lp, lf.cross(lp)).inverse()
					R = Basis(Quaternion.IDENTITY.slerp((want_h * cur_h.inverse()).get_rotation_quaternion(), hw)) * R
					continue
				if AXES.has(pair[0]): axis = frame * AXES[pair[0]]
				elif pair[0] == "along" or pair[0] == "hinge":
					var kids := skel.get_bone_children(b)
					if kids.is_empty(): push_error("'" + pair[0] + "' on a bone with no child: " + skel.get_bone_name(b)); continue
					var down: Vector3 = (g * base_local[kids[0]]).origin - g.origin                     # this bone, as the joints above have posed it
					if pair[0] == "along": axis = (R * down).normalized()
					else:
						var up: Vector3 = g.origin - parent_g.origin                                      # the bone above
						var h := up.cross(down)
						if h.length_squared() < 1e-9: h = acc * Vector3(1, 0, 0)                          # a straight joint: the lateral axis, carried
						axis = (R * h).normalized()
				else: axis = (R * (acc * HINGES[pair[0]])).normalized()
				R = Basis(axis, deg_to_rad(float(pair[1]))) * R
		var basis: Basis = R * g.basis
		var origin: Vector3 = g.origin + (frame * moves[b] if moves.has(b) else Vector3.ZERO)
		g = Transform3D(basis, origin)
		local = parent_g.affine_inverse() * g
		acc_here = R * acc
	out[b] = local
	for c in skel.get_bone_children(b):
		_pose_chain(skel, c, g, acc_here, frame, false, base_local, deltas, moves, out)

## 295: both legs solved onto their ankles' places (two bones, the knee kept the base pose's way as the waist has turned it), the feet level as in the base
## pose. locals is rewritten for the thigh, the shin and the ankle. Returns "" or a note of an ankle that could not reach ("L short 2.1").
func _solve_legs(skel: Skeleton3D, locals: Array, base_g: Array, heading: Basis, feet: Dictionary, knees_out: float) -> String:
	var g := _fk_locals(skel, locals)
	var waist := skel.find_bone("jnt_waist")
	var carried: Basis = (g[waist].basis.orthonormalized() * base_g[waist].basis.orthonormalized().inverse()) if waist >= 0 else heading   # the heading and the waist's own turns
	var note := ""
	for side in ["L", "R"]:
		var b1 := skel.find_bone("jnt_leg_%s1" % side); var b2 := skel.find_bone("jnt_leg_%s2" % side); var bf := skel.find_bone("chn_foot_%s" % side)
		if b1 < 0 or b2 < 0 or bf < 0: continue
		var spec: Dictionary = feet.get(side, {})
		var at_a: Array = spec.get("at", [0, 0, 0])
		var at := Vector3(float(at_a[0]), float(at_a[1]), float(at_a[2]))
		var p0: Vector3 = g[b1].origin; var k0: Vector3 = g[b2].origin; var a0: Vector3 = g[bf].origin
		var la: float = (base_g[b2].origin - base_g[b1].origin).length(); var lb: float = (base_g[bf].origin - base_g[b2].origin).length()
		var target: Vector3 = heading * (base_g[bf].origin + at)
		var to := target - p0
		var want := to.length()
		var d := clampf(want, absf(la - lb) + 0.05, la + lb - 0.02)
		if want - d > 0.3: note += ("%s short %.1f" % [side, want - d]) if note == "" else (", %s short %.1f" % [side, want - d])
		var axis := to.normalized()
		var a1 := p0 + axis * d
		# the knee's way: the base pose's knee off its hip-ankle line, as the waist has turned it; turned out about the line by "knees"
		var kb: Vector3 = base_g[b2].origin - base_g[b1].origin; var ab: Vector3 = (base_g[bf].origin - base_g[b1].origin).normalized()
		var pole: Vector3 = carried * (kb - ab * kb.dot(ab)).normalized()
		if absf(knees_out) > 0.001:
			var outward: Vector3 = heading * Vector3(1.0 if side == "L" else -1.0, 0, 0)
			var pa := pole.rotated(axis, deg_to_rad(knees_out)); var pb := pole.rotated(axis, deg_to_rad(-knees_out))
			pole = pa if (pa.dot(outward) > pb.dot(outward)) == (knees_out > 0.0) else pb
		var pp := pole - axis * pole.dot(axis)
		if pp.length() < 1e-4: pp = (carried * Vector3(0, 0, 1)) - axis * (carried * Vector3(0, 0, 1)).dot(axis)
		pp = pp.normalized()
		var cos_a := clampf((la * la + d * d - lb * lb) / (2.0 * la * d), -1.0, 1.0)
		var k1 := p0 + axis * (la * cos_a) + pp * (la * sqrt(maxf(0.0, 1.0 - cos_a * cos_a)))
		# the thigh: the frame (along it, the leg's plane) turned from the unsolved leg's to the solved one's; the shin: about the plane's normal
		var u0 := (k0 - p0).normalized(); var n0 := (k0 - p0).cross(a0 - k0)
		if n0.length() < 1e-5: n0 = u0.cross(carried * Vector3(0, 0, 1))
		n0 = n0.normalized()
		var u1 := (k1 - p0).normalized(); var n1 := (k1 - p0).cross(a1 - k1)
		if n1.length() < 1e-5: n1 = u1.cross(pp)
		n1 = n1.normalized()
		var q1: Basis = Basis(u1, n1, u1.cross(n1)) * Basis(u0, n0, u0.cross(n0)).inverse()
		var g1 := Transform3D(q1 * g[b1].basis, p0)
		var v0: Vector3 = (q1 * (a0 - k0)).normalized(); var v1 := (a1 - k1).normalized()
		var q2 := Basis(n1, v0.signed_angle_to(v1, n1))
		var g2 := Transform3D(q2 * (q1 * g[b2].basis), k1)
		var lateral: Vector3 = heading * Vector3(1, 0, 0)
		var foot_turn := Basis(Vector3.UP, deg_to_rad(float(spec.get("yaw", 0.0))))
		var foot_basis: Basis = foot_turn * Basis(lateral, deg_to_rad(float(spec.get("pitch", 0.0)))) * (heading * base_g[bf].basis)
		var gf := Transform3D(foot_basis, a1)
		locals[b1] = g[skel.get_bone_parent(b1)].affine_inverse() * g1
		locals[b2] = g1.affine_inverse() * g2
		locals[bf] = g2.affine_inverse() * gf
	return note

## 295: the head's GAZE -- look = {"yaw": deg, "pitch": deg, "w": 0..1, "max_yaw": 80, "max_up": 55, "max_down": 35}. The head (as the base pose holds it)
## turned to face "yaw" about the vertical (the same count as "heading": + = to his left, 0 = the way the clip starts facing, -180 = behind him the way a
## turn to his RIGHT gets there; NOT wrapped, so the side he looks over is the one the numbers say) and "pitch" up, as far as the neck allows off the CHEST
## as posed (max_yaw either way, max_up / max_down) -- so a gaze held on a point stays on it while the body hops, crouches and turns under it, and the
## head arrives before the body in a turn. "w" blends it over the key's own head pose.
func _look_head(skel: Skeleton3D, locals: Array, base_g: Array, heading_deg: float, look: Dictionary) -> void:
	var head := skel.find_bone("jnt_head")
	if head < 0: return
	var chest := skel.get_bone_parent(head)
	var w := clampf(float(look.get("w", 1.0)), 0.0, 1.0)
	if w <= 0.0: return
	var g := _fk_locals(skel, locals)
	var heading := Basis(Vector3.UP, deg_to_rad(heading_deg))
	var carried: Basis = g[chest].basis.orthonormalized() * base_g[chest].basis.orthonormalized().inverse()   # the chest's turn off the base pose (the heading in it)
	# the chest's own facing: its yaw off the heading (small) and its pitch
	var cf: Vector3 = (heading.inverse() * carried) * Vector3(0, 0, 1)
	var chest_yaw := heading_deg + rad_to_deg(atan2(cf.x, cf.z))
	var chest_pitch := rad_to_deg(asin(clampf(cf.y, -1.0, 1.0)))
	var yaw_rel := clampf(float(look.get("yaw", 0.0)) - chest_yaw, -float(look.get("max_yaw", 80.0)), float(look.get("max_yaw", 80.0)))
	var pitch_rel := clampf(float(look.get("pitch", 0.0)) - chest_pitch, -float(look.get("max_down", 35.0)), float(look.get("max_up", 55.0)))
	# off the chest: pitched about its lateral axis, then turned about its up
	var rel := Basis(Vector3.UP, deg_to_rad(yaw_rel)) * Basis(Vector3(1, 0, 0), deg_to_rad(-pitch_rel))
	var want: Basis = carried * rel * base_g[head].basis.orthonormalized()
	var q_look: Quaternion = (g[chest].basis.orthonormalized().inverse() * want).get_rotation_quaternion()
	var q_now: Quaternion = locals[head].basis.get_rotation_quaternion()
	locals[head] = Transform3D(Basis(q_now.slerp(q_look, w)).scaled(locals[head].basis.get_scale()), locals[head].origin)

## 295: a clip's local pose at a time (its rotation / position / scale tracks sampled; bones it does not key hold the base).
func _clip_locals(anim: Animation, skel: Skeleton3D, t: float, base_local: Array) -> Array:
	var n := skel.get_bone_count()
	var local := []; local.resize(n)
	for b in n: local[b] = base_local[b]
	for ti in anim.get_track_count():
		var b := skel.find_bone(String(anim.track_get_path(ti).get_concatenated_subnames()))
		if b < 0: continue
		match anim.track_get_type(ti):
			Animation.TYPE_ROTATION_3D: local[b] = Transform3D(Basis(anim.rotation_track_interpolate(ti, t)).scaled(base_local[b].basis.get_scale()), local[b].origin)
			Animation.TYPE_POSITION_3D: local[b] = Transform3D(local[b].basis, anim.position_track_interpolate(ti, t))
	return local

## 295: forward kinematics of a set of local transforms: the skeleton-space transform per bone.
func _fk_locals(skel: Skeleton3D, local: Array) -> Array:
	var g := []; g.resize(skel.get_bone_count())
	for root in skel.get_parentless_bones():
		_fk_chain(skel, root, Transform3D.IDENTITY, local, g)
	return g

## Forward kinematics of a saved clip at a time (null = the base pose): the global (skeleton-space) transform per bone, the rotation and position
## tracks sampled, scales the base's.
func _fk_at(anim: Animation, skel: Skeleton3D, t: float, base_local: Array) -> Array:
	var n := skel.get_bone_count()
	var local := []; local.resize(n)
	for b in n: local[b] = base_local[b]
	if anim != null:
		for ti in anim.get_track_count():
			var b := skel.find_bone(String(anim.track_get_path(ti).get_concatenated_subnames()))
			if b < 0: continue
			if anim.track_get_type(ti) == Animation.TYPE_ROTATION_3D:
				var q: Quaternion = anim.rotation_track_interpolate(ti, t)
				local[b] = Transform3D(Basis(q).scaled(base_local[b].basis.get_scale()), local[b].origin)
			elif anim.track_get_type(ti) == Animation.TYPE_POSITION_3D:
				local[b] = Transform3D(local[b].basis, anim.position_track_interpolate(ti, t))
	return _fk_locals(skel, local)

func _fk_chain(skel: Skeleton3D, b: int, parent_g: Transform3D, local: Array, out: Array) -> void:
	var gg: Transform3D = parent_g * local[b]
	out[b] = gg
	for c in skel.get_bone_children(b):
		_fk_chain(skel, c, gg, local, out)
