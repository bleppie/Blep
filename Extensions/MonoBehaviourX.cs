/*
 * MonoBehaviour Extensions
 */

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Blep {

    /// Utility functions to handle exceptions thrown from coroutine and iterator functions
    public static class MonoBehaviourX {

        public static WaitForSeconds Wait(this MonoBehaviour monoBehaviour, float t) =>
            new WaitForSeconds(t);

        // Start a coroutine that might throw an exception. Call the callback
        // with the exception if it does or null if it finishes without
        // throwing an exception.
        /// http://JacksonDunstan.com/articles/3718
        public static Coroutine StartCoroutine(this MonoBehaviour monoBehaviour,
                                               IEnumerator enumerator,
                                               Action<Exception> onDone) {
            return monoBehaviour.StartCoroutine(_RunThrowingIterator(enumerator, onDone));
        }

        // Run an iterator function that might throw an exception. Call the
        // callback with the exception if it does or null if it finishes without
        // throwing an exception.
        static IEnumerator _RunThrowingIterator(IEnumerator enumerator,
                                                Action<Exception> onDone) {
            // The enumerator might yield return enumerators, in which case
            // we need to enumerate those here rather than yield-returning
            // them. Otherwise, any exceptions thrown by those "inner enumerators"
            // would actually escape to an outer level of iteration, outside this
            // code here, and not be passed to the done callback.
            // So, this stack holds any inner enumerators.
            var stack = new Stack<IEnumerator>();
            stack.Push(enumerator);

            while (stack.Count > 0) {
                // Inner enumerators will be at the top of the stack, otherwise the original one
                var currentEnumerator = stack.Peek();

                // What "yield returned" in the work enumerator
                object currentYieldedObject;

                // Run the work enumerator until it gets to a yield return statement
                try {
                    if (currentEnumerator.MoveNext() == false) {
                        // In this case, the enumerator has finished
                        stack.Pop();
                        continue;
                    }
                    currentYieldedObject = currentEnumerator.Current;
                }
                catch (Exception ex) {
                    // This part is the whole point of this method!
                    onDone(ex);
                    yield break;
                }

                // In unity you can yield return whatever the hell you want, so
                // this will pick up whether it's something to enumerate here,
                // or pass through by yield returning it
                var currentYieldedEnumerator = currentYieldedObject as IEnumerator;
                if (currentYieldedEnumerator != null) {
                    stack.Push(currentYieldedEnumerator);
                }
                else {
                    yield return currentYieldedObject;
                }
            }
            onDone(null);
        }
    }
}
