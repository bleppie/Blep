using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace Blep {

    [System.Serializable]
    public struct Interval : System.IEquatable<Interval> {
        public float min;
        public float max;

        public Interval(float min, float max) {
            this.min = min;
            this.max = max;
        }
        public Interval(float value) {
            this.min = value;
            this.max = value;
        }

        public Interval empty => new Interval(float.PositiveInfinity,
                                              float.NegativeInfinity);
        public Interval zero => new Interval(0, 0);

        public float center => (max + min) * 0.5f;
        public float size => max - min;
        public float halfSize => (max - min) * 0.5f;
        public float length => max - min;
        public bool isValid => max >= min;

        public float random => Lerp(UnityEngine.Random.value);

        public float Clamp(float value) => clamp(value, min, max);
        public float Lerp(float t) => lerp(min, max, t);
        public float Unlerp(float t) => unlerp(min, max, t);
        public float SmoothStep(float t) => smoothstep(min, max, t);

        public bool Contains(float value) => min <= value && value <= max;
        public bool Contains(Interval other) => min <= other.min && other.max <= max;
        public bool Overlaps(Interval other) =>
            (min <= other.max && other.min <= max);
        public bool Overlaps(Interval other, ref Interval intersection) {
            intersection.min = max(min, other.min);
            intersection.max = min(max, other.max);
            return Overlaps(other);
        }

        public float RemapFrom(Interval other, float value) =>
            remap(other.min, other.max, min, max, value);
        public float RemapTo(Interval other, float value) =>
            remap(min, max, other.min, other.max, value);
        public float RemapFrom(float fromMin, float fromMax, float value) =>
            remap(fromMin, fromMax, min, max, value);
        public float RemapTo(float toMin, float toMax, float value) =>
            remap(min, max, toMin, toMax, value);

        public void Encapsulate(float value) {
            min = min(min, value);
            max = max(max, value);
        }
        public void Encapsulate(Interval other) {
            min = min(min, other.min);
            max = max(max, other.max);
        }

        public static Interval operator+ (Interval i, float value) =>
            new Interval(min(i.min, value),
                         min(i.max, value));
        public static Interval operator+ (Interval i, Interval j) =>
            new Interval(min(i.min, j.min),
                         min(i.max, j.max));

        public bool Equals(Interval other) =>
            min == other.min && max == other.max;
        public override bool Equals(object obj) =>
            (obj is Interval) && Equals((Interval) obj);
        public override int GetHashCode() => (min, max).GetHashCode();

        public override string ToString() => $"Interval({min}, {max})";

        // Explicit cast because the semantics are different
        public static explicit operator float2(Interval i) => new float2(i.min, i.max);
        public static explicit operator Interval(float2 f) => new Interval(f.x, f.y);

        public static bool operator < (Interval lhs, Interval rhs) => lhs.max < rhs.min;
        public static bool operator > (Interval lhs, Interval rhs) => lhs.min > rhs.max;
        public static bool operator <=(Interval lhs, Interval rhs) => lhs.max <= rhs.min;
        public static bool operator >=(Interval lhs, Interval rhs) => lhs.min >= rhs.max;
        public static bool operator < (Interval lhs, float    rhs) => lhs.max < rhs;
        public static bool operator > (Interval lhs, float    rhs) => lhs.min > rhs;
        public static bool operator <=(Interval lhs, float    rhs) => lhs.max <= rhs;
        public static bool operator >=(Interval lhs, float    rhs) => lhs.min >= rhs;
        public static bool operator < (float    lhs, Interval rhs) => lhs < rhs.min;
        public static bool operator > (float    lhs, Interval rhs) => lhs > rhs.max;
        public static bool operator <=(float    lhs, Interval rhs) => lhs <= rhs.min;
        public static bool operator >=(float    lhs, Interval rhs) => lhs >= rhs.max;
        public static bool operator ==(Interval lhs, Interval rhs) => lhs.Equals(rhs);
        public static bool operator !=(Interval lhs, Interval rhs) =>!lhs.Equals(rhs);
    }

    public static class RandomInterval {
        public static float NextFloat(this Random rng, Interval interval) =>
            rng.NextFloat(interval.min, interval.max);
    }
}
