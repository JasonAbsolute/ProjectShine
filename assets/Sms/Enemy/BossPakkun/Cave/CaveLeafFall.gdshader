shader_type spatial;
// CaveLeafFall -- 347: a leaf that has let go of the cave's canopy, coming down. Worn by the particles "LeafFall" (a flat quad each,
// its long side the leaf's length): the leaf's jagged shape is cut out of the quad here, and it ROCKS and TURNS as it falls -- it tips
// about its length and about its width, each leaf at its own place in that, and turns about the upright by how far it has come down.
// Both are worked out from the leaf's height, so as it comes down to the sand the rocking dies away and the turning stops with the
// fall: it lands flat and lies still (the particles stop it on "LeafFloor" and shrink it away later).
//
// | parameter | what it does                                                        |
// |-----------|---------------------------------------------------------------------|
// | leaf      | the leaf's colour (the canopy's leaves: #004A39)                    |
// | rib       | its midrib and its lit side                                         |
// | rock      | how far it tips each way, in degrees                                |
// | rock_rate | how fast it rocks (radians a second)                                |
// | turn      | how far it turns for each metre it falls, in degrees                |
// | swing     | how far it swings to each side as it falls, in metres               |
// | swing_rate| how often: radians for each metre it falls                          |
// | ground    | the height it comes to rest at, in metres (the generator sets it)   |
// | settle    | within this many metres over that, the rocking dies away            |
render_mode cull_disabled;

uniform vec3 leaf : source_color = vec3(0.0, 0.29, 0.224);
uniform vec3 rib : source_color = vec3(0.031, 0.42, 0.322);
uniform float rock : hint_range(0.0, 80.0) = 38.0;
uniform float rock_rate = 2.1;
uniform float turn = 50.0;
uniform float swing = 1.1;
uniform float swing_rate = 0.9;
uniform float ground = 0.1;
uniform float settle = 1.8;

void vertex() {
	float ph = float(INSTANCE_ID) * 1.618;
	float over = MODEL_MATRIX[3].y - ground;
	float air = smoothstep(0.02, settle, over);                                      // 1 in the air .. 0 lying on the sand
	float a = radians(rock) * air * sin(TIME * rock_rate + ph);                      // about its length (the quad's z)
	float b = radians(rock * 0.6) * air * sin(TIME * rock_rate * 0.63 + ph * 1.7);   // about its width (the quad's x)
	float y = ph * 2.3 + radians(turn) * over * (mod(float(INSTANCE_ID), 2.0) < 0.5 ? 1.0 : -1.0);      // about the upright
	vec3 v = VERTEX;
	v = vec3(v.x * cos(a) - v.y * sin(a), v.x * sin(a) + v.y * cos(a), v.z);
	v = vec3(v.x, v.y * cos(b) - v.z * sin(b), v.y * sin(b) + v.z * cos(b));
	v = vec3(v.x * cos(y) + v.z * sin(y), v.y, v.z * cos(y) - v.x * sin(y));
	// its swing from side to side on the way down: by its height, so where it lands it stays
	float size = max(length(MODEL_MATRIX[0].xyz), 0.001);
	v += vec3(sin(over * swing_rate + ph), 0.0, sin(over * swing_rate * 0.71 + ph * 2.9)) * (swing / size);
	VERTEX = v;
	vec3 n = NORMAL;
	n = vec3(n.x * cos(a) - n.y * sin(a), n.x * sin(a) + n.y * cos(a), n.z);
	n = vec3(n.x, n.y * cos(b) - n.z * sin(b), n.y * sin(b) + n.z * cos(b));
	n = vec3(n.x * cos(y) + n.z * sin(y), n.y, n.z * cos(y) - n.x * sin(y));
	NORMAL = n;
}

void fragment() {
	float along = UV.y;
	float across = abs(UV.x - 0.5) * 2.0;
	// the blade: widest a third of the way along, to a point at each end, its edge in teeth
	float teeth = 0.78 + 0.22 * step(0.5, fract(along * 6.0));
	float width = pow(max(sin(PI * pow(along, 0.75)), 0.0), 0.8) * teeth;
	if (across > width) {
		discard;
	}
	ALBEDO = mix(leaf, rib, 1.0 - smoothstep(0.0, 0.10, across));
	ROUGHNESS = 0.9;
	SPECULAR = 0.1;
	EMISSION = leaf * 0.35;      // the cave's own light on it, as on the canopy's leaves: never a black speck against the sand
}
