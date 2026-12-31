shader_type spatial;
// CaveSandWhirl -- SMS 352: the sand running in to Petey's open mouth, his PIT (SmsCaveSandFx.Whirl). A flat disc just over the cave's
// floor that only DARKENS what is under it: arms of darker sand winding in to the middle, turning and running inward, loose grains
// running in along them, and the whole of it darker the nearer the mouth -- the sand going down. The floor's own look, its pools of
// light and any goop lying on it show through. Its RIM is where the pull begins: the arms start there at once, at full strength.
// The mesh is a flat square (a QuadMesh lying on the floor, scaled by the game to twice the pit's radius); the disc is cut out of it.
//
//   strength   0 = not there .. 1 (the game runs it up as the pit opens and down as it closes)
//   dark       the colour it darkens toward (the sand in shadow)
//   arms       how many arms wind in (a whole number: the disc is seamless)
//   wind       how tightly they wind                    flow    how fast they turn and run inward (turns a second)
//   deep       how dark it gets at the mouth            streak  how dark an arm is at the rim
//   grain      how strong the running speckle is
// (How dark: the floor's pools of light are far brighter than the picture can show -- 350's patches: 0.7 is faint on a pool, 0.85 a
// shadow, 0.95 a dark one, and on plain sand 0.95 is still a dark teal, not a hole.)
render_mode unshaded, cull_disabled, shadows_disabled, blend_mix, depth_draw_never;

uniform float strength : hint_range(0.0, 1.0) = 1.0;
uniform vec3 dark : source_color = vec3(0.01, 0.15, 0.19);
uniform float arms = 5.0;
uniform float wind = 2.4;
uniform float flow = 0.8;
uniform float deep : hint_range(0.0, 1.0) = 0.9;
uniform float streak : hint_range(0.0, 1.0) = 0.85;
uniform float grain : hint_range(0.0, 1.0) = 0.25;

void fragment() {
	vec2 p = (UV - 0.5) * 2.0;
	float u = length(p);
	if (u >= 1.0) discard;
	float a = atan(p.y, p.x) / TAU;                          // once round: -0.5 .. 0.5
	float lu = log(u + 0.05);
	// the arms: where the phase is the same, time takes it inward and round
	float band = sin(TAU * (arms * a + wind * lu + flow * TIME));
	float arm = smoothstep(0.05, 0.85, band * 0.5 + 0.5);
	// how far down the sand has gone: nothing at the rim, all the way at the mouth
	float down = 1.0 - u;
	down = down * down * (3.0 - 2.0 * down);
	// loose grains, longer along the way in than across it, running in with the arms
	// (cells of a few centimetres: at 900 round and 60 inward they showed as a grid of blocks in the picture)
	vec2 cell = floor(vec2(a * 2400.0, lu * 150.0 + flow * 55.0 * TIME));
	float g = fract(sin(dot(cell, vec2(12.9898, 78.233))) * 43758.5453);
	float edge = smoothstep(1.0, 0.94, u);
	float between = deep * down;                             // between two arms: only as dark as it is deep there
	float in_arm = max(between, streak + (deep - streak) * down);
	float al = edge * mix(between, in_arm, arm);
	al *= mix(1.0, 0.6 + 0.8 * g, grain);
	ALBEDO = dark;
	ALPHA = clamp(al, 0.0, 0.95) * strength;
}
