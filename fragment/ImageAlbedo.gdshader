shader_type canvas_item;
uniform sampler2D albedo_texture : source_color;

uniform vec3 tint=vec3(1.0);
void vertex() {
	// Called for every vertex the material is visible on.

}

void fragment() {
	// Called for every pixel the material is visible on.
		vec4 tex = texture(albedo_texture, UV);
   COLOR = tex;
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
