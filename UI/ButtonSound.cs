/*
 * Attach to a button to play a sound when the button is clicked
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Blep {

    [RequireComponent(typeof(Button))]

    public class ButtonSound : MonoBehaviour, IPointerDownHandler {

        public AudioClip clip;

        [Tooltip("Play the sound when pressing rather than releasing the button")]
        public bool onPress;

        private Button _button => GetComponent<Button>();
        private AudioSource _audioSource => this.GetOrAddComponent<AudioSource>();

        public void Start() {
            // Use Button callback rather than IPointerClickHandler in case
            // button has a callback that disables the button.
            _button.onClick.AddListener(OnButtonClick);
        }

        private void _PlaySound() =>
            _audioSource.PlayOneShot(clip);

        public void OnPointerDown(PointerEventData eventData) {
            if (onPress && _button.interactable) _PlaySound();
        }

        public void OnButtonClick() {
            if (! onPress) _PlaySound();
        }
    }
}
