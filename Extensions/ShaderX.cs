/*
 * Shader Extensions
 */

using UnityEngine;
using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace Blep {

public static class ShaderX {
    public static void SetGlobal(string id, float value) =>
        Shader.SetGlobalFloat(id, value);

    public static void SetGlobal(string id, float2 value) =>
        Shader.SetGlobalVector(id, new Vector4(value.x, value.y, 0, 0));

    public static void SetGlobal(string id, float3 value) =>
        Shader.SetGlobalVector(id, new Vector4(value.x, value.y, value.z, 0));

    public static void SetGlobal(string id, float4 value) =>
        Shader.SetGlobalVector(id, new Vector4(value.x, value.y, value.z, value.w));
}

}
