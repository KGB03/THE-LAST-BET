Shader "DSH/MenuWater"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _WaveAmp ("Wave Amp X (uv)", Float) = 0.0045
        _WaveFreq ("Wave Freq X", Float) = 28
        _WaveSpeed ("Wave Speed X", Float) = 2.2
        _WaveAmpY ("Wave Amp Y (uv)", Float) = 0.0015
        _WaveFreqY ("Wave Freq Y", Float) = 18
        _WaveSpeedY ("Wave Speed Y", Float) = 1.6
        _FlowSpeed ("Flow Speed X (uv/sec)", Float) = 0.012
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
            float _WaveAmp, _WaveFreq, _WaveSpeed;
            float _WaveAmpY, _WaveFreqY, _WaveSpeedY;
            float _FlowSpeed;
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
                // 水面的波纹/倒影整体横向流动（纹理左右循环）
                uv.x += _Time.y * _FlowSpeed;
                // 沿水深的横向正弦波：让倒影/灯光左右晃动
                float wx = sin(uv.y * _WaveFreq + _Time.y * _WaveSpeed) * _WaveAmp
                         + sin(uv.y * _WaveFreq * 0.57 + _Time.y * _WaveSpeed * 0.71 + 1.7) * _WaveAmp * 0.5;
                // 轻微的纵向起伏，避免横纹太机械
                float wy = sin(uv.x * _WaveFreqY + _Time.y * _WaveSpeedY) * _WaveAmpY;
                uv.x += wx;
                uv.y += wy;
                fixed4 c = tex2D(_MainTex, uv) * _Color * i.color;
                // 水面纵向明暗：越靠下越暗（uv.y=0 为水面底部），用平滑乘色而不是黑色遮罩
                float bf = saturate((_BottomFadeStart - i.texcoord.y) / max(0.0001, _BottomFadeStart));
                bf = bf * bf * (3.0 - 2.0 * bf);
                c.rgb *= lerp(1.0, _BottomFadeMin, bf);
                return c;
            }
            ENDCG
        }
    }
}
