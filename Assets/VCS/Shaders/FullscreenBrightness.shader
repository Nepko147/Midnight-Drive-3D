Shader "Custom/URP/FullscreenBrightness"
{
    Properties
    {
        // ƒл€ отладки в инспекторе, в рантайме перезаписываетс€ глобальной переменной
        _Brightness ("Brightness", Range(0.2, 2.0)) = 1.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline" = "UniversalPipeline" }
        LOD 100
        ZWrite Off Cull Off

        Pass
        {
            Name "BrightnessPass"

            HLSLPROGRAM
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #pragma vertex Vert
            #pragma fragment Frag

            // √лобальна€ переменна€, которую мы будем мен€ть из C# через Shader.SetGlobalFloat
            float _GlobalBrightness;

            half4 Frag (Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                
                // „итаем исходный пиксель экрана
                half4 color = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, input.texcoord);

                // ≈сли глобальна€ €ркость еще не задана (равна 0 при старте), используем 1.0
                float brightness = _GlobalBrightness > 0.001 ? _GlobalBrightness : 1.0;

                // ”множаем RGB на коэффициент €ркости, оставл€€ альфу нетронутой
                color.rgb *= brightness;

                return color;
            }
            ENDHLSL
        }
    }
}