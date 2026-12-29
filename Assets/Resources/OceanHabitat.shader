Shader "Gallery/OceanHabitat" {
 Properties {
  _Layer("Detail, school or projection", Float) = 0
  _Depth("Write depth", Int) = 1
  _Tide("Seconds since room completion", Float) = -1
 }
 SubShader {
  Tags {"Queue"="Geometry+2" "RenderType"="Opaque"}
  Pass {
   Cull Off
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite [_Depth]
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float _Tide,_Layer;
   struct v2f {float4 vertex:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; fixed3 tint:COLOR;};
   v2f vert(appdata_full v){
     v2f o;
     float3 p=v.vertex.xyz;
     if(_Layer>.5 && _Layer<1.5){
        float t=_Time.y;
        float ready=smoothstep(0,1.75,_Tide);
        float a=t*1.1+p.z*1.37+p.x;
        p.y+=(.10+.11*ready)*sin(a)+.06*cos(a*1.74);
        p.z+=(.35+.17*ready)*sin(t*.72+p.y);
        p.x+=.13*cos(a-1.1);
     }
     o.vertex=UnityObjectToClipPos(float4(p,1));o.p=p;o.n=v.normal;o.tint=v.color.rgb;
     return o;
   }
   // Intersect two staggered rows of hexagons, deformed by travelling waves.
   float caustic(float2 uv,float t){
     float2 q=uv+.158*sin(uv.yx*3.41+t*float2(.69,-.57))+.117*cos(uv*.95+uv.yx*1.76-t*.47);
     const float2 basis=float2(1.73205,1);
     float2 a=frac(q/basis)-.5;
     float2 b=frac(q/basis+.5)-.5;
     a*=basis;b*=basis;
     float2 cell=abs(dot(a,a)<dot(b,b)?a:b);
     float edge=.5-max(dot(cell,float2(.866025,.5)),cell.y);
     float thin=.004+min(.065,fwidth(edge));
     return (1-smoothstep(.005,.018+thin,edge))*.63+(1-smoothstep(0,.088+thin,edge))*.37;
   }
   fixed4 frag(v2f i):SV_Target{
     float3 p=i.p;
     float t=_Time.y;
     float pulse=_Tide*10.6-(p.x+12);
     float crest=step(0,_Tide)*(1-smoothstep(.08,1.36,abs(pulse)));
     float restored=smoothstep(-.25,1,pulse)*step(0,_Tide);
     if(_Layer<1.5){
        float mobile=step(.5,_Layer);
        float lit=lerp(.97,.83+.25*abs(dot(i.n,float3(-.45,.781,.41))),mobile);
        float shine=.5+.5*sin(p.y*3+p.z*.93+t*.69+p.x*.7);
        float3 rgb=i.tint*(lit+restored*.10);
        rgb+=float3(.08,.20,.21)*shine*shine*(.33+.48*restored);
        rgb+=float3(.38,.32,.17)*crest;
        return fixed4(rgb,1);
     }
     float ceiling=step(6,p.y);
     float2 uv=p.xz*float2(.76,.72);
     float2 drift=t*float2(.14,-.11);
     float vein=caustic(uv+drift,t);
     float band=.5+.5*sin(uv.x*1.6+uv.y*1.3+sin(uv.y*2.36+t*.77)+t*.62);
     float3 deep=lerp(float3(.032,.447,.775),float3(.046,.896,.836),band);
     float3 color=lerp(deep,float3(.86,1,1),vein*.92);
     float opacity=.16+restored*.21+ceiling*.35+(.26+.21*restored)*vein;
     // Concentric ribbons around the two raised display plinths.
     float radial=length(float2(p.x+4.6,abs(p.z)-3.62));
     float rim=1-smoothstep(.04,.093,abs(radial-2.62));
     float band2=1-smoothstep(.012,.04,abs(radial-2.78));
     float gold=restored*(1-ceiling)*max(rim,band2);
     color=lerp(color,float3(1,.78,.22),gold);
     color=lerp(color,float3(.88,1,.96),crest);
     return fixed4(color,saturate(opacity+.5*crest+.57*gold));
   }
   ENDCG
  }
 }
}
