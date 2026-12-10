/*
 * Attach to a toggle have separate callbacks for on and off
 */

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace Blep {

    [RequireComponent(typeof(Toggle))]

    public class ToggleEventTrigger : MonoBehaviour {
        public UnityEvent<Toggle> onTurnedOn;
        public UnityEvent<Toggle> onTurnedOff;

        public void Awake() {
            var toggle = GetComponentInChildren<Toggle>();
            toggle.onValueChanged.AddListener((onOrOff) =>
                                              (onOrOff ? onTurnedOn : onTurnedOff).Invoke(toggle));
        }
    }
}
