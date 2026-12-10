using System.IO;
using UnityEngine;
using UnityEditor;

namespace Blep.Editor {

public class SaveRenderTextureToFile {

    // Save render texture to a png with the same name
    private static void _SavePNG(RenderTexture rt) {
        string path = Path.ChangeExtension(AssetDatabase.GetAssetPath(rt), ".png");
        TextureUtility.SaveFromEditor(rt, path);
    }

    private static void _SaveEXR(RenderTexture rt) {
        string path = Path.ChangeExtension(AssetDatabase.GetAssetPath(rt), ".exr");
        TextureUtility.SaveFromEditor(rt, path, 0, Texture2D.EXRFlags.OutputAsFloat);

        // // Force to float
        // var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        // if (importer == null) return;

        // importer.mipmapEnabled       = false;
        // importer.sRGBTexture         = false;
        // importer.textureType = TextureImporterType.SingleChannel;
        // importer.textureShape = TextureImporterShape.Texture2D;
        // importer.npotScale = TextureImporterNPOTScale.None;
        // importer.textureCompression  = TextureImporterCompression.Uncompressed;

        // var settings = importer.GetDefaultPlatformTextureSettings();
        // settings.format = TextureImporterFormat.RFloat;
        // settings.textureCompression = TextureImporterCompression.Uncompressed;
        // importer.SetPlatformTextureSettings(settings);

        // EditorUtility.SetDirty(importer);
        // importer.SaveAndReimport();
    }

    // Menu
    [MenuItem("Assets/Save RenderTexture to PNG")]
    public static void SavePNG() =>
        _SavePNG(Selection.activeObject as RenderTexture);
    [MenuItem("Assets/Save RenderTexture to EXR")]
    public static void SaveEXR() =>
        _SaveEXR(Selection.activeObject as RenderTexture);

    // Menu validation
    [MenuItem("Assets/Save RenderTexture to PNG", true)]
    public static bool SavePNGValidation() =>
        Selection.activeObject is RenderTexture;
    [MenuItem("Assets/Save RenderTexture to EXR", true)]
    public static bool SaveEXRValidation() =>
        Selection.activeObject is RenderTexture;

    // Context menu
    [MenuItem("CONTEXT/RenderTexture/Save to PNG")]
    static void SavePNG(MenuCommand command) =>
        _SavePNG(command.context as RenderTexture);
    [MenuItem("CONTEXT/RenderTexture/Save to EXR")]
    static void SaveEXR(MenuCommand command) =>
        _SaveEXR(command.context as RenderTexture);
}

}
