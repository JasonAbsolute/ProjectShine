// SMS 322: THE PAINTING TRAP's picture -- what is in King Boo's gold frame (SmsUltimatePainting): the purple fire of Luigi's Mansion's
// portraits (its own noise, lm_gaku_fire01), wound about the picture's middle and turning, brighter toward the middle and dark under the
// frame's lip. `flash` whitens it the moment it catches Mario. Seen from both sides: the frame is held up before it is thrown.
shader_type spatial;
render_mode unshaded, cull_disabled, shadows_disabled;

uniform sampler2D noise_tex : repeat_enable, filter_linear_mipmap;
uniform vec3 tint : source_color = vec3(0.5, 0.14, 0.82);   // the fire's colour (the dark behind it and its bright tongues are made from it)
uniform vec2 size_m = vec2(8.2, 5.2);                       // the picture's size, metres
uniform float glow = 1.0;                                   // how bright it is
uniform float turn = 0.2;                                   // how fast it turns, turns a second
uniform float flash = 0.0;                                  // 0..1: whitened (it has him)

void fragment() {
	vec2 p = (UV - 0.5) * size_m;                           // metres from the picture's middle
	float half_diag = 0.5 * length(size_m);
	float r = length(p) / half_diag;                        // 0 at the middle, 1 at the corners
	// the fire wound about the middle: the nearer the middle, the further round it has turned
	float w = TIME * turn * 6.2832 + (1.0 - r) * (1.0 - r) * 5.0;
	vec2 q = vec2(p.x * cos(w) - p.y * sin(w), p.x * sin(w) + p.y * cos(w)) / half_diag;
	float n1 = texture(noise_tex, q * 0.85 + vec2(0.0, TIME * 0.05)).r;
	float n2 = texture(noise_tex, q * 1.9 - vec2(TIME * 0.04, TIME * 0.09) + 0.37).r;
	float f = n1 * 0.62 + n2 * 0.38 + (1.0 - smoothstep(0.0, 0.7, r)) * 0.22;
	vec3 c = mix(tint * 0.16, tint, smoothstep(0.3, 0.62, f));
	c = mix(c, mix(tint, vec3(1.0), 0.55), smoothstep(0.66, 0.92, f));
	// darker under the frame's lip
	vec2 e = 0.5 * size_m - abs(p);
	c *= mix(0.3, 1.0, smoothstep(0.0, 0.8, min(e.x, e.y)));
	ALBEDO = mix(c * glow, vec3(1.0, 0.94, 0.78), clamp(flash, 0.0, 1.0));
}
