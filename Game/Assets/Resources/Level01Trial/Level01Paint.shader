// Shared colour wash so the valley ground, bridge and ledges read as one painting.
Shader "PassingLight/Level01 Paint Trial"
{
    Properties
    {
        _MainTex ("Art", 2D) = "white" {}
        _Shade ("Wash shadow", Color) = (0.08,0.20,0.19,1)
        _Paper ("Wash light", Color) = (0.72,0.82,0.54,1)
        _Keep ("Original colour", Range(0,1)) = 0.35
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
            half4 _Shade, _Paper;
            float _Keep;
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
                half3 g = LinearToGammaSpace(c.rgb);
                float l = dot(g, float3(.28,.58,.14));
                half3 wash = lerp(LinearToGammaSpace(_Shade.rgb), LinearToGammaSpace(_Paper.rgb), smoothstep(.05,.85,l));
                return half4(GammaToLinearSpace(lerp(wash, g, _Keep)), c.a) * i.color;
            }
            ENDCG
        }
    }
}
