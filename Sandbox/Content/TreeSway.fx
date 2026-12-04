Texture2D SpriteTexture : register(t0);
SamplerState SpriteTextureSampler : register(s0);
float Time;

float4 SwayPixel(float4 color : COLOR0, float2 uv : TEXCOORD0) : SV_Target0
{
    // The base stays rooted while the canopy moves gently in the wind.
    float height = 1.0 - uv.y;
    float sway = sin(Time * 1.7 + uv.y * 2.0) * 4.0 * height * height;
    uv.x -= sway / 112.0;
    return SpriteTexture.Sample(SpriteTextureSampler, uv) * color;
}

technique TreeSway
{
    pass P0
    {
        PixelShader = compile ps_6_0 SwayPixel();
    }
};
