shader_type spatial;
// CaveRock -- the rock, the trunks, the vines, the leaves and the stone of Petey's cave, painted the way the Gritzy Caves of
// Mario & Luigi: Partners in Time are drawn: flat tones (a dark crease, the surface's own colour, a pale stripe where the light
// falls full on) over smooth forms. One shader, worn with different colours by each kind of piece.
// The cave lights its rock itself, from its middle ("wash"): a fold's or a trunk's front is lit whatever the camera, as in the
// DS picture. That light is this shader's own: it reaches no sand and no character. The scene's lights add to it, in the same steps.
//
// | parameter    | what it does                                                                  |
// |--------------|-------------------------------------------------------------------------------|
// | dark         | the creases                                                                   |
// | mid          | the surface's own colour                                                      |
// | pale         | the paler pieces (each piece's share of it is in its mesh)                    |
// | shine        | the pale stripe where the light falls full on, the edge light and the glint   |
// | paint        | 0 = lit smoothly; 1 = lit in flat steps, like the DS picture                  |
// | wash         | how strong the light from the cave's middle is (0 = none)                     |
// | wash_height  | how high over the floor that light sits, in metres                            |
// | stripe       | how strong the pale stripe is (0 = none)                                      |
// | rim          | the pale light along edges seen side on (0 = none)                            |
// | outline      | the dark line drawn round a piece, as the DS picture outlines its trunks (0 = none) |
// | line_width   | how wide that line is: its share of the piece's half width                    |
// | ink          | that line's colour                                                            |
// | gloss        | how strong the wet glint under the scene's lights is (0 = dry)                |
// | top_shade    | how dark the top of the cave gets (0 = as bright as the bottom)               |
// | bump         | how deep the fine grooves look (0 = smooth)                                   |
// | detail       | the grooves: red and green are the slope, alpha the height                    |
// | detail_scale | how many times the grooves repeat in a metre                                  |
// | glow_color   | the light of an opening in the wall, or of a hole in the roof, at its edge    |
// | glow_core    | that light at its middle                                                      |
// | glow         | how bright that light is                                                      |
// | glow_shimmer | 347: how much that light wavers, as daylight does through leaves (0 = steady) |
// | sway         | 347: metres a free end swings in the cave's slow draught (0 = still: the rock)|
// | sway_rate    | 347: swings a second                                                          |
// | flutter      | 347: metres a leaf's tip shivers on top of that (0 = none)                    |
//
// 347, the sway: on a piece with sway over 0 the mesh's BLUE is not an opening's light but each point's share of the sway -- up to
// 0.5 the slow swing (0.5 = in full), over 0.5 the quick flutter as well (1 = in full). Give such a piece glow 0. A leaf's foot has
// its vine's share, so both move as one: the vine and its leaves must wear the same sway and sway_rate.
//
// The mesh's vertex colour: red = how open the spot is (0 deep in a crease .. 1 open), green = how high in the cave (0 floor .. 1 roof),
// blue = an opening's light (0 none, 0.6 its edge colour in full, 1 its middle), alpha = how much of the paler colour the piece takes.
render_mode cull_back;

uniform vec3 dark : source_color = vec3(0.0, 0.13, 0.094);
uniform vec3 mid : source_color = vec3(0.031, 0.322, 0.259);
uniform vec3 pale : source_color = vec3(0.0, 0.42, 0.353);
uniform vec3 shine : source_color = vec3(0.094, 0.58, 0.47);
uniform float paint : hint_range(0.0, 1.0) = 0.8;
uniform float wash : hint_range(0.0, 2.0) = 0.5;
uniform float wash_height = 8.0;
uniform float stripe : hint_range(0.0, 1.0) = 0.25;
uniform float rim : hint_range(0.0, 2.0) = 0.25;
uniform float outline : hint_range(0.0, 1.0) = 0.0;
uniform float line_width : hint_range(0.01, 0.4) = 0.09;
uniform vec3 ink : source_color = vec3(0.0, 0.094, 0.094);
uniform float gloss : hint_range(0.0, 4.0) = 0.15;
uniform float top_shade : hint_range(0.0, 1.0) = 0.6;
uniform float bump : hint_range(0.0, 3.0) = 0.5;
uniform sampler2D detail : filter_linear_mipmap_anisotropic, repeat_enable;
uniform float detail_scale = 0.125;
uniform vec3 glow_color : source_color = vec3(0.031, 0.549, 0.647);
uniform vec3 glow_core : source_color = vec3(0.39, 0.87, 0.97);
uniform float glow = 1.0;
uniform float glow_shimmer : hint_range(0.0, 1.0) = 0.0;
uniform float sway : hint_range(0.0, 2.0) = 0.0;
uniform float sway_rate : hint_range(0.0, 2.0) = 0.16;
uniform float flutter : hint_range(0.0, 1.0) = 0.0;

varying vec3 wpos;
varying vec3 wnrm;

