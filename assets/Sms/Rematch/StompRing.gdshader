// SMS 324: the DOUBLE STOMP's RING OF GHOST FIRE (SmsUltimateStomp). One ring-shaped mesh of unit radius is drawn twice: as a low wall of
// flames standing on the ring, and (floor_band) as a band of light lying on the floor under it. The vertices are put where the ring is
// NOW by `radius` (metres), so the flames' height and the band's width stay what they are while the ring spreads -- a scaled ring would
// grow thicker as it went. Nothing of it is drawn past the stone's edge. The flames are cloud noise read by the place on the floor, so
// they do not slide round the ring as it grows.
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;

uniform float radius = 5.0;                 // the ring's radius now, metres
uniform float height = 1.5;                 // how high the flames stand, metres
uniform float width = 1.3;                  // the band's width on the floor, metres
uniform float floor_band = 0.0;             // 1 = this is the band on the floor; 0 = the flames
uniform vec3 color_a : source_color = vec3(0.78, 1.0, 0.9);    // its bright
uniform vec3 color_b : source_color = vec3(0.08, 0.85, 0.5);   // its deep
uniform float alpha = 1.0;
uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform vec3 stone_centre = vec3(0.0);
uniform float stone_radius = 0.0;           // 0 = no edge to stop at

varying vec3 world_pos;

void vertex() {
	vec2 dir = normalize(VERTEX.xz);
	float r = radius + (floor_band > 0.5 ? (UV.y - 0.5) * width : 0.0);
	VERTEX = vec3(dir.x * max(r, 0.01), floor_band > 0.5 ? 0.0 : UV.y * height, dir.y * max(r, 0.01));
	world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	if (stone_radius > 0.5 && distance(world_pos.xz, stone_centre.xz) > stone_radius) discard;
	float a;
	vec3 col;
	if (floor_band > 0.5) {
		float v = abs(UV.y - 0.5) * 2.0;                          // 0 along its middle, 1 at its edges
		float n = texture(noise_tex, world_pos.xz * 0.13 + vec2(TIME * 0.35, -TIME * 0.2)).r;
		a = pow(1.0 - v, 1.4) * (0.55 + 0.35 * n);
		col = mix(color_b, color_a, pow(1.0 - v, 3.0));
	} else {
		vec2 base = world_pos.xz * 0.16;
		float n1 = texture(noise_tex, base + vec2(UV.y * 0.22, UV.y * 0.3 - TIME * 1.15)).r;
		float n2 = texture(noise_tex, base * 2.3 + vec2(0.37 - UV.y * 0.2, UV.y * 0.6 - TIME * 2.1)).r;
		float n = n1 * 0.62 + n2 * 0.38;
		float top = 0.55 + 0.45 * n;                              // how high the flame stands just here, of the wall's height (never under half)
		a = smoothstep(top, top - 0.36, UV.y) * (0.55 + 0.45 * n2);
		float heat = clamp(1.0 - UV.y / max(top, 0.05), 0.0, 1.0);
		col = mix(color_b, color_a, heat * heat) + vec3(1.0) * pow(heat, 5.0) * 0.45;   // white-hot at its foot
	}
	ALBEDO = col;
	ALPHA = clamp(a * alpha, 0.0, 1.0);
}
