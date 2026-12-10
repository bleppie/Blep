/*
 * Animator Extensions
 */

using System.Linq;
using System.Collections;
using UnityEngine;

namespace Blep {

    public static class AnimatorX {

        // Returns true if animator has the given parameter.
        // Slow and should not be used in update
        public  static bool HasParameter(this Animator animator, int paramHash) =>
            animator.parameters.Any(param => param.nameHash == paramHash);

        // Returns true if animator has the given parameter.
        // Slow and should not be used in update.
        public static bool HasParameter(this Animator animator, string paramName) =>
            animator.parameters.Any(param => param.name == paramName);

        // Returns true if animator is in the given state
        public static bool IsInState(this Animator animator, string name) =>
            animator.GetCurrentAnimatorStateInfo(0).IsName(name);

        // Returns true if animator is in the given state
        public static bool IsInState(this Animator animator,
                                     int hash, bool fullPath=true) {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return fullPath
                ? stateInfo.fullPathHash == hash
                : stateInfo.shortNameHash == hash;
        }

        // Waits until the animator is in the given state
        public static IEnumerator WaitForState(this Animator animator,
                                               string name) {
            while (! animator.IsInState(name)) {
                yield return null;
            }
        }

        // Waits until the animator is in the given state
        public static IEnumerator WaitForState(this Animator animator,
                                               int hash, bool fullPath=true) {
            while (! animator.IsInState(hash, fullPath)) {
                yield return null;
            }
        }
    }
}
