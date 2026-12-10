using UnityEngine;
using UnityEditor;
using DG.Tweening;

namespace Blep.Editor {

    [CustomPropertyDrawer(typeof(TweenSettings))]

    public class TweenSettingsPropertyDrawer : PropertyDrawer {

        private Ease _GetEase(SerializedProperty property) {
            var easeIndex = property.FindPropertyRelative("ease").enumValueIndex;
            return (Ease) System.Enum.GetValues(typeof(Ease)).GetValue(easeIndex);
        }

        public override float GetPropertyHeight( SerializedProperty property, GUIContent label ) {
            var height = EditorGUIUtility.singleLineHeight;
            var ease = _GetEase(property);
            if (ease.IsBack() || ease.IsElastic()) {
                height = height * 2;
            }
            return height;
        }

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
            var x = position.x;
            var y = position.y;
            var width = position.width;
            var height = EditorGUIUtility.singleLineHeight;
            var elementWidth = width / 4;

            var rect = new Rect(x, y, elementWidth, height);
            EditorGUI.LabelField(rect, "Duration");

            rect.x += elementWidth;
            EditorGUI.PropertyField(rect, property.FindPropertyRelative("duration"), GUIContent.none);

            rect.x += elementWidth;
            rect.width = elementWidth * 2;
            EditorGUI.PropertyField(rect, property.FindPropertyRelative("ease"), GUIContent.none);

            var ease = _GetEase(property);

            if (ease.IsBack()) {

                rect = new Rect(x, y + height, elementWidth, height);
                EditorGUI.LabelField(rect, "Overshoot");

                rect.x += elementWidth;
                EditorGUI.PropertyField(rect, property.FindPropertyRelative("overshoot"), GUIContent.none);
            }
            else if (ease.IsElastic() || ease.IsFlash()) {

                rect = new Rect(x, y + height, elementWidth, height);
                EditorGUI.LabelField(rect, "Amp");

                rect.x += elementWidth;
                EditorGUI.PropertyField(rect, property.FindPropertyRelative("overshoot"), GUIContent.none);

                rect.x += elementWidth;
                EditorGUI.LabelField(rect, "Period");

                rect.x += elementWidth;
                EditorGUI.PropertyField(rect, property.FindPropertyRelative("period"), GUIContent.none);
            }

            // Set indent back to what it was
            EditorGUI.indentLevel = indent;

            EditorGUI.EndProperty();
        }
    }

}
