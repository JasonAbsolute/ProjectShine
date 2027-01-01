// SMS 272: bosspaku_end.bmd's body materials (_body2 / _kuti2 / _nuki2) -- Petey's MELT. The bmd's five TEV stages (bmd_mat_dump):
//   stage 0  REG2 = (M_mask.a [UV2] > konst0.a) ? 1 : 0       GX_TEV_COMP_GR16_GT: the DISSOLVE selector
//   stage 1  PREV = pakkun_3 x REG2                            the skin where the mask is above the threshold
//   stage 2  PREV = B_RAK_choco2 x (1 - REG2) + PREV           the choco goop where it is not
//   stage 3  REG1 = C0 (150, 150, 180) + mix(toon, COLOR0, 5/8) - 1/2      (the enemy toon form 4, scale x1)
//   stage 4  PREV = PREV + mix(REG1, the specular, 1/2) - 1/2
//   alpha = konst2.a x pakkun_3.a, alpha test GEQUAL 128 (a cutout)
// bosspaku_end.brk drives the two konst alphas over the 560-frame clip: konst0.a 0 -> 255 over frames 0..199 (the skin turns to goop from the mask's
// dark parts up), konst2.a 255 until 299 -> 0 at 329 (the body is cut away as it sinks into the puddle). SmsBossPakkun.StartEndModel / DieTick set
// threshold and body_alpha from the clip's frame. Lighting as EnemyToon.gdshaderinc (unshaded: the GX lighting is in the TEV result).
shader_type spatial;
render_mode cull_back, unshaded, fog_disabled, depth_prepass_alpha;
#include "res://assets/Sms/Enemy/EnemyToon.gdshaderinc"

uniform sampler2D choco_tex : filter_linear, repeat_enable;     // B_RAK_choco2 (texmap2, UV1)
uniform sampler2D mask_tex : filter_linear, repeat_enable;      // M_mask (texmap1, UV2): I8, read as its alpha
uniform float threshold = 0.0;                                   // konst0.a / 255: 0 = all skin, 1 = all goop
uniform float body_alpha = 1.0;                                  // konst2.a / 255: cut away under 0.5 (GEQUAL 128)
// SMS 375 (the cave's Petey, whose petals come off with his hit points): 1 = the PETAL's part of pakkun_nuki3 is cut away -- its
// lower third; the upper two are his leaves -- so that an end model whose petals are painted on has none. 0 (the default, and
// every other material that wears this shader) = nothing is cut. Set by SmsPeteyCaveBoss.EndPetalsCut on the _nuki surface only.
uniform float petal_cut = 0.0;

void vertex() {
	vec3 lit0; float lita; vec3 spec;
	enemy_light(normalize(MODELVIEW_NORMAL_MATRIX * NORMAL), normalize((VIEW_MATRIX * vec4(normalize(sun_dir), 0.0)).xyz), lit0, lita, spec);
	v_lit0 = lit0; v_lita = lita; v_spec = spec;
}

void fragment() {
	vec4 skin = texture(base_tex, UV);
	vec3 choco = texture(choco_tex, UV).rgb;
	float sel = texture(mask_tex, UV2).a > threshold ? 1.0 : 0.0;
	vec3 tex = mix(choco, skin.rgb, sel);
	vec3 toon = texture(toon_tex, v_lit0.rg).rgb;
	vec3 s0x = clamp(c0 + mix(toon, v_lit0, s0_k) - 0.5, 0.0, 1.0);
	vec3 prev = clamp(tex + mix(s0x, v_spec, 0.5) - 0.5, 0.0, 1.0);
	ALBEDO = damage_fog(to_linear(prev), VERTEX);   // 274: the hit's red fog (a no-op till the script moves it)
	ALPHA = body_alpha * skin.a;
	if (petal_cut > 0.5 && fract(UV.y) > 0.667) ALPHA = 0.0;   // 375: the petal's third of the texture
	ALPHA_SCISSOR_THRESHOLD = 0.5;
}
