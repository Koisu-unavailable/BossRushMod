sampler uImage0 : register(s0);

float2 uTargetPosition;
float2 uScreenResolution;
float uTime;

// TODO: Credit creator
float hash11(float p)
{
    float3 p3 = frac(float3(p, p, p) * 0.1031);
    p3 += dot(p3, p3.yzx + 19.19);
    return frac((p3.x + p3.y) * p3.z + uTime);
}

float4 MainPS(float2 coords : TEXCOORD0) : COLOR
{
    float verticalSize = max(uTargetPosition.y, 1.0);
    float horizontalOffset = uTargetPosition.x;

    float pixels = uScreenResolution.y / verticalSize;
    float offset = horizontalOffset / uScreenResolution.x;

    float r = hash11(floor(coords.y * pixels)) * 2.0 - 1.0;

    return tex2D(
        uImage0,
        float2(coords.x + r * offset, coords.y)
    );
}

technique SpriteDrawing
{
    pass P0
    {
        PixelShader = compile ps_3_0 MainPS();
    }
};