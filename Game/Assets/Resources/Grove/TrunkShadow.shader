Shader "PassingLight/TrunkShadow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Heartwood", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False" }
        Cull Off ZWrite Off ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            // Shaft half width, web half width, lower and upper inside ledges.
            float4 _Trunk;
            float _Ceiling;
            struct Varyings { float4 pos : SV_POSITION; float2 world : TEXCOORD0; };

            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xy;
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                float2 p = i.world;
                float side = abs(p.x);
                if (side < _Trunk.x - .4 && p.y > 0 && p.y < _Ceiling - .6) return 0;
                float t = p.y + (p.x < 0 ? 4.2 : 0);
                float grain = .105*sin(1.36*t) + .055*sin(3.72*t) + .025*sin(8.2*t);
                float door = p.x < 0 ? 1-smoothstep(1.47,2.05,abs(p.y-11.2)) : 0;
                float shaft = smoothstep(-.16 + grain + .84*door, 1.06 + .5*grain + .35*door, side - _Trunk.x);

                // Union of the vertical shaft and the broad web room. The fade
                // lies in solid bark, leaving the threads at each corner visible.
                float crown = .13*sin(.78*p.x) + .06*sin(2.1*p.x);
                float webSide = smoothstep(-.12 + grain, .95 + .25*grain, side - _Trunk.y);
                float webCap = smoothstep(-.08 + .5*crown, .95 + .25*crown, max(_Trunk.z-p.y, p.y-_Trunk.w));
                float edge = min(shaft, 1 - (1-webSide)*(1-webCap));
                float bottom = smoothstep(.04, 2.15, -p.y);
                float top = smoothstep(-.35 + crown, .93 + .3*crown, p.y - _Ceiling);
                float opacity = 1 - (1-edge)*(1-bottom)*(1-top);
                return fixed4(0,0,0,opacity);
            }
            ENDCG
        }
    }
}
