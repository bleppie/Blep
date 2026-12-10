using UnityEngine;
using UnityEditor;

namespace Blep.Editor {

    [CustomPropertyDrawer(typeof(StreamingAsset))]

    public class StreamingAssetPropertyDrawer : PropertyDrawer {

        // Draw the property inside the given rect
        public override void OnGUI(Rect position, SerializedProperty property,
                                   GUIContent label) {

            var resourceProperty = property.FindPropertyRelative("_resource");
            var assetPathProperty = property.FindPropertyRelative("_assetPath");

            // Using BeginProperty / EndProperty on the parent property means that
            // prefab override logic works on the entire property.
            EditorGUI.BeginProperty(position, label, property);

            // Draw label
            position = EditorGUI.PrefixLabel
                (position, GUIUtility.GetControlID(FocusType.Passive), label);

            // Don't make child fields be indented
            var indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            // Draw resource field, ignore assetPath field
            var rect = new Rect(position.x, position.y, position.width, position.height);
            EditorGUI.PropertyField(rect, resourceProperty, GUIContent.none);

            // Set indent back to what it was
            EditorGUI.indentLevel = indent;

            EditorGUI.EndProperty();

            // If there is a resource, save it's path in assetPath
            var resource = resourceProperty.objectReferenceValue;
            if (resource != null) {
                var assetPath = AssetDatabase.GetAssetPath(resource);//.GetInstanceID());
                // Remove everything before the StreamingAssets subfolder
                assetPath = assetPath.Substring(assetPath.IndexOf("StreamingAssets") +
                                                "StreamingAseets/".Length);
                assetPathProperty.stringValue = assetPath;
                property.serializedObject.ApplyModifiedProperties();
            }
        }
    }

}
