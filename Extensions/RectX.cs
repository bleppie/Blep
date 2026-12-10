/*
 * Rect Extensions
 */

using UnityEngine;

namespace Blep {

    public static class RectX {

        public static Vector2 Denormalize(this Rect rect, Vector2 pos) =>
            Rect.NormalizedToPoint(rect, pos);

        public static Vector2 Normalize(this Rect rect, Vector2 pos) =>
            Rect.PointToNormalized(rect, pos);

        // Returns the same rect but exchanged values
        // Use like this: rect.With(width: 2)
        public static Rect With(this Rect rect,
                                float? x=null, float? y=null,
                                float? width=null, float? height=null) =>
            new Rect(x ?? rect.x, y ?? rect.y,
                     width ?? rect.width, height ?? rect.height);

        public static bool Contains(this Rect rect, Rect other) =>
            rect.Contains(other.min) && rect.Contains(other.max);

        public static Rect Inflate(this Rect rect, Vector2 amount) {
            rect.xMin -= amount.x;
            rect.yMin -= amount.y;
            rect.xMax += amount.x;
            rect.yMax += amount.y;
            return rect;
        }

        // Expand to contain point
        public static Rect Union(this Rect rect, Vector2 point) {
            var xMin = Mathf.Min(rect.xMin, point.x);
            var yMin = Mathf.Min(rect.yMin, point.y);
            var xMax = Mathf.Max(rect.xMax, point.x);
            var yMax = Mathf.Max(rect.yMax, point.y);
            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        // Expand to contain another rectangle
        public static Rect Union(this Rect rect, Rect other) {
            var xMin = Mathf.Min(rect.xMin, other.xMin);
            var yMin = Mathf.Min(rect.yMin, other.yMin);
            var xMax = Mathf.Max(rect.xMax, other.xMax);
            var yMax = Mathf.Max(rect.yMax, other.yMax);
            return Rect.MinMaxRect(xMin, yMin, xMax, yMax);
        }

        public static Rect Intersection(this Rect rect, Rect other) {
            var res = new Rect();
            float x1 = Mathf.Min(rect.xMax, other.xMax);
            float x2 = Mathf.Max(rect.xMin, other.xMin);
            float y1 = Mathf.Min(rect.yMax, other.yMax);
            float y2 = Mathf.Max(rect.yMin, other.yMin);
            res.x = Mathf.Min(x1, x2);
            res.y = Mathf.Min(y1, y2);
            res.width = Mathf.Max(0.0f, x1 - x2);
            res.height = Mathf.Max(0.0f, y1 - y2);
            return res;
        }

        // Returns true if the line segment from p1 to p2 overlaps this rectangle
        // https://stackoverflow.com/questions/5514366/how-to-know-if-a-line-intersects-a-rectangle
        public static bool Overlaps(this Rect rect, Vector2 p1, Vector2 p2) {
            // Find min and max X for the segment
            float minX = p1.x;
            float maxX = p2.x;
            if (p1.x > p2.x) {
                minX = p2.x;
                maxX = p1.x;
            }

            // Find the intersection of the segment's and rectangle's x-projections
            if (maxX > rect.xMax) {
                maxX = rect.xMax;
            }
            if (minX < rect.xMin) {
                minX = rect.xMin;
            }

            // If their projections do not intersect return false
            if (minX > maxX) {
                return false;
            }

            // Find corresponding min and max Y for min and max X we found before
            float minY = p1.y;
            float maxY = p2.y;
            float dx = p2.x - p1.x;

            if (Mathf.Abs(dx) > 0.0000001f) {
                float a = (p2.y - p1.y) / dx;
                float b = p1.y - a * p1.x;
                minY = a * minX + b;
                maxY = a * maxX + b;
            }
            if (minY > maxY) {
                float tmp = maxY;
                maxY = minY;
                minY = tmp;
            }

            // Find the intersection of the segment's and rectangle's y-projections
            if (maxY > rect.yMax) {
                maxY = rect.yMax;
            }
            if (minY < rect.yMin) {
                minY = rect.yMin;
            }

            // If Y-projections do not intersect return false
            if (minY > maxY) {
                return false;
            }

            return true;
        }
    }
}
