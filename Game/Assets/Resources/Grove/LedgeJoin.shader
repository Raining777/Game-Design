Shader "PassingLight/LedgeJoin"
{
    Properties {
        [PerRendererData] _MainTex ("Ledge", 2D) = "white" {}
        // Side of the trunk (-1 or 1), start and end of the blend, walking height.
        [PerRendererData] _Join ("Join", Vector) = (1,1000,1001,0)
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Join;
            struct Output { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 world:TEXCOORD1; fixed4 color:COLOR; };
            Output vert(appdata_full v) {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.world = mul(unity_ObjectToWorld, v.vertex).xy;
                o.color = v.color;
                return o;
            }
            fixed4 frag(Output i):SV_Target {
                fixed4 c = tex2D(_MainTex, i.uv) * i.color;
                // Dissolve along the painted fibres, so the blend has no straight edge.
                float x = _Join.x*i.world.x;
                float drop = _Join.w-i.world.y;
                float grain = .11*sin(drop*11+x*2.3) + .05*sin(drop*29-x*3.1) + .35*(c.g-.45);
                float join = smoothstep(_Join.y, _Join.z, x - grain*(_Join.z-_Join.y)*saturate((_Join.z-x)*4));
                // The fern and grass stand above the surface and stay whole.
                c.a *= 1-join*smoothstep(-.05,.02,drop);
                return c;
            }
            ENDCG
        }
    }
}
