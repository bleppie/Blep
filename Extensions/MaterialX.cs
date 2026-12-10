/*
 * Material Extensions
 */

using UnityEngine;
using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace Blep {

    public static class MaterialX {

        // Shortcut for setting alpha
        public static void SetAlpha(this Material mat, float value) =>
            mat.color = mat.color.With(a: value);

        // Shortcut for setting alpha
        public static void SetAlpha(this Material mat, int nameID, float value) =>
            mat.SetColor(nameID, mat.GetColor(nameID).With(a: value));

        // Shortcut for setting alpha
        public static void SetAlpha(this Material mat, string name, float value) =>
            mat.SetAlpha(Shader.PropertyToID(name), value);


        // Shortcut for getting alpha
        public static float GetAlpha(this Material mat) =>
            mat.color.a;

        // Shortcut for getting alpha
        public static float GetAlpha(this Material mat, int nameID) =>
            mat.GetColor(nameID).a;

        // Shortcut for getting alpha
        public static float GetAlpha(this Material mat, string name) =>
            mat.GetColor(name).a;


        public static void SetVector(this Material mat, string name, float2 val) =>
            mat.SetVector(name, float4(val, 0, 0));

        public static void SetVector(this Material mat, int nameID, float2 val) =>
            mat.SetVector(nameID, float4(val, 0, 0));


        public static void SetVector(this Material mat, string name, float3 val) =>
            mat.SetVector(name, float4(val, 0));

        public static void SetVector(this Material mat, int nameID, float3 val) =>
            mat.SetVector(nameID, float4(val, 0));

    }

}
