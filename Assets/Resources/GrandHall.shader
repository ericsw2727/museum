Shader "Gallery/GrandHall" {
 Properties { _Level("Level", Float)=0  _Hub("Room centre and base", Vector)=(0,0,0,0) }
 SubShader {
   Tags {"Queue"="Geometry" "RenderType"="Opaque"}
   Pass {
    Cull Off
    CGPROGRAM
    #pragma target 3.0
    #pragma vertex vert
    #pragma fragment frag
    #include "UnityCG.cginc"
    float4 _Hub;
    float _Level;
    struct input { float4 vertex:POSITION; float3 normal:NORMAL; fixed4 color:COLOR; };
    struct v2f { float4 pos:SV_POSITION; float3 w:TEXCOORD0; float3 n:TEXCOORD1; fixed4 tint:COLOR; };
    v2f vert(input v) {
        v2f o;
        o.pos=UnityObjectToClipPos(v.vertex);
        o.w=mul(unity_ObjectToWorld,v.vertex).xyz;
        o.n=UnityObjectToWorldNormal(v.normal);
        o.tint=v.color;return o;
    }
    float hash(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
    float noise(float2 p){
        float2 a=floor(p), f=frac(p);f=f*f*(3-2*f);
        return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
    }
    float beam(float x,float width,float softness){
        return smoothstep(width,width+softness,abs(frac(x+.5)-.5));
    }
    fixed4 frag(v2f i,fixed facing:VFACE):SV_Target{
        float3 p=i.w, n=normalize(i.n)*sign(facing);
        float3 eye=_WorldSpaceCameraPos.xyz-p;
        p.y-=_Level;
        float d=length(eye);float3 v=eye/max(.001,d);
        float3 light=normalize(float3(-.52,.8,.36));
        float3 col=i.tint.rgb;
        float t=i.tint.a;
        float2 q=p.xz;
        bool nave=abs(_Hub.x)<1;
        float2 room=abs(q-_Hub.xy);
        float wall=nave?9-abs(q.x):min(12-room.x,8-room.y);
        float2 rel=q-_Hub.zw;
        rel.y=room.y-3.62;
        float plinth=length(rel);
        if(t<.3){
            float cloud=smoothstep(.39,.78,noise(q*.136)+noise(q*.48)*.21);
            return float4(lerp(float3(.48,.81,.96),float3(1,.99,.92),cloud+.2*(1-abs(v.y))),1);
        }
        float3 lit=lerp(float3(.65,.61,.61),float3(.87,.89,.94),n.y*.5+.5);
        lit+=float3(.26,.20,.105)*saturate(dot(n,light));
        lit+=.04*saturate(p.y*.4)+.03*n.x;
        float3 reflected=reflect(-v,n);
        float spec=pow(saturate(dot(n,normalize(light+v))),28);
        float graz=pow(1-saturate(dot(v,n)),3);
        if(t>.53 && t<.68){
            float2 wood=abs(n.z)>.6?p.xy:p.zy;
            if(abs(n.y)>.6)wood=q;
            col*=.90+noise(wood*float2(28,1.6))*.16+noise(wood*float2(75,5.2))*.06;
        }
        lit*=.76+.24*smoothstep(-.05,.75,p.y+max(0,n.y)*.65);
        // Tall glazed roof. Repeat the pattern of rafters across the sun patches.
        float2 s=q+float2(-.47,.22)*p.y;
        float shade=beam(s.y/2,.027,.044)*beam((s.x+.5)/2.1,.012,.044);
        float sky=nave ? 1-smoothstep(4.3,5.2,abs(s.x-1.65)) : .7*(1-smoothstep(2.8,3.8,length(s-_Hub.xy-float2(.66,0))));
        float sun=shade*sky;
        lit+=float3(.12,.084,.04)*sun*saturate(dot(n,light));
        if(p.y<.065 && n.y>.5){
            float edge=smoothstep(-.15,.85,wall);
            lit*=.77+.23*edge;
            if(nave){
                float2 colDist=float2(abs(q.x)-7.2,abs(frac((q.y+6.5)/16+.5)-.5)*16);
                lit*=.71+.29*smoothstep(.46,1.76,length(colDist));
            }else{
                float2 cab=float2((q.x-_Hub.x)*sign(_Hub.x)+3.47,room.y-4.60);
                cab.x-=clamp(round(cab.x/2.2),-1,1)*2.2;
                lit*=.64+.36*smoothstep(.7,1.34,max(abs(cab.x),abs(cab.y)));
                lit*=.64+.36*smoothstep(2.16,3.21,plinth);
                lit*=1-.15*(1-smoothstep(1.65,2.9,length(rel+float2(-.64,.28))));
            }
            if(t<.5){
                float2 grid=q/1.6;
                float2 edge=abs(frac(grid)-.5);float g=.5-max(edge.x,edge.y);
                float aa=max(.00001,fwidth(g));
                col*=1-.18*(1-smoothstep(.002-aa,.003+aa,g));
                col*=.956+hash(floor(grid))*.044+.041*noise(q*19);
                float2 rp=q+reflected.xz*3/max(.08,reflected.y);
                float glow=smoothstep(.42,.98,cos(rp.y*1.65))*smoothstep(.0,.65,cos(rp.x*1.12));
                lit+=float3(.21,.17,.12)*glow*pow(1-saturate(v.y),1.5);
            }
        }
        else if(!nave){
            if(p.y>.78 && p.y<.8 && n.y>.9)lit*=.61+.39*smoothstep(.39,2.25,plinth);
            lit+=.12*(1-smoothstep(1.3,3.6,plinth))*smoothstep(.25,1.25,p.y);
            lit*=.86+.14*smoothstep(-.42,1.1,7.8-min(room.x,room.y));
        }
        float brass=saturate((col.r-col.b-.3)*3)*saturate((col.g-.44)*3);
        float3 result=col*lit+spec*(.045+brass*.33)+graz*(.04+brass*.11);
        if(t>.70 && t<.88)result=col*1.09;
        float air=saturate((d-8)/125);
        result=lerp(result,float3(.98,.87,.73),air*.67);
        return float4(result,1);
    }
    ENDCG
   }
 }
}
