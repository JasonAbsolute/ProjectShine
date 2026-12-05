// Mario's damage fog -- the surfaces whose StandardMaterial3D has transparency ALPHA SCISSOR and back-face culling (298: the body's OPEN
// hands, _mat_head(5) / (6); Mario.cs hides them with a zero albedo alpha while a fist or grip model is on the hand bone). An opaque draw
// that discards under the threshold: fogged in the opaque pass like the rest of him, depth written. See MarioFog.gdshaderinc.
shader_type spatial;
render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley, specular_schlick_ggx;
#define MARIO_FOG_SCISSOR
#include "res://assets/Sms/Fx/MarioFog.gdshaderinc"
