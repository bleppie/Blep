/*
 * Color Extensions
 */

using UnityEngine;

namespace Blep {

    public static class ColorX {

        public static Color clearWhite => new Color(1, 1, 1, 0);

        // Returns the same color but exchanged values
        // Use like this: color.With(a: 0.5f)
        public static Color With(this Color color,
                                 float? r=null, float? g=null,
                                 float? b=null, float? a=null) =>
            new Color(r ?? color.r, g ?? color.g, b ?? color.b, a ?? color.a);

        // Returns the elements
        public static void Deconstruct(this Color color,
                                       out float r, out float g,
                                       out float b, out float a) {
            r = color.r;
            g = color.g;
            b = color.b;
            a = color.a;
        }

        // Returns the same color but with  alpha set to 1.
        public static Color Opaque(this Color color) =>
            new Color(color.r, color.g, color.b);

        // Returns the same color but with  alpha set to 0.
        public static Color Transparent(this Color color) =>
            new Color(color.r, color.g, color.b, 0);

    }
}
