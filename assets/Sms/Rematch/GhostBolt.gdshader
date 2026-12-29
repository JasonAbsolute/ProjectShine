// SMS pass 320: A BOLT OF GHOST LIGHTNING out of the sky onto a spot of the floor (the duo's BOLTS, SmsUltimateBolts). A tall quad -- two of them,
// crossed, so it is seen from any side -- standing on the spot. The shock's bolt sheet (P_ms_biri_l1, white with its alpha: the ghost lightning's
// own) runs UP it, shoved sideways, flipped and re-rolled `jitter_hz` times a second by a hash of the time so the bolt jumps about, waving up its
// length; a second, wider layer behind; the lightning's two colours by the bolt's brightness, whitened at its core; a hot foot where it lands; faded
// out toward the sky, and to nothing at the quad's two sides. Additive, two-sided.
//   color_a / color_b   its bright and its deep colour (the ghost lightning's yellow and orange)
//   stretch             how many times the sheet's streak repeats up the bolt
//   jitter_hz, wave     how often it is re-rolled, and how far it waves sideways
//   intensity           how bright
//   column_glow         how strong the faint column of light about it is (0 = the jagged bolt alone)
//   alpha               all of it: 1 as it lands, down to 0 as it dies away (the game runs it)
//   seed                each bolt's own, so no two jump alike
shader_type spatial;
render_mode blend_add, depth_draw_never, cull_disabled, unshaded, shadows_disabled, fog_disabled;

uniform sampler2D bolt_tex : filter_linear, repeat_enable;
uniform vec3 color_a : source_color = vec3(1.0, 0.95, 0.5);
uniform vec3 color_b : source_color = vec3(1.0, 0.62, 0.1);
uniform float stretch = 3.0;
uniform float jitter_hz = 24.0;
uniform float wave = 0.1;
uniform float intensity : hint_range(0.0, 4.0) = 2.6;
uniform float column_glow : hint_range(0.0, 1.0) = 0.28;
uniform float alpha : hint_range(0.0, 1.0) = 1.0;
uniform float seed = 0.0;

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7)) + seed * 17.0) * 43758.5453);
}

void fragment() {
	float t = floor(TIME * jitter_hz);
	float h1 = hash(vec2(1.0, t)), h2 = hash(vec2(101.0, t)), h3 = hash(vec2(201.0, t));
	float up = 1.0 - UV.y;                                                              // 0 at the floor, 1 at the sky
	float x = UV.x + (h1 - 0.5) * 0.22 + wave * sin(up * 22.0 + t * 1.7);               // shoved sideways and waving up its length
	if (h2 > 0.5) x = 1.0 - x;                                                          // or flipped
	float y = up * stretch * (0.8 + 0.4 * h3) + h1 * 0.3;                               // stretched and slid along its length
	float a = texture(bolt_tex, vec2(x, y)).a;                                          // the sheet upright: its streak runs up the bolt
	float a2 = texture(bolt_tex, vec2(fract(UV.x * 0.5 + h3), up * 1.3 + t * 0.07)).a * 0.5;   // a second, wider layer behind
	float bolt = max(a, a2);
	float side = smoothstep(0.0, 0.18, UV.x) * (1.0 - smoothstep(0.82, 1.0, UV.x));     // nothing at the quad's two sides
	float sky = 1.0 - smoothstep(0.65, 1.0, up);                                        // it comes down out of nothing
	float foot = exp(-up * 16.0) * 1.4 * side;                                          // the hot foot where it lands
	float column = exp(-pow((UV.x - 0.5) * 5.5, 2.0)) * column_glow * sky;              // the faint column of light it stands in
	vec3 ramp = mix(color_b, color_a, clamp(bolt * 1.5, 0.0, 1.0));
	vec3 c = (mix(ramp, vec3(1.0), 0.4 * bolt) * bolt * side * sky + ramp * (foot + column)) * intensity;
	ALBEDO = c * alpha;
	ALPHA = clamp((bolt * side * sky * 0.95 + foot + column) * alpha, 0.0, 1.0);
}
