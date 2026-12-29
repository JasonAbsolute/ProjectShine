shader_type spatial;
// CaveSand -- the sand of Petey's cave, in the DS game's own colours (the Gritzy Caves of Mario & Luigi: Partners in Time): bright cyan,
// broad paler streaks running across it, a few soft dimples, paler on the raised ledge, and the pale yellow round pools of light
// under the holes in the roof. The ripples and the dimples are a real relief: the cave's lights catch them.
//
// | parameter    | what it does                                                               |
// |--------------|----------------------------------------------------------------------------|
// | sand         | the sand's colour (the DS game's #10C6DE)                                  |
// | streak       | the paler streaks across it (#39EFF7)                                      |
// | streaks      | how much of the sand the streaks colour (0 = none)                         |
// | dimple       | the colour inside a dimple                                                 |
// | ledge        | the lit top of the raised ledge round the floor (#84EFFF)                  |
// | ledge_mix    | how much of that colour the ledge's sand takes                             |
// | glow         | how much of its own colour the sand gives off, so shade does not grey it   |
// | bump         | how deep the ripples and the dimples look (0 = flat)                       |
// | detail       | the relief: red and green are the slope, alpha the height                  |
// | detail_scale | how many times the relief repeats in a metre                               |
// | pools        | the pools of light, up to eight: x, z, radius, strength (0 = none);        |
// |              | written by tools/cave/gen_petey_cave.gd from the roof's holes              |
// | pool_tint    | the pools' colour (the DS game's #FFFF9C)                                  |
// | pool_glow    | how much brighter than the sand a pool's middle is                         |
// | pool_core    | how much of a pool is at full strength before it fades to its rim          |
//
// The mesh's vertex colour: red = how open the spot is (0 at the foot of a wall .. 1 open floor), blue = 1 on the raised ledge.
render_mode cull_back;

uniform vec3 sand : source_color = vec3(0.063, 0.776, 0.871);
uniform vec3 streak : source_color = vec3(0.224, 0.937, 0.969);
uniform float streaks : hint_range(0.0, 1.0) = 0.6;
uniform vec3 dimple : source_color = vec3(0.04, 0.60, 0.74);
uniform vec3 ledge : source_color = vec3(0.518, 0.937, 1.0);
uniform float ledge_mix : hint_range(0.0, 1.0) = 0.3;
uniform float glow : hint_range(0.0, 1.0) = 0.04;
uniform float bump : hint_range(0.0, 3.0) = 1.0;
uniform sampler2D detail : filter_linear_mipmap_anisotropic, repeat_enable;
uniform float detail_scale = 0.0625;
uniform vec4 pools[8];
uniform vec3 pool_tint : source_color = vec3(1.0, 1.0, 0.612);
uniform float pool_glow : hint_range(0.0, 2.0) = 0.12;
uniform float pool_core : hint_range(0.0, 0.95) = 0.6;

varying vec3 wpos;
varying vec3 wnrm;

void vertex() {
	wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	wnrm = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
}

void fragment() {
	vec2 p = wpos.xz;
	vec4 near_d = texture(detail, p * detail_scale);
	vec4 far_d = texture(detail, p.yx * (detail_scale * 0.37) + vec2(0.31, 0.57));
	vec2 slope = (near_d.xy * 2.0 - 1.0) + (far_d.yx * 2.0 - 1.0) * 0.35;
	vec3 n = normalize(normalize(wnrm) + vec3(slope.x, 0.0, slope.y) * bump);
	NORMAL = normalize((VIEW_MATRIX * vec4(n, 0.0)).xyz);

	vec3 c = mix(sand, streak, streaks * smoothstep(0.55, 0.68, far_d.a));
	c = mix(c, dimple, 1.0 - smoothstep(0.16, 0.26, near_d.a));      // only a dimple's floor lies this low in the relief
	c = mix(c, ledge, COLOR.b * ledge_mix);
	float lit = 0.0;
	for (int i = 0; i < 8; i++) {
		vec4 q = pools[i];
		float out_by = length(p - q.xy) / max(q.z, 0.001);
		lit = max(lit, q.w * (1.0 - smoothstep(pool_core, 1.0, out_by)));
	}
	ALBEDO = mix(c, pool_tint, lit);
	AO = mix(0.5, 1.0, COLOR.r);
	AO_LIGHT_AFFECT = 0.6;
	EMISSION = c * (glow * COLOR.r) + pool_tint * (lit * pool_glow);
	ROUGHNESS = 1.0;
	SPECULAR = 0.1;
}
