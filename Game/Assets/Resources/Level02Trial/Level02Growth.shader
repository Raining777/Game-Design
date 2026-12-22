// Corals and sponges lifted out of the reef painting. _Key 1 keeps yellow, 2 keeps pink and violet, 0 keeps the cut-out.
Shader "PassingLight/Level02 Growth"
{
    Properties { [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}  _Key ("Key", Float) = 0  _Rect ("Cut", Vector) = (0,0,1,1) }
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
            sampler2D _MainTex; float _Key; float4 _Rect;
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            Varyings vert(appdata_full v)
            {
                Varyings o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.color = v.color; return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                half4 c = tex2D(_MainTex,i.uv);
                half3 g = LinearToGammaSpace(c.rgb);
                float2 r = (i.uv-_Rect.xy)/_Rect.zw;
                float keep = 1;
                if (_Key > 1.5) keep = smoothstep(-.10,.02,g.r-g.g);
                else if (_Key > .5) keep = smoothstep(-.10,.03,min(g.r,g.g+.02)-g.b);
                float side = smoothstep(0,.05,r.x)*smoothstep(1,.95,r.x)*smoothstep(1,.97,r.y);
                return half4(c.rgb,c.a*keep*side*smoothstep(0,.12,r.y))*i.color;
            }
            ENDCG
        }
    }
}
