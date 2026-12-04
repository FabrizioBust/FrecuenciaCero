Shader "FrecuenciaCero/Cabana/Niebla con linterna"
{
    Properties
    {
        [PerRendererData] _MainTex("Niebla", 2D) = "white" {}
        _MaskTex("Mask", 2D) = "white" {}
        _NormalMap("Normal", 2D) = "bump" {}
        [HideInInspector] _Color("Color", Color) = (1,1,1,1)
        [HideInInspector] _FogViewer("Leo", Vector) = (0,0,0,0)
        [HideInInspector] _FogBeamPosition("Origen", Vector) = (0,0,0,0)
        [HideInInspector] _FogBeamDirection("Direccion", Vector) = (0,1,0,0)
        [HideInInspector] _FogBeamSettings("Haz", Vector) = (6,.92,0,.78)
        [HideInInspector] _FogDistance("Profundidad", Vector) = (2.2,9,.24,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "CanUseSpriteAtlas"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex FogVertex
            #pragma fragment FogFragment
            #pragma multi_compile_instancing
            #pragma multi_compile _ DEBUG_DISPLAY
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings { COMMON_2D_LIT_OUTPUTS half4 color : COLOR; float3 fogWorld : TEXCOORD4; };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _FogViewer, _FogBeamPosition, _FogBeamDirection, _FogBeamSettings, _FogDistance;
            CBUFFER_END
            Varyings FogVertex(Attributes input)
            {
                SetUpSpriteInstanceProperties();
                input.positionOS = UnityFlipSprite(input.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonLitVertex(input);
                o.color = input.color * _Color * unity_SpriteColor;
                o.fogWorld = TransformObjectToWorld(input.positionOS);
                return o;
            }
            half4 FogFragment(Varyings input) : SV_Target
            {
                half4 lit = CommonLitFragment(input, input.color);
                half4 cloud = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv) * input.color;
                float2 ray = input.fogWorld.xy - _FogBeamPosition.xy;
                float rayLength = length(ray);
                float alignment = dot(ray / max(rayLength, .001), _FogBeamDirection.xy);
                float angular = smoothstep(_FogBeamSettings.y - .035, min(.9995, _FogBeamSettings.y + .045), alignment);
                float reach = 1 - smoothstep(_FogBeamSettings.x * .55, _FogBeamSettings.x, rayLength);
                float beam = angular * reach * _FogBeamSettings.z;
                float distanceMask = lerp(_FogDistance.z, 1, smoothstep(_FogDistance.x, _FogDistance.y, distance(input.fogWorld.xy, _FogViewer.xy)));
                // World-space clouds retain their texture and depth; the real cone opens visibility locally.
                half opacity = cloud.a * distanceMask * (1 - beam * _FogBeamSettings.w);
                half3 air = cloud.rgb * half3(.27, .33, .39);
                half3 scattering = beam * half3(.11, .115, .12);
                return half4(lerp(air, lit.rgb, .35) + scattering, opacity);
            }
            ENDHLSL
        }
    }
    Fallback "Sprites/Default"
}
