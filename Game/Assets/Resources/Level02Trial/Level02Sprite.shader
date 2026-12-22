// Same colour wash as the trial ground, for the ledges, cliff and reef rocks.
Shader "PassingLight/Level02 Sprite Trial"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Shade ("Wash shadow", Color) = (0.03,0.25,0.35,1)
        _Paper ("Wash light", Color) = (0.45,0.80,0.68,1)
        _Keep ("Original colour", Range(0,1)) = 0.25
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;

            // Pull the paint towards the muted sage and teal of the backdrop.
            half4 _Shade, _Paper;
            float _Keep;
            half3 grade(half3 c)
            {
                half3 g = LinearToGammaSpace(c);
                float l = dot(g, float3(.28,.58,.14));
                half3 wash = lerp(LinearToGammaSpace(_Shade.rgb), LinearToGammaSpace(_Paper.rgb), smoothstep(.02,.78,l));
                return GammaToLinearSpace(lerp(wash, g, _Keep));
            }

            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            Varyings vert(appdata_full v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.color = v.color;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv);
                return half4(grade(c.rgb), c.a) * i.color;
            }
            ENDCG
        }
    }
}
