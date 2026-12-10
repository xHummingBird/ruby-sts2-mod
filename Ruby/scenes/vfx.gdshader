shader_type canvas_item;

uniform vec4 red_color : source_color = vec4(1.0, 0.08, 0.04, 1.0);

void fragment()
{
    vec4 tex = texture(TEXTURE, UV);

    float brightness = max(tex.r, max(tex.g, tex.b));

    float whiteness = min(tex.r, min(tex.g, tex.b));

    float white_mask = smoothstep(0.65, 0.95, whiteness);

    vec3 recolored = red_color.rgb * brightness;

    vec3 final_color = mix(
        recolored,
        tex.rgb,
        white_mask
    );

    COLOR = vec4(final_color, tex.a);
}