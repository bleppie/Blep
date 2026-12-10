/*
 * Transform Extensions
 */

using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Blep {

    public static class TransformX {

        // Makes linq ops clearer
        public static IEnumerable<Transform> Children(this Transform xform) {
            return xform.Cast<Transform>();
        }

        // Returns the fully qualified name (eg, Root/Widget/Button/Title)
        public static string Path(this Transform xform) {
            var name = xform.name;
            while (xform.parent != null) {
                xform = xform.parent;
                name = xform.name + "/" + name;
            }
            return name;
        }

        // Returns a descendant, if any, with the given name (recursize search)
        public static Transform FindDeep(this Transform xform, string aName) {
            var result = xform.Find(aName);
            if (result == null) {
                foreach (Transform child in xform) {
                    result = child.FindDeep(aName);
                    if (result != null)
                        break;
                }
            }
            return result;
        }

        // Destroys all children
        public static void DestroyChildren(this Transform xform, int start=0) {
            for (int c = xform.childCount; --c >= start; ) {
                Object.Destroy(xform.GetChild(c).gameObject);
            }
        }

        // Deactivates extra children
        public static void DeactivateChildren(this Transform xform, int start=0) {
            for (int c = xform.childCount; --c >= start; ) {
                xform.GetChild(c).gameObject.SetActive(false);
            }
        }
        // Add an empty node between this transform and it's parent. Useful when
        // you're animating from script and want to start with an empty xform
        public static Transform CreateEmptyParent(this Transform xform) {
            var newParent = new GameObject("__" + xform.name).transform;
            newParent.SetParent(xform.parent);
            newParent.localPosition = Vector3.zero;
            newParent.localScale = Vector3.one;
            xform.SetParent(newParent, worldPositionStays: true);
            return newParent;
        }

        public static bool IsApproximatelyIdentity(this Transform xform, float eps=0.0001f) =>
            (xform.localScale - Vector3.one).magnitude < eps &&
            Quaternion.Angle(xform.localRotation, Quaternion.identity) < eps &&
            xform.localPosition.magnitude < eps;

        // Maps screen point to local point
        public static Vector3 InverseTransformScreenPoint(this Transform xform,
                                                          Vector2 point,
                                                          Camera cam=null) {

            cam = cam ?? Camera.main;
            var worldPoint = cam.ScreenToWorldPoint(point);
            return xform.InverseTransformPoint(worldPoint);
        }


        public static void UpdatePosition(this Transform xform,
                                          float? x=null, float? y=null, float? z=null) =>
            xform.position = xform.position.With(x, y, z);

        public static void UpdateLocalPosition(this Transform xform,
                                               float? x=null, float? y=null, float? z=null) =>
            xform.localPosition = xform.localPosition.With(x, y, z);

        public static void UpdateLocalScale(this Transform xform,
                                               float? x=null, float? y=null, float? z=null) =>
            xform.localScale = xform.localScale.With(x, y, z);

        public static void UpdateLocalEulerAngles(this Transform xform,
                                               float? x=null, float? y=null, float? z=null) =>
            xform.localEulerAngles = xform.localEulerAngles.With(x, y, z);



    }

}
