/*
 * Mesh Extensions
 */

using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Blep {

    public static class MeshX {

        public static void Flip(this Mesh mesh, float offsetAlongNormals=0) {
            // Flip normals and offset verices
            var vertices = mesh.vertices;
            var normals = mesh.normals;
            for (int i = 0; i < normals.Length; i++) {
                normals[i] = -normals[i];
                vertices[i] += normals[i] * offsetAlongNormals;

            }
            mesh.vertices = vertices;
            mesh.normals = normals;

            // Flip triangles
            var triangles = mesh.triangles;
            for (int i = 0; i < triangles.Length; i += 3) {
                var tmp = triangles[i];
                triangles[i] = triangles[i + 2];
                triangles[i + 2] = tmp;
            }
            mesh.triangles = triangles;
        }

        public static Mesh Flipped(this Mesh mesh, float offsetAlongNormals=0) {
            var newMesh = (Mesh) Object.Instantiate(mesh);
            newMesh.Flip(offsetAlongNormals);
            return newMesh;
        }

        // Find boundary edges. Only works on simple 2d manifolds. Edges will
        // all be oriented the same way around the boundary, but will not be in
        // order.
        public static ISet<(int, int)> FindBoundaryEdges(this Mesh mesh) {
            var triangles = mesh.triangles;

            // Set of edges (v0, v1)
            var edges = new HashSet<(int, int)>();

            // For each triangle
            for (var i = 0; i < triangles.Length; i += 3) {

                // For each edge
                for (var v = 0; v < 3; v++) {
                    var v0 = triangles[i + v];
                    var v1 = triangles[i + (v + 1) % 3];

                    // If there's a neighboring triangle, its version of this edge
                    // (v0, v1) will be in the opposite direction (v1, v0). Check if
                    // that version is in the set, and if it is, remove it since
                    // this is not a boundary edge. Otherwise, add this edge to the
                    // set. We can do this quickly by trying to Remove and checking
                    // its results.
                    if (! edges.Remove((v1, v0))) edges.Add((v0, v1));
                }
            }

            return edges;
        }

        // Returns a single contour. For multiple contours call
        // FindBoundaryCountours, which is slightly slower.
        public static List<int> FindBoundaryContour(this Mesh mesh) {
            // Get boundary edges
            var edges = mesh.FindBoundaryEdges();

            // Map each vertex to the neighboring one on the boundary
            var edgeMap = edges.ToDictionary(e => e.Item1, e => e.Item2);

            var contour = new List<int>(edges.Count());

            // Grab the first edge and walk its contour
            var edge = edgeMap.First();
            var firstV = edge.Key;
            contour.Add(firstV);
            var curV = edge.Value;
            while (curV != firstV) {
                contour.Add(curV);
                curV = edgeMap[curV];
            }
            return contour;
        }

        // Returns a list of contour vertices.
        public static List<List<int>> FindBoundaryContours(this Mesh mesh) {
            // Get boundary edges
            var edges = mesh.FindBoundaryEdges();

            // Map each vertex to the neighboring one on the boundary
            var edgeMap = edges.ToDictionary(e => e.Item1, e => e.Item2);

            var contours = new List<List<int>>();

            // While there are still edges in the map
            while (edgeMap.Count() > 0) {
                var contour = new List<int>();

                // Grab the first edge and walk its contour
                var edge = edgeMap.First();
                var firstV = edge.Key;
                contour.Add(firstV);
                var curV = edge.Value;
                while (curV != firstV) {
                    contour.Add(curV);
                    var nxtV = edgeMap[curV];
                    edgeMap.Remove(curV);
                    curV = nxtV;
                }

                contours.Add(contour);
            }

            return contours;
        }

        // public static List<List<(int, int)>> FindBoundaryContours(this Mesh mesh) {
        //     var contours = new List<List<(int, int)>>();

        //     var edges = mesh.FindBoundaryEdges();
        //     var edgeMap = edges.ToDictionary(e => e.Item1); // maps vertex v0 to edge (v0, v1)

        //     while (edges.Count() > 0) {
        //         var contour = new List<(int, int)>();

        //         var firstE = edges.First();
        //         var curE = firstE;
        //         do {
        //             contour.Add(curE);
        //             edges.Remove(curE);
        //             curE = edgeMap[curE.Item2];
        //         } while (curE != firstE);

        //         contours.Add(contour);
        //     }

        //     return contours;
        // }
    }

}
