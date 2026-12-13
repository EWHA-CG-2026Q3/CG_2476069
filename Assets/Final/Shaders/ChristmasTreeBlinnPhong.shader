Shader "Christmas/Tree Blinn Phong Rim"
{
    Properties { _BaseColor("Leaf Color", Color) = (0.035,0.24,0.095,1) _SpecColor("Specular", Color) = (0.65,0.82,0.55,1) _Smoothness("Smoothness", Range(8,128)) = 48 _RimColor("Rim Color", Color) = (0.16,0.45,0.24,1) _RimPower("Rim Power", Range(0.5,8)) = 3 }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _BaseColor, _SpecColor, _RimColor; float _Smoothness, _RimPower;
            CBUFFER_END
            struct A { float4 positionOS:POSITION; float3 normalOS:NORMAL; };
            struct V { float4 positionCS:SV_POSITION; float3 positionWS:TEXCOORD0; float3 normalWS:TEXCOORD1; };
            V vert(A i) { V o; VertexPositionInputs p=GetVertexPositionInputs(i.positionOS.xyz); o.positionCS=p.positionCS; o.positionWS=p.positionWS; o.normalWS=TransformObjectToWorldNormal(i.normalOS); return o; }
            half4 frag(V i):SV_Target
            {
                float3 n=normalize(i.normalWS), v=SafeNormalize(GetWorldSpaceViewDir(i.positionWS));
                Light l=GetMainLight(); float ndl=saturate(dot(n,l.direction));
                float3 h=SafeNormalize(l.direction+v); float spec=pow(saturate(dot(n,h)),_Smoothness);
                float rim=pow(1-saturate(dot(n,v)),_RimPower);
                float3 c=_BaseColor.rgb*(0.18+ndl*l.color)+spec*_SpecColor.rgb*l.color+rim*_RimColor.rgb;
                #if defined(_ADDITIONAL_LIGHTS)
                uint count=GetAdditionalLightsCount(); for(uint k=0;k<count;k++){ Light q=GetAdditionalLight(k,i.positionWS); float d=saturate(dot(n,q.direction)); float s=pow(saturate(dot(n,SafeNormalize(q.direction+v))),_Smoothness); c+=_BaseColor.rgb*d*q.color*q.distanceAttenuation+_SpecColor.rgb*s*q.color*q.distanceAttenuation; }
                #endif
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
