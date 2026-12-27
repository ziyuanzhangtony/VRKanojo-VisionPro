using UnityEditor;
using UnityEngine;

public static class FixVisionOSTextures
{
    public static void Apply()
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D");
        int changed = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;
            var settings = importer.GetPlatformTextureSettings("visionOS");
            if (!settings.overridden || settings.format != TextureImporterFormat.ASTC_4x4)
            {
                settings.name = "visionOS";
                settings.overridden = true;
                settings.format = TextureImporterFormat.ASTC_4x4;
                settings.maxTextureSize = importer.maxTextureSize;
                settings.textureCompression = TextureImporterCompression.Compressed;
                importer.SetPlatformTextureSettings(settings);
                importer.SaveAndReimport();
                changed++;
            }
        }
        AssetDatabase.SaveAssets();
        Debug.Log("FixVisionOSTextures changed=" + changed + " of " + guids.Length);
    }
}
