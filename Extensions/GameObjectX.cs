/*
 * GameObject Extensions
 */

using UnityEngine;

namespace Blep {

    public static class GameObjectX {

        // Sets object layer recuresively
        public static void SetLayer(this GameObject go, int layer, bool recurse=true) {
            go.layer = layer;
            if (recurse) {
                foreach (var trans in
                         go.transform.GetComponentsInChildren<Transform>(true)) {
                    trans.gameObject.layer = layer;
                }
            }
        }

        // Returns the fully qualified name (eg, Root/Widget/Button/Title)
        public static string Path(this GameObject go) =>
            go.transform.Path();
    }

}
