// Grown vine bridge, washed and brushed like the valley turf so both banks run into it.
Shader "PassingLight/Level01 Vine Deck"
{
    Properties
    {
        _MainTex ("Vine", 2D) = "white" {}
        _Turf ("Turf brushwork", 2D) = "gray" {}
        _Shade ("Wash shadow", Color) = (0.07,0.17,0.13,1)
        _Paper ("Wash light", Color) = (0.62,0.73,0.45,1)
        _Keep ("Original colour", Range(0,1)) = 0.2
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
            sampler2D _MainTex, _Turf;
            half4 _Shade, _Paper;
            float _Keep;
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 world : TEXCOORD1; };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy;
                o.world = mul(unity_ObjectToWorld, v.vertex).xy;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv);
                half3 g = LinearToGammaSpace(c.rgb);
                // Soft strokes from the turf picture, taken from its flat stretch.
                float depth = saturate((.12-i.world.y)/1.5);
                half3 turf = LinearToGammaSpace(tex2D(_Turf, float2(.48+.30*abs(frac(i.world.x/14)*2-1), .93-depth*.17)).rgb);
                float stroke = dot(turf, float3(.28,.58,.14))-.46;
                float leaf = smoothstep(.10,.30, g.g-max(g.r,g.b)*.82-.10);   // Leaves and flowers stay clean.
                float l = dot(g, float3(.28,.58,.14));
                l = saturate(l*1.02 + stroke*.75*(1-.6*leaf) - .20*smoothstep(.25,1,depth));
                half3 wash = lerp(LinearToGammaSpace(_Shade.rgb), LinearToGammaSpace(_Paper.rgb), smoothstep(.10,.84,l));
                // A darker brushed rim below, a light one along the walking line.
                float under = 1-tex2D(_MainTex, i.uv-float2(0,.010)).a, over = 1-tex2D(_MainTex, i.uv+float2(0,.012)).a;
                wash = wash*(1-.38*under)+half3(.10,.11,.05)*over;
                return half4(GammaToLinearSpace(lerp(wash, g, _Keep)), c.a);
            }
            ENDCG
        }
    }
}
