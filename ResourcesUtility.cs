/*
 * Resources Extensions
 */

using System.IO;
using UnityEngine;

namespace Blep {

    public static class ResourcesUtility {

				// Like Resource.Load but throws an Exception if not found
				public static T Load<T>(string path) where T: Object {
						T ret = Resources.Load<T>(path);
						if (ret == null) {
								throw new FileNotFoundException(path);
						}
						return ret;
				}

				// Like Resource.LoadAll but throws an Exception if not found
				public static T[] LoadAll<T>(string path) where T: Object {
						T[] ret = Resources.LoadAll<T>(path);
						if (ret == null || ret.Length == 0) {
								throw new FileNotFoundException(path);
						}
						return ret;
				}
		}
}
