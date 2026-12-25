Shader "DSH/MenuReflection"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _TintColor ("Tint", Color) = (0.6,0.7,0.9,1)
        _HorizonY ("Horizon World Y", Float) = -0.33
        _FadeDist ("Fade Distance", Float) = 1.05
        _WaveAmp ("Wave Amplitude (uv)", Float) = 0.0035
        _WaveFreq ("Wave Frequency", Float) = 38
        _WaveSpeed ("Wave Speed", Float) = 2.2
        _Alpha ("Alpha", Float) = 0.82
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
                float3 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            fixed4 _TintColor;
            float _HorizonY, _FadeDist, _WaveAmp, _WaveFreq, _WaveSpeed, _Alpha;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.texcoord = v.texcoord;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float depth = max(0.0, _HorizonY - i.worldPos.y);
                float amp = _WaveAmp * saturate(depth / 0.5);
                float wave = sin(depth * _WaveFreq + _Time.y * _WaveSpeed) * amp
                           + sin(depth * _WaveFreq * 0.47 + _Time.y * _WaveSpeed * 0.67 + 1.3) * amp * 0.55;

                float2 uv = i.texcoord;
                uv.x += wave;
                uv.y += wave * 0.35;

                fixed4 c = tex2D(_MainTex, uv) * i.color;
                c.rgb *= _TintColor.rgb;
                float fade = saturate(1.0 - depth / _FadeDist);
                c.a *= _TintColor.a * _Alpha * fade;
                return c;
            }
            ENDCG
        }
    }
}
