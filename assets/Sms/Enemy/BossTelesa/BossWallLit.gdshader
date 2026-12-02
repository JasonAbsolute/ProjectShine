// BossWallLit.gdshader -- the casino boss room's WALL lit the Godot way (SMS pass 282: KingBooFightLights). BossWall.gdshader paints the game's TEV
// as it is: unshaded, the stars-on-purple x the dark register colour (96, 73, 96), the three drifting coloured spots added -- the game's room is
// dark because its paint is. This one gives the wall the star texture's OWN colour as its ALBEDO (a deep violet-blue with gold stars; measured:
// the base texels (0.31, 0.05, 0.64), the stars (0.86, 0.72, 0.34)) and lets the scene's lights set how dark the room is -- the chandelier and the
// fill (the suns), the three real SWEEPING SPOTS (SmsCasinoLights) that stand in for the painted drifting spots, King Boo's own glow -- with two
// things of its own so the wall never goes black:
//   self_lit:  a share of its own colour as EMISSION (a floor of deep violet under the dark; 0 = lit by the lights alone)
//   star_glow: the GOLD STARS glint on their own (the texture's bright texels, over star_cut, as emission): the stars keep twinkling in the gloom.
// The painted spots (spot_strength) are still here as EMISSION (they are lights), for mixing with the real sweeps or instead of them.
//   Parameter      Default      What
//   stars_tex      -            boss_wall_stars.png (raw: display values)
//   spots_tex      -            boss_wall_spots.png (the I8 in .r)
//   albedo_tint    (1, 1, 1)    x the texture's colour as the wall's albedo
//   k0 / k1 / k2   the game's   the painted spots' colours (red, yellow, violet)
//   spot_scale     0.125        TEXMTX1..3's scale
//   spot_speed     1            x the btks' 30 frames a second
//   spot_strength  0            x the painted spot layers (282: 0 -- the real sweeps paint the wall instead; 1 = the game's)
//   brightness     1            x the painted spots
//   self_lit       0.15         the wall's own colour as emission (the floor under the dark)
//   star_glow      0.35         the gold stars' own glint
//   star_cut       0.45         the luminance a texel must beat to count as a star
//   roughness      0.85         the wall's finish (matte paint)
shader_type spatial;
render_mode blend_mix, cull_back, depth_draw_opaque;

uniform sampler2D stars_tex : filter_linear_mipmap, repeat_enable;   // raw, as BossWall.gdshader samples it: the texels are DISPLAY values
uniform sampler2D spots_tex : filter_linear_mipmap, repeat_enable;
uniform vec3 albedo_tint = vec3(1.0, 1.0, 1.0);
uniform vec3 mat_color = vec3(0.3765, 0.2863, 0.3765);              // the game's register colour: unused here (kept so the wall script's knobs land)
uniform vec3 k0 = vec3(0.4353, 0.0, 0.0941);
uniform vec3 k1 = vec3(0.3765, 0.3765, 0.0);
uniform vec3 k2 = vec3(0.0941, 0.0, 0.2824);
uniform float spot_scale = 0.125;
uniform float spot_speed = 1.0;
uniform float spot_strength = 0.0;
uniform float brightness = 1.0;
uniform float self_lit : hint_range(0.0, 2.0) = 0.15;
uniform float star_glow : hint_range(0.0, 4.0) = 0.35;
uniform float star_cut : hint_range(0.0, 1.0) = 0.45;
uniform float roughness : hint_range(0.0, 1.0) = 0.85;

vec3 to_linear(vec3 c) {
	return mix(c / 12.92, pow((c + 0.055) / 1.055, vec3(2.4)), step(0.04045, c));
}
float hump(float x) { return 0.5 - 0.5 * cos(6.2831853 * x); }
vec2 layer_uv(vec2 uv, vec2 trans) { return spot_scale * (uv - 0.5) + 0.5 + trans; }

void fragment() {
	float f = TIME * 30.0 * spot_speed;
	float p1 = fract(f / 600.0), p2 = fract(f / 850.0), p3 = fract(f / 930.0);
	vec2 t1 = vec2(-0.7 * hump(p1), 2.0 * p1);
	vec2 t2 = vec2(0.5 - 3.0 * p2, 0.8 * hump(p2));
	vec2 t3 = vec2(p3, 0.5 + hump(p3));
	vec3 tex = texture(stars_tex, UV).rgb;                                             // display values (the raw texture)
	vec3 albedo = to_linear(tex) * albedo_tint;
	float s1 = texture(spots_tex, layer_uv(UV, t1)).r;
	float s2 = texture(spots_tex, layer_uv(UV, t2)).r;
	float s3 = texture(spots_tex, layer_uv(UV, t3)).r;
	vec3 painted = clamp(spot_strength * (k0 * s1 + k1 * s2 + k2 * s3), 0.0, 1.0);    // the game's painted lights (display)
	float lum = dot(tex, vec3(0.299, 0.587, 0.114));
	float star = smoothstep(star_cut, star_cut + 0.25, lum);                          // the gold stars: the texture's bright texels
	ALBEDO = albedo;
	ROUGHNESS = roughness;
	METALLIC = 0.0;
	SPECULAR = 0.3;
	EMISSION = albedo * self_lit + to_linear(tex) * star * star_glow + to_linear(painted) * brightness;
}
