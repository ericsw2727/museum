// Metal, jade and glaze for close-up relics. The reflected studio is computed
// here because the galleries have no reflection probes or shared room lights.
Shader "Gallery/Artwork" {
    Properties {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Art", 2D) = "white" {}
        _BumpMap ("Relief", 2D) = "bump" {}
        _BumpScale ("Relief strength", Float) = 0
        _Metallic ("Metal", Range(0,1)) = 0
        _Roughness ("Roughness", Range(0,1)) = .15
        _Patina ("Oxide", Range(0,1)) = 0
        _Jade ("Translucent stone", Range(0,1)) = 0
        _Glow ("Glow", Float) = 0
        _Detail ("Patina scale", Float) = 1
        _Facing ("Front is -Z (1) or +Z (-1)", Float) = 1
    }
    SubShader {
        Tags {"Queue"="Geometry" "RenderType"="Opaque"}
        Pass {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            struct v2f {
                float4 pos : SV_POSITION;
                float3 w : TEXCOORD0;
                float3 n : TEXCOORD1;
                float4 t : TEXCOORD2;
                float2 uv : TEXCOORD3;
                float3 local : TEXCOORD4;
            };
            float4 _Color;
            sampler2D _MainTex, _BumpMap;
            float _BumpScale, _Metallic, _Roughness, _Patina, _Jade, _Glow, _Detail, _Facing;
            v2f vert(appdata_full v) {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.w = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.n = UnityObjectToWorldNormal(v.normal);
                o.t = float4(UnityObjectToWorldDir(v.tangent.xyz), v.tangent.w*unity_WorldTransformParams.w);
                o.uv = v.texcoord.xy;
                o.local = v.vertex.xyz*_Detail;
                return o;
            }
            float hash(float3 p) {
                p = frac(p*float3(.1031,.1030,.0973));
                p += dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            float mineral(float3 p) {
                float3 c=floor(p), t=frac(p);
                t=t*t*(3-2*t);
                float4 a=float4(hash(c),hash(c+float3(0,1,0)),hash(c+float3(0,0,1)),hash(c+float3(0,1,1)));
                c.x+=1;
                float4 b=float4(hash(c),hash(c+float3(0,1,0)),hash(c+float3(0,0,1)),hash(c+float3(0,1,1)));
                float4 h=lerp(a,b,t.x);
                float2 z=lerp(h.xz,h.yw,t.y);
                return lerp(z.x,z.y,t.z);
            }
            float3 studio(float3 v) { return float3(v.x*_Facing,v.y,v.z*_Facing); }
            float area(float3 r,float3 centre,float2 size,float rough) {
                centre=normalize(centre);
                float3 side=normalize(cross(centre,float3(0,1,0)));
                float3 up=cross(side,centre);
                float2 d=abs(float2(dot(r,side),dot(r,up)));
                float2 q=smoothstep(size+rough,size-rough,d);
                return q.x*q.y*smoothstep(.1,.65,dot(r,centre));
            }
            float4 frag(v2f i) : SV_Target {
                float3 v=studio(normalize(_WorldSpaceCameraPos-i.w));
                float3 normal=normalize(i.n);
                if (_BumpScale>.001 && abs(i.t.w)>.01) {
                    float3 relief=UnpackNormal(tex2D(_BumpMap,i.uv));
                    float3 tangent=normalize(i.t.xyz);
                    float3 across=normalize(cross(normal,tangent))*i.t.w;
                    normal=normalize(relief.z*normal+_BumpScale*(relief.x*tangent+relief.y*across));
                }
                float3 n=studio(normal);
                n=faceforward(n,-v,n);
                float3 color=GammaToLinearSpace(tex2D(_MainTex,i.uv).rgb*_Color.rgb);
                float metal=_Metallic, rough=_Roughness;
                if (_Patina>.01) {
                    float broad=mineral(i.local*33+.214), chips=mineral(i.local*135+.91), dust=mineral(i.local*410+.355);
                    float stain=smoothstep(.595,.78,broad*.46+chips*.32+dust*.22);
                    float oxide=_Patina*saturate(.75*stain+.48*smoothstep(.77,.91,dust));
                    color*=.9+.2*chips;
                    color=lerp(color,float3(.021,.188,.148)*(.6+.67*broad),oxide);
                    metal=lerp(metal,.22,oxide);
                    rough*=.82+.30*chips+.14*dust+.43*oxide;
                }
                float3 diffuse=color*(1-metal);
                float3 f0=lerp(float3(.042,.047,.053),color,metal);
                float fres=pow(1-saturate(dot(v,n)),4);
                float3 spec=f0+.67*(1-f0)*fres;
                float3 r=reflect(-v,n);
                float3 key=normalize(float3(-.65,1,-.75)), rim=normalize(float3(.43,.86,.71)), fill=normalize(float3(.95,.27,-.68));
                float3 warm=float3(1,.866,.71), cool=float3(.57,.87,1);
                // The museum is brighter and warmer than the original dark studio.
                float3 light=lerp(float3(.30,.24,.19),float3(.46,.47,.46),saturate(n.y*.58+.5))
                    +warm*1.1*saturate(dot(n,key))+cool*.5*saturate(dot(n,rim))
                    +float3(.60,.66,.72)*.55*saturate(dot(n,fill));
                float3 env=lerp(float3(.16,.125,.095),float3(.38,.42,.43),saturate(r.y+.4));
                env+=warm*3.6*area(r,key,float2(.50,.15),rough);
                env+=float3(.81,.97,1)*3.4*area(r,rim,float2(.57,.088),rough*.72);
                env+=cool*1.8*area(r,fill,float2(.06,.54),rough*.7);
                env+=warm*1.25*area(r,float3(-1,-.1,.33),float2(.24,.44),rough*.74);
                env+=float3(.84,.54,.22)*1.21*area(r,float3(.1,-.48,-1),float2(.88,.043),rough);
                env+=float3(.47,.61,.67)*.5*smoothstep(.07,.86,r.y);
                env+=metal*float3(.40,.33,.23)*area(r,float3(.28,.005,-1),float2(.31,.82),.32);
                float3 col=diffuse*light+spec*env+color*_Glow;
                if (_Jade>.01) {
                    float cloudy=mineral(i.local*118);
                    col*=lerp(1,.76+.30*cloudy,_Jade);
                    col+=_Jade*float3(.045,.23,.115)*((1-saturate(dot(n,v)))*.88+.23)*(.68+.55*cloudy);
                }
                float3 shoulder=max(col-.56,0);
                col=min(col,.56)+shoulder/(1+shoulder/.46);
                return float4(LinearToGammaSpace(max(0,col)),1);
            }
            ENDCG
        }
    }
    Fallback "VertexLit"
}
