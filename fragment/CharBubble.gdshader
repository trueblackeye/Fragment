shader_type canvas_item;
uniform sampler2D albedo_texture : source_color;
uniform vec2 offset=vec2(0.0);
//uniform vec2 scale=vec2(1.0);
uniform vec3 tint=vec3(1.0);
void fragment() {
    vec2 uv = UV - vec2(0.5)+offset;
	uv/=(vec2(1)+abs(offset)*vec2(2));
    float dist = length(uv);
    float alpha = step(dist, 0.5);
	vec4 tex = texture(albedo_texture, UV);
    COLOR = vec4(tex.rgb*tint,alpha);
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
