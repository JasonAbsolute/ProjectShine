// SMS 326: THE PAINTING TRAP's frame -- its GOLD (SmsPaintingFrame). The frame's bars are a moulding (a rope edge, a broad band, a row of
// pearls, a lip); this carves them -- the rope's twist, eggs and darts along the band, the pearls -- and lights the gold itself: by where
// the camera is, from over its shoulder, so the frame reads as gold wherever it is in the arena's low light. A glint crosses it every few
// seconds, and the picture's own light lies on its inner edge: brightest down by the picture, dying up the wall.
//   gold, trim     the gold and the brighter gold of its lights
//   inner_tint     the picture's colour (its light on the frame's inner edge)
//   carving        how deep the carving reads: 0 = smooth gold, 1 = as made
//   sheen          how bright the glint that crosses it is: 0 = none
//   half_m         the frame's half size, metres (where the glint is)
//   picture_y      how high the picture lies in the frame, metres from its middle (under 0: at its back)
// The mesh says what is what. COLOR red = a bar's carved face (its UV: metres along the bar from its middle, and across it, 0 its outer
// edge to 1 its inner). COLOR blue = a leaf or a petal (its UV: -1..1 along it, root to tip, and across it): a rib and veins are cut
// in it. Neither: plain gold (the outer wall, the corner blocks, the bosses, the pearls). COLOR green = how much of the picture's light
// lies there.
// THE COLOUR: the rematch's arena is tonemapped (ACES, RematchArenaLights.tscn), and that shows a bright unshaded gold paler and yellower
// than it is -- 0.95, 0.66, 0.16 came out a cream (217, 197, 137 on the screen). So the gold is DEEPENED here (DEEPEN) before it is lit:
// what the screen then shows is about the colour the knob has, with brown in its cuts and pale gold only on its lights.
shader_type spatial;
render_mode unshaded, cull_disabled, shadows_disabled;

uniform vec3 gold : source_color = vec3(0.95, 0.66, 0.16);
uniform vec3 trim : source_color = vec3(1.0, 0.86, 0.42);
uniform vec3 inner_tint : source_color = vec3(0.5, 0.14, 0.82);
uniform float carving = 1.0;
uniform float sheen = 1.0;
uniform vec2 half_m = vec2(5.0, 3.5);
uniform float picture_y = -0.19;

const float BAR = 0.9;
const vec3 DEEPEN = vec3(0.94, 0.6, 0.36);

varying vec3 w_pos;
varying vec3 w_nrm;
varying vec3 l_pos;
varying float m_scale;

