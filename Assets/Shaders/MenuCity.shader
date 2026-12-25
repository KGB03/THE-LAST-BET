Shader "DSH/MenuCity"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _MaskTex ("Window Flicker Mask", 2D) = "black" {}
        _OnColor ("Window On Color", Color) = (0.85, 0.93, 1.0, 1)
        _OffStrength ("Off Strength", Range(0, 1)) = 0.92
        _OnStrength ("On Strength", Float) = 0.55
        _Rate ("Flicker Rate", Float) = 0.28
    }
    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };
            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            sampler2D _MainTex;
            sampler2D _MaskTex;
            fixed4 _OnColor;
            float _OffStrength;
            float _OnStrength;
            float _Rate;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.texcoord) * i.color;
                fixed4 m = tex2D(_MaskTex, i.texcoord);
                float p = m.b;

                // 已有的亮窗：偶尔熄灭（大部分时间保持亮）
                float rateOff = _Rate * (0.65 + 0.9 * frac(p * 3.7 + 0.11));
                float stepOff = floor(_Time.y * rateOff + p * 17.0);
                float randOff = frac(sin(stepOff * 12.9898 + p * 78.233) * 43758.5453);
                float off = step(0.68, randOff);
                c.rgb *= 1.0 - m.r * _OffStrength * off;

                // 原本暗的窗：偶尔亮起
                float rateOn = _Rate * (0.6 + 1.0 * frac(p * 5.3 + 0.37));
                float stepOn = floor(_Time.y * rateOn + p * 23.0 + 0.7);
                float randOn = frac(sin(stepOn * 39.3467 + p * 11.135) * 15487.123);
                float on = step(0.68, randOn);
                c.rgb += m.g * _OnColor.rgb * _OnStrength * on;

                return c;
            }
            ENDCG
        }
    }
}
