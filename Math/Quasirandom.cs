/*
 * Quasirandom number generator
 */

using Unity.Mathematics;
using static Unity.Mathematics.math;

namespace Blep {

    // From https://github.com/zalo/MathUtilities/blob/master/Assets/Quasirandom/QuasirandomSequence.cs#L16
    // From http://extremelearning.com.au/unreasonable-effectiveness-of-quasirandom-sequences/

    public class Quasirandom {

        private long _seed;
        private static readonly float _alpha;
        private static readonly float2 _alpha2;
        private static readonly float3 _alpha3;
        private static readonly float4 _alpha4;

        public Quasirandom(long seed) {
            _seed = seed;
        }

        public Quasirandom() {
            _seed = (long) System.Environment.TickCount;
        }

        static private float _Phi(int dimension) {
            float x = 1.0f;
            for (int i = 0; i < 20; i++) {
                x -= ((pow(x, dimension + 1) - x - 1) /
                      ((dimension + 1) * pow(x, dimension) - 1));
            }
            return x;
        }

        // Initialize static variables
        static Quasirandom() {
            float gamma = 1.0f / _Phi(1);
            _alpha = gamma % 1.0f;

            float gamma2 = 1.0f / _Phi(2);
            _alpha2 = float2(gamma2, gamma2 * gamma2) % 1.0f;

            float gamma3 = 1.0f / _Phi(3);
            _alpha3 = float3(gamma3, gamma3 * gamma3, gamma3 * gamma3 * gamma3) % 1.0f;

            float gamma4 = 1.0f / _Phi(4);
            _alpha4 = float4(gamma4, gamma4 * gamma4, gamma4 * gamma4 * gamma4, 
                             gamma4 * gamma4 * gamma4 * gamma4) % 1.0f;
        }

        public float  NextFloat () => (_seed++ * _alpha ) % 1.0f;
        public float2 NextFloat2() => (_seed++ * _alpha2) % 1.0f;
        public float3 NextFloat3() => (_seed++ * _alpha3) % 1.0f;
        public float4 NextFloat4() => (_seed++ * _alpha4) % 1.0f;
    }

}
