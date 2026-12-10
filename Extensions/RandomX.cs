/*
 * Random Extensions
 */

using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Unity.Mathematics;
using static Unity.Mathematics.math;
using Random = Unity.Mathematics.Random;

namespace Blep {

    public static class RandomX {

        // Lets you do 'Random random = new().RandomState();
        public static Random RandomState(this Random random) {
            random.InitState((uint) Environment.TickCount);
            return random;
        }

        public static float NextFloatGaussian(this Random random, float mu=0, float sigma=1) {
            var u1 = random.NextFloat();
            var u2 = random.NextFloat();
            var normal = sqrt(-2.0f * log(u1)) * sin(2.0f * PI * u2);
            return sigma * normal + mu;
        }

        static public string NextString(this Random random, int length,
                                        string alphabet="abcdefghijklmnopqrstuvwxyz") =>
            string.Concat(Enumerable
                          .Range(0, length)
                          .Select(x => alphabet[random.NextInt(alphabet.Length)]));

        // Why sqrt for circles and cbrt for spheres? see
        // https://stackoverflow.com/questions/5837572/generate-a-random-point-within-a-circle-uniformly

        public static float2 NextOnCircle(this Random random) =>
            random.NextFloat2Direction();

        public static float2 NextInCircle(this Random random) =>
            sqrt(random.NextFloat()) * random.NextFloat2Direction();

        public static float2 NextOnCircle(this Random random, float2 center, float radius) =>
            random.NextOnCircle() * radius + center;

        public static float2 NextInCircle(this Random random, float2 center, float radius) =>
            random.NextInCircle() * radius + center;


        public static float3 NextOnSphere(this Random random) =>
            random.NextFloat3Direction();

        public static float3 NextInSphere(this Random random) =>
            (float) System.Math.Cbrt((float) random.NextFloat()) * random.NextFloat3Direction();

        public static float3 NextOnSphere(this Random random, float3 center, float radius) =>
            random.NextOnSphere() * radius + center;

        public static float3 NextInSphere(this Random random, float3 center, float radius) =>
            random.NextInSphere() * radius + center;


        public static float2 NextInRect(this Random random, float2 min, float2 size) =>
            random.NextFloat2() * size + min;

        public static float3 NextInCube(this Random random, float3 min, float3 size) =>
            random.NextFloat3() * size + min;


        static public float2 NextInRect(this Random random, Rect rect) =>
            random.NextInRect(rect.min, rect.size);

        static public float3 NextInBounds(this Random random, Bounds bounds)  =>
            random.NextInCube(bounds.min, bounds.size);


        static public float3 NextInCollider(this Random random, BoxCollider box) =>
            random.NextInCube(box.center - box.size * 0.5f, box.size);

        static public float3 NextInCollider(this Random random, SphereCollider sphere) =>
            random.NextInSphere(sphere.center, sphere.radius);

        static public float3 NextInCollider(this Random random, Collider coll) =>
            coll switch {
            SphereCollider sphere => random.NextInCollider(sphere),
            BoxCollider    box    => random.NextInCollider(box),
            _ => throw new NotImplementedException($"NextInsideCollider {coll.GetType().Name}")
            };


    }

}
