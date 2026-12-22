Shader "PassingLight/DandelionAir"
{
    Properties { [PerRendererData] _MainTex ("Sprite", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Output { float4 pos:SV_POSITION; float2 world:TEXCOORD0; };
            Output vert(appdata_full v)
            {
                Output o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.world = mul(unity_ObjectToWorld, v.vertex).xy;
                return o;
            }
            float4 _Zone; // centre x, half width, floor and ceiling in world space
            float3 _Roof; // underside, mist attenuation near the root and higher up
            fixed4 frag(Output i):SV_Target
            {
                float x = (i.world.x-_Zone.x)/_Zone.y;
                float y = i.world.y-_Zone.z;
                float phase = y*1.6-_Time.y*3;
                float a = 1-smoothstep(.08,1.0,abs(x+.08*sin(phase*.68)));
                a *= smoothstep(0,.42,y) * smoothstep(0,1.3,_Zone.w-i.world.y);
                float dy = i.world.y-_Roof.x;
                float drift = .075*sin(phase+2*x);
                float cover = lerp(_Roof.y,_Roof.z,smoothstep(.05,1.45,dy+drift));
                a *= 1-smoothstep(-.55,.03,dy+drift)*cover;
                return fixed4(.21,.86,.74,a*(.165+.027*sin(phase)));
            }
            ENDCG
        }
    }
}
