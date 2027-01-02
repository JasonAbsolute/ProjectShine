extends SceneTree
# gen_petey_cave.gd -- BUILDS Petey's cave arena: the Gritzy Caves of Mario & Luigi: Partners in Time carried into 3D.
# What the DS pictures show, each piece built here as real shapes: bright cyan sand with paler streaks and dimples; a raised ledge
# round the floor edged by a curb of upright stone slabs; walls of tall draped folds; tree trunks wound with thorny vines; bright
# openings in the wall behind them; a canopy of vines overhead; striped spikes, pale crystals and stone Piranha heads on the ledge;
# glowing bulbs among the vines; holes in the roof with beams of light and pale yellow pools on the sand.
# Everything is saved as ordinary resources, so the editor shows the cave as it is:
#   res://assets/Sms/Enemy/BossPakkun/Cave/cave_*.res        the meshes, the two relief pictures, the three collision shapes
#                                                            (cave_ground_shape: the sand and the ledge; cave_walls_shape and, 354,
#                                                            cave_camera_hull_shape: build_solid)
#   res://assets/Sms/Enemy/BossPakkun/Cave/Cave*.tres        the materials and the environment
#   res://assets/Sms/Enemy/BossPakkun/PeteyCaveArena.tscn    the arena
# 347: everything is in play and the cave is alive. In play: the stone on the ledge (spikes, crystals, boulders, the stone heads) is
# solid as plain hulls, a piece each, on the body "Stones" (build_solid); the sand is sand to Mario (the group sms_sand on "Ground").
# Alive: the node "Life" (sand running down from three holes in the roof, fireflies, falling leaves), and what the shaders move on
# their own -- the canopy's sway, the beams and pools breathing, wisps over the sand, the crystals' twinkle, the bulbs' pulse.
# Run it from the project's root, headless; every file above is written again from the numbers below:
#   <Godot> --headless --path . --script tools/cave/gen_petey_cave.gd
# Nothing here runs in the game. The .gdshader files in Cave/ are written by hand and are not touched.

const DIR := "res://assets/Sms/Enemy/BossPakkun/Cave/"
const SCENE := "res://assets/Sms/Enemy/BossPakkun/PeteyCaveArena.tscn"

# ---- HOW BIG: the whole cave is built in the measures below and every length of it is then multiplied by this -- the meshes, what is
# solid, the lights' places and reach, the pools of light, the dust. 1 = the cave as first built (a floor 30 m in radius). The arena's
# root carries it as "cave_scale" (metadata) for the level's tools. The level's PlayerSpawner is placed by hand: move it to suit. ----
const SCALE := 1.2

# ---- the shape, in metres BEFORE the scale (Petey stands 12.9 m tall, Mario 2.15) ----
const RF := 30.0          # the fight's sand floor: its radius
const STEP_H := 1.6       # the ledge round it: how high over the floor
const RW := 37.0          # the wall's radius
const HW := 24.0          # the wall's height before the roof closes in
const HD := 15.0          # the roof's rise over that
const SKY_R := 4.5        # the middle skylight's radius
const LOBES := 60.0       # the ledge's face: half the number of its rounded posts (120)
const SEG_STEP := 480     # steps round the ledge's edge (4 a post)
# the roof's other holes: [angle in degrees, distance from the middle, radius]
const HOLES := [[40.0, 19.0, 2.8], [128.0, 16.5, 3.4], [205.0, 20.0, 2.5], [300.0, 17.5, 3.1]]
const SUN := Vector3(-0.10, -1.0, 0.06)      # the way the light falls through the holes
const KEY := Vector3(0.30, -1.0, -0.45)      # the way the cave's soft top light falls
const TRUNKS := 8
const TRUNK_D := 33.6     # the trunks' distance from the middle
# the bright openings in the wall: [angle in degrees, half their width in degrees]
const WINDOWS := [[225.0, 7.5], [315.0, 7.5], [180.0, 6.5], [0.0, 6.5], [90.0, 7.0]]
const WIN_SILL := 6.0     # an opening's foot
const WIN_TOP := 17.5     # the top of its arch
const WIN_DEPTH := 7.0    # how far the wall falls back behind it
# the stone Piranha heads at the wall's foot: [angle in degrees, radius]
const HEADS := [[270.0, 3.4], [135.0, 2.4], [45.0, 2.5]]
# the glowing bulbs on the wall: [angle in degrees, height]
const BULBS := [[257.0, 9.5], [283.0, 10.5], [168.0, 8.5], [12.0, 9.0], [108.0, 8.0], [72.0, 9.5]]
# the crystal clusters on the ledge: angles in degrees
const CRYSTALS := [236.0, 304.0, 191.0, 349.0, 101.0, 79.0, 152.0, 28.0, 120.0, 60.0]

var n1 := FastNoiseLite.new()
var n2 := FastNoiseLite.new()
var rng := RandomNumberGenerator.new()
var trunk_ph := []        # a trunk's own numbers: lobes' turn, roots' turn, the way it leans, its waver, its twist, its tone
var hulls := []           # 347: what is solid of the stone on the ledge -- [name, points] a piece, a plain rounded hull each (build_solid)


# A mesh being built: rows of points joined into a skin. With flip off the skin faces (the way round the row) x (the way up the rows):
# up for a floor laid ring by ring outward, INWARD for a wall built upward round the middle, outward for a tube.
class MB:
	static var out_scale := 1.0       # every point is multiplied by this as it goes into a mesh (the cave's SCALE, set once at the start)
	var st := SurfaceTool.new()
	var base := 0
	var flat := false

	func _init(flat_faces: bool = false) -> void:
		flat = flat_faces
		st.begin(Mesh.PRIMITIVE_TRIANGLES)

	func grid(pts: Array, cols: Array, wrap: bool, flip: bool, skip: Callable = Callable()) -> void:
		var rows := pts.size()
		var n: int = (pts[0] as PackedVector3Array).size()
		st.set_smooth_group(-1 if flat else 0)
		for i in rows:
			var row: PackedVector3Array = pts[i]
			var crow: PackedColorArray = cols[i]
			for j in n:
				st.set_color(crow[j])
				st.add_vertex(row[j] * out_scale)
		var jmax := n if wrap else n - 1
		for i in rows - 1:
			for j in jmax:
				if skip.is_valid() and skip.call(i, j):
					continue
				var j1 := (j + 1) % n
				var a := base + i * n + j
				var b := base + i * n + j1
				var c := base + (i + 1) * n + j1
				var d := base + (i + 1) * n + j
				if not flip:
					st.add_index(a); st.add_index(c); st.add_index(b)
					st.add_index(a); st.add_index(d); st.add_index(c)
				else:
					st.add_index(a); st.add_index(b); st.add_index(c)
					st.add_index(a); st.add_index(c); st.add_index(d)
		base += rows * n

	# a tube along a path, its radius given point by point; its colour runs from c0 to c1, or is given ring by ring
	func tube(path: PackedVector3Array, radii: PackedFloat32Array, sides: int, c0: Color, c1: Color, ref_up: Vector3 = Vector3.UP, ring_cols: PackedColorArray = PackedColorArray()) -> void:
		var pts := []
		var cols := []
		var m := path.size()
		for i in m:
			var t: Vector3
			if i == 0:
				t = path[1] - path[0]
			elif i == m - 1:
				t = path[m - 1] - path[m - 2]
			else:
				t = path[i + 1] - path[i - 1]
			t = t.normalized()
			var up := ref_up
			if absf(t.dot(up)) > 0.95:
				up = Vector3.RIGHT if absf(ref_up.dot(Vector3.RIGHT)) < 0.5 else Vector3.UP
			var nrm := (up - t * up.dot(t)).normalized()
			var bin := t.cross(nrm)
			var row := PackedVector3Array()
			var crow := PackedColorArray()
			var cc := c0.lerp(c1, float(i) / float(m - 1))
			if ring_cols.size() == m:
				cc = ring_cols[i]
			for j in sides:
				var a := TAU * float(j) / float(sides)
				row.append(path[i] + (nrm * cos(a) + bin * sin(a)) * radii[i])
				crow.append(cc)
			pts.append(row)
			cols.append(crow)
		grid(pts, cols, true, false)

	static func sp(x: float, e: float) -> float:
		return signf(x) * pow(absf(x), e)

	# a rounded block: n = 2 is a ball, higher is boxier; bx, by, bz are its half-sizes along its own three axes
	func blob(c: Vector3, bx: Vector3, by: Vector3, bz: Vector3, n: float, nu: int, nv: int, c0: Color, c1: Color, noise: FastNoiseLite = null, wob: float = 0.0) -> void:
		var e := 2.0 / n
		var pts := []
		var cols := []
		for i in nv + 1:
			var v := -PI * 0.5 + PI * float(i) / float(nv)
			var cv := pow(maxf(cos(v), 0.0), e)
			var sv := sp(sin(v), e)
			var row := PackedVector3Array()
			var crow := PackedColorArray()
			for j in nu:
				var u := TAU * float(j) / float(nu)
				var p := bx * (cv * sp(cos(u), e)) + by * sv + bz * (cv * sp(sin(u), e))
				if noise != null:
					p *= 1.0 + wob * noise.get_noise_3dv((c + p) * 1.7)
				row.append(c + p)
				crow.append(c0.lerp(c1, sv * 0.5 + 0.5))
			pts.append(row)
			cols.append(crow)
		grid(pts, cols, true, bx.dot(bz.cross(by)) < 0.0)

	# half a ball, from its rim (the circle square to the pole) up to the pole; ridge = bands round it like a melon's
	func hemi(c: Vector3, r: float, pole: Vector3, front: Vector3, col_rim: Color, col_top: Color, ridge: float = 0.0, ridges: float = 5.0) -> void:
		var nrm := (front - pole * front.dot(pole)).normalized()
		var bin := pole.cross(nrm)
		var pts := []
		var cols := []
		var rows := 16
		var sides := 32
		for i in rows:
			var f := float(i) / float(rows - 1)
			var lat := PI * 0.5 * f
			var wave := cos(lat * ridges * 2.0)
			var rr := r * (1.0 + ridge * wave)
			var cc := col_rim.lerp(col_top, f)
			cc.r *= 0.72 + 0.28 * (wave * 0.5 + 0.5) if ridge > 0.0 else 1.0
			var row := PackedVector3Array()
			var crow := PackedColorArray()
			for j in sides:
				var a := TAU * float(j) / float(sides)
				row.append(c + pole * (rr * sin(lat)) + (nrm * cos(a) + bin * sin(a)) * (rr * cos(lat)))
				crow.append(cc)
			pts.append(row)
			cols.append(crow)
		grid(pts, cols, true, false)

	# the flat face that closes half a ball, looking away from its pole
	func cap(c: Vector3, r: float, pole: Vector3, front: Vector3, col: Color) -> void:
		var nrm := (front - pole * front.dot(pole)).normalized()
		var bin := pole.cross(nrm)
		var ring := PackedVector3Array()
		var mid := PackedVector3Array()
		var cr := PackedColorArray()
		var sides := 32
		for j in sides:
			var a := TAU * float(j) / float(sides)
			ring.append(c + (nrm * cos(a) + bin * sin(a)) * r)
			mid.append(c)
			cr.append(col)
		grid([ring, mid], [cr, cr], true, true)

	func mesh(path: String) -> ArrayMesh:
		st.generate_normals()
		var m := st.commit()
		ResourceSaver.save(m, path, ResourceSaver.FLAG_COMPRESS)
		m.take_over_path(path)        # so the arena's scene points at the saved file instead of holding a copy of the mesh
		return m


# ---- the cave's own measures ----
# The sand is DRAWN with a faint swell and STOOD ON flat (build_ground: a slab at 0 for the floor, a flat ring at STEP_H for the ledge),
# so every height here stays within 5 cm of those, but for the low bank at the ledge's foot and the heap against the wall.
# (345b: the first sand rose and fell by 0.25 m and was solid as drawn, 37,000 small triangles. The player's body is a flat-footed
# cylinder; the engine read the small rises under its rim as walls, and he stuck on open sand -- IsOnWall, the wallPush state.)
func floor_y(x: float, z: float) -> float:                   # the fight floor: a faint swell, and sand banked a little against the ledge
	var bank := smoothstep(RF - 2.2, RF + 0.2, sqrt(x * x + z * z))
	return 0.035 * n1.get_noise_2d(x, z) + 0.012 * n2.get_noise_2d(x, z) + 0.12 * bank * bank

func top_y(x: float, z: float) -> float:                     # the ledge's sand: heaped a little against the wall
	var r := sqrt(x * x + z * z)
	return STEP_H + 0.03 * n1.get_noise_2d(x, z) + 0.01 * n2.get_noise_2d(x, z) + pow(smoothstep(RF + 3.0, RW + 0.5, r), 2.0) * 0.6

func step_top_r(a: float) -> float:                          # the ledge's face: rounded posts side by side, a crease between each
	return RF + 0.34 - 0.26 * pow(absf(sin(a * LOBES)), 0.6)

func dome_y(r: float) -> float:                              # the roof's height over a spot that far from the middle
	var k := minf(r / RW, 1.0)
	return HW + HD * sqrt(1.0 - k * k)

func high(y: float) -> float:                                # 0 at the floor .. 1 at the roof's top
	return clampf(y / (HW + HD), 0.0, 1.0)

