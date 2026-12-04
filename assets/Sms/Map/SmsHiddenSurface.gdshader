shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;

// SMS 279: a surface that is NOT DRAWN. For a painted shadow sheet (dolpic's kage and underpass decals: the game's shadows, painted on) in a
// scene lit by a real sun, when the sheet is one surface of a mesh whose other surfaces stay -- a MeshInstance3D has no per-surface visible
// flag, but a surface_material_override can be this. Every vertex is sent to one point outside the clip volume, so every triangle is clipped
// before rasterisation: no pixels, no depth, no shadow (the shadow pass runs the same vertex function). Costs the vertex shader and nothing else.
// Knobs: none. To show the sheet again, clear the override.

void vertex() {
	POSITION = vec4(2.0, 2.0, 2.0, 1.0);
}

void fragment() {
	discard;
}
