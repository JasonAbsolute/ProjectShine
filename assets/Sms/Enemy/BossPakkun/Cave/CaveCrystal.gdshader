shader_type spatial;
// CaveCrystal -- the pale cyan crystals that stand on the ledge of Petey's cave (the Gritzy Caves have them behind the fighters):
// flat faces, a deep colour at the foot, pale at the tip and along edges seen side on, glowing a little of their own.
//
// | parameter | what it does                                   |
// |-----------|------------------------------------------------|
// | deep      | the colour at a crystal's foot                 |
// | pale      | the colour at its tip (the DS game's #84EFFF)  |
// | glow      | how much light of its own it gives off         |
//
// The mesh's vertex colour: green = how far up the crystal (0 foot .. 1 tip).
render_mode cull_back;

uniform vec3 deep : source_color = vec3(0.04, 0.50, 0.66);
uniform vec3 pale : source_color = vec3(0.52, 0.94, 1.0);
uniform float glow : hint_range(0.0, 3.0) = 0.8;

void fragment() {
	float side = pow(1.0 - clamp(dot(NORMAL, VIEW), 0.0, 1.0), 2.0);
	vec3 c = mix(deep, pale, clamp(COLOR.g * 0.8 + side * 0.6, 0.0, 1.0));
	ALBEDO = c;
	ROUGHNESS = 0.15;
	SPECULAR = 0.8;
	EMISSION = c * glow * (0.35 + 0.65 * COLOR.g) + vec3(side * 0.25);
}
