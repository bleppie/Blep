using UnityEngine;

namespace Blep {

    [RequireComponent(typeof(Camera))]
    public class CameraAspect : MonoBehaviour {

        public Vector2 aspect;

        public void Awake() {
            if (! Application.isEditor) {
                GetComponent<Camera>().Letterbox(aspect.x / aspect.y);
            }
        }
    }
}
