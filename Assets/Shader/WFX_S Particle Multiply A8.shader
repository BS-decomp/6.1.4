// Rebuilt from APK evidence: tools/shader-extract/shader_46_WFX_S_Particle_Multiply_A8.txt
// Properties, subshader LOD/tags, pass state and SetTexture are copied verbatim
// from the 6.1.4 Shader object; the program bodies are CG translations of the
// compiled GLSL stored in the same file. Origin: own, from APK GLSL (WFX 4 family, Asset Store asset)
Shader "WFX/Multiply Alpha8" {
Properties {
 _MainTex ("Particle Texture", 2D) = "white" {}
 _InvFade ("Soft Particles Factor", Range(0.01,3)) = 1
}
SubShader {
 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    BindChannels {
     Bind "vertex", Vertex
     Bind "color", Color
     Bind "texcoord", TexCoord
    }
    ZWrite Off
    Cull Off
    Fog {
     Color (1,1,1,1)
    }
    Blend Zero SrcColor



  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_particles
  #include "UnityCG.cginc"

  sampler2D _MainTex;
  float4 _MainTex_ST;
  UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
  float _ScrollSpeed;
  float _InvFade;
  fixed4 _TintColor;

  struct appdata {
      float4 vertex : POSITION;
      float4 color : COLOR;
      float2 texcoord : TEXCOORD0;
  };
  struct v2f {
      float4 pos : SV_POSITION;
      fixed4 color : COLOR;
      float2 uv : TEXCOORD0;
      float4 projPos : TEXCOORD1;
  };

  float scroll_offset ()
  {
      float t = _Time.x * _ScrollSpeed;
      float f = frac(abs(t));
      return (t >= 0.0) ? f : -f;
  }

  v2f vert (appdata v)
  {
      v2f o;
      o.pos = UnityObjectToClipPos(v.vertex);
      o.color = v.color;
      o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
      o.projPos = ComputeScreenPos(o.pos);
      COMPUTE_EYEDEPTH(o.projPos.z);
      return o;
  }

  fixed4 frag (v2f i) : SV_Target
  {
      fixed4 col = i.color;
  #ifdef SOFTPARTICLES_ON
      float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
      col.a *= saturate(_InvFade * (sceneZ - i.projPos.z));
  #endif

      col.a *= tex2D(_MainTex, i.uv).a;
      return fixed4(col.rgb * col.a, 1.0);
  }
  ENDCG
 }

}

SubShader {
 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    BindChannels {
     Bind "vertex", Vertex
     Bind "color", Color
     Bind "texcoord", TexCoord
    }
    ZWrite Off
    Cull Off
    Fog {
     Color (1,1,1,1)
    }
    Blend Zero SrcColor
    SetTexture [_MainTex] { combine texture alpha * primary }
    SetTexture [_MainTex] { ConstantColor (1,1,1,1) combine previous lerp(previous) constant }

 }

}

SubShader {
 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
  Pass {
    Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="true" "RenderType"="Transparent" }
    BindChannels {
     Bind "vertex", Vertex
     Bind "color", Color
     Bind "texcoord", TexCoord
    }
    ZWrite Off
    Cull Off
    Fog {
     Color (1,1,1,1)
    }
    Blend Zero SrcColor
    SetTexture [_MainTex] { ConstantColor (1,1,1,1) combine texture alpha lerp(texture) constant }

 }

}

}