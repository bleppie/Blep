/*
 * Animator Id, an easy way to keep id and name connected,
 * also lets you say:
 *     AnimatorId foo = "lala"
 * rather than
 *     int foo = Animator.StringToHash("Lala");
 */

using UnityEngine;

namespace Blep {

    [System.Serializable]
    public struct AnimatorId  {

        public readonly string name;
        public readonly int id;

        public AnimatorId(string name) {
            this.name = name;
            this.id = Animator.StringToHash(name);
        }

        public override string ToString() => name;

        // Implciitly creates AnimatorId from string. Let's you write:
        //    AnimatorId walkSpeedId = "WalkingSpeed";
        static public implicit operator AnimatorId(string name) =>
            new AnimatorId(name);

        // Implicitly converts AnimatorId to int. Let's you write:
        //    animator.SetFloat(walkSpeedId, 2.0f);
        static public implicit operator int(AnimatorId aid) =>
            aid.id;
    }

}
