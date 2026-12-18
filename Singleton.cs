/*
 * Singleton Pattern
 */

using System.Linq;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace Blep {

    [AutoStaticsCleanup]
    public partial class Singleton<T> : MonoBehaviour where T : Component {

        private static T _instance;
        private static object _lock = new object();

        public static T instance {
            get {
                Init();
                return _instance;
            }
        }

        public static void Init() {
            if (_instance == null) {
                lock(_lock) {
                    _instance ??= _Find();
                }
            }
        }

        private static T _Find() {
            // Check scene objects
            T foundInstance = FindAnyObjectByType<T>(FindObjectsInactive.Include);

            // // Check resources
            // if (foundInstance == null) {
            //     var all = Resources.FindObjectsOfTypeAll(typeof(T));
            //     var count = all.Count();
            //     Debug.Assert(count <= 1, $"More than one {typeof(T)} in scene");

            //     foundInstance = (T) all.FirstOrDefault();
            // }

            // Make a new object
            if (foundInstance == null) {
                var gameObject = new GameObject();
                gameObject.name = $"{typeof(T)} (Singleton)";
                DontDestroyOnLoad(gameObject);
                foundInstance = gameObject.AddComponent<T>();
            }

            return foundInstance;
        }

        // In fast-play-mode in the editor, static variables aren't reset. Null
        // it here so it gets recreated the next time it's used. The only
        // problem is if another class uses this instance in its OnDestroy,
        // which might get called after this OnDestroy. Oy. Might have to look
        // at UnityEditor Attributes InitOnPlayMode?]
        private void OnDestroy() {
            lock (_lock) {
                _instance = null;
            }
        }
    }

}
