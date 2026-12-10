using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Unity.Mathematics;
using static Unity.Mathematics.math;
using Random = Unity.Mathematics.Random;

namespace Blep {

    public static class math {

        private const MethodImplOptions IL = MethodImplOptions.AggressiveInlining;

        public const float INV_PI = 1.0f / PI;
        public const float INV_PI2 = 1.0f / PI2;
        public const float INV_PIHALF = 1.0f / PIHALF;

        // ----------------------------------------------------------------------
        // Shuffle

        [MethodImpl(IL)]
        public static bool2 shuffle(in bool2 v, in Random rng) =>
            rng.NextBool() ? v.xy : v.yx;

        [MethodImpl(IL)]
        private static bool3 _shuffle(in bool3 v, in int which) {
            return which switch {
                0 => v.xyz,
                1 => v.xzy,
                2 => v.yxz,
                3 => v.yzx,
                4 => v.zxy,
                5 => v.zyx,
                _ => throw new ArgumentOutOfRangeException("Unexpected value")
            };
        }

        [MethodImpl(IL)]
        public static bool3 shuffle(in bool3 v, in Random rng) =>
            _shuffle(v, rng.NextInt(0, 6));

        [MethodImpl(IL)]
        public static bool4 shuffle(in bool4 v, in Random rng) {
            int idx = rng.NextInt(0, 24);
            return (idx % 4) switch {
                0 => bool4(v.x, _shuffle(v.yzw, idx >> 2)),
                1 => bool4(v.y, _shuffle(v.xzw, idx >> 2)),
                2 => bool4(v.z, _shuffle(v.xyw, idx >> 2)),
                3 => bool4(v.w, _shuffle(v.xyz, idx >> 2)),
                _ => throw new ArgumentOutOfRangeException("Unexpected value")
            };
        }


        [MethodImpl(IL)]
        public static int2 shuffle(in int2 v, in Random rng) =>
            rng.NextBool() ? v.xy : v.yx;

        [MethodImpl(IL)]
        private static int3 _shuffle(in int3 v, in int which) {
            return which switch {
                0 => v.xyz,
                1 => v.xzy,
                2 => v.yxz,
                3 => v.yzx,
                4 => v.zxy,
                5 => v.zyx,
                _ => throw new ArgumentOutOfRangeException("Unexpected value")
            };
        }

        [MethodImpl(IL)]
        public static int3 shuffle(in int3 v, in Random rng) =>
            _shuffle(v, rng.NextInt(0, 6));

        [MethodImpl(IL)]
        public static int4 shuffle(in int4 v, in Random rng) {
            int idx = rng.NextInt(0, 24);
            return (idx % 4) switch {
                0 => int4(v.x, _shuffle(v.yzw, idx >> 2)),
                1 => int4(v.y, _shuffle(v.xzw, idx >> 2)),
                2 => int4(v.z, _shuffle(v.xyw, idx >> 2)),
                3 => int4(v.w, _shuffle(v.xyz, idx >> 2)),
                _ => throw new ArgumentOutOfRangeException("Unexpected value")
            };
        }

        [MethodImpl(IL)]
        public static float2 shuffle(in float2 v, in Random rng) =>
            rng.NextBool() ? v.xy : v.yx;

        [MethodImpl(IL)]
        private static float3 _shuffle(in float3 v, in int which) {
            return which switch {
                0 => v.xyz,
                1 => v.xzy,
                2 => v.yxz,
                3 => v.yzx,
                4 => v.zxy,
                5 => v.zyx,
                _ => throw new ArgumentOutOfRangeException("Unexpected value")
            };
        }

        [MethodImpl(IL)]
        public static float3 shuffle(in float3 v, in Random rng) =>
            _shuffle(v, rng.NextInt(0, 6));

        [MethodImpl(IL)]
        public static float4 shuffle(in float4 v, in Random rng) {
            int idx = rng.NextInt(0, 24);
            return (idx % 4) switch {
                0 => float4(v.x, _shuffle(v.yzw, idx >> 2)),
                1 => float4(v.y, _shuffle(v.xzw, idx >> 2)),
                2 => float4(v.z, _shuffle(v.xyw, idx >> 2)),
                3 => float4(v.w, _shuffle(v.xyz, idx >> 2)),
                _ => throw new ArgumentOutOfRangeException("Unexpected value")
            };
        }

        // ----------------------------------------------------------------------
        // Decay

        [MethodImpl(IL)]
        static public float decay(float amount, float dt) => 1 - exp(-amount * dt);

