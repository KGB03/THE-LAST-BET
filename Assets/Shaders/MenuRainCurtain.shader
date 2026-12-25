Shader "DSH/MenuRainCurtain"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Speed ("UV Speed (x,y)", Vector) = (0.01, 0.033, 0, 0)
        _Tiling ("Tiling", Vector) = (1,1,0,0)
        _FadeY ("Fade Y Range (bottom,top)", Vector) = (0.39, 0.62, 0, 0)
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
            float4 _Speed;
            float4 _Tiling;
            float4 _FadeY;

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
                uv = uv * _Tiling.xy + _Time.y * _Speed.xy;
                fixed4 c = tex2D(_MainTex, uv) * _Color * i.color;
                // 以屏幕位置做垂直渐隐：落到水面上后继续渐隐，到水面中段完全消失
                float fade = smoothstep(_FadeY.x, _FadeY.y, i.texcoord.y);
                c.a *= fade;
                return c;
            }
            ENDCG
        }
    }
}
