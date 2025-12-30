Shader "Universal Render Pipeline/FishVertexAnimationUnlit"
{
    Properties
{
    _BaseMap("Base Map", 2D) = "white" {}
    _BaseColor("Base Color", Color) = (1,1,1,1)
    _AnimationSpeed("Animation Speed", Range(0 , 10)) = 0.5
    _Scale("Scale", Range(0 , 1)) = 0.8
    _Yaw("Yaw", Float) = 0.2
    _Roll("Roll", Float) = 0.2

    _ForwardOS("Forward Axis (OS)", Vector) = (0,0,1,0) // default: Z
    _SwayOS("Sway Axis (OS)", Vector)     = (1,0,0,0) // default: X
}
    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "RenderPipeline"="UniversalRenderPipeline"
            "Queue"="Geometry"
        }
        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

          CBUFFER_START(UnityPerMaterial)
    float4 _BaseColor, _BaseMap_ST;
    float _AnimationSpeed, _Yaw, _Roll, _Scale;
    float4 _ForwardOS; // xyz used
    float4 _SwayOS;    // xyz used
CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv           : TEXCOORD0;
            };

            Varyings vert (Attributes IN)
            {
                                Varyings OUT;
                    float3 posOS = IN.positionOS.xyz;

                    float3 forward = normalize(_ForwardOS.xyz);
                    float3 sway    = normalize(_SwayOS.xyz);

                    // Wave phase runs along the *length* of the fish
                    float along   = dot(posOS, forward);
                    // Optional secondary roll term: use any orthogonal variation; here we use object up (0,1,0)
                    float rollArg = dot(posOS, float3(0,1,0));

                    float phase  = (_Time.y * _AnimationSpeed) + (along * _Yaw) + (rollArg * _Roll);
                    float offset = sin(phase) * _Scale;

                    posOS += sway * offset;

                    OUT.positionHCS = TransformObjectToHClip(float4(posOS, 1.0));
                    OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                    return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                half4 col = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                return col;
            }
            ENDHLSL
        }
    }
    FallBack Off
}
