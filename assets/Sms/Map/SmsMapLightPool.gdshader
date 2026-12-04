// 275: a map's BAKED LIGHT POOL -- biancoBoss map.bmd's "white" sheet (`_ground_1(2)` under the LightingEffects joint): the sun's pool on the
// windmill's floor, a flat outline 3 u (4 cm) over the tiles, drawn after the opaque map with GX blend src SRCCLR dst ONE. The GX reads the
// DESTINATION for a SRCCLR source factor (GX_BL_DSTCLR == GX_BL_SRCCLR), so out = dst x reg + dst = dst x (1 + reg): the floor under the sheet
// BRIGHTENED by 1 + C0 / 255 (C0 = (200, 190, 160): x 1.78 / 1.75 / 1.63), then clamped at white by the 8-bit frame buffer -- most of the pool's
// tiles clip to cream, the grout stays. Godot's blend_mul would do the multiply (goop_footprint.gdshader's way) but not the clamp, and an HDR
// x 1.8 floor under the room's glow would bloom; so this reads the OPAQUE pass (hint_screen_texture), multiplies and clamps in DISPLAY space
// (the GX's), converts back to linear once and writes the result over the pixel (ALPHA 1). It must draw FIRST among the room's blended things
// (render_priority -50 on the material: after the sky sheets at -100, before the shade sheets, the goop rim, the water, the effects): the screen
// copy holds the opaque pass alone, so a blended thing drawn before this would be written over. The pollution layer sits ABOVE the sheet (0.05 m
// over the floor) so the goop keeps its own colour over the pool, as in the game, where the layer draws after the map.
shader_type spatial;
render_mode unshaded, blend_mix, depth_draw_never, cull_back, shadows_disabled, fog_disabled;

uniform vec3 reg = vec3(0.784314, 0.745098, 0.627451);  // GX_TEVREG0 / 255, display space: the sheet's colour, the source of the blend
uniform float dst_factor = 1.0;                         // the blend's destination factor: 1 for GX_BL_ONE; the register's alpha / 255 for GX_BL_SRCALPHA
uniform sampler2D screen_tex : hint_screen_texture, filter_nearest;
// `lift` raises the sheet in model units (1 u = 1 / 74.44 m) above where the bmd put it: the room's goop canvas follows map.col, whose outer
// ring is at 3 u like the sheets, and the pollution layer sits 1 cm over that -- the sheets must still draw OVER the goop (the game's
// order: the layer first, the lighting sheets after), so PeteyArena lifts them 2 u.
uniform float lift = 0.0;

vec3 to_linear(vec3 c) {
	return mix(c / 12.92, pow((c + 0.055) / 1.055, vec3(2.4)), step(0.04045, c));
}

vec3 to_display(vec3 lin) {
	return mix(lin * 12.92, 1.055 * pow(lin, vec3(1.0 / 2.4)) - 0.055, step(0.0031308, lin));
}

void vertex() {
	VERTEX.y += lift;
}

void fragment() {
	vec3 dst = max(textureLod(screen_tex, SCREEN_UV, 0.0).rgb, vec3(0.0));
	vec3 disp = to_display(min(dst, vec3(1.0)));
	ALBEDO = to_linear(clamp(disp * (reg + dst_factor), 0.0, 1.0));
	ALPHA = 1.0;
}
