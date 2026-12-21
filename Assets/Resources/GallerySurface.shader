Shader "Gallery/Sunlit" {
 Properties { _MainTex("Texture", 2D)="white" {} _Color("Tint",Color)=(1,1,1,1) _Finish("Finish",Float)=0 }
 SubShader {
   Tags {"RenderType"="Opaque" "Queue"="Geometry"}
   Pass {
     Tags {"LightMode"="ForwardBase"}
     CGPROGRAM
     #pragma vertex vert
     #pragma fragment frag
     #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
     #include "UnityCG.cginc"
     #include "Lighting.cginc"
     #include "AutoLight.cginc"
     struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 w:TEXCOORD1; float3 n:TEXCOORD2; SHADOW_COORDS(3) };
     sampler2D _MainTex;
     float4 _MainTex_ST;
     float4 _Color;
     float _Finish;
     v2f vert(appdata_base v) {
         v2f o;
         o.pos=UnityObjectToClipPos(v.vertex); o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
         o.n=UnityObjectToWorldNormal(v.normal);o.uv=TRANSFORM_TEX(v.texcoord,_MainTex);
         TRANSFER_SHADOW(o)
         return o;
     }
     // Low-contrast stone and oak grain, locked in world space across panels.
     float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
     float noise(float2 p){float2 i=floor(p),f=frac(p); f=f*f*(3.-2.*f);
       return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);}
     fixed4 frag(v2f i):SV_Target {
       float3 n=normalize(i.n), p=i.w;
       float3 albedo=_Color.rgb*tex2D(_MainTex,i.uv).rgb;
       if(_Finish==3)return float4(albedo,1);
       float3 v=normalize(_WorldSpaceCameraPos.xyz-p);
       float3 l=normalize(_WorldSpaceLightPos0.xyz);
       float sun=SHADOW_ATTENUATION(i);
       float3 baseLight=lerp(float3(.73,.675,.635),float3(.87,.875,.91),n.y*.5+.5);
       baseLight+=.035*n.x+.024*min(p.y,3);
       float3 lit=baseLight+float3(.35,.28,.16)*sun*saturate(dot(n,l));
       float spec=pow(saturate(dot(normalize(l+v),n)),25)*sun;
       if(_Finish==1) {
           float2 q=p.xz+float2(p.y,p.y*.67);
           float nv=noise(q*4)*.045+noise(q*21)*.034+noise(q*93)*.022;
           albedo*=.95+nv;
           if(p.y<.02 && n.y>.9){
             float2 tile=abs(frac(q/1.2)-.5);
             float dist=.5-max(tile.x,tile.y);
             float aa=max(.0001,fwidth(dist));
             albedo*=1.-.20*(1.-smoothstep(.001-aa,.002+aa,dist));
             albedo*=.98+hash(floor(q/1.2))*.04;
             float3 reflected=reflect(-v,n);
             float2 rp=p.xz+reflected.xz*2.7/max(.08,reflected.y);
             float streak=smoothstep(.5,1.,cos(rp.x*2.84))*smoothstep(2.5,4.0,p.z+4);
             lit+=float3(.108,.085,.057)*streak*pow(1.-saturate(v.y),2);
             lit*=.84+.16*smoothstep(.0,.55,min(7-abs(p.x),6.5-abs(p.z)));
           }
       }
       if(_Finish==2){
          float2 q=(abs(n.z)>.6?p.xy:p.zy);
          if(abs(n.y)>.6)q=p.zx;
          albedo*=.9+.14*noise(float2(q.x*44,q.y*1.4))+.065*noise(float2(q.x*130,q.y*6));
       }
       if(_Finish==4){
           float halo=smoothstep(.0,.9, i.uv.y);
           lit+=float3(.24,.18,.085)*halo;
       }
       if(_Finish==5)lit+=float3(.25,.21,.11)*pow(1.-saturate(dot(v,n)),3);
       return float4(albedo*lit+spec*(_Finish==5?.6:.048),1);
     }
     ENDCG
   }
   UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
 }
 Fallback "Diffuse"
}
