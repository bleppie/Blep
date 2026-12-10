/*
 * Component Extensions
 */

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace Blep {

    public static class ComponentX {

        public static T GetOrAddComponent<T>(this Component comp) where T : Component =>
            comp.GetComponent<T>() ?? comp.gameObject.AddComponent<T>();

        // Returns the component of type T in the named child (using a deep
        // search). If required, asserts that the child and component exist.
        public static T GetComponent<T>(this Component comp,
                                        string childName, bool required=false)
            where T : Component {
            var child = comp.transform.FindDeep(childName);
            Assert.IsFalse(required && child == null,
                           $"{comp.name} has no child named {childName}");

            var subComp = child?.GetComponent<T>();
            Assert.IsFalse(required && subComp == null,
                           $"{comp.name} child {childName} has no component {typeof(T)}");
            return subComp;
        }

        // Returns all component of type T in children the named child (using a
        // deep search).
        public static T[] GetComponents<T>(this Component comp, string childName)
            where T : Component {
            return comp.transform.FindDeep(childName)?.GetComponentsInChildren<T>();
        }

        // Returns the fully qualified name (eg, Root/Widget/Button/Title)
        public static string Path(this Component comp)  => comp.transform.Path();

        // Returns the fully qualified name (eg, Root/Widget/Button/Title)
        public static void Trace(this Component comp, params object[] list) {
            var name = comp.Path();
            var method = new System.Diagnostics.StackTrace().GetFrame(1).GetMethod();

            var newList = new List<object>(list.Length + 1);
            newList.Add($"{method.DeclaringType.Name}.{method.Name}: '{name}'");
            newList.AddRange(list);
            Log.Debug(comp, newList.ToArray());
        }

    }

}
