// SMS 313: a MARK OF LIGHT ON THE ARENA'S FLOOR, for the ultimates' tells (SmsFloorMark) -- a DISC (the big one's blast: everything inside it is
// hit), a STRIP (a lane, rim to rim) or (322) a RECTANGLE (where a picture frame lands). Drawn on a flat quad lying just over the stone, added to it; it is measured in METRES, so its edge line is as
// wide on a 40 m disc as on a 6 m lane. Nothing of it is drawn beyond the stone's edge (stone_radius), so a strip runs from rim to rim and stops.
shader_type spatial;
render_mode unshaded, blend_add, depth_draw_never, cull_disabled, shadows_disabled;

uniform vec4 color : source_color = vec4(1.0, 0.25, 0.12, 1.0);
uniform float shape = 0.0;                    // 0 = a disc (its radius is half the quad's size), 1 = a strip (x across it, y along it), 2 = a rectangle (322)
uniform vec2 size_m = vec2(40.0, 40.0);       // the quad's size, metres
uniform float fill = 0.16;                    // how bright the inside is
uniform float edge = 0.9;                     // how bright the line along its edge is
uniform float edge_m = 0.5;                   // that line's width, metres
uniform float soft_m = 0.35;                  // how soft the edges are, metres
uniform float alpha = 1.0;                    // all of it (the fade in and out)
uniform float pulse = 0.0;                    // 0..1 brighter (the game's beat)
uniform float chevron = 0.0;                  // a strip: how strong the chevrons running along it are (0 = none)
uniform float chevron_m = 6.0;                // ...how far apart, metres
uniform float run = 0.0;                      // ...how far along they have run, metres (the game moves them the way the danger comes)
uniform vec3 stone_centre = vec3(0.0);
uniform float stone_radius = 0.0;             // over 0: nothing is drawn further than this from stone_centre (the stone's edge)
uniform float inset_radius = 0.0;             // over 0: within this of stone_centre the floor lies inset_drop lower (the arena's middle platform) ...
uniform float inset_drop = 0.0;               // ... and the mark's quad (cut fine enough for it) is let down onto it there

varying vec3 world_pos;

void vertex() {
	world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	if (inset_radius > 0.0) {
		float r = length(world_pos.xz - stone_centre.xz);
		VERTEX.y -= inset_drop * (1.0 - smoothstep(inset_radius - 0.7, inset_radius - 0.15, r));
	}
}

void fragment() {
	vec2 p = (UV - 0.5) * size_m;             // metres from the quad's middle
	float a;
	if (shape < 0.5) {
		float r = length(p);
		float big_r = 0.5 * min(size_m.x, size_m.y);
		float inside = 1.0 - smoothstep(big_r - soft_m, big_r, r);
		float line = smoothstep(big_r - edge_m - soft_m, big_r - edge_m, r) * inside;
		a = fill * inside + edge * line;
	} else if (shape > 1.5) {
		// (322) a RECTANGLE: lit inside, its line running round all four edges
		vec2 h = 0.5 * size_m;
		float d = min(h.x - abs(p.x), h.y - abs(p.y));   // metres in from the nearest edge
		float inside = smoothstep(0.0, soft_m, d);
		float line = (1.0 - smoothstep(edge_m, edge_m + soft_m, d)) * inside;
		a = fill * inside + edge * line;
	} else {
		vec2 h = 0.5 * size_m;
		float dx = h.x - abs(p.x);            // metres in from the long edges
		float inside = smoothstep(0.0, soft_m, dx);
		float line = (1.0 - smoothstep(edge_m, edge_m + soft_m, dx)) * inside;
		float ends = smoothstep(0.0, soft_m, h.y - abs(p.y));
		float ch = 0.0;
		if (chevron > 0.001) {
			float v = fract((p.y + abs(p.x) * 0.8 - run) / chevron_m);
			ch = chevron * smoothstep(0.0, 0.08, v) * (1.0 - smoothstep(0.35, 0.5, v));
		}
		a = (fill * inside * (1.0 + 2.0 * ch) + edge * line) * ends;
	}
	if (stone_radius > 0.0) {
		a *= 1.0 - smoothstep(stone_radius - 0.2, stone_radius, length(world_pos.xz - stone_centre.xz));
	}
	a *= alpha * (1.0 + pulse);
	ALBEDO = color.rgb * max(1.0, a);
	ALPHA = clamp(a, 0.0, 1.0);
}
