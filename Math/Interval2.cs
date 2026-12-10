using UnityEngine;
using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace Blep {

    [System.Serializable]
    public struct Interval2 : System.IEquatable<Interval2> {
        public float2 min;
        public float2 max;

        public Interval x => new Interval(min.x, max.x);
        public Interval y => new Interval(min.y, max.y);

        public Interval2(float2 min, float2 max) {
            this.min = min;
            this.max = max;
        }
        public Interval2(float2 value) {
            this.min = value;
            this.max = value;
        }

        public Interval2 empty => new Interval2(float.PositiveInfinity,
                                                float.NegativeInfinity);
        public Interval2 zero => new Interval2(0);

        public float2 center => (max + min) * 0.5f;
        public float2 size => max - min;
        public float2 halfSize => (max - min) * 0.5f;
        public float area => (max.x - min.x) * (max.y - min.y);
        public bool isValid => all(max >= min);

        public float2 random => Lerp(float2(UnityEngine.Random.value,
                                            UnityEngine.Random.value));

        public float2 Clamp(float2 value) => clamp(value, min, max);
        public float2 Lerp(float2 t) => lerp(min, max, t);
        public float2 Unlerp(float2 t) => unlerp(min, max, t);
        public float2 SmoothStep(float2 t) => smoothstep(min, max, t);

        public bool Contains(float2 value) => all(min <= value & value <= max);
        public bool Contains(Interval2 other) => all(min <= other.min & other.max <= max);
        public bool Overlaps(Interval2 other) =>
            all(min <= other.max & other.min <= max);
        public bool Overlaps(Interval2 other, ref Interval2 intersection) {
            intersection.min = max(min, other.min);
            intersection.max = min(max, other.max);
            return Overlaps(other);
        }

        public float2 RemapFrom(Interval2 other, float2 value) =>
            remap(other.min, other.max, min, max, value);
        public float2 RemapTo(Interval2 other, float2 value) =>
            remap(min, max, other.min, other.max, value);


        public void Encapsulate(float2 value) {
            min = min(min, value);
            max = max(max, value);
        }
        public void Encapsulate(Interval2 other) {
            min = min(min, other.min);
            max = max(max, other.max);
        }

        public static Interval2 operator+ (Interval2 i, float2 value) =>
            new Interval2(min(i.min, value),
                          min(i.max, value));
        public static Interval2 operator+ (Interval2 i, Interval2 j) =>
            new Interval2(min(i.min, j.min),
                          min(i.max, j.max));

        public bool Equals(Interval2 other) =>
            min.Equals(other.min) && max.Equals(other.max);
        public override int GetHashCode() => (min, max).GetHashCode();

        public override string ToString() => $"Interval2({min}, {max})";

        // Implicit casts to similar structures
        public static implicit operator Rect(Interval2 i) => new Rect(i.min, i.size);
        public static implicit operator Interval2(Rect r) => new Interval2(r.min, r.max);

        // Explicit cast because the semantics are different
        public static explicit operator float4(Interval2 i) => new float4(i.min, i.max);
        public static explicit operator Interval2(float4 f) => new Interval2(f.xy, f.yz);

    }

    public static class RandomInterval2 {
        public static float2 NextFloat2(this Unity.Mathematics.Random rng,
                                        Interval2 interval) =>
            rng.NextFloat2(interval.min, interval.max);
    }
}
