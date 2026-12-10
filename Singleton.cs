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
                if (_instance == null) {
                    lock(_lock) {
                        _instance = _instance ?? _Find();
                    }
                }
                return _instance;
            }
        }

        private static T _Find() {
            //  Check all resources
            // Object.FindObjectOfType doesn't return inactive objects
            var all = Resources.FindObjectsOfTypeAll(typeof(T))
                .Cast<Component>()
                .Where(x => x.gameObject.scene.name != null);
            var count = all.Count();
            Debug.Assert(count <= 1, $"More than one {typeof(T)} in scene");

            T foundInstance = (T) all.FirstOrDefault();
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
