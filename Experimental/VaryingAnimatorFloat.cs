using UnityEngine;

namespace Blep {

    public class VaryingAnimatorFloat : MonoBehaviour {
        public Animator animator;
        public string parameterName;
        public VaryingFloat value;
        int _parameterId;

        void Awake() {
            if (animator == null) {
                animator = GetComponent<Animator>();
            }
            _parameterId = Animator.StringToHash(parameterName);
        }

        void Update() {
            animator?.SetFloat(_parameterId, value);
        }
    }
}
