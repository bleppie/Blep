using UnityEngine;
using static UnityEngine.Debug;

namespace Blep {

    public class DebugDraw {
        // Some of this from red-blue-games github gist

        // Draw a Circle
        public static void Circle(Vector2 center, float radius, Color color,
                                  float numSegments=40, float duration=0.01f) {
            #if UNITY_EDITOR
            Quaternion rotQuaternion = Quaternion.AngleAxis(360.0f / numSegments, Vector3.forward);
            Vector2 vertexStart = new Vector2(radius, 0.0f);
            for (int i = 0; i < numSegments; i++) {
                Vector2 rotatedPoint = rotQuaternion * vertexStart;
                DrawLine(center + vertexStart, center + rotatedPoint, color, duration);
                vertexStart = rotatedPoint;
            }
            #endif
        }

        // Draw a box using Draw functions
        public static void Crosshairs(Vector2 center, float size, Color color,
                                      float duration=0.01f) {
            #if UNITY_EDITOR
            DrawLine(center - new Vector2(size, 0),
                           center + new Vector2(size, 0), color, duration);
            DrawLine(center - new Vector2(0, size),
                           center + new Vector2(0, size), color, duration);
            #endif
        }

        // Draw a box using Draw functions
        public static void Box(Vector2 worldTopLeft, Vector2 worldBottomRight, Color color,
                               float duration=0.01f) {
            #if UNITY_EDITOR
            Vector2 worldTopRight = new Vector2(worldBottomRight.x, worldTopLeft.y);
            Vector2 worldBottomLeft = new Vector2(worldTopLeft.x, worldBottomRight.y);
            DrawLine(worldTopLeft, worldBottomLeft, color, duration);
            DrawLine(worldBottomLeft, worldBottomRight, color, duration);
            DrawLine(worldBottomRight, worldTopRight, color, duration);
            DrawLine(worldTopRight, worldTopLeft, color, duration);
            #endif
        }

        // Draw an polylie
        public static void Polyline(Vector2[] worldPoints, Color color,
                                    bool closed=false, float duration=0.01f) {
            #if UNITY_EDITOR
            int numPoints = worldPoints.Length;
            for (int i = numPoints; --i > 0; ) {
                DrawLine(worldPoints[i], worldPoints[i-1], color, duration);
            }
            if (closed && numPoints > 1) {
                DrawLine(worldPoints[numPoints - 1], worldPoints[0], color, duration);
            }
            #endif
        }

        // Draw a polygon
        public static void Polygon(Vector2[] worldPoints, Color color,
                                   float duration=0.01f) =>
            Polyline(worldPoints, color, true, duration);

        // Draw an arrow
        public static void Arrow(Vector2 origin, Vector2 endpoint, Color color,
                                 float duration=0.01f) {
            #if UNITY_EDITOR
            // Draw the line that makes up the body of the arrow
            DrawLine(origin, endpoint, color, 0.01f);

            // Draw arrowhead so we can see direction
            Vector2 arrowDirection = endpoint - origin;
            float size = arrowDirection.magnitude * 0.05f;
            Arrowhead(endpoint, arrowDirection.normalized, size, color, duration);
            #endif
        }

        // Draw an arrowhead
        private static void Arrowhead(Vector2 origin, Vector2 direction, float size,
                                      Color color, float theta=30.0f,
                                      float duration=0.01f) {
            #if UNITY_EDITOR
            // Theta angle is the acute angle of the arrow, so flip direction or
            // else arrow will be pointing "backwards"
            Vector2 arrowheadHandle = -direction * size;

            Quaternion arrowRotationR = Quaternion.AngleAxis(theta, Vector3.forward);
            Vector2 arrowheadR = arrowRotationR * arrowheadHandle;
            DrawLine(origin, origin + arrowheadR, color, duration);

            Quaternion arrowRotationL = Quaternion.AngleAxis(-theta, Vector3.forward);
            Vector2 arrowheadL = arrowRotationL * arrowheadHandle;
            DrawLine(origin, origin + arrowheadL, color, duration);
            #endif
        }
    }
}
