shader_type spatial;
render_mode unshaded,depth_test_disabled;

uniform sampler2D depth_texture : hint_depth_texture, filter_nearest;
uniform sampler2D normal_roughness_texture : hint_normal_roughness_texture, filter_linear_mipmap;
varying vec3 vertex_local;
uniform sampler2D lightNoise;
uniform vec3 lightColor;
uniform float lengthMod = 1.5;
uniform float globalAlphaMod = 1.0;

void vertex() {
	// Called for every vertex the material is visible on.
	vertex_local = VERTEX;
}

vec3 get_world_position(vec2 uv, float depth, mat4 inv_proj, mat4 inv_view) {
    // Convert UV and depth to Normalized Device Coordinates (NDC)
    // Note: In Godot 4 (Vulkan/Forward+), depth is already in the [0, 1] range
    vec3 ndc = vec3(uv * 2.0 - 1.0, depth);
    
    // Transform from clip space to view space
    vec4 view_pos = inv_proj * vec4(ndc, 1.0);
    view_pos.xyz /= view_pos.w;
    
    // Transform from view space to world space
    vec4 world_pos = inv_view * vec4(view_pos.xyz, 1.0);
    return world_pos.xyz;
}
void fragment() {
	// Sample view-space normal in [0.0, 1.0]
	vec3 normal_vs = texture(normal_roughness_texture, SCREEN_UV).xyz;
	// Remap to [-1.0, 1.0]
	normal_vs = normal_vs * 2.0 - 1.0;

	// Optional: convert from view space to world space
	vec3 normal_ws = (INV_VIEW_MATRIX * vec4(normal_vs, 0.0)).xyz;
	vec3 rawDis = vertex_local;
	float depth = texture(depth_texture, SCREEN_UV).r;
	float noise = texture(lightNoise,SCREEN_UV).r/.05f;
    vec3 world_pos = get_world_position(SCREEN_UV, depth, INV_PROJECTION_MATRIX, INV_VIEW_MATRIX);
	
	float alph = (1.0-dot(normal_ws,rawDis))*0.5 + 0.5;
	float lerpVal = length(world_pos - NODE_POSITION_WORLD);
	float a = mix(1,0,lerpVal/lengthMod);
	alph = clamp((alph*a)-.002*noise,0.0,1.0);
	alph = floor(alph*9.0)/3.0;
	alph = clamp(alph,0.0,0.5);
	ALBEDO = lightColor;
	ALPHA = alph * globalAlphaMod;
}

//void light() {
//	// Called for every pixel for every light affecting the material.
//	// Uncomment to replace the default light processing function with this one.
//}
