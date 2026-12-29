shader_type spatial;
// CaveGlow -- a glowing bulb on the cave's wall (the Gritzy Caves have yellow ones among the vines): a ball that only gives off light,
// pale at its middle and deeper toward its edge. Bright enough to bloom.
//
// | parameter  | what it does                                                        |
// |------------|---------------------------------------------------------------------|
// | core       | the colour at the bulb's middle                                     |
// | rim        | the colour toward its edge                                          |
// | energy     | how bright it is                                                    |
// | pulse      | 347: how much it swells and fades on its own (0 = steady)           |
// | pulse_rate | 347: how fast (radians a second); each bulb is at its own place in it |
render_mode cull_back;

uniform vec3 core : source_color = vec3(1.0, 1.0, 0.72);
uniform vec3 rim : source_color = vec3(1.0, 0.78, 0.10);
uniform float energy : hint_range(0.0, 8.0) = 3.0;
uniform float pulse : hint_range(0.0, 1.0) = 0.22;
uniform float pulse_rate = 1.3;

varying float own_phase;

void vertex() {
	// a bulb is under a metre across and the bulbs stand far apart: where it is (in 6 m boxes) gives each its own phase
	vec3 w = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	own_phase = dot(floor(w / 6.0), vec3(1.3, 2.1, 0.7));
}

void fragment() {
	float facing = clamp(dot(NORMAL, VIEW), 0.0, 1.0);
	float swell = 1.0 + pulse * (0.7 * sin(TIME * pulse_rate + own_phase) + 0.3 * sin(TIME * pulse_rate * 2.7 + own_phase * 1.9));
	ALBEDO = vec3(0.0);
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	EMISSION = mix(rim, core, facing * facing) * energy * swell;
}
