#version 330 core
 
// shader inputs
in vec4 positionWorld;              // fragment position in World Space
in vec4 normalWorld;                // fragment normal in World Space
in vec2 uv;                         // fragment uv texture coordinates

uniform sampler2D diffuseTexture;	// texture sampler

uniform vec3 ambientLight;          //ambient light

const int maxLights = 32;
uniform int numLights;
uniform vec3 lightPositionWorld[maxLights];    //light position in world
uniform vec3 lightColor[maxLights];            //light color

out vec4 outputColor;               // shader output

// fragment shader
void main()
{
    vec3 albedo = texture(diffuseTexture, uv).rgb;
    vec3 diffuse = vec3(0.0);                           //we add for each light
    vec3 N = normalize(normalWorld.xyz);                //shouldnt be necessary but just to be sure.

    for (int i = 0; i < numLights; i++) 
    {
        vec3 L = lightPositionWorld[i] - positionWorld.xyz;    //get light pos in world coordinates
        float dist2 = max(dot(L,L), 0.001);                 //we avoid dividing by zero by picking the max. Dotproduct could produce 0 on its own.
        vec3 Ldir = normalize(L);                           //normalize L to get the direction to the light
        float attenuation = 1.0 / dist2;                    //use dist2 instead of dot(L, L) in powerpoint to prevent /0
        float NdotL = max(0.0, dot(N, Ldir));
        
        diffuse += lightColor[i] * albedo * NdotL * attenuation;
    }

    //ambient color
    vec3 ambient = ambientLight * albedo;

    //calc final result
    vec3 result = diffuse + ambient;

    outputColor = vec4(result, 1.0);
    //outputColor = texture(diffuseTexture, uv) + 0.5 * normalWorld;
}