func ang_dist(a: float, deg: float) -> float:
	return absf(angle_difference(a, deg_to_rad(deg)))

func near_trunk(a: float, margin_deg: float) -> bool:
	for k in TRUNKS:
		if absf(angle_difference(a, TAU * (float(k) + 0.5) / float(TRUNKS))) < deg_to_rad(margin_deg):
			return true
	return false

func near_head(a: float, extra_deg: float) -> bool:
	for h in HEADS:
		var hr: float = h[1]
		if ang_dist(a, h[0]) < deg_to_rad(extra_deg) + hr / (RW - 3.0):
			return true
	return false

func in_window(a: float, extra_deg: float) -> bool:
	for w in WINDOWS:
		var hw: float = w[1]
		if ang_dist(a, w[0]) < deg_to_rad(hw + extra_deg):
			return true
	return false

func win_mask(a: float, y: float) -> float:                  # 0 .. 1: how far inside an opening's arch a spot of the wall is
	var best := 0.0
	for w in WINDOWS:
		var hw: float = deg_to_rad(w[1])
		var u := ang_dist(a, w[0]) / hw
		if u < 1.6:
			var arch := WIN_SILL + (WIN_TOP - WIN_SILL) * sqrt(maxf(0.0, 1.0 - minf(u, 1.0) * minf(u, 1.0)))
			var across := 1.0 - smoothstep(0.75, 1.25, u)
			var along := smoothstep(WIN_SILL - 1.5, WIN_SILL + 0.5, y) * (1.0 - smoothstep(arch - 0.5, arch + 2.0, y))
			best = maxf(best, across * along)
	return best

func window_open(a: float) -> Vector2:                       # for a fold at this angle: (the opening's foot, its top); below 0 = no opening
	for w in WINDOWS:
		var hw: float = deg_to_rad(w[1])
		var u := ang_dist(a, w[0]) / hw
		if u < 1.0:
			return Vector2(WIN_SILL, WIN_SILL + (WIN_TOP - WIN_SILL) * sqrt(1.0 - u * u))
	return Vector2(-1.0, -1.0)

func trunk_center(k: int, y: float) -> Vector3:
	var a0 := TAU * (float(k) + 0.5) / float(TRUNKS)
	var p: Array = trunk_ph[k]
	var lean: float = p[2]
	var t := clampf((y - STEP_H) / 30.0, 0.0, 1.0)
	return Vector3(cos(a0) * TRUNK_D, y, sin(a0) * TRUNK_D) + Vector3(cos(lean), 0.0, sin(lean)) * (0.7 * sin(t * PI))

func trunk_r(k: int, th: float, y: float) -> float:
	var p: Array = trunk_ph[k]
	var ph_lobes: float = p[0]
	var ph_roots: float = p[1]
	var ph_wave: float = p[3]
	var twist: float = p[4]
	var body := (2.15 + 0.22 * sin(y * 0.21 + ph_wave)) * (1.0 + 0.07 * sin(3.0 * th + ph_lobes + y * twist))
	var roots := 1.5 * exp(-maxf(y - STEP_H + 0.4, 0.0) / 1.1) * (0.45 + 0.55 * pow(absf(sin(2.5 * th + ph_roots)), 1.2))
	var r := body + roots + 1.6 * smoothstep(27.0, 35.0, y)
	# 347: below the curb's top no root reaches out through the ledge's face: it stops inside the curb. (A root that pointed at the
	# middle came out of the face by up to 0.5 m: a flat green patch on the ledge's face, and solid there -- a bump at the floor's edge.)
	if y < STEP_H + 0.74:
		var c := trunk_center(k, y)
		var cd := c.x * cos(th) + c.z * sin(th)
		var lim := RF + 0.45
		var disc := cd * cd - (c.x * c.x + c.z * c.z - lim * lim)
		if cd < 0.0 and disc > 0.0:
			r = minf(r, -cd - sqrt(disc))
	return r

func trunk_point(k: int, th: float, y: float, out: float) -> Vector3:
	return trunk_center(k, y) + Vector3(cos(th), 0.0, sin(th)) * (trunk_r(k, th, y) + out)


# ---- small helpers ----
func shader_mat(shader_file: String, params: Dictionary, save_as: String) -> ShaderMaterial:
	var m := ShaderMaterial.new()
	m.shader = load(DIR + shader_file)
	for k in params:
		m.set_shader_parameter(k, params[k])
	ResourceSaver.save(m, DIR + save_as)
	m.take_over_path(DIR + save_as)
	return m

func mi(parent: Node, node_name: String, mesh: Mesh, mat: Material, shadows: bool = true) -> MeshInstance3D:
	var n := MeshInstance3D.new()
	n.name = node_name
	n.mesh = mesh
	n.material_override = mat
	if not shadows:
		n.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	parent.add_child(n)
	return n

func own(n: Node, o: Node) -> void:
	for c in n.get_children():
		c.owner = o
		own(c, o)

func omni(parent: Node, node_name: String, at: Vector3, col: Color, energy: float, reach: float) -> void:
	var l := OmniLight3D.new()
	l.name = node_name
	l.position = at * SCALE
	l.light_color = col
	l.light_energy = energy
	l.omni_range = reach * SCALE
	l.omni_attenuation = 1.3
	parent.add_child(l)

func thorn(mb: MB, at: Vector3, dir: Vector3, length: float, radius: float, sway_b: float = 0.0) -> void:
	var c := Color(1.0, high(at.y), sway_b, 1.0)
	mb.tube(PackedVector3Array([at, at + dir * (length * 0.55), at + dir * length]), PackedFloat32Array([radius, radius * 0.5, 0.012]), 6, c, c, Vector3.UP if absf(dir.y) < 0.9 else Vector3.RIGHT)


# ---- the two relief pictures: red and green hold the slope, alpha the height ----
func field(noise_seed: int, freq: float, size: int) -> PackedByteArray:
	var n := FastNoiseLite.new()
	n.seed = noise_seed
	n.frequency = freq
	var img := n.get_seamless_image(size, size, false, false, 0.3)
	img.convert(Image.FORMAT_L8)
	return img.get_data()

func rock_heights(size: int) -> PackedFloat32Array:          # streaks that run up and down, wandering a little
	var w1 := field(11, 0.006, size)
	var w2 := field(12, 0.013, size)
	var g := field(13, 0.09, size)
	var h := PackedFloat32Array()
	h.resize(size * size)
	for y in size:
		for x in size:
			var i := y * size + x
			var u := float(x) / float(size)
			var s1 := pow(absf(sin(PI * 6.0 * u + 1.7 * (float(w1[i]) / 127.5 - 1.0))), 0.8)
			var s2 := pow(absf(sin(PI * 15.0 * u + 2.6 * (float(w2[i]) / 127.5 - 1.0) + 1.0)), 0.8)
			h[i] = 0.60 * s1 + 0.38 * s2 + 0.02 * float(g[i]) / 255.0
	return h

func sand_heights(size: int) -> PackedFloat32Array:          # broad ripples, finer ones across them, grain, and the dimples
	var w1 := field(21, 0.005, size)
	var w2 := field(22, 0.012, size)
	var g := field(23, 0.11, size)
	var h := PackedFloat32Array()
	h.resize(size * size)
	for y in size:
		for x in size:
			var i := y * size + x
			var u := float(x) / float(size)
			var v := float(y) / float(size)
			h[i] = 0.5 + 0.13 * sin(TAU * (2.0 * u + 3.0 * v) + 2.2 * (float(w1[i]) / 127.5 - 1.0)) + 0.045 * sin(TAU * (9.0 * u + 13.0 * v) + 3.0 * (float(w2[i]) / 127.5 - 1.0)) + 0.04 * (float(g[i]) / 127.5 - 1.0)
	var r2 := RandomNumberGenerator.new()
	r2.seed = 77
	var px0 := 0
	var py0 := 0
	for q in 22:
		var cx := int(r2.randf() * size)
		var cy := int(r2.randf() * size)
		var rx := r2.randf_range(0.014, 0.024) * size
		if q % 2 == 1:        # every second one sits beside the one before it, smaller: the DS sand's dimples come in pairs
			rx *= 0.65
			cx = px0 + int(rx * 3.4)
			cy = py0 + int(rx * r2.randf_range(-1.2, 1.2))
		px0 = cx
		py0 = cy
		var ry := rx * r2.randf_range(0.55, 0.8)
		var tilt := r2.randf_range(-0.5, 0.5)
		var reach := int(rx) + 2
		for dy in range(-reach, reach + 1):
			for dx in range(-reach, reach + 1):
				var px := float(dx) * cos(tilt) + float(dy) * sin(tilt)
				var py := -float(dx) * sin(tilt) + float(dy) * cos(tilt)
				var dd := sqrt(px * px / (rx * rx) + py * py / (ry * ry))
				if dd < 1.0:        # a shallow dish with a flat floor: its rim catches the light on one side
					h[posmod(cy + dy, size) * size + posmod(cx + dx, size)] -= 0.5 * (1.0 - smoothstep(0.45, 1.0, dd))
	return h

func to_texture(h: PackedFloat32Array, size: int, slope: float, path: String) -> ImageTexture:
	var bytes := PackedByteArray()
	bytes.resize(size * size * 4)
	for y in size:
		var yc := y * size
		var yu := posmod(y - 1, size) * size
		var yd := posmod(y + 1, size) * size
		for x in size:
			var dx := (h[yc + posmod(x + 1, size)] - h[yc + posmod(x - 1, size)]) * slope
			var dy := (h[yd + x] - h[yu + x]) * slope
			var inv := 1.0 / sqrt(dx * dx + dy * dy + 1.0)
			var o := (yc + x) * 4
			bytes[o] = int(clampf((-dx * inv * 0.5 + 0.5) * 255.0, 0.0, 255.0))
			bytes[o + 1] = int(clampf((-dy * inv * 0.5 + 0.5) * 255.0, 0.0, 255.0))
			bytes[o + 2] = int(clampf((inv * 0.5 + 0.5) * 255.0, 0.0, 255.0))
			bytes[o + 3] = int(clampf(h[yc + x] * 255.0, 0.0, 255.0))
	var img := Image.create_from_data(size, size, false, Image.FORMAT_RGBA8, bytes)
	img.generate_mipmaps()
	var tex := ImageTexture.create_from_image(img)
	ResourceSaver.save(tex, path, ResourceSaver.FLAG_COMPRESS)
	tex.take_over_path(path)
	return tex


# ---- the sand, the ledge's face, the curb ----
func build_ground(root: Node3D, sand_mat: Material, stone_mat: Material) -> PackedVector3Array:
	var sand := MB.new()
	var pts := []
	var cols := []
	var rings := 52
	var fsegs := 200
	for i in rings + 1:
		var r := (RF + 0.5) * float(i) / float(rings)
		var row := PackedVector3Array()
		var crow := PackedColorArray()
		for j in fsegs:
			var a := TAU * float(j) / float(fsegs)
			var x := cos(a) * r
			var z := sin(a) * r
			row.append(Vector3(x, floor_y(x, z), z))
			crow.append(Color(1.0 - 0.5 * smoothstep(RF - 2.4, RF + 0.2, r), 0.0, 0.0, 1.0))
		pts.append(row)
		cols.append(crow)
	sand.grid(pts, cols, true, false)
	pts = []
	cols = []
	var trings := 12
	for i in trings + 1:
		var f := float(i) / float(trings)
		var row := PackedVector3Array()
		var crow := PackedColorArray()
		for j in SEG_STEP:
			var a := TAU * float(j) / float(SEG_STEP)
			var r := lerpf(step_top_r(a) - 0.14, RW + 3.0, f)
			var x := cos(a) * r
			var z := sin(a) * r
			row.append(Vector3(x, top_y(x, z), z))
			crow.append(Color(1.0 - 0.5 * smoothstep(RW - 3.4, RW - 0.8, r), 0.0, 1.0, 1.0))
		pts.append(row)
		cols.append(crow)
	sand.grid(pts, cols, true, false)
	var sand_mesh := sand.mesh(DIR + "cave_sand.res")
	mi(root, "Sand", sand_mesh, sand_mat, false)

	# the ledge's face: rounded posts side by side under a rounded lip
	var face := MB.new()
	pts = []
	cols = []
	var outs := PackedFloat32Array([0.0, 0.0, 0.0, 0.17, 0.22, 0.14])
	var opens := PackedFloat32Array([0.4, 0.62, 0.85, 0.95, 1.0, 1.0])
	for i in 6:
		var row := PackedVector3Array()
		var crow := PackedColorArray()
		for j in SEG_STEP:
			var a := TAU * float(j) / float(SEG_STEP)
			var fr := step_top_r(a)
			var top := top_y(cos(a) * (fr - 0.14), sin(a) * (fr - 0.14))
			var y := -0.5
			if i == 1:
				y = top * 0.45
			elif i == 2:
				y = top - 0.42
			elif i == 3:
				y = top - 0.30
			elif i == 4:
				y = top - 0.12
			elif i == 5:
				y = top
			var r := fr - outs[i]
			row.append(Vector3(cos(a) * r, y, sin(a) * r))
			crow.append(Color(opens[i] * (0.4 + 0.6 * pow(absf(sin(a * LOBES)), 0.5)), high(y), 0.0, 0.25 if i < 3 else 0.9))
		pts.append(row)
		cols.append(crow)
	face.grid(pts, cols, true, false)
	var face_mesh := face.mesh(DIR + "cave_step.res")
	mi(root, "Step", face_mesh, stone_mat, false)

	# the curb: upright rounded slabs of uneven widths, a thin gap between each
	var curb := MB.new()
	var radius := RF + 0.62
	var round_to := 0.0
	while round_to < TAU - 0.006:
		var w := rng.randf_range(0.55, 1.45)
		var h := rng.randf_range(0.72, 1.0)
		var gap := rng.randf_range(0.07, 0.16)
		var room := (TAU - round_to) * radius
		if room < w + gap + 0.5:
			w = room - gap
		var am := round_to + 0.5 * w / radius
		var cx := cos(am) * radius
		var cz := sin(am) * radius
		var c := Vector3(cx, top_y(cx, cz) + h * 0.5 - 0.12, cz)
		var tone := rng.randf_range(0.2, 0.8)
		curb.blob(c, Vector3(cos(am), 0.0, sin(am)) * 0.24, Vector3.UP * (h * 0.5), Vector3(-sin(am), 0.0, cos(am)) * (w * 0.5), 5.0, 14, 8, Color(0.5, high(c.y), 0.0, tone), Color(1.0, high(c.y), 0.0, tone))
		round_to += (w + gap) / radius
	mi(root, "Curb", curb.mesh(DIR + "cave_curb.res"), stone_mat)

	# ---- what he walks on, besides the floor's slab (a box, added with the body in _initialize): NOT the sand as drawn (see floor_y)
	# but two plain skins of large flat pieces -- the ledge's face as a wall at its posts' fronts, and the ledge's top as one flat ring ----
	var walk := MB.new()
	var wseg := 96
	var wcols := PackedColorArray()
	wcols.resize(wseg)
	wcols.fill(Color.WHITE)
	var wrows := []
	for spec in [Vector2(FACE_R, -0.5), Vector2(FACE_R, STEP_H), Vector2(RW + 1.0, STEP_H)]:
		var sv: Vector2 = spec
		var row := PackedVector3Array()
		for j in wseg:
			var a := TAU * float(j) / float(wseg)
			row.append(Vector3(cos(a) * sv.x, sv.y, sin(a) * sv.x))
		wrows.append(row)
	walk.grid(wrows, [wcols, wcols, wcols], true, false)
	return walk.st.commit().get_faces()


