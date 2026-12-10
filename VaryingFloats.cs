/*
 * Float that oscillates across a Interval
 */

using UnityEngine;
using Unity.Mathematics;
using static Unity.Mathematics.math;
using Random = Unity.Mathematics.Random;

namespace Blep {

   [System.Serializable]
    public abstract class VaryingFloat {
        public Interval range;

        private float _time = -1;
        private float _value;

        public float value {
            get {
                if (_time != Time.time) {
                    _time = Time.time;
                    _value = range.Lerp(CalculateT(_time));
                }
                return _value;
            }
        }

        protected abstract float CalculateT(float time);

        static public implicit operator float(VaryingFloat vf) => vf.value;

        public override string ToString() => value.ToString();
        public string ToString(string format) => value.ToString(format);
    }

    [System.Serializable]
    public class RandomFloat : VaryingFloat {
        public bool normalized;
        public float standardDeviation;
        private Random _random = new Random().RandomState();

        protected override float CalculateT(float time) =>
            normalized
            ? clamp(_random.NextFloatGaussian(0.5f, standardDeviation), 0, 1)
            : _random.NextFloat();
    }


    [System.Serializable]
    public class NoisyFloat : VaryingFloat {
        public float frequency = 1;
        public float seed;

        public NoisyFloat() =>
            this.seed = (GetHashCode() % 30031) / 3.0f;

        protected override float CalculateT(float time) =>
            0.5f *  noise.snoise(float2(time * frequency, seed)) + 0.5f;
    }
}
