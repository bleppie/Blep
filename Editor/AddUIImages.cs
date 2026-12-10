using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Blep.Editor {

    public class AddUIImages : ScriptableWizard {

        public Transform root;
        public bool tight;

       [MenuItem("Tools/Add UI Images")]
       static void CreateWizard() {
           ScriptableWizard.DisplayWizard<AddUIImages>("Add UI Images", "Add");
       }

       void OnWizardCreate() {
           foreach (var selected in Selection.objects) {
               var texture = selected as Texture2D;
               if (texture != null) {
                   Debug.Log($"Adding {selected.name}");

                   // Map from selected texture to asset
                   var path = AssetDatabase.GetAssetPath(texture);
                   var sprite = (Sprite) AssetDatabase.LoadAssetAtPath(path, typeof(Sprite));

                   var go = new GameObject(selected.name,  typeof(CanvasRenderer), typeof(Image));
                   if (root != null) {
                       go.transform.SetParent(root, false);
                   }
                   var image = go.GetComponent<Image>();
                   image.sprite = sprite;
                   image.SetNativeSize();

                   EditorUtility.SetDirty(go);
                   EditorUtility.SetDirty(image);
               }
           }
           EditorUtility.SetDirty(root);
       }

       void OnWizardUpdate() {
           helpString = "Add each selected texture to the scene as a UI image";
           maxSize = new Vector2(500, 500);
       }
    }

}
