/*
 * Dictionary Extensions
 */

using System.Collections.Generic;

namespace Blep {

    public static class DictionaryX {

        public static TValue GetValueOrDefault<TKey,TValue>
            (this IDictionary<TKey, TValue> dictionary, TKey key) =>
            dictionary.GetValueOrDefault(key, default(TValue));

        public static TValue GetValueOrDefault<TKey,TValue>
            (this IDictionary<TKey, TValue> dictionary, TKey key, TValue def) {
            dictionary.TryGetValue(key, out def);
            return def;
        }

    }

}