        [MethodImpl(IL)]
        static public float decay(float src, float dst, float amount, float dt) =>
            lerp(src, dst, decay(amount, dt));

        [MethodImpl(IL)]
        static public float2 decay(float2 src, float2 dst, float amount, float dt) =>
            lerp(src, dst, decay(amount, dt));

        [MethodImpl(IL)]
        static public float3 decay(float3 src, float3 dst, float amount, float dt) =>
            lerp(src, dst, decay(amount, dt));

        [MethodImpl(IL)]
        static public float4 decay(float4 src, float4 dst, float amount, float dt) =>
            lerp(src, dst, decay(amount, dt));

        // ----------------------------------------------------------------------
        // Approx

        public static readonly float APPROX_EPSILON = EPSILON * 8;

        [MethodImpl(IL)]
        public static bool  approxzero(float  a) => abs(a) < APPROX_EPSILON;

        [MethodImpl(IL)]
        public static bool2 approxzero(float2 a) => abs(a) < APPROX_EPSILON;

        [MethodImpl(IL)]
        public static bool3 approxzero(float3 a) => abs(a) < APPROX_EPSILON;

        [MethodImpl(IL)]
        public static bool4 approxzero(float4 a) => abs(a) < APPROX_EPSILON;

        // Copied from Mathf, see note in Unity src code
        [MethodImpl(IL)]
        public static bool  approx(float a, float b) =>
            abs(b - a) < max(0.000001f * max(abs(a), abs(b)), APPROX_EPSILON);

        [MethodImpl(IL)]
        public static bool2 approx(float2 a, float2 b) =>
            abs(b - a) < max(0.000001f * max(abs(a), abs(b)), APPROX_EPSILON);

        [MethodImpl(IL)]
        public static bool3 approx(float3 a, float3 b) =>
            abs(b - a) < max(0.000001f * max(abs(a), abs(b)), APPROX_EPSILON);

        [MethodImpl(IL)]
        public static bool4 approx(float4 a, float4 b) =>
            abs(b - a) < max(0.000001f * max(abs(a), abs(b)), APPROX_EPSILON);

        // ----------------------------------------------------------------------
        // Fast trig, from https://github.com/ltmx/Unity.mathx
        // ** Copyright (C) 2026 @ltmx. All rights reserved.
        // With some changes

        const float t1 = 1.27323954f;
        const float t2 = 0.405284735f;

        // Low precision sine (~14x faster)
        [MethodImpl(IL)]
        public static float sfsin(float x) {
            // Wrap input angle to -PI..PI
            x -= PI2 * floor((x + PI) * INV_PI2);
            return x * (t1 - t2 * abs(x));
        }

        // Low precision cosine (~14x faster)
        [MethodImpl(IL)]
        public static float sfcos(float x) =>
            sfsin(x + PIHALF);

        // High precision sine (~8x faster)
        [MethodImpl(IL)]
        public static float fsin(float x) {
            float s = sfsin(x);
            return s * (0.225f * (abs(s) - 1) + 1);
        }

        // High precision cosine (~8x faster)
        [MethodImpl(IL)]
        public static float fcos(float x) =>
            fsin(x + PIHALF);

        // Atan2, from https://mazzo.li/posts/vectorized-atan2.html
        [MethodImpl(IL)]
        private static float _fatan(float x) {
            const float a1  =  0.99997726f;
            const float a3  = -0.33262347f;
            const float a5  =  0.19354346f;
            const float a7  = -0.11643287f;
            const float a9  =  0.05265332f;
            const float a11 = -0.01172120f;

            float x_sq = x * x;
            return x * (a1 + x_sq * (a3 + x_sq * (a5 + x_sq * (a7 + x_sq * (a9 + x_sq * a11)))));
        }

        public static float fatan2(float y, float x) {
            bool swap = abs(x) < abs(y);
            float atan_input = swap ? x / y : y / x;

            // Approximate atan
            float res = _fatan(atan_input);

            // If swapped, adjust atan output
            res = swap ? (atan_input >= 0.0f ? PI2 : -PI2) - res : res;

            // Adjust quadrants
            if (x < 0)
                res += (y >= 0.0f ? PI : -PI);

            return res;
        }

        // ----------------------------------------------------------------------
        // Fast sqrt

        // Fast sqrt using bit manipulation
        // TODO: Test
        public static float fsqrt(float x) {
            if (x == 0) return 0;
            int i = asint(x);
            i -= 1 << 23; // Subtract 2^m.
            i >>= 1; // Divide by 2.
            i += 1 << 29; // Add ((b + 1) / 2) * 2^m.
            return asfloat(i);
        }

