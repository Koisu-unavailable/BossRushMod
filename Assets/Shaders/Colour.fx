sampler uImage0 : register(s0);
float3 uColor;
float uOpacity;

float4 PixelShaderFunction(float2 coords : TEXCOORD0) : COLOR0
{
    float4 scene = tex2D(uImage0, coords);

    return lerp(scene, float4(uColor, scene.a), uOpacity);
}

technique Technique1
{
    pass Pass1
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}