# ---- the wall behind everything and the roof, one skin; it falls back and glows behind each opening ----
func build_shell(root: Node3D, mat: Material) -> void:
	var mb := MB.new()
	var seg := 240
	var wall_rows := 26
	var dome_rows := 32
	var y0 := STEP_H - 0.8
	var phi_max := acos(SKY_R / RW)
	var pts := []
	var cols := []
	for i in wall_rows + dome_rows + 1:
		var row := PackedVector3Array()
		var crow := PackedColorArray()
		for j in seg:
			var a := TAU * float(j) / float(seg)
			var p := Vector3.ZERO
			var lit := 0.0
			if i <= wall_rows:
				var y := lerpf(y0, HW, float(i) / float(wall_rows))
				var hole := win_mask(a, y)
				lit = hole * (0.6 + 0.4 * win_core(a, y))
				var r := RW + 1.7 + WIN_DEPTH * hole + 0.4 * n1.get_noise_3d(cos(a) * 30.0, y * 0.4, sin(a) * 30.0)
				p = Vector3(cos(a) * r, y, sin(a) * r)
			else:
				var phi := phi_max * float(i - wall_rows) / float(dome_rows)
				p = Vector3(cos(a) * RW * cos(phi), HW + HD * sin(phi), sin(a) * RW * cos(phi))
			row.append(p)
			crow.append(Color(0.45, high(p.y), lit, 0.0))
		pts.append(row)
		cols.append(crow)
	var hole_xz := []
	for h in HOLES:
		var ha := deg_to_rad(h[0])
		var hd: float = h[1]
		var hr: float = h[2]
		hole_xz.append(Vector3(cos(ha) * hd, hr + 1.0, sin(ha) * hd))      # x, the radius cut away, z
	var skip := func(i: int, j: int) -> bool:
		if i < wall_rows:
			return false
		var pa: Vector3 = pts[i][j]
		var pb: Vector3 = pts[i + 1][(j + 1) % seg]
		for h in hole_xz:
			var hv: Vector3 = h
			if Vector2((pa.x + pb.x) * 0.5 - hv.x, (pa.z + pb.z) * 0.5 - hv.z).length() < hv.y:
				return true
		return false
	mb.grid(pts, cols, true, false, skip)
	mi(root, "Shell", mb.mesh(DIR + "cave_shell.res"), mat, false)


# ---- each hole in the roof: a lip of rock under it and a chimney up to the sky, lit from above ----
func build_chimneys(root: Node3D, mat: Material) -> void:
	var mb := MB.new()
	var all := [[0.0, 0.0, SKY_R]] + HOLES
	for h in all:
		var a := deg_to_rad(h[0])
		var d: float = h[1]
		var hr: float = h[2]
		var cx := cos(a) * d
		var cz := sin(a) * d
		var ytop := dome_y(d) + 7.0
		# [radius, height against the roof's skin, how much sky light]
		var prof := [Vector3(hr + 2.6, -0.05, 0.0), Vector3(hr + 1.5, -0.6, 0.0), Vector3(hr + 0.5, -0.9, 0.0), Vector3(hr + 0.05, -0.55, 0.05), Vector3(hr * 0.97, 0.7, 0.2)]
		var pts := []
		var cols := []
		var sides := 40
		for pr in prof:
			var pv: Vector3 = pr
			var row := PackedVector3Array()
			var crow := PackedColorArray()
			for j in sides:
				var b := TAU * float(j) / float(sides)
				var x := cx + cos(b) * pv.x
				var z := cz + sin(b) * pv.x
				var y := dome_y(minf(sqrt(x * x + z * z), RW - 0.2)) + pv.y
				row.append(Vector3(x, y, z))
				crow.append(Color(0.85, high(y), pv.z, 0.0))
			pts.append(row)
			cols.append(crow)
		for up in [Vector3(0.93, ytop - 3.0, 0.6), Vector3(0.9, ytop, 1.0)]:
			var uv: Vector3 = up
			var row := PackedVector3Array()
			var crow := PackedColorArray()
			for j in sides:
				var b := TAU * float(j) / float(sides)
				row.append(Vector3(cx + cos(b) * hr * uv.x, uv.y, cz + sin(b) * hr * uv.x))
				crow.append(Color(0.9, 0.0, uv.z, 0.0))
			pts.append(row)
			cols.append(crow)
		mb.grid(pts, cols, true, false)
	mi(root, "Chimneys", mb.mesh(DIR + "cave_chimneys.res"), mat, false)


# ---- the walls: tall folds side by side, in two layers; they part round each opening ----
func drape(mb: MB, a: float, radius: float, w: float, d: float, y0: float, y1: float, tip0: bool, tip1: bool, tone: float, shade: float) -> void:
	if y1 - y0 < 0.6:
		return
	var radial := Vector3(-cos(a), 0.0, -sin(a))
	var tang := Vector3(-sin(a), 0.0, cos(a))
	var c0 := Vector3(cos(a) * radius, 0.0, sin(a) * radius)
	var ph1 := rng.randf() * TAU
	var ph2 := rng.randf() * TAU
	var rings := []        # each: (height, how wide a share of the fold)
	if tip0:
		for th in [88.0, 66.0, 44.0, 22.0]:
			rings.append(Vector2(y0 - 0.9 * d * sin(deg_to_rad(th)), maxf(cos(deg_to_rad(th)), 0.04)))
	var n := maxi(2, int(ceil((y1 - y0) / 1.4)))
	for i in n + 1:
		rings.append(Vector2(lerpf(y0, y1, float(i) / float(n)), 1.0))
	if tip1:
		for th in [22.0, 44.0, 66.0, 88.0]:
			rings.append(Vector2(y1 + 0.9 * d * sin(deg_to_rad(th)), maxf(cos(deg_to_rad(th)), 0.04)))
	var pts := []
	var cols := []
	var m := 8
	for ring in rings:
		var rg: Vector2 = ring
		var y := rg.x
		var wf := 0.86 + 0.20 * sin(y * 0.47 + ph2) + 0.09 * sin(y * 1.13 + ph1)
		var c := c0 + Vector3(0.0, y, 0.0) + tang * (0.30 * sin(y * 0.33 + ph1))
		var foot := 1.0
		if not tip0:
			foot = 0.72 + 0.28 * smoothstep(0.0, 2.6, y - STEP_H)
		var row := PackedVector3Array()
		var crow := PackedColorArray()
		for j in m + 1:
			var ang := deg_to_rad(lerpf(-105.0, 105.0, float(j) / float(m)))
			row.append(c + radial * (d * wf * rg.y * cos(ang)) + tang * (0.5 * w * wf * rg.y * sin(ang)))
			crow.append(Color((0.2 + 0.8 * pow(maxf(cos(ang), 0.0), 0.55)) * shade * foot, high(y), 0.0, tone))
		pts.append(row)
		cols.append(crow)
	mb.grid(pts, cols, false, false)

func build_drapes(root: Node3D, mat: Material) -> void:
	var mb := MB.new()
	for layer in 2:
		var back := layer == 0
		var radius := RW + 0.55 if back else RW - 0.45
		var shade := 0.55 if back else 1.0
		var a := rng.randf() * 0.03
		var prev_w := 2.0
		while true:
			var w := rng.randf_range(1.5, 2.8)
			a += 0.5 * (prev_w + w) * 0.80 / radius
			prev_w = w
			if a >= TAU:
				break
			var d := rng.randf_range(0.75, 1.05)
			var tone := rng.randf()
			var ground := top_y(cos(a) * radius, sin(a) * radius) - 0.5
			var top := dome_y(radius - 0.8) + 1.2
			var op := window_open(a)
			if op.x > 0.0:
				var lift := 1.6 if back else 0.0
				drape(mb, a, radius, w, d, op.y + rng.randf_range(0.0, 1.0) + lift, top, true, false, tone, shade)
				drape(mb, a, radius, w, d, ground, op.x - rng.randf_range(0.2, 1.2) - lift * 0.6, false, true, tone, shade)
			elif not back and rng.randf() < 0.14:
				drape(mb, a, radius, w, d, rng.randf_range(3.5, 7.5), top, true, false, tone, shade)
			else:
				drape(mb, a, radius, w, d, ground, top, false, false, tone, shade)
	mi(root, "Drapes", mb.mesh(DIR + "cave_drapes.res"), mat, false)


# ---- the roof's stalactites ----
func build_stalactites(root: Node3D, mat: Material) -> void:
	var mb := MB.new()
	var made := 0
	var tries := 0
	while made < 120 and tries < 3000:
		tries += 1
		var a := rng.randf() * TAU
		var r := sqrt(rng.randf()) * (RW - 3.5)
		if r < SKY_R + 3.2:
			continue
		var x := cos(a) * r
		var z := sin(a) * r
		var blocked := false
		for h in HOLES:
			var ha := deg_to_rad(h[0])
			var hd: float = h[1]
			var hr: float = h[2]
			if Vector2(x - cos(ha) * hd, z - sin(ha) * hd).length() < hr + 2.9:
				blocked = true
		if blocked:
			continue
		var length := rng.randf_range(1.0, 2.6) + 2.4 * smoothstep(18.0, 33.0, r) * rng.randf()
		var rb := 0.28 + length * 0.11
		var top := Vector3(x, dome_y(r) + 0.5, z)
		var bend := Vector3(rng.randf_range(-0.2, 0.2), 0.0, rng.randf_range(-0.2, 0.2))
		var path := PackedVector3Array()
		var rad := PackedFloat32Array()
		var rc := PackedColorArray()
		var n := 6
		for i in n:
			var t := float(i) / float(n - 1)
			var p := top + Vector3(0.0, -(length + 0.5) * t, 0.0) + bend * (t * t)
			path.append(p)
			rad.append(maxf(rb * pow(1.0 - t, 0.75), 0.02))
			rc.append(Color(0.7 + 0.3 * t, high(p.y), 0.0, 0.3))
		mb.tube(path, rad, 7, Color.WHITE, Color.WHITE, Vector3.RIGHT, rc)
		made += 1
	mi(root, "Stalactites", mb.mesh(DIR + "cave_stalactites.res"), mat, false)


# ---- the trunks: smooth, a little lobed, roots spreading at the foot, widening into the roof ----
func build_trunks(root: Node3D, mat: Material) -> void:
	var mb := MB.new()
	var ys := PackedFloat32Array()
	var y := STEP_H - 1.0
	while y < 34.2:
		ys.append(y)
		y += 0.35 if y < 3.0 else (0.7 if y < 6.0 else 1.5)
	for k in TRUNKS:
		var p: Array = trunk_ph[k]
		var ph_lobes: float = p[0]
		var twist: float = p[4]
		var tone: float = p[5]
		var pts := []
		var cols := []
		var sides := 40
		for yy in ys:
			var row := PackedVector3Array()
			var crow := PackedColorArray()
			var c := trunk_center(k, yy)
			for j in sides:
				var th := TAU * float(j) / float(sides)
				var r := trunk_r(k, th, yy)
				row.append(c + Vector3(cos(th) * r, 0.0, sin(th) * r))
				var lobe := 0.5 + 0.5 * sin(3.0 * th + ph_lobes + yy * twist)
				crow.append(Color((0.5 + 0.5 * smoothstep(0.0, 3.2, yy - STEP_H)) * (0.82 + 0.18 * lobe), high(yy), 0.0, tone))
			pts.append(row)
			cols.append(crow)
		mb.grid(pts, cols, true, true)
	mi(root, "Trunks", mb.mesh(DIR + "cave_trunks.res"), mat, false)


