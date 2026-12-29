shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, blend_mix;

// The water in FLUDD's tank (SmsTankWater.cs drives it). Drawn in the tank's own frame: the cylinder's axis is local Y, from -half_len to +half_len.
// Two passes of the one shader: surface_pass false = the body of water (the cylinder's wall, cut by the water plane), true = the surface (a disc that
// is lifted to the plane, rippled, and clipped to the tank's radius). The plane is level + tilt.x * x + tilt.y * z + the waves, so the water can lean
// when Mario accelerates and the top of the body follows the ripples exactly.
// up_sign says which end of the axis is up in the world (+1: local +Y is up, -1: local +Y is down -- FLUDD's tank bone has its axis pointing DOWN, so
// the base is at +half_len). The water is the side of the plane that is down, bubbles rise toward up: with the sign wrong the water hangs at the lid.

uniform bool surface_pass = false;
uniform float radius = 17.6;
uniform float half_len = 18.145;
uniform float up_sign = 1.0;        // +1 or -1: which way along the axis is up in the world
uniform float level = 0.0;          // the plane's height on the tank's axis
uniform vec2 tilt = vec2(0.0);      // the plane's slope along x and z
uniform float wave_amp = 0.5;       // ripple height in tank units
uniform float wave_speed = 1.0;
uniform vec4 deep_color : source_color = vec4(0.0, 0.25, 0.8, 1.0);
uniform vec4 shallow_color : source_color = vec4(0.1, 0.6, 1.0, 1.0);
uniform vec4 surface_color : source_color = vec4(0.45, 0.88, 1.0, 1.0);
uniform vec4 foam_color : source_color = vec4(0.95, 1.0, 1.0, 1.0);
uniform float body_alpha = 0.86;
uniform float surface_alpha = 0.92;
uniform float bubbles = 1.0;
uniform float streaks = 0.5;
// 318: how shiny the water is, 0..1 -- one dial for its white highlights (the web of light and the foam on the surface, the glint on the bubbles,
// the pale band under the surface, the pale edge of the body) and for how pale the surface is. 1 = the look of 290 exactly, 0 = plain water.
uniform float shine = 0.15;
// the pot's radius by height (a 1-D float texture over -half_len..+half_len), so the surface disc fits the neck and the belly alike
uniform bool has_profile = false;
uniform sampler2D profile_tex : filter_linear, repeat_disable;
uniform float profile_inset = 1.0;  // the disc stops this short of the glass

varying vec3 lp;

float rim_radius(float y) {
	if (!has_profile) return radius;
	return texture(profile_tex, vec2(clamp((y + half_len) / (2.0 * half_len), 0.0, 1.0), 0.5)).r - profile_inset;
}

float hash21(vec2 p) {
	p = fract(p * vec2(123.34, 456.21));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

float wave(vec2 p, float t) {
	return sin(p.x * 0.55 + t * 1.7) * 0.5 + sin(p.y * 0.7 - t * 1.3) * 0.35 + sin((p.x + p.y) * 0.4 + t * 2.1) * 0.25;
}

float plane_y(vec2 p, float t) {
	return level + tilt.x * p.x + tilt.y * p.y + wave(p, t) * wave_amp;
}

void vertex() {
	lp = VERTEX;
	if (surface_pass) {
		VERTEX.y = plane_y(VERTEX.xz, TIME * wave_speed);
		lp = VERTEX;
	}
}

void fragment() {
	float t = TIME * wave_speed;
	float sh = clamp(shine, 0.0, 1.0);
	// the surface's colour: its own pale colour at full shine, and nearer the water's own colour as the shine goes (a dull surface shows the water)
	vec3 surf = mix(mix(shallow_color.rgb, surface_color.rgb, 0.45), surface_color.rgb, sh);
	if (!surface_pass) {
		if (!FRONT_FACING) discard;
		float py = plane_y(lp.xz, t);
		// the water is below the plane, "below" measured the world's way along the axis
		float depth = up_sign * (py - lp.y);
		if (depth < 0.0) discard;
		float d = clamp(depth / (2.0 * half_len), 0.0, 1.0);
		vec3 col = mix(shallow_color.rgb, deep_color.rgb, smoothstep(0.0, 0.85, d));
		// slow vertical light streaks around the wall
		float ang = atan(lp.z, lp.x);
		float s = sin(ang * 5.0 + lp.y * 0.25 - TIME * 0.6) * sin(ang * 9.0 - lp.y * 0.15 + TIME * 0.45);
		col += streaks * 0.12 * s;
		// bubbles rising through the water (toward up): 16 columns round the wall so the seam lines up
		vec2 g = vec2(ang / 6.2831853 * 16.0, (up_sign * lp.y - TIME * 3.0) / 7.0 * 2.2);
		vec2 id = floor(g);
		vec2 f = fract(g) - 0.5;
		float h = hash21(id);
		vec2 off = (vec2(hash21(id + 3.1), hash21(id + 7.7)) - 0.5) * 0.45;
		float r = 0.09 + 0.09 * h;
		float b = smoothstep(r, r * 0.6, length(f - off)) * step(0.62, h);
		// (the shine sets how white a bubble is: 0.75 of the way to white at full shine, a soft pale spot without)
		col = mix(col, vec3(1.0), b * mix(0.22, 0.75, sh) * bubbles);
		// the light band under the surface and a lighter edge where the wall turns away from the eye
		float band = smoothstep(2.4, 0.0, depth);
		col = mix(col, surf, band * mix(0.25, 0.6, sh));
		float fr = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 2.0);
		col += fr * 0.22 * sh;
		ALBEDO = clamp(col, 0.0, 1.0);
		ALPHA = clamp(body_alpha + fr * 0.2 + band * 0.18 + b * 0.2 * bubbles, 0.0, 1.0);
	} else {
		float r2 = length(lp.xz);
		if (abs(lp.y) > half_len) discard;
		// the glass at this height: the pot narrows at the lid and the base
		float rmax = rim_radius(lp.y);
		if (r2 > rmax) discard;
		vec2 p = lp.xz;
		// a caustic web of light lines drifting over the surface
		float c = abs(sin(p.x * 0.35 + sin(p.y * 0.3 + t * 0.7) * 1.5)) * abs(sin(p.y * 0.35 + sin(p.x * 0.3 - t * 0.6) * 1.5));
		float web = smoothstep(0.22, 0.0, c);
		vec3 col = mix(surf, foam_color.rgb, web * 0.65 * sh);
		float rim = smoothstep(rmax - 2.6, rmax - 0.2, r2);
		col = mix(col, foam_color.rgb, rim * mix(0.2, 0.85, sh));
		ALBEDO = col;
		ALPHA = clamp(surface_alpha + rim * 0.08, 0.0, 1.0);
	}
}
