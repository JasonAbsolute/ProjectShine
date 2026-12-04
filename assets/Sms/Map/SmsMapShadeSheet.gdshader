// 275: a map's BAKED SHADE SHEET -- biancoBoss map.bmd's "shadow" and "DeatailShadow" sheets (`_ground_1(3)`, `_ground_1(4)` under the
// LightingEffects joint): flat constant-colour outlines 3 u (4 cm) over the floor, drawn after the opaque map with GX blend src SRCCLR dst
// SRCALPHA. The GX reads the DESTINATION for a SRCCLR source factor (GX_BL_DSTCLR == GX_BL_SRCCLR), so out = dst x reg + dst x reg.a =
// dst x (reg + reg.a): a MULTIPLY of the floor by the register's colour plus its alpha -- the "shadow" ring round the sun's pool, out to the
// wall: x ((0, 40, 70) + 100) / 255 = x (0.39, 0.55, 0.67), the floor darkened and turned blue; the "DeatailShadow" band inside the pool's far
// edge: x ((141, 194, 226) + 50) / 255 = x (0.75, 0.96, 1.08), a blue cast. Godot's blend_mul in the linear buffer equals the GX's display-space
// multiply ((a b)^g = a^g b^g: goop_footprint.gdshader), and it composes with whatever is under it in the frame buffer -- the band over the
// pool (SmsMapLightPool.gdshader) comes out as the game's pool x band. The factor is clamped at 1: the game's frame buffer clamps the product,
// and these sheets lie on the pool's clipped-white tiles. render_priority -49 / -48 on the materials: after the pool, before the goop rim.
shader_type spatial;
render_mode unshaded, blend_mul, depth_draw_never, cull_back, shadows_disabled, fog_disabled;

uniform vec3 reg = vec3(0.0, 0.156863, 0.27451);  // GX_TEVREG0 rgb / 255, display space
uniform float reg_a = 0.392157;                    // GX_TEVREG0 a / 255: the destination factor (GX_BL_SRCALPHA)
// `lift` raises the sheet in model units (1 u = 1 / 74.44 m) above where the bmd put it: the room's goop canvas follows map.col, whose outer
// ring is at 3 u like the sheets, and the pollution layer sits 1 cm over that -- the sheets must still draw OVER the goop (the game's
// order: the layer first, the lighting sheets after), so PeteyArena lifts them 2 u.
uniform float lift = 0.0;

vec3 to_linear(vec3 c) {
	return mix(c / 12.92, pow((c + 0.055) / 1.055, vec3(2.4)), step(0.04045, c));
}

void vertex() {
	VERTEX.y += lift;
}

void fragment() {
	ALBEDO = to_linear(clamp(reg + reg_a, 0.0, 1.0));
}
