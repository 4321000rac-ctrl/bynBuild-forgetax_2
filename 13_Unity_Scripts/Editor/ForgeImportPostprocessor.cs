#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
/// Applies Android import defaults by folder. Place inside an Editor folder.
public class ForgeImportPostprocessor : AssetPostprocessor {
    void OnPreprocessTexture(){
        var ti = (TextureImporter)assetImporter; string p = assetPath;
        if (!p.Contains("FORGETAX_MOBILE_ART")) return;
        bool ui = p.Contains("06_UI") || p.Contains("10_Branding");
        int max = (p.Contains("05_Dragon") || p.Contains("Relic_Machine")) ? 2048 : 1024;
        if (ui) { ti.textureType = TextureImporterType.Sprite; ti.mipmapEnabled = false; max = 2048; }
        else {
            ti.mipmapEnabled = true;
            if (p.EndsWith("_N.png")) ti.textureType = TextureImporterType.NormalMap;
            if (p.EndsWith("_MRO.png") || p.EndsWith("_N.png")) ti.sRGBTexture = false;
        }
        var s = ti.GetPlatformTextureSettings("Android");
        s.overridden = true; s.maxTextureSize = max;
        s.format = ui ? TextureImporterFormat.ASTC_4x4 : TextureImporterFormat.ASTC_6x6;
        ti.SetPlatformTextureSettings(s);
    }
    void OnPreprocessModel(){
        var mi = (ModelImporter)assetImporter;
        if (!assetPath.Contains("FORGETAX_MOBILE_ART")) return;
        mi.meshCompression = ModelImporterMeshCompression.Medium;
        mi.isReadable = false; mi.optimizeMeshPolygons = true; mi.optimizeMeshVertices = true;
        mi.importCameras = false; mi.importLights = false;
    }
}
#endif
