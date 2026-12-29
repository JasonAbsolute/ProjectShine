// SMS 313: a MARK OF LIGHT ON THE ARENA'S FLOOR, for the ultimates' tells (SmsFloorMark) -- a DISC (the big one's blast: everything inside it is
// hit), a STRIP (a lane, rim to rim) or (322) a RECTANGLE (where a picture frame lands). Drawn on a flat quad lying just over the stone, added to it; it is measured in METRES, so its edge line is as
// wide on a 40 m disc as on a 6 m lane. Nothing of it is drawn beyond the stone's edge (stone_radius), so a strip runs from rim to rim and stops.
// 326 (Jaysonn: "can you make sure all the graphics your making with the attacks look good? ... giving a little glow maybe?"): the marks were
// a flat fill inside a flat band. The line along the edge is now a LIGHT (glow): a hot line right on the edge -- the mark's outline is where it
// always was, and sharper -- with its glow dying away inward. And the painting trap's rectangle is drawn as THE FRAME'S OWN OUTLINE (frame_m):
// its bars lit a little more than the picture inside them, a finer line where the picture's edge will lie, a block with a boss at each corner.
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
uniform float glow = 1.0;                     // (326) the edge line: 0 = the flat band it was; 1 = a hot line on the edge, its glow dying away inward
uniform float frame_m = 0.0;                  // (326) a rectangle: over 0, it is drawn as a picture frame's outline, its bars this wide (metres)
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
	vec2 q = 0.5 * size_m - abs(p);           // metres in from its edges (x: from its sides; y: from its ends)
	float d;                                  // metres in from the MARK's edge
	float ends = 1.0, ch = 0.0;
	if (shape < 0.5) {
		d = 0.5 * min(size_m.x, size_m.y) - length(p);
	} else if (shape > 1.5) {
		d = min(q.x, q.y);                    // (322) a RECTANGLE: its line runs round all four edges
	} else {
		d = q.x;                              // a STRIP: its line runs along its two long edges
		ends = smoothstep(0.0, soft_m, q.y);
		if (chevron > 0.001) {
			float v = fract((p.y + abs(p.x) * 0.8 - run) / chevron_m);
			ch = chevron * smoothstep(0.0, 0.08, v) * (1.0 - smoothstep(0.35, 0.5, v));
		}
	}
	// the line along the edge: (as it was) a flat band edge_m wide, soft both sides; (326) a hot line right on the edge -- half as wide,
	// and the mark's outer edge crisper for it -- with its glow dying away inward. It lies where the mark's edge is
	float k = clamp(glow, 0.0, 1.0);
	float inside_was = smoothstep(0.0, soft_m, d), inside_now = smoothstep(0.0, 0.35 * soft_m, d);
	float inside = mix(inside_was, inside_now, k);
	float band = (1.0 - smoothstep(edge_m, edge_m + soft_m, d)) * inside_was;
	float core = (1.0 - smoothstep(edge_m * 0.5, edge_m * 0.5 + 0.7 * soft_m, d)) * inside_now;
	float halo = exp(-max(d, 0.0) / max(0.05, edge_m * 1.1)) * inside_now;
	float line = mix(band, 0.6 * core + 0.4 * halo, k);   // (no brighter on the edge than the flat band was: the light is in its shape)
	float hot = core * k;
	float f = fill * inside * (1.0 + 2.0 * ch);
	if (shape > 1.5 && frame_m > 0.01) {
		// (326) THE PICTURE FRAME's outline, in light: its bars lit a little more than the picture inside them, a finer line where the
		// picture's edge will lie, and a block at each corner (its two inner sides drawn, a boss in its middle)
		float lo = min(q.x, q.y), hi = max(q.x, q.y);
		float bars = 1.0 - smoothstep(frame_m - 0.5 * soft_m, frame_m + 0.5 * soft_m, lo);
		float block = 1.0 - smoothstep(frame_m - 0.5 * soft_m, frame_m + 0.5 * soft_m, hi);
		float w = max(0.05, edge_m * 0.3);
		float inner = exp(-abs(lo - frame_m) / w);
		float sides = exp(-abs(hi - frame_m) / w) * bars;
		float boss = (1.0 - smoothstep(frame_m * 0.2, frame_m * 0.2 + 0.6 * soft_m, length(q - vec2(frame_m * 0.5)))) * block;
		f += fill * (bars + 0.6 * block) * inside;
		line += (0.5 * inner + 0.4 * sides + 0.4 * boss) * inside;
		hot = max(hot, 0.5 * boss);
	}
	float a = (f + edge * line) * ends;
	if (stone_radius > 0.0) {
		a *= 1.0 - smoothstep(stone_radius - 0.2, stone_radius, length(world_pos.xz - stone_centre.xz));
	}
	a *= alpha * (1.0 + pulse);
	ALBEDO = mix(color.rgb, vec3(1.0), hot * 0.22) * max(1.0, a);
	ALPHA = clamp(a, 0.0, 1.0);
}
