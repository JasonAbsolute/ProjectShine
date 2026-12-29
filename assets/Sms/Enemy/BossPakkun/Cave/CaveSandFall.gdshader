shader_type spatial;
// CaveSandFall -- 347: sand running down from the lip of a hole in the cave's roof to the floor.
// The mesh (tools/cave/gen_petey_cave.gd, trickle) is one strip from the lip to the floor with BOTH points of each end on the stream's
// middle line; this shader spreads them to the camera's left and right, so the stream shows its full width from wherever it is seen.
// UV.x: 0 and 1 are the strip's two edges. UV.y: 0 at the lip .. 1 at the floor.
// The sand falls as sand does: what left the lip t seconds ago has fallen by t squared. So the gaps in the stream ride down faster and
// faster and stretch as they go: it is whole at the lip, in strands half way down and loose streaks at the bottom.
//
// | parameter    | what it does                                                                   |
// |--------------|--------------------------------------------------------------------------------|
// | sand         | the stream's colour (the cave's sand, its paler streak: #39EFF7)               |
// | pale         | its lit middle                                                                 |
// | width_top    | metres across at the lip                                                       |
// | width_bottom | metres across at the floor                                                     |
// | fullness     | how much of the stream is still sand at the floor (1 = whole all the way down)  |
// | surge        | how much it runs thicker and thinner by turns (0 = even)                       |
// | strength     | how solid the sand in it is (0 = not drawn)                                    |
// | flow         | 1 = running; 0 = stopped in mid-air                                            |
// | fall_seconds | each stream's own: how long a grain takes from the lip to the floor            |
// | phase        | each stream's own: where it is in its surges, so no two run alike              |
render_mode blend_mix, unshaded, cull_disabled, depth_draw_never, shadows_disabled, world_vertex_coords;

uniform vec3 sand : source_color = vec3(0.224, 0.937, 0.969);
uniform vec3 pale : source_color = vec3(0.78, 0.98, 1.0);
uniform float width_top = 0.34;
uniform float width_bottom = 0.85;
uniform float fullness : hint_range(0.0, 1.0) = 0.45;
uniform float surge : hint_range(0.0, 1.0) = 0.35;
uniform float strength : hint_range(0.0, 1.0) = 0.9;
uniform float flow : hint_range(0.0, 1.0) = 1.0;
instance uniform float fall_seconds = 2.9;
instance uniform float phase = 0.0;

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float vnoise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void vertex() {
	// (world_vertex_coords: VERTEX is the point's place in the world)
	vec3 to_cam = CAMERA_POSITION_WORLD - VERTEX;
	vec3 side = cross(vec3(0.0, 1.0, 0.0), to_cam);
	float len = length(side);
	side = len > 0.001 ? side / len : vec3(1.0, 0.0, 0.0);
	VERTEX += side * ((UV.x - 0.5) * mix(width_top, width_bottom, UV.y));
}

void fragment() {
	float down = UV.y;
	float across = abs(UV.x - 0.5) * 2.0;                     // 0 at the stream's middle .. 1 at the strip's edge
	float left_at = TIME * flow - sqrt(down) * fall_seconds + phase * 7.3;      // WHEN this sand left the lip: the pattern rides on that
	// it runs thicker and thinner by turns; a thin run is narrower
	float run = 1.0 - surge * (0.5 + 0.5 * sin(left_at * 1.9 + 1.3 * sin(left_at * 0.7)));
	float half_w = mix(0.62, 1.0, down) * run;                // how much of the strip the stream fills at its widest
	float in_stream = 1.0 - smoothstep(half_w * 0.55, half_w, across);
	// strands: a few columns across, each with its own gaps along the fall; and finer grain over them
	float strand = vnoise(vec2(UV.x * 4.0 + phase * 3.1, left_at * 8.0));
	float grain = vnoise(vec2(UV.x * 11.0 + 5.7, left_at * 27.0));
	float body = mix(strand, grain, 0.35);
	// whole at the lip; lower down the gaps open, most at the edges
	float gaps = (1.0 - fullness) * smoothstep(0.0, 1.0, pow(down, 0.6)) + 0.18 * across * down;
	float solid = smoothstep(gaps - 0.10, gaps + 0.10, body + 0.22 * (1.0 - down));
	float lit = (1.0 - across) * (1.0 - across);
	ALBEDO = mix(sand, pale, clamp(lit * 0.8 + (body - 0.5) * 0.5, 0.0, 1.0));
	ALPHA = strength * in_stream * solid * smoothstep(0.0, 0.012, down) * (1.0 - 0.25 * down);
}
