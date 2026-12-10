/*
 * Log widget. Attach to a text object.
 * Can be set up to disappear after a delay.
 */

using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Blep {

    public class LogWidget : Widget {

        public int maxLines = 500;
        public bool colorLines = true;
        public LogType logLevel = LogType.Log;
        public TextMeshProUGUI text;

        private Queue<string> _lines = new ();
        private bool _isDirty;

        public void Awake () {
            if (text == null) {
                text = GetComponentInChildren<TextMeshProUGUI>();
            }
            Application.logMessageReceived += _OnLog;
        }

        void Update() {
            if (_isDirty) {
                text.text = string.Join("\n", _lines);
                _isDirty = false;
            }
        }

        void OnEnable() {
            text.enabled = true;
        }

        void OnDisable() {
            text.enabled = false;
        }

        public void Clear() {
            _lines.Clear();
            _isDirty = true;
        }

        private void _OnLog(string msg, string stackTrace, LogType type) {
            // Abort if called after the instance has been destroyed
            if (this == null) return;

            // If below log level, bail
            if ((int) type < (int) logLevel) return;

            // Foreach line in message ...
            foreach (var line in msg.Split('\n')) {

                // Make space in the queue
                while (_lines.Count >= maxLines) {
                    _lines.Dequeue();
                }

                // Color if WARNING, ERROR, etc
                var color = "white";
                if (colorLines) {
                    color = type switch {
                        LogType.Warning   => "orange",
                        LogType.Assert or LogType.Error or LogType.Exception => "red",
                        _ => "white"
                    };
                }
                _lines.Enqueue($"<color={color}>{line}</color>");
            }

            // Don't update the Text component here in case we're in a "graphic rebuild loop"
            // Also, lazy evaluation is better in case multiple Logs are generated per Update
            _isDirty = true;
        }
    }
}
