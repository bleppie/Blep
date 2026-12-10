using System;
using System.IO;
using UnityEngine;

namespace Blep {

[Serializable]
public class StreamingAsset {
    // Filled by dragging in inspector from StreamingAssets
    [SerializeField] private UnityEngine.Object _resource;

    // Path used at runtime to the StreamingAsset
    [SerializeField] [HideInInspector] private string _assetPath;

    // Full path used at runtime to the StreamingAsset
    public string path => Path.Combine(Application.streamingAssetsPath, _assetPath);
}

}
