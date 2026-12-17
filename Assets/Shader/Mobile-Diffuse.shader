// Rebuilt from APK evidence: tools/shader-extract/shader_04_Mobile-Diffuse.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 6.1.4 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL + UnityCG helpers (Unity 4.7 built-in family)
Shader "Mobile/Diffuse" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader {
 
 LOD 150
 Tags { "RenderType"="Opaque" }
  Pass {
    Name "FORWARD"
    Tags { "LIGHTMODE"="ForwardBase" "SHADOWSUPPORT"="true" "RenderType"="Opaque" }



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_fwdbase
  #pragma multi_compile_fog
  #include "UnityCG.cginc"
  #include "Lighting.cginc"
  #include "AutoLight.cginc"

  struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 texcoord : TEXCOORD0; float2 texcoord1 : TEXCOORD1; };
  struct v2f {
      float4 pos : SV_POSITION;
      float2 uv : TEXCOORD0;
      fixed3 amb : TEXCOORD1;
      fixed3 diff : TEXCOORD2;
      SHADOW_COORDS(3)
      UNITY_FOG_COORDS(4)
  };

  sampler2D _MainTex;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      float3 worldNormal = UnityObjectToWorldNormal(v.normal);
      o.amb = ShadeSH9(float4(worldNormal, 1.0));
  #ifdef LIGHTMAP_ON
      o.amb = DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw));
  #endif
      o.diff = _LightColor0.rgb * saturate(dot(worldNormal, _WorldSpaceLightPos0.xyz));
      TRANSFER_VERTEX_TO_FRAGMENT(o);
      UNITY_TRANSFER_FOG(o, o.pos);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed4 c = tex2D(_MainTex, i.uv);
      c.rgb *= i.amb + i.diff * LIGHT_ATTENUATION(i);
      UNITY_APPLY_FOG(i.fogCoord, c);
      return c;
  }
  ENDCG
 }

  Pass {
    Name "PREPASS"
    Tags { "LIGHTMODE"="PrePassBase" "RenderType"="Opaque" }
    Fog { Mode Off }



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "UnityCG.cginc"

  struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
  struct v2f { float4 pos : SV_POSITION; fixed3 normal : TEXCOORD0; };

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.normal = normalize(UnityObjectToWorldNormal(v.normal)) * 0.5 + 0.5;
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      return fixed4(i.normal, 0.0);
  }
  ENDCG
 }

  Pass {
    Name "PREPASS"
    Tags { "LIGHTMODE"="PrePassFinal" "RenderType"="Opaque" }
    ZWrite Off



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile _ LIGHTMAP_ON
  #pragma multi_compile_fog
  #include "UnityCG.cginc"

  struct appdata { float4 vertex : POSITION; float2 texcoord : TEXCOORD0; float2 texcoord1 : TEXCOORD1; };
  struct v2f {
      float4 pos : SV_POSITION;
      float2 uv : TEXCOORD0;
      float2 uvlm : TEXCOORD1;
      UNITY_FOG_COORDS(2)
  };

  sampler2D _MainTex;
  float4 _MainTex_ST;

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.uvlm = v.texcoord1.xy * unity_LightmapST.xy + unity_LightmapST.zw;
      UNITY_TRANSFER_FOG(o, o.pos);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed4 c = tex2D(_MainTex, i.uv);
  #ifdef LIGHTMAP_ON
      c.rgb *= DecodeLightmap(UNITY_SAMPLE_TEX2D(unity_Lightmap, i.uvlm));
  #endif
      UNITY_APPLY_FOG(i.fogCoord, c);
      return c;
  }
  ENDCG
 }

}

Fallback "Mobile/VertexLit"
}