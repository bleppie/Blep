using System;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;
using Blep;

// Add something like this to the top of your class:
// [CreateAssetMenu(fileName = "XXXSettings", menuName = "ScriptableObjects/XXXSettings", order = 1)]

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Blep {

#if UNITY_EDITOR
public class SaveAppSettings : AssetModificationProcessor {
    static string[] OnWillSaveAssets(string[] paths) {
        foreach (var pref in Resources.FindObjectsOfTypeAll<AppSettings>()) {
            pref.Save();
        }
        return paths;
    }
}
#endif

// Partial class for Unity.Scripting.LifecycleManagement
[JsonObject(MemberSerialization.Fields)]
public partial class AppSettings : ScriptableObject {
    // Name of the prefs file
    [JsonIgnore] public string prefsFileName;

    public enum FileLocation {
        Desktop,
        Application,
        StreamingAssets
    }
    // Folder where the prefs file lives
    [JsonIgnore] public FileLocation prefsLocation = FileLocation.StreamingAssets;

    // Path to folder where the prefs file lives (map FileLocation to a path)
    public string prefsLocationPath => prefsLocation switch {
        FileLocation.Desktop =>
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
        FileLocation.Application =>
            Environment.CurrentDirectory,
        FileLocation.StreamingAssets =>
            Application.streamingAssetsPath,
        _ => throw new ArgumentException("Invalid AppSettings.Location.")
    };

    // Full path to the prefs file
    public string prefsFilePath {
        get {
            Debug.Assert(!string.IsNullOrEmpty(prefsFileName),
                $"{GetType().Name} preferences file name is empty");
            var path = Path.Combine(prefsLocationPath, prefsFileName);
            if (! prefsFileName.EndsWith(".json")) {
                path += ".json";
            }

            return path;
        }
    }

    public event Action onChanged;

    // True if Load has been called. This is useful when testing networking and
    // a bootstrapper might load the settings and modify them before starting
    // the main scene. The main scene can check this before loading settings and
    // potentially overwriting the modified settings.
    public bool isLoaded { get; private set; }

    // When domain-reload is disabled, these private props keep their old
    // values, so reset them on play.
    [OnEnteringPlayMode]
    static void _ResetFields() {
        foreach (var instance in Resources.FindObjectsOfTypeAll<AppSettings>()) {
            instance.onChanged = null;
            instance.isLoaded = false;
            instance._watcher = null;
            instance._isDelayedSaving = false;
        }
    }

    // Must be called manually
    public void Changed() {
        OnChanged();
        onChanged?.Invoke();
    }

    // Watches the prefs file for changes
    private FileSystemWatcher _watcher;

    // Whether or not to watch for changes to the prefs file
    [JsonIgnore]
    public bool watchForChanges {
        get => _watcher != null;
        set => _Watch(value);
    }

    // Currently doing a delayed save?
    private bool _isDelayedSaving;

    public void Awake() {
        if (string.IsNullOrEmpty(prefsFileName)) {
            prefsFileName = GetType().Name + ".json";
        }

        #if UNITY_EDITOR
        Load(); // Make sure in sync with file
        #endif
    }

    public void OnDestroy() {
        watchForChanges = false;
    }

    public override string ToString() {
        //var json = JsonUtility.ToJson(this, true);
        var settings = new JsonSerializerSettings {
            ContractResolver = new FieldsOnlyContractResolver(),
            Formatting = Formatting.Indented
        };
        return JsonConvert.SerializeObject(this, settings);
    }

    [NaughtyAttributes.Button]
    public void Load() {
        if (File.Exists(prefsFilePath)) {
            Log.Info($"Loading {prefsFilePath}");
            var json = File.ReadAllText(prefsFilePath);
            //JsonUtility.FromJsonOverwrite(json, this);
            JsonConvert.PopulateObject(json, this);
            isLoaded = true;
            OnLoad();
            Changed();
        }
        else {
            Log.Warning($"Can't load '{prefsFilePath}', it doesn't exist");
        }
    }

    // Called by editor UI when a value changes
    public void OnValidate() =>
        Changed();

    // Call after load
    public virtual void OnLoad() {}

    // Call when something changes
    public virtual void OnChanged() {}

    [NaughtyAttributes.Button]
    public void Save() {
        Log.Info($"Saving {prefsFilePath}");

        // Backup existing prefs file
        if (File.Exists(prefsFilePath)) {
            try {
                File.Copy(prefsFilePath, prefsFilePath + ".bak", true);
            }
            catch (IOException ioe) {
                Log.Warning($"Couldn't back up '{prefsFilePath} [{ioe.Message}]");
            }
        }

        // Save
        File.WriteAllText(prefsFilePath, ToString());
    }

    public async Awaitable SaveAsync() {
        Log.Info($"Saving {prefsFilePath}");

        // Backup exoisting prefs file
        if (File.Exists(prefsFilePath)) {
            try {
                // File.CopyAsync doesn't exist
                // https://stackoverflow.com/questions/882686/asynchronous-file-copy-move-in-c-sharp
                using var src = new FileStream
                              (prefsFilePath,
                              FileMode.Open, FileAccess.Read, FileShare.Read,
                              4096, FileOptions.Asynchronous | FileOptions.SequentialScan);
                using var dst = File.Create(prefsFilePath + ".bak");
                await src.CopyToAsync(dst);
            }
            catch (IOException ioe) {
                Log.Warning($"Couldn't back up '{prefsFilePath} [{ioe.Message}]");
            }
        }

        // Save
        await File.WriteAllTextAsync(prefsFilePath, ToString());
    }

    public void DelayedSave(float seconds=1) {
        _ = DelayedSaveAsync(seconds);
    }

    public async Awaitable DelayedSaveAsync(float seconds=1) {
        if (!_isDelayedSaving) {
            _isDelayedSaving = true;
            try {
                await System.Threading.Tasks.Task.Delay((int)(seconds * 1000));
                await SaveAsync();
            }
            catch (IOException ioe) {
                Log.Warning($"Couldn't save '{prefsFilePath} [{ioe.Message}]");
            }
            finally {
                _isDelayedSaving = false;
            }
        }
    }

    private void _Watch(bool onOrOff) {
        if (onOrOff) {
            if (_watcher == null) {
                Log.Info($"Watching {prefsFilePath} for changes.");

                _watcher = new FileSystemWatcher();
                _watcher.Path = prefsLocationPath;
                _watcher.Filter = Path.GetFileName(prefsFilePath);
                _watcher.NotifyFilter = NotifyFilters.LastWrite;
                _watcher.EnableRaisingEvents = true;
                _watcher.Changed += (_, _) => Dispatcher.RunOnMainThread(_OnFileChanged);
                _watcher.Deleted += (_, _) => Log.Warning($"{prefsFilePath} deleted");
            }
        }
        else {
            if (_watcher != null) {
                Log.Info($"Stopping watching {prefsFilePath} for changes.");
                _watcher.Dispose();
                _watcher = null;
            }
        }
    }

    private void _OnFileChanged() {
        Log.Info("Settings file changed.");
        Load();
    }

    // Only serialize public fields and fields with the SerializeField attribute
    public class FieldsOnlyContractResolver : DefaultContractResolver {
        protected override JsonProperty CreateProperty
            (MemberInfo member, MemberSerialization memberSerialization) {

            var property = base.CreateProperty(member, memberSerialization);
            bool serialize = false;

            // Check [JsonIgnore]
            if (member.GetCustomAttributes(typeof(JsonIgnoreAttribute), true).Length > 0) {
                serialize = false;
            }

            else if (member.MemberType == MemberTypes.Field) {
                var field = member as FieldInfo;
                serialize = field.IsPublic || Attribute.IsDefined(field, typeof(SerializeField));
            }

            if (! serialize) {
                // Ignore
                property.ShouldSerialize = _ => false;
            }

            return property;
        }
    }
}
}