# ---- the vines: two wound round each trunk, thin ones with round buds down the walls, the bulbs' stalks ----
func build_vines(root: Node3D, mat: Material) -> Array:
	var mb := MB.new()
	for k in TRUNKS:
		var first := rng.randf() * TAU
		for s in 2:
			var sgn := 1.0 if s == 0 else -1.0
			var phase := first + PI * float(s) + rng.randf_range(-0.4, 0.4)
			var turns := rng.randf_range(2.1, 2.9)
			var reach := rng.randf_range(15.0, 21.0)
			var path := PackedVector3Array()
			var rad := PackedFloat32Array()
			var rc := PackedColorArray()
			var m := 130
			for i in m:
				var t := float(i) / float(m - 1)
				var y := STEP_H + 0.3 + t * reach
				var rr := lerpf(0.52, 0.2, t)
				path.append(trunk_point(k, phase + sgn * t * turns * TAU, y, rr * 0.5))
				rad.append(rr)
				rc.append(Color(0.9, high(y), 0.0, 0.5))
			mb.tube(path, rad, 8, Color.WHITE, Color.WHITE, Vector3.UP, rc)
			for i in range(3, m - 2, 3):
				var t := float(i) / float(m - 1)
				var th := phase + sgn * t * turns * TAU
				var lean := 0.4 if (i / 3) % 2 == 0 else -0.4
				var out := (Vector3(cos(th), 0.3, sin(th)) + Vector3(-sin(th), 0.0, cos(th)) * lean).normalized()
				thorn(mb, path[i] + out * (rad[i] * 0.5), out, lerpf(0.85, 0.45, t), lerpf(0.2, 0.12, t))
	# down the walls, with round buds
	var made := 0
	var tries := 0
	while made < 16 and tries < 600:
		tries += 1
		var a := rng.randf() * TAU
		if in_window(a, 2.0) or near_trunk(a, 6.5) or near_head(a, 2.0):
			continue
		var ytop := rng.randf_range(14.0, 21.0)
		var ybot := rng.randf_range(3.2, 6.5)
		var ph := rng.randf() * TAU
		var path := PackedVector3Array()
		var rad := PackedFloat32Array()
		var rc := PackedColorArray()
		var m := 46
		for i in m:
			var t := float(i) / float(m - 1)
			var y := lerpf(ytop, ybot, t)
			var aa := a + 0.028 * sin(y * 0.55 + ph) + 0.011 * sin(y * 1.7 + ph * 2.0)
			var r := RW - 1.75 - 0.2 * sin(t * PI)
			path.append(Vector3(cos(aa) * r, y, sin(aa) * r))
			rad.append(lerpf(0.2, 0.11, t))
			rc.append(Color(0.85, high(y), 0.0, 0.45))
		mb.tube(path, rad, 6, Color.WHITE, Color.WHITE, Vector3.RIGHT, rc)
		for i in range(2, m - 1, 3):
			var side := 1.0 if (i / 3) % 2 == 0 else -1.0
			var c := path[i] + Vector3(-sin(a), 0.0, cos(a)) * (0.26 * side) + Vector3(-cos(a), 0.0, -sin(a)) * 0.05
			mb.blob(c, Vector3.RIGHT * 0.19, Vector3.UP * 0.19, Vector3.BACK * 0.19, 2.0, 8, 6, Color(0.8, high(c.y), 0.0, 0.9), Color(1.0, high(c.y), 0.0, 0.9))
		made += 1
	# the bulbs' stalks: out of the wall, over, and down to a cup
	var spots := []
	for b in BULBS:
		var a := deg_to_rad(b[0])
		var y: float = b[1]
		var out := Vector3(cos(a), 0.0, sin(a))
		var wall := out * (RW - 1.3) + Vector3(0.0, y + 1.5, 0.0)
		var over := out * (RW - 2.9) + Vector3(0.0, y + 1.9, 0.0)
		var bulb := out * (RW - 2.9) + Vector3(0.0, y, 0.0)
		var path := PackedVector3Array()
		var rad := PackedFloat32Array()
		for i in 12:
			var t := float(i) / 11.0
			path.append(wall * ((1.0 - t) * (1.0 - t)) + over * (2.0 * t * (1.0 - t)) + (bulb + Vector3(0.0, 0.45, 0.0)) * (t * t))
			rad.append(0.14)
		mb.tube(path, rad, 6, Color(0.9, high(y), 0.0, 0.5), Color(0.9, high(y), 0.0, 0.5), Vector3.RIGHT)
		mb.blob(bulb + Vector3(0.0, 0.34, 0.0), Vector3.RIGHT * 0.44, Vector3.UP * 0.3, Vector3.BACK * 0.44, 2.0, 10, 6, Color(0.8, high(y), 0.0, 0.8), Color(1.0, high(y), 0.0, 0.8))
		spots.append(bulb)
	mi(root, "Vines", mb.mesh(DIR + "cave_vines.res"), mat, false)
	return spots


# ---- on the ledge: striped spikes, crystal clusters, boulders ----
func build_spikes(root: Node3D, mat: Material) -> void:
	var mb := MB.new()
	var made := 0
	var tries := 0
	while made < 44 and tries < 1500:
		tries += 1
		var a := rng.randf() * TAU
		if near_trunk(a, 7.5) or near_head(a, 1.0):
			continue
		var r := rng.randf_range(RF + 1.7, RW - 1.6)
		var h := rng.randf_range(1.3, 4.2)
		var rb := 0.32 + h * 0.17
		var base := Vector3(cos(a) * r, top_y(cos(a) * r, sin(a) * r) - 0.3, sin(a) * r)
		var lean := Vector3(rng.randf_range(-0.12, 0.12), 1.0, rng.randf_range(-0.12, 0.12)).normalized()
		var path := PackedVector3Array()
		var rad := PackedFloat32Array()
		var rc := PackedColorArray()
		var n := 10
		for i in n:
			var t := float(i) / float(n - 1)
			path.append(base + lean * (h * t))
			rad.append(maxf(rb * pow(1.0 - t, 0.85) * (1.0 + 0.10 * sin(t * h * 6.0)), 0.015))
			rc.append(Color(0.55 + 0.45 * smoothstep(0.0, 0.35, t), high(base.y + h * t), 0.0, 0.2 + 0.7 * float(i % 2)))
		mb.tube(path, rad, 10, Color.WHITE, Color.WHITE, Vector3.RIGHT, rc)
		# what is solid of it: a plain cone (its foot, a ring nearly half way up, its tip)
		var sn := (Vector3.RIGHT - lean * lean.dot(Vector3.RIGHT)).normalized()
		var sb := lean.cross(sn)
		var hp := PackedVector3Array()
		for ring in [Vector2(0.0, 1.05), Vector2(0.45, 0.66)]:
			var rv: Vector2 = ring
			for j in 8:
				var ang := TAU * float(j) / 8.0
				hp.append(base + lean * (h * rv.x) + (sn * cos(ang) + sb * sin(ang)) * (rb * rv.y))
		hp.append(base + lean * (h * 0.97))
		hulls.append(["Spike%02d" % made, hp])
		made += 1
	mi(root, "Spikes", mb.mesh(DIR + "cave_spikes.res"), mat)

func build_crystals(root: Node3D, mat: Material) -> Array:
	var mb := MB.new(true)
	var spots := []
	for deg in CRYSTALS:
		var a: float = deg_to_rad(deg)
		var r := rng.randf_range(RF + 2.4, RW - 2.8)
		var base := Vector3(cos(a) * r, top_y(cos(a) * r, sin(a) * r), sin(a) * r)
		spots.append(base + Vector3(0.0, 1.3, 0.0))
		var count := rng.randi_range(4, 6)
		for i in count:
			var spread := 0.12 if i == 0 else 0.55
			var dir := Vector3(rng.randf_range(-spread, spread), 1.0, rng.randf_range(-spread, spread)).normalized()
			var rr := rng.randf_range(0.5, 0.65) if i == 0 else rng.randf_range(0.22, 0.48)
			var hh := rng.randf_range(2.6, 3.6) if i == 0 else rng.randf_range(1.0, 2.4)
			var b := base + Vector3(rng.randf_range(-0.6, 0.6), -0.3, rng.randf_range(-0.6, 0.6))
			if i == 0:
				b = base + Vector3(0.0, -0.3, 0.0)
			var nrm := dir.cross(Vector3.RIGHT).normalized()
			var bin := dir.cross(nrm)
			var turn := rng.randf() * TAU
			var pts := []
			var cols := []
			var hp := PackedVector3Array()        # what is solid of it: the crystal itself (two rings of six and its tip)
			for rw in [Vector2(0.0, 1.0), Vector2(0.78, 1.0), Vector2(1.0, 0.0)]:
				var rv: Vector2 = rw
				var row := PackedVector3Array()
				var crow := PackedColorArray()
				for j in 6:
					var ang := turn + TAU * float(j) / 6.0
					row.append(b + dir * (hh * rv.x) + (nrm * cos(ang) + bin * sin(ang)) * (rr * rv.y))
					crow.append(Color(1.0, rv.x, 0.0, 1.0))
					if rv.y > 0.0:
						hp.append(row[j])
				pts.append(row)
				cols.append(crow)
			hp.append(b + dir * hh)
			hulls.append(["Crystal%02d_%d" % [spots.size() - 1, i], hp])
			mb.grid(pts, cols, true, false)
	mi(root, "Crystals", mb.mesh(DIR + "cave_crystals.res"), mat)
	return spots

func build_boulders(root: Node3D, mat: Material) -> void:
	var mb := MB.new()
	var made := 0
	var tries := 0
	while made < 30 and tries < 900:
		tries += 1
		var a := rng.randf() * TAU
		if near_head(a, 1.0):
			continue
		var r := RW - rng.randf_range(1.5, 3.0)
		var s := rng.randf_range(0.45, 1.25)
		var c := Vector3(cos(a) * r, top_y(cos(a) * r, sin(a) * r) + s * 0.3, sin(a) * r)
		var turn := rng.randf() * TAU
		var tone := rng.randf_range(0.1, 0.6)
		var bx := Vector3(cos(turn), 0.0, sin(turn)) * s
		var by := Vector3.UP * (s * 0.7)
		var bz := Vector3(-sin(turn), 0.0, cos(turn)) * (s * rng.randf_range(0.7, 1.0))
		mb.blob(c, bx, by, bz, 2.6, 14, 9, Color(0.45, high(c.y), 0.0, tone), Color(1.0, high(c.y), 0.0, tone), n2, 0.22)
		# what is solid of it: the same rounded block, its lumps and all, on fewer points (the hull round them)
		var hp := PackedVector3Array()
		# (rounder than the drawn block, n 2.2 against its 2.6, and on 12 points round: a plain flat face a quarter of the way round
		# caught him as a wall does, wallPush, on a slanting rub; a rounder hull turns him aside)
		var e := 2.0 / 2.2
		for i in 8:
			var v := -PI * 0.5 + PI * float(i) / 7.0
			var cv := pow(maxf(cos(v), 0.0), e)
			var sv := MB.sp(sin(v), e)
			for j in (1 if (i == 0 or i == 7) else 12):
				var u := TAU * float(j) / 12.0
				var p := bx * (cv * MB.sp(cos(u), e)) + by * sv + bz * (cv * MB.sp(sin(u), e))
				p *= 1.0 + 0.22 * n2.get_noise_3dv((c + p) * 1.7)
				hp.append(c + p)
		hulls.append(["Boulder%02d" % made, hp])
		made += 1
	mi(root, "Boulders", mb.mesh(DIR + "cave_boulders.res"), mat)


