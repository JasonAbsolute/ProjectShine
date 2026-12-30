shader_type spatial;
// CaveSandRing -- SMS 350: the wave of sand Petey's body slam sends out over the cave's floor (SmsCaveSandFx.Ring). A low ridge of sand on
// a circle whose radius the game moves: every vertex is put on that circle HERE, so the ridge keeps its own width and height however
// far it has run (a ring mesh that is scaled up gets as fat as it gets wide).
// The mesh is a strip: UV.x = once round the ring (0..1), UV.y = across it (0 = its inner foot, behind the wave .. 1 = its outer foot,
// ahead of it). It is sand: opaque, speckled, the floor's colour on its long back slope and darker on its steep front, never paler
// than the floor; its two feet are cut away where they are lowest, so it comes up out of the floor.
//
//   radius   metres: the circle its crest is on                 width    metres: foot to foot
//   height   metres: its crest (0 = it has run out)             crest    where across it the crest is (0.5 = the middle; more = a steeper front)
//   lit      the sand where the light is on it                  shade    the sand in the ridge's own shadow (its front)
//   lumps    how uneven its crest is round the ring (0 = a smooth hoop)
//   seed     turns that unevenness round (each wave lies another way)
//   grain    how strong the speckle is
// It is the FLOOR's sand heaved up, so where it crosses one of the floor's pools of light it is that pool's pale yellow, as the floor
// under it is (a ridge that stayed the sand's blue over a yellow pool read as a hoop lying on the floor). The pools are the floor's own:
//   pools, pool_tint, pool_core, pool_breathe, pool_rate    as in CaveSand.gdshader -- SmsCaveSandFx.Ring copies them from CaveSand.tres
//   pool_under   how far under the pool's own brightness the ridge stays (so that it still shows against the floor there)
render_mode unshaded, cull_disabled, shadows_disabled;

uniform float radius = 4.0;
uniform float width = 1.8;
uniform float height = 0.5;
uniform float crest : hint_range(0.3, 0.9) = 0.68;
uniform vec3 lit : source_color = vec3(0.15, 0.86, 0.92);
uniform vec3 shade : source_color = vec3(0.10, 0.58, 0.63);
uniform float lumps : hint_range(0.0, 1.0) = 0.5;
uniform float seed = 0.0;
uniform float grain : hint_range(0.0, 0.5) = 0.18;
uniform vec4 pools[8];
uniform vec3 pool_tint : source_color = vec3(1.0, 1.0, 0.612);
uniform float pool_core : hint_range(0.0, 0.95) = 0.6;
uniform float pool_breathe : hint_range(0.0, 1.0) = 0.3;
uniform float pool_rate = 0.5;
uniform float pool_under : hint_range(0.5, 1.0) = 0.86;

varying float across;
varying float rise;
varying vec2 at_floor;

void vertex() {
	float a = UV.x * TAU;
	across = UV.y;
	// uneven round its length: three waves of different counts, turned by the seed
	float lump = 1.0 + lumps * (0.5 * sin(a * 7.0 + seed) + 0.3 * sin(a * 17.0 + seed * 2.3) + 0.2 * sin(a * 31.0 + seed * 0.7));
	// its shape across: long behind, steep in front
	float p = across < crest ? smoothstep(0.0, crest, across) : 1.0 - smoothstep(crest, 1.0, across);
	rise = p;
	float r = radius + (across - crest) * width;
	VERTEX = vec3(cos(a) * r, height * p * max(lump, 0.25), sin(a) * r);
	at_floor = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xz;
}

void fragment() {
	if (rise < 0.07) discard;
	// the pool of light it is crossing, if any: the floor's own sum (CaveSand.gdshader), its breathing included
	float pool = 0.0;
	float swell_at = 1.0;
	for (int i = 0; i < 8; i++) {
		vec4 q = pools[i];
		float out_by = length(at_floor - q.xy) / max(q.z, 0.001);
		float shape = q.w * (1.0 - smoothstep(pool_core, 1.0, out_by));
		if (shape > pool) {
			float ph = float(i) * 1.7;
			swell_at = 1.0 + pool_breathe * (0.6 * sin(TIME * pool_rate + ph) + 0.4 * sin(TIME * pool_rate * 0.37 + ph * 2.3));
			pool = shape;
		}
	}
	pool *= min(swell_at, 1.0);
	vec3 top = mix(lit, pool_tint * pool_under, pool);
	vec3 dark = mix(shade, pool_tint * (pool_under * 0.7), pool);
	float front = smoothstep(crest - 0.08, crest + 0.2, across);
	// (a cell of the speckle is a few centimetres: 3000 round the ring, 60 across it)
	float g = fract(sin(dot(floor(UV * vec2(3000.0, 60.0)), vec2(12.9898, 78.233))) * 43758.5453);
	vec3 c = mix(top, dark, front * 0.9) * (1.0 - grain + 2.0 * grain * g);
	ALBEDO = min(c, top);
}
