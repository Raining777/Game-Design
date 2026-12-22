// Light falling through the canopy onto the gate flower. It only adds light, so it never looks brown,
// and every side fades out before the quad ends.
Shader "PassingLight/Level01 Gate Light"
{
    Properties { _Power ("Power", Float) = 0.4 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off
        Blend One OneMinusSrcColor
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Power;
            struct Varyings { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(appdata_base v)
            {
                Varyings o;
                o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy;
                return o;
            }
            float ray(float x, float at, float wide) { float d = (x-at)/wide; return exp(-d*d); }
            half4 frag(Varyings i) : SV_Target
            {
                float y = i.uv.y, t = _Time.y;
                // Leans a little and widens towards the flower.
                float x = (i.uv.x-.5-(y-.2)*.13)/lerp(1.15,.62,y);
                float beam = .60*ray(x,0,.17)
                    + .34*ray(x,-.115+.012*sin(t*.31),.045)*(.75+.25*sin(t*.47))
                    + .30*ray(x,.095+.014*sin(t*.23+2),.060)*(.75+.25*sin(t*.38+1));
                beam *= smoothstep(1,.35,y)*smoothstep(0,.24,y);
                float2 p = (i.uv-float2(.5,.21))*float2(1,1.28);
                float pool = exp(-dot(p,p)*26);
                float edge = smoothstep(0,.16,i.uv.x)*smoothstep(1,.84,i.uv.x)*smoothstep(0,.12,y);
                float a = (beam*.34+pool*.30)*edge*_Power;
                return half4(GammaToLinearSpace(lerp(half3(1,.93,.68),half3(.78,1,.76),smoothstep(.22,.62,y)))*a*.62,1);
            }
            ENDCG
        }
    }
}
