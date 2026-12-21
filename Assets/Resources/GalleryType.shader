Shader "Gallery/Type" {
 Properties { _MainTex("Texture", 2D)="white" {} _Color("Tint",Color)=(1,1,1,1) }
 SubShader {
    Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
    Pass {
      Blend SrcAlpha OneMinusSrcAlpha
      ZWrite Off
      Cull Off
      CGPROGRAM
      #pragma vertex vert
      #pragma fragment frag
      #include "UnityCG.cginc"
      struct input {float4 vertex:POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0;};
      struct v2f {float4 pos:SV_POSITION; fixed4 color:COLOR; float2 uv:TEXCOORD0;};
      sampler2D _MainTex;
      fixed4 _Color;
      v2f vert(input v){v2f o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.uv; o.color=v.color*_Color;return o;}
      fixed4 frag(v2f i):SV_Target {return fixed4(i.color.rgb,tex2D(_MainTex,i.uv).a*i.color.a);}
      ENDCG
    }
 }
}

