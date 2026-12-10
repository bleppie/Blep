using UnityEngine;
using UnityEditor;

namespace Blep.Editor {

    [CustomPropertyDrawer(typeof(Interval))]

    public class IntervalPropertyDrawer : PropertyDrawer {
        // Draw the property inside the given rect
        public override void OnGUI(Rect position, SerializedProperty property,
                                   GUIContent label) {
            // Using BeginProperty / EndProperty on the parent property means that
            // prefab override logic works on the entire property.
            EditorGUI.BeginProperty(position, label, property);

            // Draw label
            position = EditorGUI.PrefixLabel
                (position, GUIUtility.GetControlID(FocusType.Passive), label);

            // Don't make child fields be indented
            var indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            // Calculate rects
            var toWidth = 22;
            var width = (position.width - toWidth) / 2;
            var height = position.height;
            var minRect = new Rect(position.x, position.y, width, height);
            var toRect  = new Rect(position.x + width, position.y, toWidth, height);
            var maxRect = new Rect(position.x + width + toWidth, position.y, width, height);

            // Draw fields - passs GUIContent.none to each so they are drawn without labels
            EditorGUI.PropertyField(minRect, property.FindPropertyRelative("min"),
                                    GUIContent.none);
            EditorGUI.LabelField(toRect, " to ");
            EditorGUI.PropertyField(maxRect, property.FindPropertyRelative("max"),
                                    GUIContent.none);

            // Set indent back to what it was
            EditorGUI.indentLevel = indent;

            EditorGUI.EndProperty();
        }
    }

}
