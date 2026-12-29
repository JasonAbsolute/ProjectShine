shader_type spatial;
// CaveGlow -- a glowing bulb on the cave's wall (the Gritzy Caves have yellow ones among the vines): a ball that only gives off light,
// pale at its middle and deeper toward its edge. Bright enough to bloom.
//
// | parameter | what it does                        |
// |-----------|-------------------------------------|
// | core      | the colour at the bulb's middle     |
// | rim       | the colour toward its edge          |
// | energy    | how bright it is                    |
render_mode cull_back;

uniform vec3 core : source_color = vec3(1.0, 1.0, 0.72);
uniform vec3 rim : source_color = vec3(1.0, 0.78, 0.10);
uniform float energy : hint_range(0.0, 8.0) = 3.0;

void fragment() {
	float facing = clamp(dot(NORMAL, VIEW), 0.0, 1.0);
	ALBEDO = vec3(0.0);
	ROUGHNESS = 1.0;
	SPECULAR = 0.0;
	EMISSION = mix(rim, core, facing * facing) * energy;
}
