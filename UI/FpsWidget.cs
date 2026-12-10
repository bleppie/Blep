/*
 * Fps widget. Attach to a text object.
 */

using UnityEngine;
using TMPro;

namespace Blep {

    public class FpsWidget : Widget {

        public TextMeshProUGUI text;
        public string format = "{0:f1} fps";

        // How often to update the widget, in seconds
        public float updateInterval = 1.0f;

        private int _frames;
        private float _deltaTime;

        void Update() {
            ++_frames;
            _deltaTime += Time.deltaTime;
            if (_deltaTime >= updateInterval) {
                text.text = string.Format(format, _frames / _deltaTime);
                _frames = 0;
                _deltaTime = 0;
            }
        }

        protected override void RestartSub() {
            text.text = "--- fps";
            _frames = 0;
            _deltaTime = 0;
        }
    }
}
