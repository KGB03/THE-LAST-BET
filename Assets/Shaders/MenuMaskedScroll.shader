Shader "DSH/MenuMaskedScroll"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _MaskTex ("Mask Texture", 2D) = "white" {}
        _ScrollSpeed ("Scroll Speed X (uv/sec)", Float) = 0.005
        _Tiling ("Tiling", Vector) = (1,1,0,0)
        _ScrollOffset ("Cloud UV Offset", Vector) = (0,0,0,0)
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
            fixed4 _Color;
            float _ScrollSpeed;
            float4 _Tiling;
            float4 _ScrollOffset;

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
                uv.x = uv.x * _Tiling.x + _Time.y * _ScrollSpeed + _ScrollOffset.x;
                uv.y = uv.y * _Tiling.y + _ScrollOffset.y;

                fixed4 c = tex2D(_MainTex, uv) * _Color * i.color;
                float mask = tex2D(_MaskTex, i.texcoord).r;
                c.a *= mask;
                return c;
            }
            ENDCG
        }
    }
}