# ---- the stone Piranha heads: banded like a melon, two jaws, lips, teeth, on a thick stalk out of the wall's foot ----
func build_heads(root: Node3D, head_mat: Material, teeth_mat: Material) -> void:
	var heads := MB.new()
	var teeth := MB.new()
	for h in HEADS:
		var a := deg_to_rad(h[0])
		var hr: float = h[1]
		var d := RW - 0.7 - hr * 0.95
		var c := Vector3(cos(a) * d, top_y(cos(a) * d, sin(a) * d) + hr * 0.80, sin(a) * d)
		var f := Vector3(-cos(a), 0.30, -sin(a)).normalized()
		var right := Vector3.UP.cross(f).normalized()
		var up := f.cross(right).normalized()
		var pu := up.rotated(right, -deg_to_rad(26.0))
		var pl := (-up).rotated(right, deg_to_rad(14.0))
		var g := high(c.y)
		# 386: the UPPER JAW is built apart, about the head's own middle -- its shell, its flat, its lip, its teeth -- and hung there
		# on a node of its own ("HeadJaw<n>", in the group sms_cave_head_jaw), so that the fight can work it: SmsPeteyStoneHead turns
		# that node about the head's axis from cheek to cheek (its meta jaw_axis; a turn the negative way opens the mouth, 40 degrees
		# the positive way shuts it on the lower jaw). The lower jaw and the stalk stay in the one mesh of all three heads.
		var jaw_mb := MB.new()
		var jaw_teeth := MB.new()
		jaw_mb.hemi(Vector3.ZERO, hr, pu, f, Color(0.55, g, 0.0, 0.2), Color(1.0, g, 0.0, 0.5), 0.045, 5.0)
		heads.hemi(c, hr * 0.97, pl, f, Color(0.5, g, 0.0, 0.2), Color(0.75, g, 0.0, 0.3), 0.045, 5.0)
		jaw_mb.cap(Vector3.ZERO, hr * 0.99, pu, f, Color(0.0, g, 0.0, 0.0))
		heads.cap(c, hr * 0.96, pl, f, Color(0.0, g, 0.0, 0.0))
		var w := Vector3(cos(a) * (RW + 0.5), STEP_H, sin(a) * (RW + 0.5))
		var p1 := w + Vector3(0.0, hr * 1.0, 0.0)
		var p2 := c - f * (hr * 0.8) - up * (hr * 0.35)
		var path := PackedVector3Array()
		var rad := PackedFloat32Array()
		var rc := PackedColorArray()
		for i in 16:
			var t := float(i) / 15.0
			path.append(w * ((1.0 - t) * (1.0 - t)) + p1 * (2.0 * t * (1.0 - t)) + p2 * (t * t))
			rad.append(hr * lerpf(0.44, 0.34, t) * (1.0 + 0.05 * float(i % 2)))
			rc.append(Color(0.55 + 0.25 * float(i % 2), g, 0.0, 0.15 + 0.3 * float(i % 2)))
		heads.tube(path, rad, 14, Color.WHITE, Color.WHITE, Vector3.UP, rc)
		# what is solid of it: one plain ball round both jaws (the mouth is not a way in), and the stalk in three pieces.
		# 354: over the ledge the ball is solid straight down from its middle, as a drum as wide as it is, and it is on 20 points
		# round (it was the whole ball on 10). The ball's middle is 0.8 of its radius over the ledge, so below it its faces leaned out
		# over him (Head2: its side 1.85 m out at his feet, 2.54 m at his chest): his head met a face that looked down, he was pressed
		# against the ledge and stuck fast without pushing (inplay347's rub past Head2, once in a few runs). There is no room to stand
		# under there in any case: the ball is lower than he is tall to within 0.1 m of its widest. Where the drum's foot would stand
		# out past the curb, over the fight's floor (the big head's front), the ball's own underside is kept: he walks under it there,
		# 3 m over the sand. And on 10 points a face was 36 degrees wide, up to 18 off the round; on 20 it is at most 9 off, so a
		# rub along it (71 degrees from head-on at 0.18 m deep) stays clear of the 60 at which he sidles along a wall.
		var hull_r := hr * 1.04
		var hp := PackedVector3Array([c + Vector3.UP * hull_r, c - Vector3.UP * hull_r])
		for j in 20:
			var lo := TAU * float(j) / 20.0
			var way := Vector3(cos(lo), 0.0, sin(lo))
			for lat in [0.0, 20.0, 45.0, 70.0]:
				var la := deg_to_rad(lat)
				hp.append(c + (way * cos(la) + Vector3.UP * sin(la)) * hull_r)
			var foot := Vector3(c.x, 0.0, c.z) + way * hull_r
			if Vector2(foot.x, foot.z).length() >= RF + 0.38:      # (the curb's inner face: the ledge, or its curb, is under the drum here)
				hp.append(Vector3(foot.x, top_y(foot.x, foot.z) - 0.5, foot.z))
			else:
				for lat in [-20.0, -60.0]:
					var la := deg_to_rad(lat)
					hp.append(c + (way * cos(la) + Vector3.UP * sin(la)) * hull_r)
		var head_no := 0
		for done in hulls:
			if str(done[0]).begins_with("Head") and not str(done[0]).begins_with("HeadStalk"):
				head_no += 1
		hulls.append(["Head%d" % head_no, hp])
		for seg in 3:
			var sp_pts := PackedVector3Array()
			for end in 2:
				var k := seg * 5 + end * 5
				var along := (path[mini(k + 1, 15)] - path[maxi(k - 1, 0)]).normalized()
				var sn := (Vector3.UP - along * along.dot(Vector3.UP))
				sn = sn.normalized() if sn.length() > 0.05 else Vector3.RIGHT
				var sb := along.cross(sn)
				for j in 8:
					var ang := TAU * float(j) / 8.0
					sp_pts.append(path[k] + (sn * cos(ang) + sb * sin(ang)) * rad[k])
			hulls.append(["HeadStalk%d_%d" % [head_no, seg], sp_pts])
		for jaw in 2:
			var pole := pu if jaw == 0 else pl
			var rr := hr if jaw == 0 else hr * 0.97
			var nrm := (f - pole * f.dot(pole)).normalized()
			var bin := pole.cross(nrm)
			var jc := Vector3.ZERO if jaw == 0 else c              # (386: the upper jaw about the head's own middle)
			var lip_mb: MB = jaw_mb if jaw == 0 else heads
			var tooth_mb: MB = jaw_teeth if jaw == 0 else teeth
			var lip := PackedVector3Array()
			var lip_r := PackedFloat32Array()
			for q in 27:
				var la := deg_to_rad(-117.0 + 9.0 * float(q))
				lip.append(jc + (nrm * cos(la) + bin * sin(la)) * rr + pole * (rr * 0.03))
				lip_r.append(rr * 0.12 * (0.4 + 0.6 * cos(la * 0.7)))
			lip_mb.tube(lip, lip_r, 8, Color(0.9, g, 0.0, 1.0), Color(0.9, g, 0.0, 1.0), pole)
			for q in 7:
				var ta := deg_to_rad(-54.0 + 18.0 * float(q) + (9.0 if jaw == 1 else 0.0))
				var on := nrm * cos(ta) + bin * sin(ta)
				var b := jc + on * (rr * 0.90)
				var dir := (-pole + on * 0.2).normalized()
				tooth_mb.tube(PackedVector3Array([b - dir * 0.15, b + dir * (rr * 0.36)]), PackedFloat32Array([rr * 0.12, 0.02]), 8, Color(1.0, g, 0.0, 0.5), Color(1.0, g, 0.0, 1.0))
		var jn := Node3D.new()
		jn.name = "HeadJaw%d" % head_no
		jn.position = c * SCALE
		jn.set_meta("jaw_axis", right)
		jn.set_meta("jaw_front", f)
		jn.set_meta("jaw_radius", hr * SCALE)
		jn.add_to_group("sms_cave_head_jaw", true)
		root.add_child(jn)
		mi(jn, "Jaw", jaw_mb.mesh(DIR + "cave_head_jaw%d.res" % head_no), head_mat)
		mi(jn, "JawTeeth", jaw_teeth.mesh(DIR + "cave_head_jaw_teeth%d.res" % head_no), teeth_mat)
	mi(root, "PiranhaRocks", heads.mesh(DIR + "cave_heads.res"), head_mat)
	mi(root, "Teeth", teeth.mesh(DIR + "cave_teeth.res"), teeth_mat)


# ---- a beam of light: a cone from a hole in the roof to its pool on the sand ----
func beam(mb: MB, top: Vector3, bot: Vector3, r0: float, r1: float, power: float) -> void:
	var axis := (bot - top).normalized()
	var nrm := (Vector3.RIGHT - axis * axis.dot(Vector3.RIGHT)).normalized()
	var bin := axis.cross(nrm)
	var sides := 40
	var pts := []
	var cols := []
	for i in 2:
		var c := top if i == 0 else bot
		var r := r0 if i == 0 else r1
		var row := PackedVector3Array()
		var crow := PackedColorArray()
		for j in sides + 1:
			var b := TAU * float(j) / float(sides)
			row.append(c + (nrm * cos(b) + bin * sin(b)) * r)
			crow.append(Color(power, float(i), float(j) / float(sides), 1.0))
		pts.append(row)
		cols.append(crow)
	mb.grid(pts, cols, false, false)

func motes(parent: Node3D, node_name: String, top: Vector3, bot: Vector3, radius: float, mat: Material) -> void:
	var span := (top - bot).length()
	var up := (top - bot) / span
	var x := (Vector3.RIGHT - up * up.dot(Vector3.RIGHT)).normalized()
	var p := GPUParticles3D.new()
	p.name = node_name
	# (the dust's place and the room it drifts in grow with the cave; a speck's own size does not)
	span *= SCALE
	radius *= SCALE
	p.transform = Transform3D(Basis(x, up, x.cross(up)), (top + bot) * 0.5 * SCALE)
	p.amount = 90
	p.lifetime = 16.0
	p.preprocess = 16.0
	p.randomness = 1.0
	p.local_coords = true
	p.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	p.visibility_aabb = AABB(Vector3(-radius - 1.0, -span * 0.5 - 1.0, -radius - 1.0), Vector3(2.0 * radius + 2.0, span + 2.0, 2.0 * radius + 2.0))
	var pm := ParticleProcessMaterial.new()
	pm.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_BOX
	pm.emission_box_extents = Vector3(radius * 0.62, span * 0.5, radius * 0.62)
	pm.direction = Vector3(0.0, -1.0, 0.0)
	pm.spread = 180.0
	pm.initial_velocity_min = 0.03
	pm.initial_velocity_max = 0.14
	pm.gravity = Vector3(0.0, -0.015, 0.0)
	pm.scale_min = 0.03
	pm.scale_max = 0.085
	var grad := Gradient.new()
	grad.offsets = PackedFloat32Array([0.0, 0.2, 0.8, 1.0])
	grad.colors = PackedColorArray([Color(1, 1, 1, 0), Color(1, 1, 1, 1), Color(1, 1, 1, 1), Color(1, 1, 1, 0)])
	var ramp := GradientTexture1D.new()
	ramp.gradient = grad
	pm.color_ramp = ramp
	p.process_material = pm
	var quad := QuadMesh.new()
	quad.size = Vector2(1.0, 1.0)
	quad.material = mat
	p.draw_pass_1 = quad
	parent.add_child(p)


# ---- 347: THE CAVE ALIVE. Things that move on their own, all under the node "Life" (hide or delete a child to be rid of it). ----
# a thin stream of sand running down from the rim of a hole in the roof, loose grains beside it, the haze where it lands, and the low
# heap it has made there
func trickle(parent: Node3D, idx: int, rim: Vector3, sand_mat: Material, fall_mat: Material, stream_mat: Material, haze_mat: Material) -> void:
	var land := Vector3(rim.x, floor_y(rim.x, rim.z), rim.z)
	var fall := (rim.y - land.y) * SCALE
	var seconds := sqrt(2.0 * fall / 9.8)                # how long a grain falls from the lip to the sand
	# the stream itself: one strip from the lip to the floor. Both points of each end lie ON its middle line: CaveSandFall spreads them
	# to the camera's left and right and runs the sand down it. (A line has no width to be seen by: the mesh is given its room.)
	var strip := ArrayMesh.new()
	var arrays := []
	arrays.resize(Mesh.ARRAY_MAX)
	var s_top := rim * SCALE
	var s_bot := land * SCALE
	arrays[Mesh.ARRAY_VERTEX] = PackedVector3Array([s_top, s_top, s_bot, s_bot])
	arrays[Mesh.ARRAY_TEX_UV] = PackedVector2Array([Vector2(0.0, 0.0), Vector2(1.0, 0.0), Vector2(0.0, 1.0), Vector2(1.0, 1.0)])
	arrays[Mesh.ARRAY_INDEX] = PackedInt32Array([0, 1, 2, 2, 1, 3])
	strip.add_surface_from_arrays(Mesh.PRIMITIVE_TRIANGLES, arrays)
	strip.custom_aabb = AABB(s_bot - Vector3(1.0, 0.0, 1.0), Vector3(2.0, fall, 2.0))
	ResourceSaver.save(strip, DIR + "cave_stream%d.res" % idx, ResourceSaver.FLAG_COMPRESS)
	strip.take_over_path(DIR + "cave_stream%d.res" % idx)
	var stream := mi(parent, "TrickleStream%d" % idx, strip, fall_mat, false)
	stream.set_instance_shader_parameter("fall_seconds", seconds)
	stream.set_instance_shader_parameter("phase", float(idx) * 1.37)
	# loose grains falling beside it, catching the light
	var p := GPUParticles3D.new()
	p.name = "Trickle%d" % idx
	p.position = rim * SCALE
	p.amount = 150
	p.lifetime = seconds + 0.02                          # a grain is gone as it reaches the sand
	p.preprocess = p.lifetime
	p.randomness = 1.0
	p.local_coords = true
	p.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	p.visibility_aabb = AABB(Vector3(-2.0, -fall - 2.0, -2.0), Vector3(4.0, fall + 4.0, 4.0))
	var pm := ParticleProcessMaterial.new()
	pm.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_SPHERE
	pm.emission_sphere_radius = 0.16
	pm.direction = Vector3(0.0, -1.0, 0.0)
	pm.spread = 3.0
	pm.initial_velocity_min = 0.0
	pm.initial_velocity_max = 0.5
	pm.gravity = Vector3(0.0, -9.8, 0.0)
	pm.scale_min = 0.05
	pm.scale_max = 0.11
	var grad := Gradient.new()
	grad.offsets = PackedFloat32Array([0.0, 0.04, 0.85, 1.0])
	grad.colors = PackedColorArray([Color(1, 1, 1, 0), Color(1, 1, 1, 1), Color(1, 1, 1, 1), Color(1, 1, 1, 0.5)])
	var ramp := GradientTexture1D.new()
	ramp.gradient = grad
	pm.color_ramp = ramp
	p.process_material = pm
	var quad := QuadMesh.new()
	quad.size = Vector2(1.0, 1.0)
	quad.material = stream_mat
	p.draw_pass_1 = quad
	parent.add_child(p)
	# where it lands: a low haze of sand thrown up and settling
	var h := GPUParticles3D.new()
	h.name = "TrickleHaze%d" % idx
	h.position = (land + Vector3(0.0, 0.15, 0.0)) * SCALE
	h.amount = 26
	h.lifetime = 1.5
	h.preprocess = 1.5
	h.randomness = 1.0
	h.local_coords = true
	h.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	h.visibility_aabb = AABB(Vector3(-4.0, -1.0, -4.0), Vector3(8.0, 5.0, 8.0))
	var hm := ParticleProcessMaterial.new()
	hm.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_SPHERE
	hm.emission_sphere_radius = 0.2
	hm.direction = Vector3(0.0, 1.0, 0.0)
	hm.spread = 80.0
	hm.initial_velocity_min = 0.5
	hm.initial_velocity_max = 1.3
	hm.gravity = Vector3(0.0, -0.9, 0.0)
	hm.damping_min = 0.6
	hm.damping_max = 0.9
	hm.scale_min = 0.35
	hm.scale_max = 0.8
	var hgrad := Gradient.new()
	hgrad.offsets = PackedFloat32Array([0.0, 0.15, 1.0])
	hgrad.colors = PackedColorArray([Color(1, 1, 1, 0), Color(1, 1, 1, 1), Color(1, 1, 1, 0)])
	var hramp := GradientTexture1D.new()
	hramp.gradient = hgrad
	hm.color_ramp = hramp
	h.process_material = hm
	var hquad := QuadMesh.new()
	hquad.size = Vector2(1.0, 1.0)
	hquad.material = haze_mat
	h.draw_pass_1 = hquad
	parent.add_child(h)
	# the heap: drawn only (a hand high; he walks through it)
	var heap := MB.new()
	heap.blob(land + Vector3(0.0, -0.05, 0.0), Vector3.RIGHT * 1.15, Vector3.UP * 0.3, Vector3.BACK * 1.15, 2.0, 20, 8, Color(0.85, 0.0, 0.0, 1.0), Color(1.0, 0.0, 0.0, 1.0))
	mi(parent, "TrickleHeap%d" % idx, heap.mesh(DIR + "cave_heap%d.res" % idx), sand_mat, false)