void vertex() {
	l_pos = VERTEX;
	w_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	w_nrm = normalize((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz);
	m_scale = length(MODEL_MATRIX[0].xyz);
}

// a band's edges eased, so the carving dies away into the fillets either side of it
float band(float o, float o0, float o1) {
	return smoothstep(o0, o0 + 0.02, o) * (1.0 - smoothstep(o1 - 0.02, o1, o));
}

// the carving on a bar's face: `u` metres along it, `o` metres in from its outer edge. x: how high the gold stands just there (metres);
// y: how open it lies, 0 (the bottom of a cut) .. 1
vec2 carve(float u, float o) {
	if (o < 0.2) {
		// the rope: strands wound round the edge
		float t = abs(fract(u / 0.22 + o * 3.2) - 0.5) * 2.0;
		float s = 1.0 - t * t;
		return vec2(0.022 * s, mix(0.55, 1.0, s)) * vec2(band(o, 0.0, 0.19), 1.0);
	}
	if (o > 0.22 && o < 0.68) {
		// eggs and darts along the broad band
		float sm = (fract(u / 0.5) - 0.5) * 0.5;                  // metres from the egg's middle, along
		float t = (o - 0.45) / 0.22;                             // -1..1 across the band
		float e = 1.0 - (sm * sm) / (0.165 * 0.165) - (t * t) / (0.8 * 0.8);
		float egg = e > 0.0 ? sqrt(e) : 0.0;
		float r = sqrt((sm * sm) / (0.215 * 0.215) + (t * t) / (0.97 * 0.97));
		float shell = exp(-pow((r - 1.0) / 0.085, 2.0)) * 0.5;   // the rim round each egg
		float dw = 0.25 - abs(sm);                               // 0 on the line between two eggs
		float dart = (1.0 - smoothstep(0.0, 0.022 + 0.02 * (1.0 - t), dw)) * 0.75 * (1.0 - smoothstep(0.7, 0.95, abs(t)));
		float h = max(egg, max(shell, dart));
		return vec2(0.05 * h * band(o, 0.23, 0.67), mix(0.42, 1.0, smoothstep(0.0, 0.5, h)));
	}
	if (o > 0.71 && o < 0.87) {
		// the pearls
		float pm = (fract(u / 0.2) - 0.5) * 0.2;
		float e = 1.0 - (pm * pm) / (0.086 * 0.086);
		float p = e > 0.0 ? sqrt(e) : 0.0;
		return vec2(0.04 * p * band(o, 0.72, 0.86), mix(0.45, 1.0, smoothstep(0.0, 0.6, p)));
	}
	return vec2(0.0, 1.0);
}

void fragment() {
	vec3 N = normalize(w_nrm);
	vec3 V = normalize(CAMERA_POSITION_WORLD - w_pos);
	float carved = COLOR.r * clamp(carving, 0.0, 2.0);
	// the carving, drawn only as fine as the screen can show it (far off it fades into smooth gold)
	float u = UV.x, o = UV.y * BAR;
	float fine = 1.0 - smoothstep(0.035, 0.1, max(fwidth(u), fwidth(o)));
	vec2 c = carve(u, o);
	float h = c.x * carved * fine * m_scale;
	float open = mix(1.0, c.y, min(carved, 1.0) * fine);
	// a leaf or a petal (COLOR blue; UV: -1..1 along it, root to tip, and across it): a rib cut down its middle, veins raking back from it
	float leafy = COLOR.b * clamp(carving, 0.0, 2.0);
	float fine_leaf = 1.0 - smoothstep(0.12, 0.45, max(fwidth(UV.x), fwidth(UV.y)));
	float rib = smoothstep(0.0, 0.2, abs(UV.y));
	float vein = 0.5 + 0.5 * cos((UV.x * 2.6 - abs(UV.y) * 1.9) * 6.2832);
	h += (0.02 * rib + 0.007 * vein * rib) * leafy * fine_leaf * m_scale;
	open *= mix(1.0, mix(0.5, 1.0, rib) * mix(0.8, 1.0, vein), min(leafy, 1.0) * fine_leaf);
	// (the height's slope across the screen turned into a tilt of the normal)
	vec3 dpx = dFdx(w_pos), dpy = dFdy(w_pos);
	vec3 r1 = cross(dpy, N), r2 = cross(N, dpx);
	float det = dot(dpx, r1);
	vec3 grad = sign(det) * (dFdx(h) * r1 + dFdy(h) * r2);
	vec3 n = normalize((abs(det) + 1e-8) * N - grad);
	// the gold's own light: from over the camera's shoulder -- above, a little behind the lens and to its left
	vec3 cam_right = normalize(INV_VIEW_MATRIX[0].xyz);
	vec3 cam_back = INV_VIEW_MATRIX[2].xyz; cam_back.y = 0.0; cam_back = normalize(cam_back + vec3(0.0001, 0.0, 0.0));
	vec3 L = normalize(vec3(0.0, 0.8, 0.0) + cam_back * 0.45 - cam_right * 0.35);
	float lit = dot(n, L) * 0.5 + 0.5;
	lit *= lit;
	// the gold: brown where it turns from the light, the gold itself over most of it, a paler gold only where it faces the light
	vec3 g = gold * DEEPEN, bright = trim * DEEPEN * 1.2;
	vec3 shade = g * vec3(0.2, 0.2, 0.5);
	vec3 col = mix(shade, g, smoothstep(0.1, 0.8, lit));
	col = mix(col, bright, smoothstep(0.84, 1.0, lit) * 0.6);
	col *= mix(0.4, 1.0, open);
	// its shine: a hard light and a soft one (warm, so they show as pale gold and not as white), and the sky on its edges
	vec3 H = normalize(L + V);
	float nh = max(dot(n, H), 0.0);
	col += vec3(1.0, 0.8, 0.42) * (pow(nh, 70.0) * 0.75 + pow(nh, 14.0) * 0.07) * open;
	col += bright * pow(1.0 - max(dot(n, V), 0.0), 3.0) * 0.08;
	// the glint: a band of light crossing the frame corner to corner, then a rest
	float d = dot(l_pos.xz, normalize(vec2(1.0, 0.6)));
	float span = length(half_m) + 1.5;
	float at = mix(-span, span, clamp(fract(TIME * 0.27) / 0.45, 0.0, 1.0));
	float glint = exp(-pow((d - at) / 0.75, 2.0)) * step(fract(TIME * 0.27), 0.45);
	col += vec3(1.0, 0.85, 0.5) * glint * 0.5 * sheen * (0.35 + 0.65 * lit);
	// the picture's light on the inner edge: the gold darker down there (it is in the frame's own shadow), and the picture's colour laid
	// on it -- brightest right by the picture, dying up the wall to the lip -- breathing with the glow round the frame
	float low = 1.0 - smoothstep(picture_y, picture_y + 0.34, l_pos.y);
	float breath = 0.88 + 0.12 * sin(TIME * 2.4);
	col = col * (1.0 - COLOR.g * mix(0.45, 0.85, low)) + inner_tint * COLOR.g * mix(0.05, 0.9, low * low) * breath;
	ALBEDO = col;
}
