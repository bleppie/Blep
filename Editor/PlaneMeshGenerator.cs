using UnityEngine;
using UnityEditor;

namespace Blep.Editor {

public class PlaneMeshGeneratorWindow : EditorWindow {
    private int _resolution = 16;

    [MenuItem("Tools/Plane Mesh Generator")]
    static void Open() => GetWindow<PlaneMeshGeneratorWindow>("Plane Mesh Generator");

    void OnGUI() {
        EditorGUILayout.BeginVertical();

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Resolution", GUILayout.Width(80));
        _resolution = EditorGUILayout.IntSlider(_resolution, 1, 2048, GUILayout.Width(200));
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(8);

        int verts = (_resolution + 1) * (_resolution + 1);
        int tris  = _resolution * _resolution * 2;
        EditorGUILayout.HelpBox($"Vertices: {verts:N0}    Triangles: {tris:N0}", MessageType.Info);

        EditorGUILayout.Space(4);

        if (GUILayout.Button("Generate & Save Mesh"))
            GenerateAndSave();

        GUILayout.FlexibleSpace();
        EditorGUILayout.EndVertical();
    }

    void GenerateAndSave() {
        string absPath = EditorUtility.SaveFilePanelInProject(
            "Save Plane Mesh",          // dialog title
            "Plane",                    // default filename
            "asset",                    // extension
            "Choose where to save the mesh asset."
        );

        if (string.IsNullOrEmpty(absPath))
            return; // user cancelled

        Mesh mesh = CreatePlaneMesh(_resolution);
        mesh.name = System.IO.Path.GetFileNameWithoutExtension(absPath);

        Mesh existing = AssetDatabase.LoadAssetAtPath<Mesh>(absPath);
        if (existing != null) {
            EditorUtility.CopySerialized(mesh, existing);
            AssetDatabase.SaveAssets();
        }
        else {
            AssetDatabase.CreateAsset(mesh, absPath);
            AssetDatabase.SaveAssets();
        }

        AssetDatabase.Refresh();
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Mesh>(absPath));
    }

    static Mesh CreatePlaneMesh(int resolution) {
        int vertCount = resolution * resolution;
        int quadCount = (resolution - 1) * (resolution - 1);
        int lastIdx = resolution - 1;

        Vector3[] vertices = new Vector3[vertCount];
        Vector3[] normals  = new Vector3[vertCount];
        Vector2[] uvs      = new Vector2[vertCount];
        int[]     tris     = new int[quadCount * 6];

        for (int z = 0; z <= lastIdx; z++) {
            for (int x = 0; x <= lastIdx; x++) {
                int   i  = z * resolution + x;
                float tx = (float)x / lastIdx;
                float tz = (float)z / lastIdx;

                vertices[i] = new Vector3(tx - 0.5f, 0f, tz - 0.5f);
                normals[i]  = Vector3.up;
                uvs[i]      = new Vector2(tx, tz);
            }
        }

        int t = 0;
        for (int z = 0; z < lastIdx; z++) {
            for (int x = 0; x < lastIdx; x++) {
                int bl = z       * resolution + x;
                int br = bl + 1;
                int tl = (z + 1) * resolution + x;
                int tr = tl + 1;

                tris[t++] = bl; tris[t++] = tl; tris[t++] = tr;
                tris[t++] = bl; tris[t++] = tr; tris[t++] = br;
            }
        }

        Mesh mesh = new Mesh();

        if (vertCount > 65535)
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        mesh.vertices  = vertices;
        mesh.normals   = normals;
        mesh.uv        = uvs;
        mesh.triangles = tris;
        mesh.bounds    = new Bounds(Vector3.zero, new Vector3(1f, 0f, 1f));

        return mesh;
    }
}

}
