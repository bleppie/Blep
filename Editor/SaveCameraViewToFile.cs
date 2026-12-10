using System.IO;
using UnityEngine;
using UnityEditor;

namespace Blep.Editor {

public class SaveCameraViewToFile {

    // Save camera screen shot
    public static void _Save(Camera camera) {
        int width = 2049;
        int height = (int) ((width / camera.aspect) + 0.5f);

        RenderTexture rt = new RenderTexture(width, height, 24,
                                             RenderTextureFormat.ARGB32,
                                             RenderTextureReadWrite.sRGB);

        RenderTexture oldRT = camera.targetTexture;
        camera.targetTexture = rt;
        camera.Render();
        camera.targetTexture = oldRT;

        var baseFileName = $"Assets/{camera.name}Screenshot";
        var fileName = $"{baseFileName}.png";
        var fileCount = 1;
        while (File.Exists(fileName)) {
            fileName = $"{baseFileName}{fileCount++:D2}.png";
        }
        TextureUtility.SaveFromEditor(rt, fileName);
    }

    // Menu
    [MenuItem("Tools/Save Camera View to File")]
    public static void Save() =>
        _Save(Selection.activeGameObject.GetComponent<Camera>());

    // Menu Validation
    [MenuItem("Tools/Render Camera to file", true)]
    public static bool SaveValidation() =>
        Selection.activeGameObject?.GetComponent<Camera>() != null;

    // Context menu
    [MenuItem("CONTEXT/Camera/Save to File")]
    static void Save(MenuCommand command) =>
        _Save(command.context as Camera);
}

}
