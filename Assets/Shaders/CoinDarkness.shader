Shader "CyberPurge/CoinDarkness"
{
    Properties
    {
        [PerRendererData] _MainTex ("Mask sprite", 2D) = "white" {}
        _LightCenter ("Light center", Vector) = (0.5, 0.5, 0, 0)
        _WorldSpan ("Visible world size", Vector) = (44, 25, 0, 0)
        _Strength ("Darkness strength", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _LightCenter;
            float4 _WorldSpan;
            half _Strength;

            struct Vertex
            {
                float4 position : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Fragment
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Fragment vert(Vertex input)
            {
                Fragment output;
                output.position = UnityObjectToClipPos(input.position);
                output.uv = input.uv;
                return output;
            }

            half4 frag(Fragment input) : SV_Target
            {
                float distanceFromRobot = length((input.uv - _LightCenter.xy) * _WorldSpan.xy);
                half outsideHalo = smoothstep(1.05, 3.45, distanceFromRobot);
                return half4(0.005, 0.009, 0.024, outsideHalo * _Strength * 0.985);
            }
            ENDCG
        }
    }
}
