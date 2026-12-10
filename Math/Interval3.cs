using UnityEngine;
using Unity.Mathematics;
using Unity.Mathematics.Geometry;
using static Unity.Mathematics.math;

namespace Blep {

    [System.Serializable]
    public struct Interval3 : System.IEquatable<Interval3> {
        public float3 min;
        public float3 max;

        public Interval x => new Interval(min.x, max.x);
        public Interval y => new Interval(min.y, max.y);
        public Interval z => new Interval(min.z, max.z);

        public Interval3(float3 min, float3 max) {
            this.min = min;
            this.max = max;
        }
        public Interval3(float3 value) {
            this.min = value;
            this.max = value;
        }

        public Interval3 empty => new Interval3(float.PositiveInfinity,
                                                float.NegativeInfinity);
        public Interval3 zero => new Interval3(0);

        public float3 center => (max + min) * 0.5f;
        public float3 size => max - min;
        public float3 halfSize => (max - min) * 0.5f;
        public float volume => (max.x - min.x) * (max.y - min.y) * (max.z - min.z);
        public bool isValid => all(max >= min);

        public float3 random => Lerp(float3(UnityEngine.Random.value,
                                            UnityEngine.Random.value,
                                            UnityEngine.Random.value));

        public float3 Clamp(float3 value) => clamp(value, min, max);
        public float3 Lerp(float3 t) => lerp(min, max, t);
        public float3 Unlerp(float3 t) => unlerp(min, max, t);
        public float3 SmoothStep(float3 t) => smoothstep(min, max, t);

        public bool Contains(float3 value) => all(min <= value & value <= max);
        public bool Contains(Interval3 other) => all(min <= other.min & other.max <= max);
        public bool Overlaps(Interval3 other) =>
            all(min <= other.max & other.min <= max);
        public bool Overlaps(Interval3 other, ref Interval3 intersection) {
            intersection.min = max(min, other.min);
            intersection.max = min(max, other.max);
            return Overlaps(other);
        }

        public float3 RemapFrom(Interval3 other, float3 value) =>
            remap(other.min, other.max, min, max, value);
        public float3 RemapTo(Interval3 other, float3 value) =>
            remap(min, max, other.min, other.max, value);

        public void Encapsulate(float3 value) {
            min = min(min, value);
            max = max(max, value);
        }
        public void Encapsulate(Interval3 other) {
            min = min(min, other.min);
            max = max(max, other.max);
        }

        public static Interval3 operator+ (Interval3 i, float3 value) =>
            new Interval3(min(i.min, value),
                          min(i.max, value));
        public static Interval3 operator+ (Interval3 i, Interval3 j) =>
            new Interval3(min(i.min, j.min),
                          min(i.max, j.max));

        public bool Equals(Interval3 other) =>
            min.Equals(other.min) && max.Equals(other.max);
        public override int GetHashCode() => (min, max).GetHashCode();

        public override string ToString() => $"Interval3({min}, {max})";

        // Implicit casts to similar structures
        public static implicit operator Bounds(Interval3 i) => new Bounds(i.center, i.size);
        public static implicit operator Interval3(Bounds b) => new Interval3(b.min, b.max);
        public static implicit operator MinMaxAABB(Interval3 i) => new MinMaxAABB(i.min, i.max);
        public static implicit operator Interval3(MinMaxAABB b) => new Interval3(b.Min, b.Max);

    }

    public static class RandomInterval3 {
        public static float3 NextFloat3(this Unity.Mathematics.Random rng,
                                        Interval3 interval) =>
            rng.NextFloat3(interval.min, interval.max);
    }
}