# glowing specks that wander low over the ledge and the floor's edge, each brightening and dimming as it goes
func fireflies(parent: Node3D, mat: Material) -> void:
	var p := GPUParticles3D.new()
	p.name = "Fireflies"
	p.position = Vector3(0.0, 4.2, 0.0) * SCALE
	p.amount = 64
	p.lifetime = 11.0
	p.preprocess = 11.0
	p.randomness = 1.0
	p.local_coords = true
	p.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	var reach := RW * SCALE
	p.visibility_aabb = AABB(Vector3(-reach, -6.0 * SCALE, -reach), Vector3(2.0 * reach, 14.0 * SCALE, 2.0 * reach))
	var pm := ParticleProcessMaterial.new()
	pm.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_RING
	pm.emission_ring_axis = Vector3.UP
	pm.emission_ring_radius = (RW - 2.2) * SCALE
	pm.emission_ring_inner_radius = (RF - 7.0) * SCALE
	pm.emission_ring_height = 6.0 * SCALE
	pm.direction = Vector3(1.0, 0.2, 0.0)
	pm.spread = 180.0
	pm.initial_velocity_min = 0.15
	pm.initial_velocity_max = 0.55
	pm.gravity = Vector3.ZERO
	pm.turbulence_enabled = true
	pm.turbulence_noise_strength = 1.6
	pm.turbulence_noise_scale = 2.4
	pm.turbulence_noise_speed_random = 0.4
	pm.turbulence_influence_min = 0.25
	pm.turbulence_influence_max = 0.55
	pm.lifetime_randomness = 0.35
	pm.scale_min = 0.16
	pm.scale_max = 0.28
	var grad := Gradient.new()
	grad.offsets = PackedFloat32Array([0.0, 0.08, 0.24, 0.40, 0.56, 0.72, 0.88, 1.0])
	grad.colors = PackedColorArray([Color(1, 1, 1, 0), Color(1, 1, 1, 1), Color(1, 1, 1, 0.12), Color(1, 1, 1, 1), Color(1, 1, 1, 0.12), Color(1, 1, 1, 1), Color(1, 1, 1, 0.15), Color(1, 1, 1, 0)])
	var ramp := GradientTexture1D.new()
	ramp.gradient = grad
	pm.color_ramp = ramp
	p.process_material = pm
	var quad := QuadMesh.new()
	quad.size = Vector2(1.0, 1.0)
	quad.material = mat
	p.draw_pass_1 = quad
	parent.add_child(p)

# now and then a leaf lets go of the canopy and comes down rocking and turning (CaveLeafFall), lands on the fight's sand, lies there a
# while and is gone. It falls 28.7 m at 1 to 1.5 m a second (19 to 29 s) and lives 34 s, so it lies 5 to 15 s before it shrinks away.
const LEAF_R := 0.7       # they let go over this share of the floor's radius (21 m): with their drift (3.4 m) and their swing (1.3 m)
                          # none comes down on the sand banked against the ledge, which begins 27.8 m out

# the height a fallen leaf lies at: just over the highest the sand swells where the leaves land (floor_y), so the sand never hides one
func leaf_rest() -> float:
	var top := -1.0
	var r_max := RF * LEAF_R + 5.0
	var x := -r_max
	while x <= r_max:
		var z := -r_max
		while z <= r_max:
			if x * x + z * z <= r_max * r_max:
				top = maxf(top, floor_y(x, z))
			z += 0.5
		x += 0.5
	return top + 0.012

func leaf_fall(parent: Node3D, mat: Material, rest: float) -> void:
	var p := GPUParticles3D.new()
	p.name = "LeafFall"
	p.position = Vector3(0.0, 24.0, 0.0) * SCALE
	p.amount = 14
	p.lifetime = 34.0
	p.preprocess = 34.0
	p.randomness = 1.0
	p.local_coords = true
	# (a leaf's shadow crosses the sand as it comes down, and sits under it where it lies)
	p.cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_DOUBLE_SIDED
	var reach := RF * SCALE
	p.visibility_aabb = AABB(Vector3(-reach, -30.0 * SCALE, -reach), Vector3(2.0 * reach, 34.0 * SCALE, 2.0 * reach))
	var pm := ParticleProcessMaterial.new()
	# (they let go over the fight's floor only)
	pm.emission_shape = ParticleProcessMaterial.EMISSION_SHAPE_RING
	pm.emission_ring_axis = Vector3.UP
	pm.emission_ring_radius = RF * LEAF_R * SCALE
	pm.emission_ring_inner_radius = 0.0
	pm.emission_ring_height = 2.0 * SCALE
	pm.direction = Vector3(0.0, -1.0, 0.0)
	pm.spread = 8.0
	pm.initial_velocity_min = 1.0
	pm.initial_velocity_max = 1.5
	pm.gravity = Vector3.ZERO
	# (no turbulence here: the particles' turbulence turns a particle's whole speed its own way, so a leaf wandered about under the
	# roof and never came down. The leaf's swing from side to side as it falls is CaveLeafFall's, worked out from its height.)
	pm.scale_min = 0.8
	pm.scale_max = 1.3
	# it grows out of the canopy's leaves as it lets go, and shrinks away at the end, lying on the sand
	var size := Curve.new()
	size.add_point(Vector2(0.0, 0.0))
	size.add_point(Vector2(0.04, 1.0))
	size.add_point(Vector2(0.94, 1.0))
	size.add_point(Vector2(1.0, 0.0))
	var size_tex := CurveTexture.new()
	size_tex.curve = size
	pm.scale_curve = size_tex
	# it stops where it meets "LeafFloor" (below)
	pm.collision_mode = ParticleProcessMaterial.COLLISION_RIGID
	pm.collision_friction = 1.0
	pm.collision_bounce = 0.0
	p.process_material = pm
	var quad := QuadMesh.new()
	quad.size = Vector2(0.62, 1.6)
	quad.orientation = PlaneMesh.FACE_Y
	quad.material = mat
	p.draw_pass_1 = quad
	parent.add_child(p)
	# what the leaves land on: the fight's floor as the particles meet it, a slab with its top at `rest` (nothing else meets it)
	var lf := GPUParticlesCollisionBox3D.new()
	lf.name = "LeafFloor"
	lf.size = Vector3(2.0 * RW, 4.0, 2.0 * RW) * SCALE
	lf.position = Vector3(0.0, rest - 2.0, 0.0) * SCALE
	parent.add_child(lf)


func win_core(a: float, y: float) -> float:                  # 0 .. 1: how near the low middle of an opening, where its light is palest
	for w in WINDOWS:
		var hw: float = deg_to_rad(w[1])
		var u := ang_dist(a, w[0]) / hw
		if u < 1.0:
			var v := clampf((y - WIN_SILL) / (WIN_TOP - WIN_SILL), 0.0, 1.0)
			return (1.0 - u * u) * pow(1.0 - v, 1.5)
	return 0.0


# a CaveRock material in four of the DS game's colours (hex), with any other settings in extra
func rock_mat(save_as: String, tex: Texture2D, dark: String, mid: String, pale: String, shine: String, extra: Dictionary = {}) -> ShaderMaterial:
	var params := {"detail": tex, "dark": Color.html(dark), "mid": Color.html(mid), "pale": Color.html(pale), "shine": Color.html(shine), "wash_height": 8.0 * SCALE}
	params.merge(extra, true)
	return shader_mat("CaveRock.gdshader", params, save_as)


# ---- a jagged leaf: a blade along a drooping midrib, its edge in teeth, drawn on both faces ----
# 347: hang = how much the vine it hangs from sways at that spot (0 at a trunk .. 1 in the middle of the span). The mesh's blue carries
# the sway (CaveRock's sway): up to 0.5 it is the slow swing (the leaf's foot moves with its vine), over 0.5 the leaf's own flutter.
func leaf(mb: MB, base: Vector3, dir: Vector3, length: float, width: float, tone: float, hang: float = 0.0) -> void:
	var side := dir.cross(Vector3.UP)
	if side.length() < 0.05:
		side = Vector3.RIGHT
	side = side.normalized()
	var up := side.cross(dir).normalized()
	var pts := []
	var cols := []
	var n := 11
	for i in n:
		var t := float(i) / float(n - 1)
		var mid := base + dir * (length * t) + Vector3.DOWN * (length * 0.45 * t * t)
		var w := width * pow(maxf(sin(PI * pow(t, 0.75)), 0.0), 0.8) * (1.0 if i % 2 == 0 else 0.55)
		var lift := up * (w * 0.25)
		var g := high(mid.y)
		var sw := 0.5 * hang + 0.5 * t
		pts.append(PackedVector3Array([mid - side * w + lift, mid, mid + side * w + lift]))
		cols.append(PackedColorArray([Color(1.0, g, sw, tone), Color(0.45, g, sw, tone), Color(1.0, g, sw, tone)]))
	mb.grid(pts, cols, false, false)
	mb.grid(pts, cols, false, true)


# ---- the canopy: thorny vines slung from trunk to trunk under the roof, jagged leaves hanging from them ----
func build_canopy(root: Node3D, vine_mat: Material, leaf_mat: Material) -> void:
	var vines := MB.new()
	var leaves := MB.new()
	for q in 16:
		var i0 := q % TRUNKS
		var i1 := (i0 + 2 + q % 3) % TRUNKS
		var thick := 0.5 if q < 3 else rng.randf_range(0.2, 0.34)
		var pa := trunk_point(i0, TAU * (float(i0) + 0.5) / float(TRUNKS) + PI, rng.randf_range(21.0, 27.0), 0.0)
		var pb := trunk_point(i1, TAU * (float(i1) + 0.5) / float(TRUNKS) + PI, rng.randf_range(21.0, 27.0), 0.0)
		var sag := rng.randf_range(0.8, 3.0)
		var across := pb - pa
		var side_dir := Vector3(-across.z, 0.0, across.x).normalized()
		var ph := rng.randf() * TAU
		var path := PackedVector3Array()
		var rad := PackedFloat32Array()
		var rc := PackedColorArray()
		var m := 64
		for i in m:
			var t := float(i) / float(m - 1)
			var p := pa.lerp(pb, t) + Vector3(0.0, -sag * 4.0 * t * (1.0 - t), 0.0) + side_dir * (1.6 * sin(t * TAU * 1.5 + ph) * sin(t * PI))
			path.append(p)
			rad.append(thick * (1.0 + 0.5 * absf(2.0 * t - 1.0)))
			rc.append(Color(0.9, high(p.y), 0.5 * sin(t * PI), 0.3))      # 347: blue = the vine's sway: none at the trunks, most mid-span
		vines.tube(path, rad, 8, Color.WHITE, Color.WHITE, Vector3.UP, rc)
		for i in range(2, m - 2, 2):
			var dir := Vector3(rng.randf_range(-1.0, 1.0), rng.randf_range(-1.0, 0.5), rng.randf_range(-1.0, 1.0)).normalized()
			thorn(vines, path[i] + dir * (rad[i] * 0.6), dir, thick * 2.4, thick * 0.5, 0.5 * sin(PI * float(i) / float(m - 1)))
		for i in range(4, m - 4, 5):
			for j in 3:
				var b := rng.randf() * TAU
				var dir := Vector3(cos(b) * 0.9, -rng.randf_range(0.1, 0.8), sin(b) * 0.9).normalized()
				var length := rng.randf_range(1.8, 3.4)
				var tone := rng.randf()
				leaf(leaves, path[i], dir, length, length * 0.3, tone, sin(PI * float(i) / float(m - 1)))
	mi(root, "Canopy", vines.mesh(DIR + "cave_canopy.res"), vine_mat, false)
	mi(root, "Leaves", leaves.mesh(DIR + "cave_leaves.res"), leaf_mat, false)


