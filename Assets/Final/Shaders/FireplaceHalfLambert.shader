Shader "Christmas/Fireplace Half Lambert Warm Ramp"
{
    Properties { _ShadowColor("Shadow", Color)=(0.12,0.035,0.025,1) _FireColor("Firelight", Color)=(1,0.33,0.07,1) _LightDirection("Manual Light Direction", Vector)=(0.2,0.8,-0.4,0) _Intensity("Intensity", Range(0,2))=1 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _ShadowColor, _FireColor, _LightDirection; float _Intensity;
            CBUFFER_END
            struct A { float4 positionOS:POSITION; float3 normalOS:NORMAL; };
            struct V { float4 positionCS:SV_POSITION; float3 normalWS:TEXCOORD0; };
            V vert(A i) { V o; o.positionCS=TransformObjectToHClip(i.positionOS.xyz); o.normalWS=TransformObjectToWorldNormal(i.normalOS); return o; }
            half4 frag(V i):SV_Target { float n=saturate(dot(normalize(i.normalWS),normalize(_LightDirection.xyz))); float halfLambert=n*0.5+0.5; float ramp=smoothstep(0.18,0.92,halfLambert); float3 c=lerp(_ShadowColor.rgb,_FireColor.rgb,ramp)*_Intensity; return half4(c,1); }
            ENDHLSL
        }
    }
}
