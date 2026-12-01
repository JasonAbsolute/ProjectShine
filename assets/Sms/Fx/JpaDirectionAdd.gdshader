// JPA's DIRECTION shape, additive (blend SRCALPHA / ONE, z test on / no write) -- JPADrawExecDirectional: a quad in WORLD space, its Y along the
// particle's direction (align_y: the Y column), every vertex at its own depth. Not the DirBillboard (JpaDirBillboardAdd.gdshader): that one is a
// view-plane quad at the particle's depth, which put a 44 m light shaft at ONE depth -- its ends over the floor and the roof, the whole of it
// over Petey when its centre was the nearer (277: "the light streaks are on top of everything").
// The quad's turn about its axis: the game fixes it by the emitter's Y axis (Z = normalize(axis x dir), X = normalize(dir x Z): parallel sheets,
// which vanish seen edge-on -- face_camera off); by default it is turned to face the camera instead, so the beam shows from every heading.
// Colour = lerp(env, prm, I) of the raw I / IA texture, alpha = A x prm.a x COLOR.a (the ESP1 fade in the colour ramp). 277: ms_wmlin_light.
shader_type spatial;
render_mode blend_add, depth_draw_never, cull_disabled, unshaded, shadows_disabled, fog_disabled;

uniform sampler2D tex : filter_linear, repeat_disable;          // raw I / IA: r = intensity, a = alpha (= I for an I texture)
uniform vec4 prm = vec4(1.0, 1.0, 1.0, 1.0);                    // colorPrm, raw 8-bit / 255
uniform vec4 env = vec4(1.0, 1.0, 1.0, 1.0);                    // colorEnv
uniform bool face_camera = true;                                // off: the game's fixed sheets (JPADraw::initParticle: the emitter's Y axis)
uniform vec3 emitter_axis_y = vec3(0.0, 1.0, 0.0);              // the emitter's Y axis in world space, for face_camera off

vec3 to_linear(vec3 c) {
	return mix(c / 12.92, pow((c + 0.055) / 1.055, vec3(2.4)), step(0.04045, c));
}

void vertex() {
	vec3 center_w = MODEL_MATRIX[3].xyz;
	vec3 dir_w = MODEL_MATRIX[1].xyz;                           // align_y: the Y column is the direction x the Y scale
	float sx = length(MODEL_MATRIX[0].xyz);
	float sy = length(dir_w);
	vec3 up_w = sy > 1e-6 ? dir_w / sy : vec3(0.0, 1.0, 0.0);
	vec3 z_w = face_camera ? CAMERA_POSITION_WORLD - center_w : cross(emitter_axis_y, up_w);
	vec3 right_w = cross(up_w, z_w);                            // across the quad: in the quad's plane, square to its axis
	right_w = length(right_w) > 1e-6 ? normalize(right_w) : normalize(INV_VIEW_MATRIX[0].xyz);
	vec3 p_w = center_w + right_w * (VERTEX.x * sx) + up_w * (VERTEX.y * sy);
	POSITION = PROJECTION_MATRIX * VIEW_MATRIX * vec4(p_w, 1.0);
}

void fragment() {
	vec4 t = texture(tex, UV);
	ALBEDO = to_linear(mix(env.rgb, prm.rgb, t.r));
	ALPHA = t.a * prm.a * COLOR.a;
}
