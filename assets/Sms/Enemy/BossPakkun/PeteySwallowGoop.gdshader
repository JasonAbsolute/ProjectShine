// SMS 346: THE SWALLOW'S GOOP -- the sheet of Petey's goop that wells up over his melt's puddle and runs out over the room's floor to Mario
// (SmsPeteySwallow). One flat square over the floor; everything is drawn here, by the point's place on it (metres from the sheet's middle):
//   the RIM   radius metres out, and lobe metres further toward lobe_dir (the reach for Mario), its line wandering in and out (rim_wander) and crawling
//   the GOOP  the melt's own texture (B_RAK_choco2, the end model's splats), two layers sliding against each other, flowing outward
//   the EDGE  a dark line at the rim and a pale swell behind it (the puddle's own splats have that dark edge)
//   the SINK  where Mario sinks (sink_at, strength sink_amt 0..1): the goop swirls in round the spot, and rings of dark and pale run out from it -- quicksand
// Shaded as the melt's own splats are (see metallic below). Opaque, cut out at the rim. No mouth, no hole: Mario goes under the sheet.
shader_type spatial;
render_mode cull_disabled, depth_draw_opaque, diffuse_lambert, specular_schlick_ggx;

uniform sampler2D goop : source_color, filter_linear_mipmap, repeat_enable;
uniform float radius = 0.0;                  // the rim, metres from the middle
uniform vec2 lobe_dir = vec2(0.0, 1.0);      // the way it reaches (x, z), a unit
uniform float lobe = 0.0;                    // metres further out that way
uniform float lobe_sharp = 2.5;              // how narrow the reach is
uniform float rim_wander = 0.55;             // metres the rim's line wanders in and out
uniform float tile = 4.5;                    // metres across one repeat of the texture
uniform float time_s = 0.0;
uniform vec2 sink_at = vec2(0.0);            // where he sinks (x, z, metres from the sheet's middle)
uniform float sink_amt = 0.0;                // 0 = nothing, 1 = the strongest swirl and rings
uniform float swirl_twist = 1.5;             // radians the goop is turned by, right at him, at sink_amt 1
uniform float swirl_reach = 2.6;             // metres the swirl reaches (its fall-off length)
uniform vec3 rim_color : source_color = vec3(0.13, 0.03, 0.015);
uniform vec3 swell_color : source_color = vec3(0.16, 0.07, 0.04);
// the melt's splats (bosspaku_end.glb's _mat1) are a StandardMaterial3D with metallic 1, roughness 1, specular 0.5 on this texture: the same here, so the
// sheet and the puddle it wells out of are one goop under any light
uniform float metallic = 1.0;
uniform float roughness = 1.0;
uniform float specular = 0.5;

varying vec2 v_xz;

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}
float vnoise(vec2 p) {
	vec2 i = floor(p), f = fract(p);
	vec2 u = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

void vertex() {
	v_xz = VERTEX.xz;
}

void fragment() {
	float d = length(v_xz);
	vec2 dir = d > 1.0e-4 ? v_xz / d : vec2(0.0, 1.0);
	float toward = max(dot(dir, lobe_dir), 0.0);
	float rim = radius + lobe * pow(toward, lobe_sharp);
	// the rim's line: read on a circle (no seam), two sizes of lobe, crawling
	float w = (vnoise(dir * 2.6 + vec2(time_s * 0.35, 3.1)) - 0.5) * 2.0 + (vnoise(dir * 7.5 + vec2(11.0, -time_s * 0.8)) - 0.5) * 0.9;
	rim += w * rim_wander * smoothstep(0.3, 2.5, radius);
	float inside = rim - d;
	if (inside < 0.0) discard;
	// quicksand: the goop is turned about him, most of all close to him, so it winds in toward the spot he goes down
	vec2 q = v_xz - sink_at;
	float qd = length(q);
	float twist = sink_amt * swirl_twist * exp(-qd / max(0.1, swirl_reach));
	float cs = cos(twist), sn = sin(twist);
	vec2 p = sink_at + vec2(q.x * cs - q.y * sn, q.x * sn + q.y * cs);
	// two layers of the texture, the second turned and larger, each pushed about by a slow swell so no row of the same swirl shows from above;
	// which of the two is on top wanders over the floor
	vec2 swell_at = p * 0.11;
	vec2 push = vec2(vnoise(swell_at + vec2(time_s * 0.05, 7.3)), vnoise(swell_at + vec2(-3.9, time_s * 0.04))) - 0.5;
	vec2 uv = p / tile + push * 0.55;
	vec2 flow = dir * time_s * 0.06;
	vec2 turned = vec2(uv.x * 0.8 - uv.y * 0.6, uv.x * 0.6 + uv.y * 0.8);
	vec3 a = texture(goop, uv - flow).rgb;
	vec3 b = texture(goop, turned * 0.57 + vec2(0.37, 0.11) + flow * 0.45).rgb;
	vec3 col = mix(a, b, smoothstep(0.25, 0.75, vnoise(p * 0.19 + vec2(5.1, 1.7))));
	float swell = smoothstep(0.18, 0.5, inside) * (1.0 - smoothstep(0.5, 1.4, inside));
	col += swell_color * swell;
	// rings running out from the spot he goes down (dark troughs, pale crests), strongest near him and gone beyond a few metres
	float ring = sin(qd * 7.0 - time_s * 5.0);
	float ring_k = sink_amt * exp(-qd * 0.55) * smoothstep(0.35, 0.9, qd);
	col *= 1.0 - 0.38 * ring_k * smoothstep(0.0, 1.0, -ring);
	col += swell_color * 1.6 * ring_k * smoothstep(0.55, 1.0, ring);
	// right at him the goop is darker and wetter: the pit he is going down
	col = mix(col, rim_color * 1.4, sink_amt * (1.0 - smoothstep(0.2, 1.3, qd)) * 0.75);
	col = mix(col, rim_color, (1.0 - smoothstep(0.0, 0.2, inside)) * 0.9);
	ALBEDO = col;
	METALLIC = metallic;
	ROUGHNESS = roughness;
	SPECULAR = specular;
}
