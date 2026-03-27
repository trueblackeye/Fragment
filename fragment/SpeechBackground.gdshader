shader_type canvas_item;

// Offsets per corner in UV space (0.0 = no change, 0.1 = shift 10% of texture size)
uniform vec2 offset_tl = vec2(0.0, 0.0); // Top-Left
uniform vec2 offset_tr = vec2(0.0, 0.0); // Top-Right
uniform vec2 offset_bl = vec2(0.0, 0.0); // Bottom-Left
uniform vec2 offset_br = vec2(0.0, 0.0); // Bottom-Right
uniform bool stretch=false;
uniform vec4 fill_color : source_color = vec4(1.0, 1.0, 1.0, 1.0);
uniform float edge_smoothness = 0.005; // Soften edges (0 = hard, 0.01 = soft)
uniform sampler2D albedo_texture : source_color;
// Signed distance from point p to the LEFT side of edge a->b
float edge_signed(vec2 p, vec2 a, vec2 b) {
    vec2 ab = b - a;
    vec2 ap = p - a;
    return (ab.x * ap.y - ab.y * ap.x) / length(ab);
}

void fragment() {
    vec2 uv = UV;

    // Build the 4 corners from base positions + offsets
    vec2 tl = vec2(0.0, 0.0) + offset_tl;
    vec2 tr = vec2(1.0, 0.0) + offset_tr;
    vec2 br = vec2(1.0, 1.0) + offset_br;
    vec2 bl = vec2(0.0, 1.0) + offset_bl;

    // Signed distance to each edge (clockwise winding: inside = positive)
    float d0 = edge_signed(uv, tl, tr); // Top edge
    float d1 = edge_signed(uv, tr, br); // Right edge
    float d2 = edge_signed(uv, br, bl); // Bottom edge
    float d3 = edge_signed(uv, bl, tl); // Left edge

    // Minimum distance to any edge (how "inside" we are)
    float inside = min(min(d0, d1), min(d2, d3));

    // Smooth the boundary
    float alpha = smoothstep(-edge_smoothness, edge_smoothness, inside);

	vec4 tex = texture(albedo_texture, UV);
    COLOR = vec4(tex.rgb*COLOR.rgb,alpha);
    
}