Shader "DSH/MenuScroll"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ScrollSpeed ("Scroll Speed (uv/sec)", Float) = 0.02
        _Tiling ("Tiling", Vector) = (1,1,0,0)
        _BottomFadeStart ("Bottom Fade Start (uv.y)", Float) = 0
        _BottomFadeMin ("Bottom Fade Min RGB", Float) = 1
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
            fixed4 _Color;
            float _ScrollSpeed;
            float4 _Tiling;
            float _BottomFadeStart, _BottomFadeMin;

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
                float2 uv = i.texcoord;
                uv.x = frac(uv.x * _Tiling.x + _Time.y * _ScrollSpeed);
                uv.y = frac(uv.y * _Tiling.y);
                fixed4 c = tex2D(_MainTex, uv) * _Color * i.color;
                // 可选的水面纵向压暗：默认关闭；只有水纹材质启用
                float bf = saturate((_BottomFadeStart - i.texcoord.y) / max(0.0001, _BottomFadeStart));
                bf = bf * bf * (3.0 - 2.0 * bf);
                c.rgb *= lerp(1.0, _BottomFadeMin, bf);
                return c;
            }
            ENDCG
        }
    }
}
