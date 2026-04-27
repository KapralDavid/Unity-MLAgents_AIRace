using UnityEditor;
using UnityEngine;

public class ConvertToURP : EditorWindow
{
    [MenuItem("Tools/Convert All Legacy & Standard Materials to URP Lit")]
    public static void ConvertMaterials()
    {
        string[] guids = AssetDatabase.FindAssets("t:Material");
        int convertedCount = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);

            string shaderName = mat.shader.name;

            bool isStandard = shaderName == "Standard" || shaderName == "Standard (Specular setup)";
            bool isLegacy = shaderName.Contains("Legacy Shaders");

            if (isStandard || isLegacy)
            {
                Texture mainTex = mat.GetTexture("_MainTex");
                Color color = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;

                mat.shader = Shader.Find("Universal Render Pipeline/Lit");

                if (mainTex != null)
                    mat.SetTexture("_BaseMap", mainTex);

                mat.SetColor("_BaseColor", color);

                convertedCount++;
                Debug.Log($"Converted: {mat.name} from {shaderName}");
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"✅ Conversion complete. Total materials updated: {convertedCount}");
    }
}