#version 330 core
out vec4 FragColor;

in vec2 ourTexCoord;
in vec3 ourNormal;

uniform vec3 light;

void main()
{
    FragColor = vec4(1.0, 1.0, 1.0, 1.0) * max(dot(normalize(ourNormal), -normalize(light)), 0.0);
}