void vertex() {
	// (the grooves and the wash are laid on by where a point RESTS, so they do not swim over a piece that sways)
	wpos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	wnrm = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	if (sway > 0.0) {
		float t = TIME * sway_rate * TAU;
		float slow = min(COLOR.b, 0.5) * 2.0;
		float quick = max(COLOR.b - 0.5, 0.0) * 2.0;
		// the draught: two swings of different pace, their phase running across the cave so that neighbours do not move as one
		vec3 d = vec3(sin(t + wpos.x * 0.11 + wpos.z * 0.07) + 0.5 * sin(t * 1.7 + wpos.z * 0.19),
			0.3 * sin(t * 1.3 + wpos.x * 0.13),
			cos(t * 0.8 + wpos.z * 0.09 - wpos.x * 0.05) + 0.5 * sin(t * 2.1 + wpos.x * 0.17));
		vec3 f = vec3(sin(t * 9.0 + wpos.x * 1.9 + wpos.y * 1.3), 0.6 * sin(t * 11.0 + wpos.z * 2.3), cos(t * 8.0 + wpos.y * 1.7 + wpos.z * 1.1));
		VERTEX += d * (sway * slow) + f * (flutter * quick);
	}
}

void fragment() {
	// the grooves, laid on from three sides so they need no unwrapping; they run up and down on anything upright
	vec3 wn = normalize(wnrm);
	vec3 bw = pow(abs(wn), vec3(4.0));
	bw /= (bw.x + bw.y + bw.z);
	vec4 sx = texture(detail, wpos.zy * detail_scale);
	vec4 sy = texture(detail, wpos.xz * detail_scale);
	vec4 sz = texture(detail, wpos.xy * detail_scale);
	float h = sx.a * bw.x + sy.a * bw.y + sz.a * bw.z;
	vec3 tx = sx.xyz * 2.0 - 1.0;
	vec3 ty = sy.xyz * 2.0 - 1.0;
	vec3 tz = sz.xyz * 2.0 - 1.0;
	tx.xy *= bump;
	ty.xy *= bump;
	tz.xy *= bump;
	tx = vec3(tx.xy + wn.zy, abs(tx.z) * wn.x);
	ty = vec3(ty.xy + wn.xz, abs(ty.z) * wn.y);
	tz = vec3(tz.xy + wn.xy, abs(tz.z) * wn.z);
	vec3 n = normalize(tx.zyx * bw.x + ty.xzy * bw.y + tz.xyz * bw.z);
	NORMAL = normalize((VIEW_MATRIX * vec4(n, 0.0)).xyz);

	float open = COLOR.r;
	float up = smoothstep(0.40, 0.90, COLOR.g);
	float shade = 1.0 - top_shade * up;
	vec3 c = mix(dark, mid, smoothstep(0.15, 0.75, open * 0.8 + h * 0.3));
	c = mix(c, pale, COLOR.a * 0.5) * shade;
	// the dark line round the piece: where its smooth form (the grooves left out) turns away from the eye
	vec3 form = normalize((VIEW_MATRIX * vec4(wn, 0.0)).xyz);
	float turned = clamp(dot(form, VIEW), 0.0, 1.0);
	float across = sqrt(1.0 - turned * turned);      // 0 at a round piece's middle .. 1 at its outline
	float inked = smoothstep(1.0 - line_width * 1.35, 1.0 - line_width * 0.65, across) * outline;
	c = mix(c, ink, inked);
	ALBEDO = c;
	AO = mix(0.4, 1.0, open);
	AO_LIGHT_AFFECT = 0.5;
	ROUGHNESS = 0.8;
	SPECULAR = 0.2;

	// the light from the cave's middle, in the same flat steps as the scene's lights
	vec3 to_mid = normalize(vec3(-wpos.x, wash_height - wpos.y, -wpos.z));
	float wl = dot(n, to_mid);
	float w1 = smoothstep(0.08, 0.20, wl);
	float w2 = smoothstep(0.80, 0.92, wl);
	float wlit = mix(clamp(wl, 0.0, 1.0), w1 * 0.6 + w2 * 0.4, paint);
	float side = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 3.0);
	float waver = 1.0 + glow_shimmer * (0.6 * sin(TIME * 0.9 + wpos.y * 0.35 + atan(wpos.z, wpos.x) * 5.0) + 0.4 * sin(TIME * 2.3 + wpos.y * 0.9 - atan(wpos.z, wpos.x) * 9.0));
	vec3 opening = mix(glow_color, glow_core, smoothstep(0.6, 1.0, COLOR.b)) * (smoothstep(0.0, 0.6, COLOR.b) * glow * waver);
	EMISSION = c * (wash * wlit) + shine * (shade * open * (1.0 - inked) * (w2 * stripe + side * rim)) + opening;
}

void light() {
	float ndl = dot(NORMAL, LIGHT);
	float l1 = smoothstep(0.10, 0.22, ndl);
	float l2 = smoothstep(0.80, 0.92, ndl);
	float lit = mix(clamp(ndl, 0.0, 1.0), l1 * 0.6 + l2 * 0.4, paint);
	DIFFUSE_LIGHT += LIGHT_COLOR * ATTENUATION * lit / PI;
	vec3 half_way = normalize(VIEW + LIGHT);
	float glint = pow(clamp(dot(NORMAL, half_way), 0.0, 1.0), 16.0) * l1;
	SPECULAR_LIGHT += LIGHT_COLOR * ATTENUATION * shine * (glint * gloss) / PI;
}
