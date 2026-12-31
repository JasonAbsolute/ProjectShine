shader_type spatial;
// CaveSpinWhirl -- SMS 357 (Jaysonn: "the spin attack should look more like hes spinning"): THE STREAKS OF A SPIN, drawn on a surface
// that goes round Petey. SmsCaveSandFx.SpinWhirl builds three of them: his leaves' SMEAR, on the surface his two leaves sweep; his
// BLUR, broad streaks of his own colours on a surface round his body and his head; and the WIND, thin pale streaks on the same
// surface a little farther out. A streak is a comet lying round the surface: a head, and a tail that thins away behind it. They
// lie in `rows` from the surface's foot to its top, `per_row` of them round each row.
// The mesh's UV: x once round, growing the way he turns; y from the surface's foot (0) to its top (1).
//
//   strength   0 = not there .. 1: how solid the streaks are and how long their tails (the game runs it with his turning)
//   tint       a streak's colour at its head                tint_tail   and at the end of its tail
//   tint_top, tint_tail_top   the same for the rows above `top_from` of the way up the surface (his head's colours over his
//              body's; top_from above 1 = one pair of colours all the way up)
//   rows       rows of streaks, foot to top                 per_row     streaks round a row (a whole number: the surface is seamless)
//   lead       where round the surface a row's heads are (turns); `stagger` sets each row that much farther round than the row
//              under it, and `scatter` (0..1) throws each row its own way on top of that
//   run        turns a second the streaks run round the SURFACE, the way he turns, each row a little faster or slower than the
//              next (0 = they stand on it: the leaves' smear, whose surface turns with him)
//   tail       how far a tail reaches toward the streak behind it at full strength (0..1)
//   thick      how thick a streak is at its head, as a part of its row's height (it thins to a third of that at its tail's end)
//   alpha      how solid a streak is at its head
//   near_gone  metres from the camera at which a streak is gone, and near_whole from which it is whole (354: nothing of the cave's
//              effects is drawn against the lens)
render_mode unshaded, cull_disabled, shadows_disabled, blend_mix, depth_draw_never;

uniform float strength : hint_range(0.0, 1.0) = 1.0;
uniform vec3 tint : source_color = vec3(0.92, 1.0, 1.0);
uniform vec3 tint_tail : source_color = vec3(0.224, 0.937, 0.969);
uniform vec3 tint_top : source_color = vec3(0.92, 1.0, 1.0);
uniform vec3 tint_tail_top : source_color = vec3(0.224, 0.937, 0.969);
uniform float top_from = 2.0;
uniform float rows = 6.0;
uniform float per_row = 2.0;
uniform float lead = 0.0;
uniform float stagger = 0.19;
uniform float scatter : hint_range(0.0, 1.0) = 1.0;
uniform float run = 1.0;
uniform float tail : hint_range(0.0, 1.0) = 0.7;
uniform float thick : hint_range(0.0, 1.0) = 0.34;
uniform float alpha : hint_range(0.0, 1.0) = 0.6;
uniform float near_gone : hint_range(0.0, 6.0) = 1.0;
uniform float near_whole : hint_range(0.1, 12.0) = 3.5;

void fragment() {
	float v = UV.y * rows;
	float row = floor(v);
	float h = fract(sin(row * 12.9898 + 4.1) * 43758.5453);          // this row's own two numbers, 0..1
	float h2 = fract(sin(row * 78.233 + 1.7) * 12345.678);
	float head = lead + row * stagger + scatter * h + run * (0.7 + 0.6 * h2) * TIME;
	// how far behind the head in front of it this point is: 0 at that head .. 1 at the next head behind it
	float behind = fract((head - UV.x) * per_row);
	float reach = max(tail * (0.35 + 0.65 * strength) * (0.75 + 0.25 * h2), 0.03);
	float along = smoothstep(0.0, 0.012, behind) * pow(clamp(1.0 - behind / reach, 0.0, 1.0), 0.75);
	float d = abs(fract(v) - 0.5) * 2.0;                             // 0 on the row's middle line .. 1 at its edge
	float w = thick * (0.33 + 0.67 * along);
	float across = 1.0 - smoothstep(w * 0.55, w, d);
	float ends = smoothstep(0.0, 0.05, UV.y) * (1.0 - smoothstep(0.95, 1.0, UV.y));
	float near = smoothstep(near_gone, max(near_whole, near_gone + 0.01), length(VERTEX));
	float top = step(top_from, (row + 0.5) / rows);                  // (a row is one colour: the row's middle says which)
	ALBEDO = mix(mix(tint_tail, tint_tail_top, top), mix(tint, tint_top, top), along);
	ALPHA = clamp(along * across * ends * near * alpha * smoothstep(0.0, 0.45, strength), 0.0, 1.0);
}