# ---- what stops Mario besides the ground. The body "Walls": the wall and the roof as one smooth skin with no openings, so nothing
# leaves the cave; the curb as a low ring; each trunk, a little fatter than it is drawn (its vines). The body "Stones" (347): the stone
# on the ledge, a plain hull a piece (the heads, the boulders, the spikes, the crystals; the build functions note each one's points in
# `hulls`). The folds, the vines, the canopy, the bulbs and the beams are not solid. The body "CameraHull" (354) is solid to the
# camera's drawn eye alone: the wall, the roof, the trunks and the stone heads. ----
const SOLID_R := 35.4     # the wall he meets: the folds' fronts stand 35.3 to 36.1 m out
const SOLID_PAD := 0.3    # how much fatter than drawn a trunk is to him
const FACE_R := RF + 0.08 # the ledge's face as he meets it: its posts' fronts (they stand RF + 0.08 to RF + 0.34 out)
const CAMERA_HULL_LAYER := 1 << 20     # 354: physics layer 21, the camera's hull alone (SunshineCamera.HullLayer)

func build_solid(root: Node3D) -> void:
	var seg := 96
	var white := PackedColorArray()
	white.resize(seg)
	white.fill(Color.WHITE)
	# the wall, from under the ledge's sand to where the roof starts, then the roof, closed over the middle
	var shell := MB.new()
	var pts := []
	var cols := []
	for i in 9:
		var wy := lerpf(STEP_H - 0.6, HW, float(i) / 8.0)
		var row := PackedVector3Array()
		for j in seg:
			var a := TAU * float(j) / float(seg)
			row.append(Vector3(cos(a) * SOLID_R, wy, sin(a) * SOLID_R))
		pts.append(row)
		cols.append(white)
	for i in range(1, 13):
		var phi := PI * 0.5 * float(i) / 12.0
		var row := PackedVector3Array()
		for j in seg:
			var a := TAU * float(j) / float(seg)
			row.append(Vector3(cos(a) * SOLID_R * cos(phi), HW + (HD - 0.6) * sin(phi), sin(a) * SOLID_R * cos(phi)))
		pts.append(row)
		cols.append(white)
	shell.grid(pts, cols, true, false)
	var all := PackedVector3Array()
	all.append_array(shell.st.commit().get_faces())
	var n_shell := all.size() / 3
	# the curb: a ring as wide as its slabs and as high as most of them, standing on the ledge's edge
	var curb := MB.new()
	var cseg := 240
	var cwhite := PackedColorArray()
	cwhite.resize(cseg)
	cwhite.fill(Color.WHITE)
	var mid_r := RF + 0.62
	pts = []
	cols = []
	for i in 4:
		var cr := (mid_r - 0.24) if i < 2 else (mid_r + 0.24)
		var row := PackedVector3Array()
		for j in cseg:
			var a := TAU * float(j) / float(cseg)
			var cy := (STEP_H + 0.74) if (i == 1 or i == 2) else (STEP_H - 0.4)      # level all the way round: he can run along its top
			row.append(Vector3(cos(a) * cr, cy, sin(a) * cr))
		pts.append(row)
		cols.append(cwhite)
	curb.grid(pts, cols, true, false)
	all.append_array(curb.st.commit().get_faces())
	var n_curb := all.size() / 3 - n_shell
	# the trunks, with their roots
	var trunks := MB.new()
	var sides := 20
	var twhite := PackedColorArray()
	twhite.resize(sides)
	twhite.fill(Color.WHITE)
	var heights := PackedFloat32Array()
	var ty := STEP_H - 1.0
	while ty < 30.5:
		heights.append(ty)
		ty += 0.5 if ty < 3.2 else (1.0 if ty < 6.0 else 2.5)
	for k in TRUNKS:
		pts = []
		cols = []
		for hy in heights:
			var row := PackedVector3Array()
			var c := trunk_center(k, hy)
			for j in sides:
				var th := TAU * float(j) / float(sides)
				var tr := trunk_r(k, th, hy) + SOLID_PAD
				row.append(c + Vector3(cos(th) * tr, 0.0, sin(th) * tr))
			pts.append(row)
			cols.append(twhite)
		trunks.grid(pts, cols, true, true)
	all.append_array(trunks.st.commit().get_faces())
	var n_trunks := all.size() / 3 - n_shell - n_curb
	# triangles with no area (a ball's pole, a crystal's tip, the roof's top) are left out: a collision shape wants none
	var kept := PackedVector3Array()
	for i in range(0, all.size(), 3):
		if (all[i + 1] - all[i]).cross(all[i + 2] - all[i]).length_squared() > 1e-10:
			kept.append(all[i])
			kept.append(all[i + 1])
			kept.append(all[i + 2])
	var shape := ConcavePolygonShape3D.new()
	shape.set_faces(kept)
	ResourceSaver.save(shape, DIR + "cave_walls_shape.res", ResourceSaver.FLAG_COMPRESS)
	shape.take_over_path(DIR + "cave_walls_shape.res")
	var body := StaticBody3D.new()
	body.name = "Walls"
	root.add_child(body)
	var cs := CollisionShape3D.new()
	cs.name = "Shape"
	cs.shape = shape
	body.add_child(cs)
	print("[CAVE] solid: ", kept.size() / 3, " triangles (the wall and roof ", n_shell, ", the curb ", n_curb, ", the trunks ", n_trunks, "; ", (all.size() - kept.size()) / 3, " with no area left out)")
	# 354: the camera's hull -- what the DRAWN eye is never let through (SunshineCamera's hull pass): the wall and the roof, the trunks
	# and the stone heads, which all stand in the wall. The ledge is only 6.5 m deep and the camera's boom is 9.4 m and more, so
	# with Mario on the ledge and the cave before him the game's own camera (its L camera checks no wall at all) went out through the
	# wall and looked at the back of a trunk. The same triangles and points as he meets, so whatever asks every layer finds nothing new;
	# without the curb (the eye passes over it) and without the smaller stone (a spike or a boulder between the eye and Mario is the
	# game's own business: his outline shows through it and the camera hurries round). Its own body, on physics layer 21 alone and in
	# the group sms_camera_hull: nothing meets it but the camera's ray from its look-at to its eye.
	var hull_faces := PackedVector3Array()
	for i in range(0, all.size(), 3):
		var tri := i / 3
		if tri >= n_shell and tri < n_shell + n_curb:
			continue
		if (all[i + 1] - all[i]).cross(all[i + 2] - all[i]).length_squared() > 1e-10:
			hull_faces.append(all[i])
			hull_faces.append(all[i + 1])
			hull_faces.append(all[i + 2])
	var hull_shape := ConcavePolygonShape3D.new()
	hull_shape.set_faces(hull_faces)
	ResourceSaver.save(hull_shape, DIR + "cave_camera_hull_shape.res", ResourceSaver.FLAG_COMPRESS)
	hull_shape.take_over_path(DIR + "cave_camera_hull_shape.res")
	var cam_hull := StaticBody3D.new()
	cam_hull.name = "CameraHull"
	cam_hull.collision_layer = CAMERA_HULL_LAYER
	cam_hull.collision_mask = 0
	cam_hull.add_to_group("sms_camera_hull", true)
	root.add_child(cam_hull)
	var hull_cs := CollisionShape3D.new()
	hull_cs.name = "Shell"
	hull_cs.shape = hull_shape
	cam_hull.add_child(hull_cs)
	var n_heads := 0
	for head in hulls:
		var head_name := str(head[0])
		if not head_name.begins_with("Head") or head_name.begins_with("HeadStalk"):
			continue
		var head_pts: PackedVector3Array = head[1]
		var head_scaled := PackedVector3Array()
		for head_p in head_pts:
			head_scaled.append(head_p * SCALE)
		var head_shape := ConvexPolygonShape3D.new()
		head_shape.points = head_scaled
		var head_cs := CollisionShape3D.new()
		head_cs.name = head_name
		head_cs.shape = head_shape
		cam_hull.add_child(head_cs)
		n_heads += 1
	print("[CAVE] the camera's hull: ", hull_faces.size() / 3, " triangles (the wall and roof, the trunks) and ", n_heads, " stone heads (their hulls of the body Stones), on physics layer 21 alone")
	# 347: the stone on the ledge -- every spike, crystal, boulder and stone head is its own plain hull (the body "Stones"), so all of
	# the ledge is in play: he runs against them, round them and along them without catching, and stands on what is flat enough.
	# (345 had them solid exactly as drawn, 27,252 small triangles with 666 slivers: rough to rub along.)
	var stones := StaticBody3D.new()
	stones.name = "Stones"
	root.add_child(stones)
	var n_points := 0
	for hull in hulls:
		var hull_pts: PackedVector3Array = hull[1]
		var scaled := PackedVector3Array()
		for hull_p in hull_pts:
			scaled.append(hull_p * SCALE)
		var hs := ConvexPolygonShape3D.new()
		hs.points = scaled
		var hc := CollisionShape3D.new()
		hc.name = str(hull[0])
		hc.shape = hs
		stones.add_child(hc)
		n_points += scaled.size()
	print("[CAVE] solid: the stone on the ledge is ", hulls.size(), " plain hulls (", n_points, " points) on the body Stones")


