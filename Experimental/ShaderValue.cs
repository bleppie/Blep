using UnityEngine;
using Unity.Mathematics;
using DG.Tweening;

namespace Blep {

    // Needed for property drawer to work
    public class ShaderValueBase {
    }

    public class ShaderValue<T> : ShaderValueBase {
        public T value;

        readonly ShaderId _id;
        public string name => _id.name;
        public int id => _id.id;

        public ShaderValue(string name){
            this._id = new (name);
        }
        public ShaderValue(string name, T value){
            this._id = new (name);
            this.value = value;
        }

        public static implicit operator T(ShaderValue<T> prop) => prop.value;
        public override string ToString() => $"{name} = {value}";

    }

    [System.Serializable]
    public class ShaderBool : ShaderValue<bool> {
        public ShaderBool(string name, bool value=false) : base(name, value) {}
    }

    [System.Serializable]
    public class ShaderInt : ShaderValue<int> {
        public ShaderInt(string name, int value=0) : base(name, value) {}
    }

    [System.Serializable]
    public class ShaderFloat : ShaderValue<float> {
        public ShaderFloat(string name, float value=0) : base(name, value) {}
    }

    [System.Serializable]
    public class ShaderFloat2 : ShaderValue<float2> {
        public ShaderFloat2(string name) : base(name) { }
        public ShaderFloat2(string name, float2 xy) : base(name, xy) {}
        public ShaderFloat2(string name, float x, float y) : base(name, new float2(x, y)) {}

    }

    [System.Serializable]
    public class ShaderFloat3 : ShaderValue<float3> {
        public ShaderFloat3(string name) : base(name) { }
        public ShaderFloat3(string name, float3 xyz) : base(name, xyz) {}
        public ShaderFloat3(string name, float x, float y, float z)
            : base(name, new float3(x, y, z)) {}

    }

    [System.Serializable]
    public class ShaderFloat4 : ShaderValue<float4> {
        public ShaderFloat4(string name) : base(name) { }
        public ShaderFloat4(string name, float4 xyzw) : base(name, xyzw) {}
        public ShaderFloat4(string name, float x, float y, float z, float w)
            : base(name, new float4(x, y, z, w)) {}

    }

    [System.Serializable]
    public class ShaderColor : ShaderValue<Color> {
        public ShaderColor(string name) : base(name) { }
        public ShaderColor(string name, float r, float g, float b, float a=1)
            : base(name, new Color(r, g, b, a)) { }

    }

    public static class MaterialValueX {
        static Material SetValue(this Material material, ShaderBool value) {
            material.SetInt(value.id, value.value ? 0 : 1);
            return material;
        }
        static Material SetValue(this Material material, ShaderInt value) {
            material.SetInt(value.id, value.value);
            return material;
        }
        static Material SetValue(this Material material, ShaderFloat value) {
            material.SetFloat(value.id, value.value);
            return material;
        }
        static Material SetValue(this Material material, ShaderFloat2 value) {
            material.SetVector(value.id, new float4(value.value, 0, 0));
            return material;
        }
        static Material SetValue(this Material material, ShaderFloat3 value) {
            material.SetVector(value.id, new float4(value.value, 0));
            return material;
        }
        static Material SetValue(this Material material, ShaderFloat4 value) {
            material.SetVector(value.id, value.value);
            return material;
        }
        static Material SetValue(this Material material, ShaderColor value) {
            material.SetVector(value.id, value.value);
            return material;
        }
    }

    public static class ShaderValueX {
        static void SetGlobalValue(ShaderBool value) {
            Shader.SetGlobalInt(value.id, value.value ? 0 : 1);
        }
        static void SetGlobalValue(ShaderInt value) {
            Shader.SetGlobalInt(value.id, value.value);
        }
        static void SetGlobalValue(ShaderFloat value) {
            Shader.SetGlobalFloat(value.id, value.value);
        }
        static void SetGlobalValue(ShaderFloat2 value) {
            Shader.SetGlobalVector(value.id, new float4(value.value, 0, 0));
        }
        static void SetGlobalValue(ShaderFloat3 value) {
            Shader.SetGlobalVector(value.id, new float4(value.value, 0));
        }
        static void SetGlobalValue(ShaderFloat4 value) {
            Shader.SetGlobalVector(value.id, value.value);
        }
        static void SetGlobalValue(ShaderColor value) {
            Shader.SetGlobalColor(value.id, value.value);
        }
    }

    public static class ComputeShaderValueX {
        static ComputeShader SetValue(this ComputeShader shader, ShaderBool value) {
            shader.SetBool(value.id, value.value);
            return shader;
        }
        static ComputeShader SetValue(this ComputeShader shader, ShaderInt value) {
            shader.SetInt(value.id, value.value);
            return shader;
        }
        static ComputeShader SetValue(this ComputeShader shader, ShaderFloat value) {
            shader.SetFloat(value.id, value.value);
            return shader;
        }
        static ComputeShader SetValue(this ComputeShader shader, ShaderFloat2 value) {
            shader.SetVector(value.id, new float4(value.value, 0, 0));
            return shader;
        }
        static ComputeShader SetValue(this ComputeShader shader, ShaderFloat3 value) {
            shader.SetVector(value.id, new float4(value.value, 0));
            return shader;
        }
        static ComputeShader SetValue(this ComputeShader shader, ShaderFloat4 value) {
            shader.SetVector(value.id, value.value);
            return shader;
        }
        static ComputeShader SetValue(this ComputeShader shader, ShaderColor value) {
            shader.SetVector(value.id, value.value);
            return shader;
        }
    }
}
