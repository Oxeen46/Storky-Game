using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Storky.Editor
{
    // Build başlarken Unity paketindeki DebugOccluder shader'ının saklı derleme mesajını siler.
    // Shader yalnızca HDRP'nin hata ayıklama ekranı içindir, oyuna girmez; ama Unity, içe aktarırken sakladığı
    // "implicit truncation of vector type" uyarısını her build'de konsola yeniden yazıyordu (Oturum 42).
    class BuildUyariTemizligi : IPreprocessBuildWithReport
    {
        const string shaderYolu = "Packages/com.unity.render-pipelines.core/Runtime/RenderPipelineResources/GPUDriven/DebugOccluder.shader";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport rapor)
        {
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderYolu);
            if (shader != null) ShaderUtil.ClearShaderMessages(shader);
        }
    }
}
