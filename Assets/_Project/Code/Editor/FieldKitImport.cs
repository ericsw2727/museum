using UnityEditor;
using UnityEngine;

// Sprite UVs are measured in the source sheets. Preserve non-power-of-two
// sizes, alpha and ink edges, especially at low resolutions.
sealed class FieldKitImport : AssetPostprocessor
{
    void OnPreprocessTexture(){
        if(!assetPath.StartsWith("Assets/Resources/FieldKit/"))return;
        var t=(TextureImporter)assetImporter;
        t.textureType=TextureImporterType.Default;
        // Legacy GUID-only meta files can otherwise import these sheets as cubemaps.
        t.textureShape=TextureImporterShape.Texture2D;
        t.alphaSource=TextureImporterAlphaSource.FromInput;
        t.alphaIsTransparency=true;
        t.npotScale=TextureImporterNPOTScale.None;
        t.textureCompression=TextureImporterCompression.Uncompressed;
        t.mipmapEnabled=true;
        t.maxTextureSize=4096;
        t.wrapMode=TextureWrapMode.Clamp;
        t.filterMode=FilterMode.Trilinear;
        t.isReadable=false;
    }
}
