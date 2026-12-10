/*
 * Vector2/3/4 Extensions
 */

using UnityEngine;

namespace Blep {

    public static class VectorX {

        // -------------------------------------------------------------------------------
        // Vector2

        // Returns the same vector but exchanged values
        // Use like this: vector.With(a: 0.5f)
        public static Vector2 With(this Vector2 vec,
                                   float? x=null, float? y=null) =>
            new Vector2(x ?? vec.x, y ?? vec.y);

        // Returns the elements
        public static void Deconstruct(this Vector2 vec,
                                       out float x, out float y) {
            x = vec.x;
            y = vec.y;
        }

        // Returns a vector pointing in the direction of the given angle (in radians)
        public static Vector2 FromAngle(float angle) =>
            new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        // Computes distance
        public static float Distance(this Vector2 vec1, Vector2 vec2) =>
            Vector2.Distance(vec1, vec2);

        // Computes squared distance
        public static float DistanceSqr(this Vector2 vec1, Vector2 vec2) {
            var dx = vec1.x - vec2.x;
            var dy = vec1.y - vec2.y;
            return dx * dx + dy * dy;
        }

        // Computes dot product
        public static float Dot(this Vector2 vec1, Vector2 vec2) =>
            vec1.x * vec2.x + vec1.y * vec2.y;

        // Rotates by the given angle (in radians)
        public static Vector2 Rotate(this Vector2 vec, float angle) {
            var c = Mathf.Cos(angle);
            var s = Mathf.Sin(angle);
            return new Vector2(c * vec.x - s * vec.y,
                               s * vec.x + c * vec.y);

        }

        // Returns true if within threshold of the other vector
        public static bool CloseTo(this Vector2 vec, Vector2 other, float thresh) {
            float threshSqr = thresh * thresh;
            float dx = vec.x - other.x;
            float d = dx * dx;
            if (d < threshSqr) {
                float dy = vec.y - other.y;
                d += dy * dy;
                return d < threshSqr;
            }
            return false;
        }

        // Returns a new size that fits inside the given size. Good for aspect ratio things.
        public static Vector2 FitInside(this Vector2 size, float width, float height) {
            if (width * size.y > height * size.x) {
                return new Vector2(size.x * height / size.y, height);
            }
            else {
                return new Vector2(width, size.y * width / size.x);
            }
        }


        // -------------------------------------------------------------------------------
        // Vector2Int

        // Returns the same vector but exchanged values
        // Use like this: vector.With(x: 2)
        public static Vector2Int With(this Vector2Int vec,
                                      int? x=null, int? y=null) =>
            new Vector2Int(x ?? vec.x, y ?? vec.y);

        // Returns the elements
        public static void Deconstruct(this Vector2Int vec,
                                       out float x, out float y) {
            x = vec.x;
            y = vec.y;
        }


        // -------------------------------------------------------------------------------
        // Vector3

        public static Vector3 With(this Vector3 vec,
                                   float? x=null, float? y=null, float? z=null) =>
            new Vector3(x ?? vec.x, y ?? vec.y, z ?? vec.z);

        // Returns the elements
        public static void Deconstruct(this Vector3 vec,
                                       out float x, out float y, out float z) {
            x = vec.x;
            y = vec.y;
            z = vec.z;
        }

        // Computes distance
        public static float Distance(this Vector3 vec1, Vector3 vec2) =>
            Vector3.Distance(vec1, vec2);

        // Computes squared distance
        public static float DistanceSqr(this Vector3 vec1, Vector3 vec2) {
            var dx = vec1.x - vec2.x;
            var dy = vec1.y - vec2.y;
            var dz = vec1.z - vec2.z;
            return dx * dx + dy * dy + dz * dz;
        }

        // Computes dot product
        public static float Dot(this Vector3 vec1, Vector3 vec2) =>
            vec1.x * vec2.x + vec1.y * vec2.y + vec1.z * vec2.z;

        // Returns true if within threshold of the other vector
        public static bool CloseTo(this Vector3 vec, Vector3 other, float thresh) {
            float threshSqr = thresh * thresh;
            float dx = vec.x - other.x;
            float d = dx * dx;
            if (d < threshSqr) {
                float dy = vec.y - other.y;
                d += dy * dy;
                if (d < threshSqr) {
                    float dz = vec.z - other.z;
                    d += dz * dz;
                    return d < threshSqr;
                }
            }
            return false;
        }


        // -------------------------------------------------------------------------------
        // Vector4

        public static Vector4 With(this Vector4 vec,
                                   float? x=null, float? y=null,
                                   float? z=null, float? w=null) =>
            new Vector4(x ?? vec.x, y ?? vec.y, z ?? vec.z, w ?? vec.w);

        // Returns the elements
        public static void Deconstruct(this Vector4 vec,
                                       out float x, out float y,
                                       out float z, out float w) {
            x = vec.x;
            y = vec.y;
            z = vec.z;
            w = vec.w;
        }

        // Computes distance
        public static float Distance(this Vector4 vec1, Vector4 vec2) =>
            Vector4.Distance(vec1, vec2);

        // Computes squared distance
        public static float DistanceSqr(this Vector4 vec1, Vector4 vec2) {
            var dx = vec1.x - vec2.x;
            var dy = vec1.y - vec2.y;
            var dz = vec1.z - vec2.z;
            var dw = vec1.w - vec2.w;
            return dx * dx + dy * dy + dz * dz + dw * dw;
        }

        // Computes dot product
        public static float Dot(this Vector4 vec1, Vector4 vec2) =>
            vec1.x * vec2.x + vec1.y * vec2.y + vec1.z * vec2.z + vec1.w * vec2.w;

    }

}
