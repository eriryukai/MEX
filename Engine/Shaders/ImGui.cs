// Copyright (c) CreationArt. All Rights Reserved.

using YotsubaShader.HlslSyntax;
using YotsubaShader.HlslSyntax.Methods;
using YotsubaShader.HlslSyntax.Resources;
using YotsubaShader.HlslSyntax.Resources.Types;
using YotsubaShader.HlslSyntax.Types;
using YotsubaShader.Language;
using static YotsubaShader.HlslSyntax.Methods.Math;

namespace MEX.Shaders;

public class ImGui
{
    /// <summary>The 16 floats of imgui_impl_dx12's "float mvp[4][4]", uploaded unchanged.</summary>
    public struct VertexConstants
    {
        public float4x4 ProjectionMatrix;
    }

    public struct VSInput
    {
        [POSITION] public float2 Position;
        [TEXCOORD(0)] public float2 UV;
        [COLOR(0)] public float4 Color;
    }

    public struct PSInput
    {
        [SV_Position] public float4 Position;
        [COLOR(0)] public float4 Color;
        [TEXCOORD(0)] public float2 UV;
    }

    [register("b0")] public ConstantBuffer<VertexConstants> Constants;
    [register("t0")] public Texture2D Texture0;
    [register("s0")] public SamplerState Sampler0;

    [ShaderStage(Stage.Vertex)]
    public PSInput VSMain(VSInput input)
    {
        PSInput output;
        float4 position = new float4(input.Position.X, input.Position.Y, 0.0f, 1.0f);
        // Matrix first, vector second: the same product as imgui's mul(ProjectionMatrix, float4(pos.xy, 0, 1)).
        output.Position = mul(Constants.Value.ProjectionMatrix, position);
        output.Color = input.Color;
        output.UV = input.UV;
        return output;
    }

    [ShaderStage(Stage.Fragment)]
    [return: SV_Target]
    public float4 PSMain(PSInput input)
    {
        float4 texel = Texture0.Sample(Sampler0, input.UV);
        return input.Color * texel;
    }
}
