shader_type spatial;
// CaveSandGrain -- 348b: a single grain of the cave's sand in the air (SmsCaveSandFx: the loose grains, the low sheet and the dust of
// what Petey throws up when he goes into the sand or comes out of it; its lumps are CaveSandGout). A speck that always faces the
// camera, OPAQUE, in its particle's own colour, with an uneven outline (each speck its own) and a darker underside: thrown by the
// hundred it reads as sand, not as balls or foam.
//
// | parameter | what it does                                        |
// |-----------|-----------------------------------------------------|
// | shade     | how much darker a speck's underside is (0 = flat)   |
// | rough     | how uneven its outline is (0 = a round dot)         |
// | near_gone | metres from the camera at which a speck is gone     |
// | near_whole| metres from the camera from which it is its size    |
//
// 354: a speck beside the lens was a blob (8 cm is 130 pixels of 900 half a metre from the camera): it SHRINKS AWAY as it nears the
// camera, its full size from near_whole out and nothing at near_gone, so no speck is drawn more than some 55 pixels across.
render_mode unshaded, cull_disabled, shadows_disabled;

uniform float shade : hint_range(0.0, 1.0) = 0.4;
uniform float rough : hint_range(0.0, 1.0) = 0.6;
uniform float near_gone : hint_range(0.0, 4.0) = 0.4;
uniform float near_whole : hint_range(0.1, 8.0) = 1.2;

varying float seed;

void vertex() {
	seed = float(INSTANCE_ID) * 0.618;
	mat4 facing = mat4(normalize(INV_VIEW_MATRIX[0]), normalize(INV_VIEW_MATRIX[1]), normalize(INV_VIEW_MATRIX[2]), MODEL_MATRIX[3]);
	MODELVIEW_MATRIX = VIEW_MATRIX * facing;
	// (354) its size, less the nearer its middle is to the camera
	float sized = smoothstep(near_gone, max(near_whole, near_gone + 0.01), length((VIEW_MATRIX * MODEL_MATRIX[3]).xyz));
	MODELVIEW_MATRIX = MODELVIEW_MATRIX * mat4(vec4(length(MODEL_MATRIX[0].xyz) * sized, 0.0, 0.0, 0.0), vec4(0.0, length(MODEL_MATRIX[1].xyz) * sized, 0.0, 0.0), vec4(0.0, 0.0, length(MODEL_MATRIX[2].xyz), 0.0), vec4(0.0, 0.0, 0.0, 1.0));
	MODELVIEW_NORMAL_MATRIX = mat3(MODELVIEW_MATRIX);
}

void fragment() {
	vec2 c = UV - vec2(0.5);
	float r = length(c) * 2.0;
	float ang = atan(c.y, c.x);
	float edge = 0.84 + rough * (0.12 * sin(ang * 4.0 + seed * 7.0) + 0.07 * sin(ang * 7.0 + seed * 13.0));
	if (r > edge) {
		discard;
	}
	ALBEDO = COLOR.rgb * (1.0 - shade * smoothstep(-0.25, 0.45, c.y));      // (UV.y grows downward: the underside)
}
