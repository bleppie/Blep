using UnityEngine;
using UnityEditor;

namespace Blep.Editor {

    // Draws a vector2 field for vector properties.
    // Usage: [Vector2] _Vector2("Vector 2", Vector) = (0,0,0,0)
    public class Vector2Drawer : MaterialPropertyDrawer {

         public override void OnGUI(Rect position, UnityEditor.MaterialProperty prop,
                                    string label, MaterialEditor editor) {

            if( prop.propertyType == UnityEngine.Rendering.ShaderPropertyType.Vector ) {

                EditorGUIUtility.labelWidth = 0f;
                EditorGUIUtility.fieldWidth = 0f;
                if (!EditorGUIUtility.wideMode) {
                    EditorGUIUtility.wideMode = true;
                    EditorGUIUtility.labelWidth = EditorGUIUtility.currentViewWidth - 212;
                }

                EditorGUI.BeginChangeCheck();
                EditorGUI.showMixedValue = prop.hasMixedValue;
                Vector4 vec = EditorGUI.Vector2Field(position, label, prop.vectorValue);
                if (EditorGUI.EndChangeCheck()) {
                    prop.vectorValue = vec;
                }
            }
            else {
                editor.DefaultShaderProperty( prop, label );
            }
        }
    }

    // Draws a vector2 field for vector properties.
    // Usage: [Vector3] _Vector3("Vector 3", Vector) = (0,0,0,0)

    public class Vector3Drawer : MaterialPropertyDrawer {

        public override void OnGUI(Rect position, UnityEditor.MaterialProperty prop,
                                   string label, MaterialEditor editor) {
            if( prop.propertyType == UnityEngine.Rendering.ShaderPropertyType.Vector ) {

                EditorGUIUtility.labelWidth = 0f;
                EditorGUIUtility.fieldWidth = 0f;
                if (!EditorGUIUtility.wideMode) {
                    EditorGUIUtility.wideMode = true;
                    EditorGUIUtility.labelWidth = EditorGUIUtility.currentViewWidth - 212;
                }

                EditorGUI.BeginChangeCheck();
                EditorGUI.showMixedValue = prop.hasMixedValue;
                Vector4 vec = EditorGUI.Vector3Field(position, label, prop.vectorValue);
                if (EditorGUI.EndChangeCheck()) {
                    prop.vectorValue = vec;
                }
            }
            else {
                editor.DefaultShaderProperty( prop, label );
            }

        }
    }
}
