/*
 * IEnumerable Extensions
 */

using System;
using System.Collections.Generic;
using System.Linq;

namespace Blep {

    public static class IEnumerableX {

        [ThreadStatic]
        #nullable enable
        private static Random? __staticRandom;
        #nullable disable
        private static Random _staticRandom => __staticRandom ??= new Random(Environment.TickCount);

        public static void AssertIsNotNull(object obj, string name) {
            if (obj == null) throw new ArgumentNullException(name);
        }

        public static bool IsNullOrEmpty<T>(this IEnumerable<T> source) =>
            source == null || ! source.Any();

        public static int IndexOf<TSource>(this IEnumerable<TSource> source,
                                           Func<TSource, bool> predicate) {
            var index = 0;
            foreach (var item in source) {
                if (predicate.Invoke(item)) {
                    return index;
                }
                index++;
            }
            return -1;
        }

        public static int IndexOfMin<T>(this IEnumerable<T> source) where T : IComparable {
            AssertIsNotNull(source, nameof(source));

            var enumerator = source.GetEnumerator() ;
            if (! enumerator.MoveNext())
                throw new ArgumentOutOfRangeException(nameof(source),"source is empty") ;

            int minIndex = 0 ;
            T   minValue = enumerator.Current ;
            for (int i = 1; enumerator.MoveNext(); ++i) {
                if (enumerator.Current.CompareTo(minValue) < 0) {
                    minValue = enumerator.Current;
                    minIndex = i;
                }
            }

            return minIndex;
        }

        public static int IndexOfMinBy<T, TKey>(this IEnumerable<T> source,
                                                Func<T, TKey> keySelector) where TKey : IComparable {
            AssertIsNotNull(source, nameof(source));

            var enumerator  = source.GetEnumerator() ;
            if (! enumerator.MoveNext())
                throw new ArgumentOutOfRangeException(nameof(source),"source is empty") ;

            int minIndex = 0 ;
            TKey minValue = keySelector(enumerator.Current);
            for (int i = 1; enumerator.MoveNext(); ++i) {
                TKey newValue = keySelector(enumerator.Current);
                if (newValue.CompareTo(minValue) < 0) {
                    minValue = newValue;
                    minIndex = i;
                }
            }

            return minIndex;
        }

        public static int IndexOfMax<T>(this IEnumerable<T> source) where T : IComparable {
            AssertIsNotNull(source, nameof(source));

            var enumerator = source.GetEnumerator() ;
            if (! enumerator.MoveNext())
                throw new ArgumentOutOfRangeException(nameof(source),"source is empty") ;

            int maxIndex = 0 ;
            T   maxValue = enumerator.Current ;
            for (int i = 1; enumerator.MoveNext(); ++i) {
                if (enumerator.Current.CompareTo(maxValue) > 0) {
                    maxValue = enumerator.Current;
                    maxIndex = i;
                }
            }

            return maxIndex;
        }

        public static int IndexOfMaxBy<T, TKey>(this IEnumerable<T> source,
                                                Func<T, TKey> keySelector) where TKey : IComparable {

            AssertIsNotNull(source, nameof(source));

            var enumerator = source.GetEnumerator() ;
            if (! enumerator.MoveNext())
                throw new ArgumentOutOfRangeException(nameof(source),"source is empty") ;

            int maxIndex = 0 ;
            TKey maxValue = keySelector(enumerator.Current);
            for (int i = 1; enumerator.MoveNext(); ++i) {
                TKey newValue = keySelector(enumerator.Current);
                if (newValue.CompareTo(maxValue) > 0) {
                    maxValue = newValue;
                    maxIndex = i;
                }
            }

            return maxIndex;
        }

        public static T Random<T>(this IEnumerable<T> source, Random rand) {
            AssertIsNotNull(source, nameof(source));
            AssertIsNotNull(rand, nameof(rand));

            var list = source as IList<T> ?? source.ToList();
            if (list.Count == 0) {
                throw new InvalidOperationException("Sequence contains no elements.");
            }

            return list[rand.Next(0, list.Count)];
        }

        public static T RandomOrDefault<T>(this IEnumerable<T> source, Random rand, T defaultValue=default(T)) {
            AssertIsNotNull(source, nameof(source));
            AssertIsNotNull(rand, nameof(rand));

            var list = source as IList<T> ?? source.ToList();
            return list.Count == 0 ? defaultValue : list[rand.Next(0, list.Count)];
        }

        public static T Random<T>(this IEnumerable<T> source) =>
            source.Random(_staticRandom);

        // From MoreLinq
        public static IEnumerable<T> RandomSubset<T>(this IEnumerable<T> source,
                                                     int subsetSize, Random rand) {
            AssertIsNotNull(source, nameof(source));
            AssertIsNotNull(rand, nameof(rand));
            if (subsetSize < 0) throw new ArgumentOutOfRangeException(nameof(subsetSize));
            return RandomSubsetImpl(source, rand, subsetSize);
        }

        public static IEnumerable<T> RandomSubset<T>(this IEnumerable<T> source,
                                                     int subsetSize) =>
            source.RandomSubset(subsetSize, _staticRandom);

        // From MoreLinq
        static IEnumerable<T> RandomSubsetImpl<T>(IEnumerable<T> source,
                                                  Random rand, int? subsetSize) {
            // The simplest and most efficient way to return a random subset is to perform
            // an in-place, partial Fisher-Yates shuffle of the sequence. While we could do
            // a full shuffle, it would be wasteful in the cases where subsetSize is shorter
            // than the length of the sequence.
            // See: http://en.wikipedia.org/wiki/Fisher%E2%80%93Yates_shuffle

            var array = source.ToArray();
            subsetSize ??= array.Length;

            if (array.Length < subsetSize) {
                // TODO Throw InvalidOperationException instead?
                throw new ArgumentOutOfRangeException(nameof(subsetSize),
                    "Subset size must be less than or equal to the source length.");
            }

            var m = 0;                // keeps track of count items shuffled
            var w = array.Length;     // upper bound of shrinking swap range
            var g = w - 1;            // used to compute the second swap index

            // perform in-place, partial Fisher-Yates shuffle
            while (m < subsetSize) {
                #pragma warning disable CA5394 // Do not use insecure randomness
                var k = g - rand.Next(w);
                #pragma warning restore CA5394 // Do not use insecure randomness
                (array[k], array[m]) = (array[m], array[k]);
                ++m;
                --w;
            }

            // yield the random subset as a new sequence
            for (var i = 0; i < subsetSize; i++)
                yield return array[i];
        }

        public static IEnumerable<T> OrderRandomly<T>(this IEnumerable<T> source, Random rand) {
            AssertIsNotNull(source, nameof(source));
            AssertIsNotNull(rand, nameof(rand));
            return RandomSubsetImpl(source, rand, subsetSize: null);
        }

        public static IEnumerable<T> OrderRandomly<T>(this IEnumerable<T> source) =>
            OrderRandomly(source, _staticRandom);

    }

}
