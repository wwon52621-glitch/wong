Shader "Custom/CRT_Palette"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _PaletteTex ("Palette", 2D) = "white" {}
        _ScanlineIntensity ("Scanline Intensity", Range(0,1)) = 0.25
        _Vignette ("Vignette", Range(0,1)) = 0.12
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _PaletteTex;
            float _ScanlineIntensity;
            float _Vignette;

            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                fixed4 col = tex2D(_MainTex, uv);

                // scanline
                float scan = sin(uv.y * _ScreenParams.y * 2.0) * _ScanlineIntensity;
                col.rgb -= scan;

                // palette - simple posterize using palette texture width
                float lum = dot(col.rgb, float3(0.299,0.587,0.114));
                float idx = lum;
                fixed4 p = tex2D(_PaletteTex, float2(idx, 0.5));
                col.rgb = lerp(col.rgb, p.rgb, 0.8);

                // vignette
                float2 pos = uv - 0.5;
                float vign = smoothstep(0.7, 0.25, length(pos)) * _Vignette;
                col.rgb *= (1 - vign);

                return col;
            }
            ENDCG
        }
    }
}
