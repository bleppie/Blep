/*
 * Simply sets the image-alpha hit test threshols since there's no editor
 * control for it. This test uses the image's alpha to determine if a ray hit.
 */

using UnityEngine;
using UnityEngine.UI;

namespace Blep {

    public class ImageAlphaHitTest : MonoBehaviour {

        [SerializeField] private float _threshold = 0.1f;
        [SerializeField] private bool _recurse = false;

        public void SetThreshold(float threshold, bool recurse=false) {
            if (recurse) {
                foreach (var image in GetComponentsInChildren<Image>(true)) {
                    image.alphaHitTestMinimumThreshold = threshold;
                }
            }
            else {
                var image = GetComponent<Image>();
                if (image != null) image.alphaHitTestMinimumThreshold = threshold;
            }
        }

        void Start() {
            SetThreshold(_threshold, _recurse);
        }
    }
}
