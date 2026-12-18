// From https://answers.unity.com/questions/305882/how-do-i-invoke-functions-on-the-main-thread.html

using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System;
using UnityEngine;

namespace Blep {

    public class Dispatcher : Singleton<Dispatcher> {

        private volatile bool _queued = false;
        private List<Action> _backlog = new List<Action>(8);
        private List<Action> _actions = new List<Action>(8);

        // Force an instance of this to exist.
        // If we don't do this and the first use of an instance is from another
        // thread (for example calling RunOnMainThread), the gameobject creation
        // will fail.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void _Create() => Init();

        public static void RunAsync(Action action) =>
            ThreadPool.QueueUserWorkItem(o => action());

        public static void RunOnMainThread(Action action) =>
            instance._RunOnMainThread(action);

        private void _RunOnMainThread(Action action) {
            lock(_backlog) {
                _backlog.Add(action);
                _queued = true;
            }
        }

        public static void RunInCoroutine(IEnumerator action) =>
            instance.StartCoroutine(action);

        public static void RunInCoroutine(IEnumerator action, Action<Exception> onDone) =>
            instance.StartCoroutine(action, onDone);


        public static void RunDelayed(float delay, Action action) =>
            instance.StartCoroutine(instance._CoRunDelayed(action, delay));

        public static void RunDelayed(float delay, Action action, Action<Exception> onDone) =>
            instance.StartCoroutine(instance._CoRunDelayed(action, delay), onDone);


        private IEnumerator _CoRunDelayed(Action action, float delay) {
            yield return new WaitForSeconds(delay);
            action();
        }


        private void Update() {
            if (_queued) {
                lock(_backlog) {
                    var tmp = _actions;
                    _actions = _backlog;
                    _backlog = tmp;
                    _queued = false;
                }

                foreach (var action in _actions) {
                    action();
                }
                _actions.Clear();
            }
        }

    }
}
