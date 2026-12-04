// SMS small-enemy toon part, opaque, two-sided (the Stu's body top and trousers: cull NONE, blend NONE, no fog). See EnemyToon.gdshaderinc.
// unshaded: the GX lighting is in the TEV result, as NpcSkin / GoobleBody do it.
shader_type spatial;
render_mode cull_disabled, unshaded, fog_disabled;
#include "res://assets/Sms/Enemy/EnemyToon.gdshaderinc"

void vertex() {
	vec3 lit0; float lita; vec3 spec;
	enemy_light(normalize(MODELVIEW_NORMAL_MATRIX * NORMAL), normalize((VIEW_MATRIX * vec4(normalize(sun_dir), 0.0)).xyz), lit0, lita, spec);
	v_lit0 = lit0; v_lita = lita; v_spec = spec;
}

void fragment() {
	ALBEDO = damage_fog(enemy_color(UV, UV2), VERTEX);   // 274: the hit's red fog (a no-op till the script moves it)
}
