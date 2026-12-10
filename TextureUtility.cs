using System;
using System.IO;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Blep {

// Utility class for loading sprite from files

    public static class TextureUtility {

        private static bool _HasExtension(string path, string extension) =>
            path.EndsWith(extension, StringComparison.InvariantCultureIgnoreCase);

        public static bool IsJPGPath(string path) =>
            _HasExtension(path, ".jpg") || _HasExtension(path, ".jpeg");

        public static bool IsPNGPath(string path) =>
            _HasExtension(path, "png");

        public static bool IsEXRPath(string path) =>
            _HasExtension(path, "exr");

        public static bool IsImagePath(string path) =>
            IsJPGPath(path) || IsPNGPath(path) || IsEXRPath(path);

        public static Texture2D Create(byte[] data, bool compress=true, bool markNonReadable=true) {

            // Create texture and load it with image data
            var tex = new Texture2D(2, 2);
            if (tex.LoadImage(data, markNonReadable)) {
								tex.wrapMode = TextureWrapMode.Clamp;
                if (compress) {
                    tex.Compress(true);
                }
                return tex;
            }

            return null;
        }

        // Load synchoronously
        public static Texture2D Load(string path, bool compress=true, bool markNonReadable=true) {
            Texture2D tex = Create(File.ReadAllBytes(path), compress, markNonReadable);
            tex.name = Path.GetFileName(path);
            return tex;
        }

        // Load asynchoronously using UWR. Seems to be the easiest way, and
        // possibly the most effecient since unity might be able to decode and
        // load the texture in another thread, whereas I can only do it in the
        // main thread.
        public static async Awaitable<Texture2D> LoadAsync(string path) {
            var url = "file://" + path;
            using (var uwr = UnityWebRequestTexture.GetTexture(url, nonReadable: true)) {
                await uwr.SendWebRequest();

                switch (uwr.result) {
                    case UnityWebRequest.Result.Success:
                        var tex = ((DownloadHandlerTexture) uwr.downloadHandler).texture;
                        tex.name = Path.GetFileName(path);
                        return tex;

                    case UnityWebRequest.Result.ConnectionError:
                    case UnityWebRequest.Result.ProtocolError:
                        throw new FileNotFoundException(uwr.error);

                    case UnityWebRequest.Result.DataProcessingError:
                        throw new IOException(uwr.error);
                }
            }

            return null;
        }

        // Load asynchoronously using a coroutine
        public static void LoadAsync(string path,
                                     Action<Texture2D> onOk, Action<string> onError) =>
            Dispatcher.RunInCoroutine(_LoadAsync(path, onOk, onError));

        // Load asynchoronously using a coroutine
        private static IEnumerator _LoadAsync(string path,
                                              Action<Texture2D> onOk, Action<string> onError) {
            var url = "file://" + path;
            using (var uwr = UnityWebRequestTexture.GetTexture(url, nonReadable: true)) {
                yield return uwr.SendWebRequest();

                switch (uwr.result) {
                    case UnityWebRequest.Result.Success:
                        var tex = ((DownloadHandlerTexture) uwr.downloadHandler).texture;
                        tex.name = Path.GetFileName(path);
                        onOk(tex);
                        break;
                    case UnityWebRequest.Result.ConnectionError:
                    case UnityWebRequest.Result.ProtocolError:
                        onError($"Can't find image at '{path}' [{uwr.error}]");
                        break;
                    case UnityWebRequest.Result.DataProcessingError:
                        onError($"Can't read image at '{path}' [{uwr.downloadHandler.error}]");
                        break;
                }
            }
        }

        public static byte[] Encode(Texture src, string path,
                                    int jpgQuality=95,
                                    Texture2D.EXRFlags exrFlags=Texture2D.EXRFlags.None) {

            // If it's a RenderTexture, copy to a texture first (float will work for all)
            if (src is RenderTexture) {
                var tex = new Texture2D(src.width, src.height, TextureFormat.RGBAFloat, false, false);
                tex.ReadPixels(src as RenderTexture);
                src = tex;
            }

            // Using WebCamTexture class triggers PITA checks that you've added a description
            // of your use case.
            // else if (src is WebCamTexture) {
            //     var tex = new Texture2D(src.width, src.height, TextureFormat.ARGB32, false, false);
            //     tex.SetPixels((src as WebCamTexture).GetPixels());
            //     tex.Apply();
            //     src = tex;
            // }

            if (src is Texture2D) {
                var tex = src as Texture2D;
                if (IsJPGPath(path)) return tex.EncodeToJPG(jpgQuality);
                if (IsEXRPath(path)) return tex.EncodeToEXR(exrFlags);
                if (IsPNGPath(path)) return tex.EncodeToPNG();
                throw new ArgumentException($"Can't recognize image type for {path}");
            }

            throw new ArgumentException("Can only encode Texture2Ds and RenderTextures");
        }

        public static void Save(Texture src, string path, int jpgQuality=95) =>
            File.WriteAllBytes(path, Encode(src, path, jpgQuality));

        public static async Awaitable SaveAsync(Texture src,
                                                string path, int jpgQuality=95) =>
            await File.WriteAllBytesAsync(path, Encode(src, path, jpgQuality));

    #if UNITY_EDITOR
    // Useful from editor scripts where you don't want to overwrite 
    public static void SaveFromEditor(Texture src, string path,
                                      int jpgQuality=95,
                                      Texture2D.EXRFlags exrFlags=Texture2D.EXRFlags.None) {
        if (! File.Exists(path) ||
            UnityEditor.EditorUtility.DisplayDialog
            ("Overwrite?",
             $"'{Path.GetFileName(path)}' exists. Do you want to replace it?",
             "Replace", "Cancel")) {
            TextureUtility.Save(src, path);
            UnityEditor.AssetDatabase.ImportAsset(path);
            Debug.Log("Saved to " + path);
        }
    }
    #endif
}

}
