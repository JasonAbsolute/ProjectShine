shader_type spatial;
// CaveMote -- a speck of dust drifting in one of the cave's beams of light: a soft dot that always faces the camera, added over the
// picture. Worn by the particles of the beams (GPUParticles3D "Motes").
//
// | parameter | what it does                    |
// |-----------|---------------------------------|
// | tint      | the specks' colour              |
// | strength  | how bright a speck is           |
render_mode blend_add, unshaded, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

uniform vec3 tint : source_color = vec3(1.0, 1.0, 0.80);
uniform float strength : hint_range(0.0, 2.0) = 0.6;

void vertex() {
	mat4 facing = mat4(normalize(INV_VIEW_MATRIX[0]), normalize(INV_VIEW_MATRIX[1]), normalize(INV_VIEW_MATRIX[2]), MODEL_MATRIX[3]);
	MODELVIEW_MATRIX = VIEW_MATRIX * facing;
	MODELVIEW_MATRIX = MODELVIEW_MATRIX * mat4(vec4(length(MODEL_MATRIX[0].xyz), 0.0, 0.0, 0.0), vec4(0.0, length(MODEL_MATRIX[1].xyz), 0.0, 0.0), vec4(0.0, 0.0, length(MODEL_MATRIX[2].xyz), 0.0), vec4(0.0, 0.0, 0.0, 1.0));
	MODELVIEW_NORMAL_MATRIX = mat3(MODELVIEW_MATRIX);
}

void fragment() {
	float out_by = length(UV - vec2(0.5)) * 2.0;
	float dot_shape = 1.0 - smoothstep(0.0, 1.0, out_by);
	ALBEDO = tint * COLOR.rgb;
	ALPHA = dot_shape * dot_shape * COLOR.a * strength;
}
