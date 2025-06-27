#version 330 core
 
// shader inputs
in vec4 positionWorld;              // fragment position in World Space
in vec4 normalWorld;                // fragment normal in World Space
in vec2 uv;                         // fragment uv texture coordinates

uniform sampler2D diffuseTexture;	// texture sampler

uniform vec3 ambientLight;          //ambient light

const int maxLights = 320;
uniform int numLights;
uniform vec3 lightPositionWorld[maxLights];    //light position in world
uniform vec3 lightColor[maxLights];            //light color

uniform vec3 camPos;
uniform float specularPower;                   //for exponent
uniform float specularMultiplier;              //for how strong it shines


out vec4 outputColor;               // shader output

// fragment shader
void main()
{
    vec3 texCol = texture(diffuseTexture, uv).rgb;
    vec3 diffuse = vec3(0.0);                           //we add for each light
    vec3 specular = vec3(0.0);
    vec3 N = normalize(normalWorld.xyz);                //shouldnt be necessary but just to be sure.
    vec3 V = normalize(camPos - positionWorld.xyz);

    for (int i = 0; i < numLights; i++) 
    {
        vec3 L = lightPositionWorld[i] - positionWorld.xyz;    //get light pos in world coordinates
        float dist2 = max(dot(L,L), 0.001);                 //we avoid dividing by zero by picking the max. Dotproduct could produce 0 on its own.
        vec3 Ldir = normalize(L);                           //normalize L to get the direction to the light
        float attenuation = 1.0 / dist2;                    //use dist2 instead of dot(L, L) in powerpoint to prevent /0
        float NdotL = max(0.0, dot(N, Ldir));
        
        diffuse += lightColor[i] * texCol * NdotL * attenuation;
        
        vec3 R = reflect(-Ldir, N);
        float VdotR = max(0.0, dot(R, V));
        float specularLight = pow(VdotR, specularPower) * specularMultiplier;
        specular += lightColor[i] * specularLight *  attenuation;
    }

    //ambient color
    vec3 ambient = ambientLight * texCol;

    //calc final result
    vec3 result = diffuse + ambient + specular;

    outputColor = vec4(result, 1.0);
    //outputColor = texture(diffuseTexture, uv) + 0.5 * normalWorld;
}