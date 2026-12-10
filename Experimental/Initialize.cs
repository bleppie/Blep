/*
 * Initiable interface and component

 * Awake isn't called on inactive objects, so they can be in a bad state when
 * other objects access them. Instead, implement IInitable, put initialization
 * stuff in Init(). For this to work, you need to add an Initialize Component to
 * the root. And to be safe, edit "Script Execution Order", add Blep.Initialize,
 * and drag it above the Default Time. This will mean it executes before
 * anything else.
 */

using UnityEngine;

namespace Blep {

    public interface IInitable {
        void Init();
    }

    public class Initialize : MonoBehaviour {

        void Awake() {
            foreach (var script in gameObject.GetComponentsInChildren<IInitable>(true)) {
                script.Init();
            }
        }
    }

}
