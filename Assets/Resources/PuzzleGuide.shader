Shader "Gallery/Puzzle inlay"
{
    Properties {
        _Color ("Porcelain",Color)=(.63,.77,.78,1)
        _Accent ("Edge",Color)=(.9,1,.95,1)
        _Lit ("Selection",Range(0,1))=0
    }
    SubShader{
        Tags {"Queue"="Geometry" "RenderType"="Opaque"}
        Pass{
            ZWrite On
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct v2f {float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
            fixed4 _Color,_Accent;
            float _Lit;
            v2f vert(appdata_base v){
                v2f o;o.pos=UnityObjectToClipPos(v.vertex);
                o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.n=UnityObjectToWorldNormal(v.normal);return o;
            }
            fixed4 frag(v2f i):SV_Target{
                float3 n=normalize(i.n),view=normalize(_WorldSpaceCameraPos-i.w);
                float rim=pow(1-saturate(dot(n,view)),2);
                float light=.72+.25*dot(n,normalize(float3(-.38,.78,-.60)));
                float bands=sin((i.w.y*.94+i.w.x*.45)*138);
                float3 clay=_Color.rgb*(light+smoothstep(.87,1.,bands)*.065);
                float sweep=pow(saturate(cos(6.8*i.w.y-_Time.y*4.8)),14);
                float3 edge=_Accent.rgb*(.9+.1*sin(_Time.y*5));
                float3 result=lerp(clay,edge,saturate(.89*rim+_Lit*(.14+.3*sweep)));
                return fixed4(result,1);
            }
            ENDCG
        }
    }
}