        [MethodImpl(IL)]
        public static float2 fsqrt(float2 x) =>
            float2(fsqrt(x.x), fsqrt(x.y));
        [MethodImpl(IL)]
        public static float3 fsqrt(float3 x) =>
            float3(fsqrt(x.x), fsqrt(x.y), fsqrt(x.z));
        [MethodImpl(IL)]
        public static float4 fsqrt(float4 x) =>
            float4(fsqrt(x.x), fsqrt(x.y), fsqrt(x.z), fsqrt(x.w));

        // The Infamous Unusual Fast Inverse Square Root (TM).
        // TODO: Test
        public static float frsqrt(float x) {
            if (x == 0) return 0;
            float xhalf = 0.5f * x;

            int i = asint(x);
            i = 0x5f375a86 - (i >> 1);
            float f = asfloat(i);
            f = f * (1.5f - xhalf * f * f);
            return f * x;
        }

        [MethodImpl(IL)] 
        public static float2 frsqrt(float2 x) =>
            float2(frsqrt(x.x), frsqrt(x.y));
        [MethodImpl(IL)]
        public static float3 frsqrt(float3 x) =>
            float3(frsqrt(x.x), frsqrt(x.y), frsqrt(x.z));
        [MethodImpl(IL)]
        public static float4 frsqrt(float4 x) =>
            float4(frsqrt(x.x), frsqrt(x.y), frsqrt(x.z), frsqrt(x.w));

        [MethodImpl(IL)]
        public static float flength(float2 f) => fsqrt(lengthsq(f));
        [MethodImpl(IL)]
        public static float flength(float3 f) => fsqrt(lengthsq(f));
        [MethodImpl(IL)]
        public static float flength(float4 f) => fsqrt(lengthsq(f));

        [MethodImpl(IL)]
        public static float fdistance(float2 a, float2 b) => fsqrt(distancesq(a, b));
        [MethodImpl(IL)]
        public static float fdistance(float3 a, float3 b) => fsqrt(distancesq(a, b));
        [MethodImpl(IL)]
        public static float fdistance(float4 a, float4 b) => fsqrt(distancesq(a, b));

        [MethodImpl(IL)]
        public static float2 fnormalize(float2 f) => f * frsqrt(lengthsq(f));
        [MethodImpl(IL)]
        public static float3 fnormalize(float3 f) => f * frsqrt(lengthsq(f));
        [MethodImpl(IL)]
        public static float4 fnormalize(float4 f) => f * frsqrt(lengthsq(f));

        [MethodImpl(IL)]
        static public float2 fnormalizesafe(float2 x, float2 defaultvalue = new float2()) {
            float lensq = dot(x, x);
            return select(defaultvalue, x * frsqrt(lensq), lensq > FLT_MIN_NORMAL);
        }
        [MethodImpl(IL)]
        static public float3 fnormalizesafe(float3 x, float3 defaultvalue = new float3()) {
            float lensq = dot(x, x);
            return select(defaultvalue, x * frsqrt(lensq), lensq > FLT_MIN_NORMAL);
        }
        [MethodImpl(IL)]
        static public float4 fnormalizesafe(float4 x, float4 defaultvalue = new float4()) {
            float lensq = dot(x, x);
            return select(defaultvalue, x * frsqrt(lensq), lensq > FLT_MIN_NORMAL);
        }

        // ----------------------------------------------------------------------
        // Smooth min

        // See https://iquilezles.org/articles/smin/
        static public float smin(float a, float b, float k) {
            var h = k <= 0 ? 0 : max(k - abs(a - b), 0) / k;
            return min(a, b) - h * h * k * 0.25f;
        }

        public static float2 smin(float2 a, float2 b, float k) {
            var h = k <= 0 ? 0 : max(k - abs(a - b), 0) / k;
            return min(a, b) - h * h * k * 0.25f;
        }

        public static float3 smin(float3 a, float3 b, float k) {
            var h = k <= 0 ? 0 : max(k - abs(a - b), 0) / k;
            return min(a, b) - h * h * k * 0.25f;
        }

        public static float4 smin(float4 a, float4 b, float k) {
            var h = k <= 0 ? 0 : max(k - abs(a - b), 0) / k;
            return min(a, b) - h * h * k * 0.25f;
        }

        static public float sawtoothWave(float t) =>
            (t % 2.0f) - 1;

        static public float triangleWave(float t) {
            t %= 4.0f;
            return t <= 2 ? t - 1 : 3 - t;
        }
    }
}
