// SMS 326: THE PAINTING TRAP's frame -- the soft GLOW round it (SmsPaintingFrame). A sheet lying at the frame's back, `reach` metres
// bigger than the frame all round, drawn only outside the frame's outline: a light that falls away from the frame's outer edge -- the
// gold's own colour at the edge, the picture's colour as it dies. It breathes a little. (A frame on the floor throws it on the floor.)
//   half_m       the frame's half size, metres
//   reach        how far out from the frame's edge the glow goes, metres
//   color_a      its colour at the frame's edge (the gold's bright)
//   color_b      its colour as it dies away (the picture's)
//   strength     how bright it is: 0 = none
// (The gold is deepened as PaintingFrame.gdshader's is: the arena's tonemapper shows a bright gold as a cream, and a cream light round
// the frame washed its edge out.)
shader_type spatial;
render_mode unshaded, blend_add, cull_disabled, depth_draw_never, shadows_disabled;

uniform vec2 half_m = vec2(5.0, 3.5);
uniform float reach = 1.3;
uniform vec3 color_a : source_color = vec3(1.0, 0.86, 0.42);
uniform vec3 color_b : source_color = vec3(0.5, 0.14, 0.82);
uniform float strength = 1.0;

const vec3 DEEPEN = vec3(0.94, 0.6, 0.36);

void fragment() {
	vec2 p = (UV - 0.5) * 2.0 * (half_m + reach);            // metres from the frame's middle
	vec2 q = abs(p) - half_m;
	float d = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0);  // metres outside the frame's outline (under 0: inside it)
	float k = 1.0 - clamp(d / reach, 0.0, 1.0);
	float a = k * k * k * smoothstep(-0.04, 0.02, d);         // (nothing of it inside: the picture lies lower than this sheet)
	float breath = 0.86 + 0.14 * sin(TIME * 2.4);
	ALBEDO = mix(color_b, color_a * DEEPEN, k * k);
	ALPHA = clamp(a * 0.5 * strength * breath, 0.0, 1.0);
}
