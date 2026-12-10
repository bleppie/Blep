/*
 * Activity Monitor.
 *
 * On a rect-transform, detects activity within that rect-transform. Otherwise
 * detects global activity.
 *
 * TODO: Update to new Input System
 */

using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Blep {

    public class ActivityMonitor : MonoBehaviour {

        [Tooltip("How long, in seconds, before being considered inactive.")]
        public float inactiveTimeout;

        public UnityEvent onActive;
        public UnityEvent onInactive;
        public bool activateOnEnable;

        // Are we active
        public bool isActive { get; private set; }

        // Marks the last time we saw any activity;
        public float lastActiveTime { get; private set; }

        private bool _HasActivity() {
            var touches = Input.touches;
            var rectTransform = transform as RectTransform;
            if (rectTransform != null) {
                return touches.Any(t => rectTransform.ContainsScreenPoint(t.position))
                    || (Input.GetMouseButtonDown(0) &&
                        rectTransform.ContainsScreenPoint(Input.mousePosition));
            }
            return Input.touchCount > 0 || Input.GetMouseButtonDown(0);
        }

        public void OnEnable() {
            if (activateOnEnable) {
                MarkActive();
            }
        }

        public void Update() {
            // Check for activity
            if (_HasActivity()) {
                MarkActive();
            }

            else if (Time.time - lastActiveTime > inactiveTimeout) {
                MarkInactive();
            }
        }

        public void MarkActive() {
            lastActiveTime = Time.time;
            if (! isActive) {
                isActive = true;
                onActive?.Invoke();
            }
        }

        public void MarkInactive() {
            //lastActiveTime = 0;
            if (isActive) {
                isActive = false;
                onInactive?.Invoke();
            }
        }
    }

}
