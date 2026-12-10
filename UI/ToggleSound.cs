/*
 * Attach to a toggle to play sounds when the toggle is clicked
 */

using UnityEngine;
using UnityEngine.UI;

namespace Blep {

    [RequireComponent(typeof(Toggle))]

    public class ToggleSound : MonoBehaviour {

        public AudioClip onClip;
        public AudioClip offClip;

        private Toggle _toggle => GetComponent<Toggle>();
        private AudioSource _audioSource => this.GetOrAddComponent<AudioSource>();

        public void Start() {
            _toggle.onValueChanged.AddListener(_OnValueChanged);
        }

        private void _OnValueChanged(bool onOrOff) {
            var clip = onOrOff ? onClip : offClip;
            if (clip != null) {
                _audioSource.PlayOneShot(clip);
            }
        }
    }
}
