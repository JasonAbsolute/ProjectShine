shader_type spatial;
// CaveSandGout -- 348b: a lump of the cave's sand in the air (SmsCaveSandFx): the BODY of what Petey throws up.
// One quad is a lump of many grains. Packed, it is SOLID, and what shows is the sand's own speckle -- lit grains beside shaded
// ones, fine as salt -- with the lump's top in the light and its underside mostly in shadow: a heap of sand, not a flat shape.
// Its outline is uneven and CRUMBLES: the sand thins to nothing through clusters of grains and then single ones, which lie as
// they fall (no rows). As it flies it CRUMBLES AWAY: it is eaten from its outside in, its tail first; what is left of it stays
// packed and gets smaller, and at the end it is a few grains. (It does not thin evenly over its whole outline: that leaves a
// flat card of dots hanging in the air.)
// Its particle's alpha says how whole it still is (1 = packed, 0 = nothing left). Every grain is drawn or not drawn, none is
// see-through.
// The particles turn the quad to the camera; a thrown lump has its length along its flight (GPUParticles3D transform_align),
// and is a drop: thick and round at its head, drawn out, narrower and thinner behind (a long quad makes a streak of sand).
//
// | parameter | what it does                                                               |
// |-----------|----------------------------------------------------------------------------|
// | grain     | the size of a crumb at the lump's edge, in metres (its speckle is finer)   |
// | tall      | the quad's height over its width (keeps the grains even)                   |
// | tail      | how much its tail narrows and thins (0 = a round lump, 1 = a drop)         |
// | spread    | how far apart the grains have moved when the lump is nearly gone (1 = not) |
// | contrast  | how much darker a shaded grain is than a lit one                           |
// | shade     | how much of the lump's underside is in shadow (0 = evenly speckled)        |
// | near_gone | metres from the camera at which nothing of a lump is left (354, below)     |
// | near_whole| metres from the camera from which a lump is whole                          |
//
// 354: A LUMP BESIDE THE LENS. Its speckle is cells of 2.6 to 4 cm: from the distance a burst is watched from they are grains,
// but a lump that flies past within half a metre of the camera drew them 70 pixels wide, a flat chequered shape over a quarter
// of the picture (353's cages: Mario runs from the smash, the camera trails him on the cage's side, and the cage comes down
// beside it). So a lump THINS AWAY AS IT NEARS THE CAMERA, by its own crumbling: whole from near_whole out, nothing left of it
// at near_gone. At 3 m a cell is 8 pixels of a picture 900 high, at 2 m twelve and the lump is down to two fifths of its grains.
render_mode unshaded, cull_disabled, shadows_disabled;

uniform float grain : hint_range(0.01, 0.3) = 0.045;
uniform float tall : hint_range(0.5, 4.0) = 2.0;
uniform float tail : hint_range(0.0, 1.0) = 1.0;
uniform float spread : hint_range(1.0, 3.0) = 1.5;
uniform float contrast : hint_range(0.0, 1.0) = 0.5;
uniform float shade : hint_range(0.0, 1.0) = 0.45;
uniform float near_gone : hint_range(0.0, 6.0) = 1.2;
uniform float near_whole : hint_range(0.1, 12.0) = 3.0;

varying float seed;
varying float cells;      // the grains across the quad at the size it has now
varying vec2 up_q;        // the world's up in the quad's own two directions (across it, along it)

void vertex() {
	seed = fract(float(INSTANCE_ID) * 0.618) * 57.0;
	cells = max(4.0, length(MODEL_MATRIX[0].xyz) / grain);
	up_q = vec2(normalize(MODEL_MATRIX[0].xyz).y, normalize(MODEL_MATRIX[1].xyz).y);
}

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float vnoise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x), mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void fragment() {
	float whole = COLOR.a;
	float loose = 1.0 - whole;
	// where this is in the lump, counted from the quad's middle in quad widths: across it, and along its flight (head = top)
	vec2 q = vec2(UV.x - 0.5, (0.5 - UV.y) * tall);
	// its outline, a drop: its thick part is nearer its head and round (as long as it is wide), its tail takes the rest of
	// the quad and narrows; pushed in and out by a slow unevenness (each lump its own)
	float head = 0.5 * tall - 0.44;                           // its thick part's middle, measured from the quad's
	vec2 c = q - vec2(0.0, head);
	float back = clamp(-c.y / (head + 0.46 * tall), 0.0, 1.0);      // 0 from its thick part forward .. 1 at the end of its tail
	float ry = c.y > 0.0 ? c.y / 0.36 : back;
	float thin = mix(1.0, 0.55 + 0.45 * fract(seed * 0.37), tail);      // a drop is thick or thin, each its own
	float r = length(vec2(c.x / (0.40 * thin * mix(1.0, 0.45, back * tail)), ry));
	float lump = vnoise(q * 4.5 + vec2(seed, seed * 1.7));
	// how much sand there is here: 1 at its middle, 0 at its outline, less along its tail (which comes apart first)
	float dens = 1.0 - r * (0.80 + 0.45 * (1.0 - lump)) - 0.35 * back * tail;
	if (dens <= 0.0) {
		discard;
	}
	// how much of this spot is taken by grains: packed, all of it but for the crumbling edge; as it loosens the lump is eaten
	// from its outside in (where there was least sand first), the crumbling edge widens, and the last of it thins away
	float p = clamp((dens - 0.75 * loose) * (1.5 + 2.5 * whole), 0.0, 1.0) * min(1.0, whole * 4.0);
	// 354: and less of it the nearer this spot is to the camera (VERTEX is the spot as the camera sees it: its length is metres
	// from the lens), down to nothing at near_gone
	p *= smoothstep(near_gone, max(near_whole, near_gone + 0.01), length(VERTEX));
	// the grains: an uneven field a crumb in scale, counted in metres from the quad's middle (it stays put while the quad grows),
	// each lump's turned its own way, and moving apart as the lump loosens. Where the field is under p there is sand.
	float ca = cos(seed);
	float sa = sin(seed);
	vec2 g = mat2(vec2(ca, sa), vec2(-sa, ca)) * q * (cells / mix(1.0, spread, loose)) + vec2(31.0 + seed, 47.0);
	float n = 0.62 * vnoise(g) + 0.38 * vnoise(mat2(vec2(0.80, 0.60), vec2(-0.60, 0.80)) * g * 2.1 + vec2(13.3, 4.7));
	if (smoothstep(0.2, 0.8, n) > mix(-0.02, 1.02, p)) {
		discard;
	}
	// its light, grain by grain: nearly every grain of the lump's top is lit, few of its underside are. Measured from the
	// middle of its thick part, so that its top is its lit side whichever way it flies (from the quad's middle, a lump on
	// its way down, head first, was all underside)
	float light = clamp(0.55 + dot(c, up_q) * 1.6, 0.0, 1.0);
	float speck = hash(floor(g * 1.7) + vec2(seed * 3.1, 9.7));
	float lit = mix(0.95 - 1.4 * shade, 0.95, light);
	float tone = 1.0 - smoothstep(lit - 0.2, lit + 0.2, speck);
	ALBEDO = COLOR.rgb * mix(1.0 - contrast, 1.0, tone);
}