func _initialize() -> void:
	MB.out_scale = SCALE
	n1.seed = 345
	n1.frequency = 0.07
	n2.seed = 346
	n2.frequency = 0.35
	rng.seed = 345
	for k in TRUNKS:
		trunk_ph.append([rng.randf() * TAU, rng.randf() * TAU, rng.randf() * TAU, rng.randf() * TAU, rng.randf_range(-0.04, 0.04), rng.randf_range(0.2, 0.8)])
	DirAccess.make_dir_recursive_absolute(ProjectSettings.globalize_path(DIR))

	# ---- the relief pictures ----
	var t0 := Time.get_ticks_msec()
	var rock_tex := to_texture(rock_heights(512), 512, 3.0, DIR + "cave_rock_detail.res")
	var sand_tex := to_texture(sand_heights(512), 512, 5.0, DIR + "cave_sand_detail.res")
	print("[CAVE] relief pictures made in ", Time.get_ticks_msec() - t0, " ms")

	# ---- materials. Every colour is one the DS game uses, measured on its screenshots: dark, the surface, the paler pieces, the stripe ----
	# the walls: little of the cave's own light and a faint stripe, so a fold's front stays the DS wall's dark green (#085242) and
	# only its edge reaches the paler tones (#10634A, #187352); with the shader's defaults (0.5, 0.25) the fronts came out #087B63
	var drape_mat := rock_mat("CaveDrape.tres", rock_tex, "#002118", "#085242", "#006B5A", "#189478", {"wash": 0.1, "stripe": 0.15, "rim": 0.15})
	# (347: glow_shimmer -- the openings' and the roof holes' light wavers a little, as daylight does through leaves)
	var shell_mat := rock_mat("CaveShell.tres", rock_tex, "#001810", "#003129", "#003931", "#085242", {"rim": 0.0, "wash": 0.25, "stripe": 0.0, "bump": 0.3, "top_shade": 0.8, "glow_color": Color.html("#088CA5"), "glow_core": Color.html("#63DEF7"), "glow": 1.0, "glow_shimmer": 0.14})
	var chimney_mat := rock_mat("CaveChimney.tres", rock_tex, "#002118", "#085242", "#006B5A", "#189478", {"wash": 0.2, "top_shade": 0.2, "glow_color": Color(1.0, 0.96, 0.70), "glow_core": Color(1.0, 1.0, 0.92), "glow": 1.2, "glow_shimmer": 0.10})
	# the trunks wear the DS picture's LIT trunks' greens (#087B42, #088442, stripe #189452), not the walls' dark teal, and its dark
	# outline. The DS trunks are nearly flat (body 0.48, stripe 0.58, shade 0.45 of green), so the wash and the stripe are kept low.
	var trunk_mat := rock_mat("CaveTrunk.tres", rock_tex, "#003931", "#087B42", "#088442", "#189452", {"bump": 0.2, "rim": 0.0, "wash": 0.15, "stripe": 0.25, "top_shade": 0.7, "outline": 1.0, "line_width": 0.11})
	# (347: sway -- the canopy's vines swing in a slow draught and their leaves with them, each leaf shivering at its tip. The vines and
	# the leaves must have the SAME sway and sway_rate, or a leaf comes away from its vine. Their meshes' blue is the sway's share, so
	# their glow is 0. The vines on the trunks and down the walls have no share: they are still.)
	var vine_mat := rock_mat("CaveVine.tres", rock_tex, "#082929", "#105A5A", "#187B73", "#5AB5AD", {"bump": 0.1, "gloss": 0.5, "rim": 0.4, "stripe": 0.3, "top_shade": 0.75, "sway": 0.32, "sway_rate": 0.16, "glow": 0.0})
	var leaf_mat := rock_mat("CaveLeaf.tres", rock_tex, "#001810", "#003929", "#004A39", "#086B52", {"bump": 0.0, "rim": 0.1, "stripe": 0.1, "wash": 0.3, "top_shade": 0.5, "sway": 0.32, "sway_rate": 0.16, "flutter": 0.14, "glow": 0.0})
	var stone_mat := rock_mat("CaveStone.tres", rock_tex, "#00423A", "#007363", "#087B6B", "#21AD94", {"detail_scale": 0.25, "bump": 0.4, "top_shade": 0.0})
	var spike_mat := rock_mat("CaveSpike.tres", rock_tex, "#085A6B", "#10ADB5", "#39D6DE", "#A5F7F7", {"detail_scale": 0.25, "bump": 0.3, "top_shade": 0.0})
	var head_mat := rock_mat("CaveHead.tres", rock_tex, "#002118", "#085A52", "#107B6B", "#18BDAD", {"detail_scale": 0.2, "bump": 0.4, "stripe": 0.45, "top_shade": 0.0})
	var teeth_mat := rock_mat("CaveTeeth.tres", rock_tex, "#317B73", "#9CDED6", "#E7FFF7", "#FFFFFF", {"bump": 0.1, "paint": 0.4, "top_shade": 0.0})
	var sand_mat := shader_mat("CaveSand.gdshader", {"detail": sand_tex}, "CaveSand.tres")
	var crystal_mat := shader_mat("CaveCrystal.gdshader", {}, "CaveCrystal.tres")
	var bulb_mat := shader_mat("CaveGlow.gdshader", {}, "CaveBulb.tres")
	var shaft_mat := shader_mat("CaveShaft.gdshader", {}, "CaveShaft.tres")
	var mote_mat := shader_mat("CaveMote.gdshader", {}, "CaveMote.tres")
	# 347, the cave alive: the fireflies; the falling sand (its stream, and its loose grains and its haze: the dust's shader in other
	# colours); the falling leaves
	var firefly_mat := shader_mat("CaveMote.gdshader", {"tint": Color(0.78, 1.0, 0.36), "strength": 1.7}, "CaveFirefly.tres")
	var sandfall_mat := shader_mat("CaveSandFall.gdshader", {}, "CaveSandFall.tres")
	var trickle_mat := shader_mat("CaveMote.gdshader", {"tint": Color(0.72, 1.0, 1.0), "strength": 0.9}, "CaveTrickle.tres")
	var haze_mat := shader_mat("CaveMote.gdshader", {"tint": Color(0.60, 0.95, 1.0), "strength": 0.16}, "CaveHaze.tres")
	var rest := leaf_rest()
	print("[CAVE] a fallen leaf lies ", snappedf(rest * SCALE, 0.001), " m up: just over the sand's highest swell where the leaves land")
	var leaf_fall_mat := shader_mat("CaveLeafFall.gdshader", {"ground": rest * SCALE}, "CaveLeafFall.tres")

	var root := Node3D.new()
	root.name = "PeteyCaveArena"
	var faces := build_ground(root, sand_mat, stone_mat)
	build_shell(root, shell_mat)
	build_chimneys(root, chimney_mat)
	build_drapes(root, drape_mat)
	build_stalactites(root, drape_mat)
	build_trunks(root, trunk_mat)
	var bulb_spots := build_vines(root, vine_mat)
	build_canopy(root, vine_mat, leaf_mat)
	var bulbs := MB.new()
	for s in bulb_spots:
		var at: Vector3 = s
		bulbs.blob(at, Vector3.RIGHT * 0.5, Vector3.UP * 0.5, Vector3.BACK * 0.5, 2.0, 16, 12, Color.WHITE, Color.WHITE)
	mi(root, "Bulbs", bulbs.mesh(DIR + "cave_bulbs.res"), bulb_mat, false)
	build_spikes(root, spike_mat)
	var crystal_spots := build_crystals(root, crystal_mat)
	build_boulders(root, stone_mat)
	build_heads(root, head_mat, teeth_mat)

	# ---- the ground Mario stands on ----
	var shape := ConcavePolygonShape3D.new()
	shape.set_faces(faces)
	ResourceSaver.save(shape, DIR + "cave_ground_shape.res", ResourceSaver.FLAG_COMPRESS)
	shape.take_over_path(DIR + "cave_ground_shape.res")
	var body := StaticBody3D.new()
	body.name = "Ground"
	body.add_to_group("sms_sand", true)      # 347: it is sand to Mario (Mario.SmsColliderIsSand): his steps raise puffs and leave prints
	root.add_child(body)
	var cs := CollisionShape3D.new()
	cs.name = "Shape"
	cs.shape = shape
	body.add_child(cs)

	# the fight floor itself: one flat slab, its top at 0 (see floor_y for why the sand is not solid as drawn)
	var slab := CollisionShape3D.new()
	slab.name = "Floor"
	var slab_box := BoxShape3D.new()
	slab_box.size = Vector3(2.0 * (RF + 0.5), 4.0, 2.0 * (RF + 0.5)) * SCALE
	slab.shape = slab_box
	slab.position = Vector3(0.0, -2.0 * SCALE, 0.0)
	body.add_child(slab)
	root.set_meta("cave_scale", SCALE)

	# ---- what stops him besides the ground ----
	build_solid(root)
	print("[CAVE] scale ", SCALE, ": the floor is ", snappedf(RF * SCALE, 0.01), " m in radius (its ledge's face ", snappedf(FACE_R * SCALE, 0.01), " m out), the ledge ", snappedf(STEP_H * SCALE, 0.01),
		" m up, the wall he meets ", snappedf(SOLID_R * SCALE, 0.01), " m out, the roof's top ", snappedf((HW + HD - 0.6) * SCALE, 0.01), " m up, the trunks ", snappedf(TRUNK_D * SCALE, 0.01), " m out")

	# ---- the light ----
	var lights := Node3D.new()
	lights.name = "Light"
	root.add_child(lights)
	# the cave's top light: it lights the sand evenly and draws everyone's shadow on it. With the fill below it comes to about 1.0,
	# so the sand shows in the DS game's own colour. (The rock is lit from the cave's middle as well, by its own shader: CaveRock's wash.)
	var key := DirectionalLight3D.new()
	key.name = "Key"
	key.transform = Transform3D(Basis.looking_at(KEY.normalized(), Vector3.UP), Vector3(0.0, 30.0, 0.0))
	key.light_color = Color(1.0, 0.97, 0.88)
	key.light_energy = 0.5
	key.light_angular_distance = 2.0
	key.shadow_enabled = true
	key.shadow_normal_bias = 1.5
	key.shadow_opacity = 0.85
	key.directional_shadow_max_distance = 110.0 * SCALE
	key.directional_shadow_blend_splits = true
	lights.add_child(key)
	# each hole in the roof: a beam, a pool on the sand (drawn by the sand itself), a spot light for whoever stands in it, dust in the beam
	var sun := SUN.normalized()
	var all := [[0.0, 0.0, SKY_R]] + HOLES
	var pools := PackedVector4Array()
	var idx := 0
	# 347: what moves on its own (see trickle, fireflies, leaf_fall). Beside these: each beam and its pool brighten and dim slowly
	# together (CaveShaft's breathe with the beam's own phase, CaveSand's pool_breathe), the sand has pale wisps drifting over it
	# (CaveSand's wisp), the crystals a band of light running up them (CaveCrystal's twinkle), the bulbs a slow pulse (CaveGlow's pulse)
	var life := Node3D.new()
	life.name = "Life"
	root.add_child(life)
	for h in all:
		var a := deg_to_rad(h[0])
		var d: float = h[1]
		var hr: float = h[2]
		var top := Vector3(cos(a) * d, dome_y(d), sin(a) * d)
		var fall := top.y / -sun.y
		var bot := top + sun * fall
		bot.y = floor_y(bot.x, bot.z)
		var sh := MB.new()
		beam(sh, top, bot, hr * 0.85, hr * 1.05, 0.6)
		beam(sh, top, bot, hr * 0.5, hr * 0.62, 1.0)
		var shaft_node := mi(lights, "Shaft%d" % idx, sh.mesh(DIR + "cave_shaft%d.res" % idx), shaft_mat, false)
		shaft_node.set_instance_shader_parameter("phase", float(idx) * 1.7)      # 347: the same phase as its pool's (CaveSand: its index x 1.7)
		motes(lights, "Motes%d" % idx, top, bot + Vector3(0.0, 0.5, 0.0), hr, mote_mat)
		if idx == 1 or idx == 2 or idx == 4:
			# 347: sand runs down off this hole's lip (its lowest part: build_chimneys' profile), on the side toward the wall
			var lip := Vector3(cos(a), 0.0, sin(a)) * (d + hr + 0.3)
			lip.y = dome_y(d + hr + 0.3) - 0.95
			trickle(life, idx, lip, sand_mat, sandfall_mat, trickle_mat, haze_mat)
		pools.append(Vector4(bot.x * SCALE, bot.z * SCALE, hr * 1.5 * SCALE, 1.0))
		var sl := SpotLight3D.new()
		sl.name = "Sun%d" % idx
		sl.transform = Transform3D(Basis.looking_at(sun, Vector3.RIGHT), (top - sun * 1.5) * SCALE)
		sl.spot_range = (fall + 8.0) * SCALE
		sl.spot_angle = rad_to_deg(atan(hr * 1.6 / fall))
		sl.spot_angle_attenuation = 0.6
		sl.spot_attenuation = 0.15
		sl.light_energy = 3.0
		sl.light_color = Color(1.0, 0.95, 0.55)
		sl.shadow_enabled = true
		sl.shadow_bias = 0.3
		sl.shadow_normal_bias = 2.0
		lights.add_child(sl)
		idx += 1
	while pools.size() < 8:
		pools.append(Vector4(0.0, 0.0, 1.0, 0.0))
	sand_mat.set_shader_parameter("pools", pools)
	ResourceSaver.save(sand_mat, DIR + "CaveSand.tres")
	fireflies(life, firefly_mat)
	leaf_fall(life, leaf_fall_mat, rest)
	# the openings: blue light spilling in past the trunks
	idx = 0
	for w in WINDOWS:
		var a := deg_to_rad(w[0])
		omni(lights, "Opening%d" % idx, Vector3(cos(a) * (RW - 2.5), 11.0, sin(a) * (RW - 2.5)), Color(0.25, 0.80, 1.0), 1.6, 18.0)
		idx += 1
	idx = 0
	for s in bulb_spots:
		var at: Vector3 = s
		omni(lights, "Bulb%d" % idx, at - Vector3(at.x, 0.0, at.z).normalized() * 0.9, Color(1.0, 0.90, 0.40), 1.4, 9.0)
		idx += 1
	idx = 0
	for s in crystal_spots:
		if idx < 6:
			var at: Vector3 = s
			omni(lights, "Crystal%d" % idx, at, Color(0.50, 0.95, 1.0), 0.6, 6.0)
		idx += 1

	# ---- the air. No tone curve: a colour comes out as it is given, so the cave shows the DS game's colours; bright things bloom ----
	var env := Environment.new()
	env.background_mode = Environment.BG_COLOR
	env.background_color = Color(0.85, 1.0, 0.92)
	env.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
	env.ambient_light_color = Color(0.85, 0.95, 0.96)
	env.ambient_light_energy = 0.7
	env.reflected_light_source = Environment.REFLECTION_SOURCE_DISABLED
	env.tonemap_mode = Environment.TONE_MAPPER_LINEAR
	env.ssao_enabled = true
	env.ssao_radius = 2.0
	env.ssao_intensity = 2.0
	env.ssao_power = 1.5
	env.glow_enabled = true
	env.glow_intensity = 0.45
	env.glow_bloom = 0.02
	env.glow_hdr_threshold = 1.0
	env.fog_enabled = true
	env.fog_light_color = Color(0.02, 0.30, 0.36)
	env.fog_density = 0.0012 / SCALE
	env.fog_sky_affect = 0.0
	print("[CAVE] environment saved: ", ResourceSaver.save(env, DIR + "CaveEnvironment.tres"))

	own(root, root)
	var ps := PackedScene.new()
	var packed := ps.pack(root)
	print("[CAVE] packed ", packed, ", saved ", ResourceSaver.save(ps, SCENE), ": ", SCENE)
	var total := 0
	for c in root.get_children():
		if c is MeshInstance3D:
			var m: ArrayMesh = (c as MeshInstance3D).mesh
			var tris := m.surface_get_array_index_len(0) / 3
			total += tris
			print("[CAVE]   ", c.name, ": ", m.surface_get_array_len(0), " points, ", tris, " triangles")
	print("[CAVE] ", total, " triangles in the cave; ground ", faces.size() / 3, " triangles; ", lights.get_child_count(), " nodes under Light")
	print("[CAVE] DONE in ", Time.get_ticks_msec() - t0, " ms")
	root.free()
	quit()
