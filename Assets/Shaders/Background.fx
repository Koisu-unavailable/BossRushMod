sampler uImage0 : register(s0);

float3 uColor;
float uOpacity;
float uIntensity;

float4 PixelShaderFunction(float2 coords : TEXCOORD0) : COLOR0
{
    float2 centered = coords - float2(0.5, 0.5);
    float radius = length(centered);

    // Keep the outer edge mostly stable while the center twists like a vortex.
    float normalizedRadius = saturate(radius * 1.41421356);
    float falloff = 1.0 - normalizedRadius;
    float twist = falloff * falloff * uIntensity;

    float sine = sin(twist);
    float cosine = cos(twist);

    float2 rotated;
    rotated.x = centered.x * cosine - centered.y * sine;
    rotated.y = centered.x * sine + centered.y * cosine;

    float2 sampleCoords = rotated + float2(0.5, 0.5);
    float4 background = tex2D(uImage0, sampleCoords);

    return background;
}

technique Technique1
{
    pass Pass1
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}
