shader_type canvas_item;

// Reveals a stroke-order map as though it were being painted.
//
// The texture is not artwork in the usual sense: it's baked by
// tools/bake_stroke_order.py from a progressive-draw frame sequence, where
//     R = when that pixel was painted (0 = first stroke, 1 = last)
//     A = the finished shape
// so a single `progress` uniform walks the whole draw. That means one texture
// instead of a frame sequence, a reveal that's smooth at any speed rather than
// locked to the source frame count, and recolouring for free.

uniform vec4 paint_color : source_color = vec4(0.933, 0.016, 0.0, 1.0);
uniform float progress : hint_range(0.0, 1.0) = 0.0;

// Width of the soft leading edge, as a fraction of the whole draw. Reads as a
// wet brush tip; 0 gives a hard cut.
uniform float softness : hint_range(0.0, 0.4) = 0.06;

// 288: a thin light rim round the painted shape, rim_px wide in the map's own
// pixels (0 = none). It sits where a neighbour is painted and this pixel is
// not, at the same progress, so it grows with the stroke -- a black Boo over a
// dark photo keeps its face. PaintReveal.cs sets both from the entry.
uniform vec4 rim_color : source_color = vec4(1.0, 0.97, 0.9, 1.0);
uniform float rim_px : hint_range(0.0, 8.0) = 0.0;

// The node's own modulate, carried from the vertex: in fragment() COLOR arrives
// already multiplied by the map's alpha, which is 0 just outside the shape --
// exactly where the rim goes -- so the alpha is rebuilt from this instead.
varying vec4 v_modulate;

void vertex() {
    v_modulate = COLOR;
}

// How much of a map sample `t` is painted by progress `p`. (The sample is taken
// at the call: a built-in sampler like TEXTURE cannot be passed to a function.)
float painted(vec4 t, float p) {
    return t.a * (1.0 - smoothstep(p - softness, p, t.r));
}

void fragment() {
    // Run the window slightly past 1 so the last-painted pixels are fully in by
    // progress = 1. Without this the soft edge leaves them permanently
    // half-drawn, the same way a wipe leaves a lingering line.
    float p = progress * (1.0 + softness);
    float fill = painted(texture(TEXTURE, UV), p);

    float fa = fill * paint_color.a;
    vec3 rgb = paint_color.rgb;
    float a = fa;
    if (rim_px > 0.0) {
        // the painted coverage round this pixel: eight taps a rim's width out
        vec2 d = TEXTURE_PIXEL_SIZE * rim_px;
        float near = 0.0;
        near = max(near, painted(texture(TEXTURE, UV + vec2( d.x, 0.0)), p));
        near = max(near, painted(texture(TEXTURE, UV + vec2(-d.x, 0.0)), p));
        near = max(near, painted(texture(TEXTURE, UV + vec2(0.0,  d.y)), p));
        near = max(near, painted(texture(TEXTURE, UV + vec2(0.0, -d.y)), p));
        near = max(near, painted(texture(TEXTURE, UV + vec2( d.x,  d.y) * 0.7071), p));
        near = max(near, painted(texture(TEXTURE, UV + vec2(-d.x,  d.y) * 0.7071), p));
        near = max(near, painted(texture(TEXTURE, UV + vec2( d.x, -d.y) * 0.7071), p));
        near = max(near, painted(texture(TEXTURE, UV + vec2(-d.x, -d.y) * 0.7071), p));
        // the rim only where the fill is not: paint over rim
        float ra = clamp(near - fill, 0.0, 1.0) * rim_color.a * (1.0 - fa);
        a = fa + ra;
        if (a > 0.0001)
            rgb = (paint_color.rgb * fa + rim_color.rgb * ra) / a;
    }

    COLOR = vec4(rgb, a * v_modulate.a);
}
