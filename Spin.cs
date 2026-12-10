/*
 * Spin the transform in steps.
 */

using UnityEngine;

namespace Blep {

    public class Spin : MonoBehaviour {

        // Full rotations per second
        public float speed = 1;

        public Vector3 axis   = Vector3.up;
        public Vector3 center = Vector3.zero;

        void Update() {
            transform.RotateAround(center, axis, speed * 360 * Time.deltaTime);
        }
    }

}
