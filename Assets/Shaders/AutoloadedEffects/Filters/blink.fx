sampler TextureSampler : register(s0);

float4 colour : register(c0);
float time : register(c1);

float4 MainPS(float2 texCoord : TEXCOORD0) : SV_TARGET
{
    float2 uv = texCoord - 0.5;

    // Animate the hallucination
    float t = time; // Replace with a time parameter if needed

    // Twist the UV coordinates
    float angle = atan2(uv.y, uv.x);
    float radius = length(uv);

    angle += sin(radius * 15.0 - t * 3.0) * 0.5;
    angle += t;

    // Psychedelic rainbow palette
    float3 psychedelic = 0.5 + 0.5 * cos(
        angle * 3.0
        + radius * 12.0
        + t
        + float3(0.0, 2.0, 4.0)
    );

    // Pulsating interference pattern
    float pattern = sin(radius * 35.0 - t * 5.0 + sin(angle * 6.0));
    psychedelic *= 0.65 + 0.35 * pattern;

    return float4(psychedelic, colour.a);
}

technique ColorShader
{
    pass AutoloadPass
    {
        PixelShader = compile ps_3_0 MainPS();
    }
}