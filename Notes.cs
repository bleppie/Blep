/*
 * Notes component. For adding random notes to a game object.
 */

using UnityEngine;

namespace Blep {

    public class Notes : MonoBehaviour {
        [TextArea]
        public string notes;
    }

}
