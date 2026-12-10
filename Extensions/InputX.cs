/*
 * Input Extensions
 */

using UnityEngine;

namespace Blep {

    public static class InputX {

        public static bool shiftDown =>
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

        public static bool controlDown =>
            Input.GetKey(KeyCode.LeftControl) ||
            Input.GetKey(KeyCode.RightControl);

        public static bool altDown =>
            Input.GetKey(KeyCode.LeftAlt) ||
            Input.GetKey(KeyCode.RightAlt);

    }

}
