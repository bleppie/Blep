/*
 * GameObject Extensions
 */

using UnityEngine;

namespace Blep {

    public static class ObjectX {

        public static void Trace(this Object obj, params object[] list) =>
            Log.Trace(obj, list);

    }

}
