/*
 * String Extensions
 */


namespace Blep {

    public static class StringX {

        public static bool IsNullOrEmpty(this string str) =>
            string.IsNullOrEmpty(str);

        public static bool Contains(this string str,
                                    string toCheck,
                                    System.StringComparison comp) =>
            str?.IndexOf(toCheck, comp) >= 0;
    }

}
