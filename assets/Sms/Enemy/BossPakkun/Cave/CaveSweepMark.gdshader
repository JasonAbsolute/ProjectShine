shader_type spatial;
// CaveSweepMark -- SMS 353, back with 381: where one of Petey's CAGES is about to sweep the sand (SmsCaveSandFx.SweepMark). A flat sheet
// just over the cave's floor that only DARKENS what is under it, in the shape of the sweep: a slice of a ring round him, from where
// the cage starts to where it stops. Two tones: the paler part, from near his feet out to the band, is where the VINE runs low over
// the sand (it trips a Mario who is not in the air); the dark band at its rim is where the CAGE itself runs. The floor's own look,
// its pools of light and any goop lying on it show through.
// The mesh is a flat square (a QuadMesh lying on the floor, scaled by the game to twice the sweep's reach and turned to face the way
// he faces); the slice is cut out of it. Angles are in his own frame: 0 = straight ahead of him, + = to his left.
//
//   strength   0 = not there .. 1 (the game runs it up through the wind-up and down when the cage has gone by)
//   dark       the colour it darkens toward (the sand in shadow)
//   a_from     where the slice begins, radians      a_to      where it ends (a_from < a_to)
//   r_in       where the paler part begins, as a part of the reach (his own feet are inside it)
//   r_band     where the dark band begins           (the reach itself, 1, is the band's outer edge)
//   light      how dark the paler part is           deep      how dark the band is
//   soft       how soft the edges are, as a part of the reach
// (How dark: the floor's pools of light are far brighter than the picture can show -- 350's patches: 0.7 is faint on a pool, 0.85 a
// shadow, 0.95 a dark one.)
render_mode unshaded, cull_disabled, shadows_disabled, blend_mix, depth_draw_never;

uniform float strength : hint_range(0.0, 1.0) = 1.0;
uniform vec3 dark : source_color = vec3(0.01, 0.15, 0.19);
uniform float a_from = -2.0;
uniform float a_to = 0.9;
uniform float r_in : hint_range(0.0, 1.0) = 0.17;
uniform float r_band : hint_range(0.0, 1.0) = 0.66;
uniform float light : hint_range(0.0, 1.0) = 0.72;
uniform float deep : hint_range(0.0, 1.0) = 0.93;
uniform float soft : hint_range(0.001, 0.2) = 0.03;

varying vec2 lp;

void vertex() {
	lp = VERTEX.xz * 2.0;                                    // his own frame: x = his left, y = ahead of him; 1 = the reach
}

void fragment() {
	float u = length(lp);
	if (u >= 1.0 || u <= r_in - soft) discard;
	float a = atan(lp.x, lp.y);                              // 0 ahead of him, + to his left
	// how far inside the slice, measured along the ground (so its two ends are as soft as its rim, near him and far from him)
	float inside = min(a - a_from, a_to - a) * max(u, 0.05);
	float ends = smoothstep(0.0, soft, inside);
	float rim = smoothstep(1.0, 1.0 - soft, u) * smoothstep(r_in - soft, r_in, u);
	float band = smoothstep(r_band - soft, r_band + soft, u);
	// the paler part is ruled with lines running round him, the way the vine will go: it reads as a sweep, not as a shadow, and
	// the band, which is not ruled, stands out of it
	float lines = 0.66 + 0.34 * sin(u * 120.0);
	float al = mix(light * lines, deep, band) * rim * ends;
	ALBEDO = dark;
	ALPHA = clamp(al, 0.0, 0.95) * strength;
}
