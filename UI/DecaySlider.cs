/*
 * Make a sliders smoothly transition to a goal value.
 * Add this to a the same GameObejct as a Slider component.
 */

using UnityEngine;
using UnityEngine.UI;

namespace Blep {

    [AddComponentMenu("UI (Canvas)/Decay Slider", 35)]
    [ExecuteAlways]
    [RequireComponent(typeof(Slider))]

    public class DecaySlider : MonoBehaviour {

        // Speed of decay to the goal value
        public float decay = 1f;

        // Sets the goal value
        public float goalValue;

        // The attached Slider
        public  Slider slider { get; private set; }

        // Sets the slider value directly
        public float sliderValue {
            get => slider.value;
            set => goalValue = slider.value = value;
        }

        private void Awake() {
            slider = GetComponent<Slider>();
            goalValue = slider.value;
        }

        private void Update() {
            if (! Mathf.Approximately(slider.value, goalValue)) {
                slider.value = math.decay(slider.value, goalValue, decay, Time.deltaTime);
            }
        }
    }

    /*
    // This is a PITA, First, it's a bunch of code to add something to the Game
    // Object menu (see MenuOptions.cs in the GUI code). Second, it's more code
    // to write a custom editor to expose the decay and goalValue properties.
    // It's much easier to attach a new Component to a GO with an existing
    // Slider.
    [AddComponentMenu("UI (Canvas)/Decay Slider", 34)] public class
    // DecaySlider : Slider {

        // Speed of decay to the goal value
        public float decay = 1f;

        // Sets the goal value
        public float goalValue;

        protected override void Update() {
            if (! Mathf.Approximately(value, goalValue)) {
                value = MathX.ExpDecay(value, goalValue, decay);
            }
            base.Update();
        }
    }
    */
}
