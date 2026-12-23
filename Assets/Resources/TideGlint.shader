Shader "Museum/TideGlint"
{
    SubShader
    {
        Tags { "Queue"="Transparent+10" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            ZWrite Off
            ZTest LEqual
            Offset -1,-1
            Blend SrcAlpha One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Sweep;
            float _Beat;
            struct v2f {
                float4 pos:SV_POSITION;
                float stripe:TEXCOORD0;
                float rim:TEXCOORD1;
            };
            v2f vert(appdata_base v){
                v2f o;
                o.pos=UnityObjectToClipPos(v.vertex);
                float3 world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.stripe=dot(_Sweep.xyz,world)+_Sweep.w;
                o.rim=1-abs(dot(UnityObjectToWorldNormal(v.normal),normalize(_WorldSpaceCameraPos-world)));
                return o;
            }
            fixed4 frag(v2f i):SV_Target{
                float q=i.stripe-lerp(-.23,1.24,_Beat);
                float band=1-smoothstep(.022,.112,abs(q));
                float glint=1-smoothstep(.006,.023,abs(q+.145));
                float3 tint=lerp(float3(.13,.79,.96),float3(1,.8,.34),glint);
                float edge=saturate(i.rim*i.rim);
                float light=band*.66+glint*.78+edge*.55+.24*saturate(1-6*_Beat);
                return float4(tint+band*.53,light*(1-smoothstep(.66,1,_Beat)));
            }
            ENDCG
        }
    }
}
