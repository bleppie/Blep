/*
 * Spin the transform in steps.
 */

using UnityEngine;

namespace Blep {

    public class Spin2D : MonoBehaviour {

        // Full rotations per second
        public float speed = 1;

        // Angle offset
        public float offset;

        // Quantization steps. Set to 0 to turn off quantization.
        public int steps = 0;
        private float _rotation;

        void OnEnable() {
            _rotation = transform.eulerAngles.z / 360.0f - offset;
        }

        void Update() {
            _rotation += speed * Time.deltaTime;

            var rotation = steps <= 0
                ? _rotation
                : Mathf.Floor(_rotation * steps) / (float) steps;

            transform.eulerAngles = new Vector3(0, 0, _rotation * 360 + offset);
        }
    }

}
