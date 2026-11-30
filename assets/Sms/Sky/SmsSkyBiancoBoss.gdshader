shader_type spatial;
render_mode unshaded, blend_mix, cull_disabled, depth_draw_never, skip_vertex_transform, fog_disabled;

// SMS 268: biancoBoss's sky.bmd (the inside of the big windmill looks out on Bianco's sky through the roof): two sheets --
//   mode 0  _03_sky     the dome: the vertex colours alone (the bmd's gradient), opaque
//   mode 1  _02_usugumo the thin clouds: B_cloud_dammy x the vertex colour, the bmd's texture matrix (scale 1.0547 x 5.1758, offset 0.8012, 0.4)
//           and a slow drift standing in for sky.btk's (its clock is not read yet: a knob)
// TSky follows the camera (skip_vertex_transform + the camera's world position), as every secret-course sky here does. Values from the disc's files
// where read; the sheets sampled raw and decoded to linear once (pow 2.2), the other skies' way.
uniform int mode = 0;
uniform sampler2D tex0 : filter_linear_mipmap, repeat_enable;
uniform vec2 scale0 = vec2(1.0546875, 5.1757812);
uniform vec2 offset0 = vec2(0.8012449, 0.4);
uniform vec2 drift = vec2(0.004, 0.0);     // uv a second: sky.btk's stand-in
uniform float alpha_scale = 1.0;
uniform float brightness = 1.0;

varying vec2 v_uv;
varying vec4 v_color;

void vertex() {
    vec3 relative = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz - MODEL_MATRIX[3].xyz;
    vec3 world = relative + CAMERA_POSITION_WORLD;
    VERTEX = (VIEW_MATRIX * vec4(world, 1.0)).xyz;
    NORMAL = normalize((VIEW_MATRIX * vec4((MODEL_MATRIX * vec4(NORMAL, 0.0)).xyz, 0.0)).xyz);
    v_uv = UV;
    v_color = COLOR;
}

void fragment() {
    vec3 color_value = v_color.rgb;
    float alpha_value = 1.0;
    if (mode == 1) {
        vec4 cloud = texture(tex0, v_uv * scale0 + offset0 + drift * TIME);
        color_value = cloud.rgb * v_color.rgb;
        alpha_value = cloud.a * v_color.a * alpha_scale;
    }
    ALBEDO = pow(clamp(color_value * brightness, 0.0, 1.0), vec3(2.2));
    ALPHA = clamp(alpha_value, 0.0, 1.0);
}
