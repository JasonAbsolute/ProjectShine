shader_type spatial;
// CaveShaft -- a beam of light falling through a hole in the cave's roof, drawn as the DS game draws its beams: a band of lighter
// cyan laid over the picture, even across its width, with a brighter band inside it (the mesh is two cones, one inside the other).
// It is added over the picture, so it is kept faint: a strong beam turns the dark rock behind it grey. It fades on the way down,
// and it fades out close to the eye, so a beam Mario stands beside does not veil the screen. Faint streaks turn slowly round it.
//
// | parameter | what it does                                                                   |
// |-----------|--------------------------------------------------------------------------------|
// | tint      | the beam's colour                                                              |
// | strength  | how bright it is (0 = none)                                                    |
// | crisp     | 0 = a soft cone, brightest down its middle; 1 = an even band with a clean edge |
// | edge      | the soft cone: how thin its bright middle is (higher = thinner)                |
// | streak    | how much the streaks break the beam up (0 = an even beam)                      |
// | turn      | how fast the streaks turn round it (0 = still)                                 |
// | fade_from | closer to the eye than this, in metres, the beam is not drawn                  |
// | fade_to   | from this far, in metres, it is drawn in full                                  |
// | breathe   | 347: how much the beam brightens and dims on its own, as clouds pass (0 = steady) |
// | breathe_rate | 347: how fast (radians a second). Its pool on the sand does the same: keep    |
// |           | CaveSand's pool_breathe and pool_rate equal to these two                       |
// | phase     | 347: this beam's own place in that swell (set on each beam by the generator:   |
// |           | its number x 1.7, the same as its pool's)                                      |
//
// The mesh's vertex colour: red = its strength there, green = how far down the beam (0 at the roof .. 1 at the sand),
// blue = how far round the beam (0 .. 1).
render_mode blend_add, unshaded, cull_disabled, depth_draw_never, shadows_disabled, fog_disabled;

uniform vec3 tint : source_color = vec3(0.22, 0.94, 0.97);
uniform float strength : hint_range(0.0, 1.0) = 0.04;
uniform float crisp : hint_range(0.0, 1.0) = 0.5;
uniform float edge : hint_range(0.5, 6.0) = 2.6;
uniform float streak : hint_range(0.0, 1.0) = 0.5;
uniform float turn : hint_range(0.0, 1.0) = 0.05;
uniform float fade_from = 5.0;
uniform float fade_to = 20.0;
uniform float breathe : hint_range(0.0, 1.0) = 0.3;
uniform float breathe_rate = 0.5;
instance uniform float phase = 0.0;

void fragment() {
	float swell = 1.0 + breathe * (0.6 * sin(TIME * breathe_rate + phase) + 0.4 * sin(TIME * breathe_rate * 0.37 + phase * 2.3));
	float facing = abs(dot(normalize(NORMAL), normalize(VIEW)));
	float band = mix(pow(facing, edge), smoothstep(0.05, 0.50, facing), crisp);
	float down = COLOR.g;
	float round_it = COLOR.b * TAU;
	float rays = 0.55 + 0.45 * sin(round_it * 7.0 + TIME * turn * 3.0) * sin(round_it * 3.0 - TIME * turn * 2.0 + down * 2.0);
	float fade = smoothstep(0.0, 0.05, down) * (1.0 - 0.5 * down) * (1.0 - smoothstep(0.93, 1.0, down));
	float away = smoothstep(fade_from, fade_to, length(VERTEX));
	ALBEDO = tint;
	ALPHA = strength * band * fade * COLOR.r * mix(1.0, rays, streak) * away * swell;
}
