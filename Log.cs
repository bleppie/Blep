/*
 * Logging.
 */

using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using UnityEngine;
using Serilog;

namespace Blep {

    static public class Log {

        private static readonly string _logFormat =
            "{Timestamp:HH:mm:ss.fff} {ThreadId} [{Level:u3}] {Message:lj}{NewLine}{Exception}";

        static Log() {
            // Capture logs from unity
            Application.logMessageReceived += _OnLog;

            // Setup serilog to create rolling log files
            Serilog.Log.Logger = new Serilog.LoggerConfiguration()
                .Enrich.WithThreadId()
                .WriteTo.File("Logs/Log-.txt",
                              rollingInterval: Serilog.RollingInterval.Day,
                              shared: true,
                              outputTemplate: _logFormat)
                .CreateLogger();

            // Write something to help visibly split runs
            Serilog.Log.Information("------------------------------------------------------------");
        }

        // Capture logs from unity and pass to serilog
        private static void _OnLog(string logString, string stackTrace, LogType type) {
            switch (type) {
                case LogType.Log:
                    Serilog.Log.Information(logString);
                    break;
                case LogType.Warning:
                    Serilog.Log.Warning(logString);
                    break;
                case LogType.Exception:
                case LogType.Assert:
                case LogType.Error:
                    Serilog.Log.Error(logString);
                    if (! stackTrace.IsNullOrEmpty()) {
                        Serilog.Log.Error($"    {stackTrace}");
                    }
                    break;
            }
        }

        // Can't call Unity.Debug.isDebugBuild from non-main thread, so cache it
        private static bool _isDebugBuild = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void _Initialize() {
            _isDebugBuild = Application.isEditor || UnityEngine.Debug.isDebugBuild;
        }

        // ----------------------------------------------------------------------


        static string _BuildMsg(IEnumerable<object> list) {
            return string.Join(" ", list.Select(obj => obj?.ToString() ?? "NULL"));
        }

        static private string _TraceMsg(params object[] list) {
            var method = new StackTrace().GetFrame(2).GetMethod();
            return $"{method.DeclaringType.Name}.{method.Name}: {_BuildMsg(list)}";
        }

        static public void Trace(params object[] list) {
            if (_isDebugBuild) {
                UnityEngine.Debug.Log(_TraceMsg(list));
            }
        }
        static public void Trace(Object context, params object[] list) {
            if (_isDebugBuild) {
                UnityEngine.Debug.Log(_TraceMsg(list), context);
            }
        }

        static public void Debug(params object[] list) {
            if (_isDebugBuild) {
                UnityEngine.Debug.Log(_BuildMsg(list));
            }
        }

        static public void Debug(Object context, params object[] list) {
            if (_isDebugBuild) {
                UnityEngine.Debug.Log(_BuildMsg(list), context);
            }
        }

        static public void Info(string message) =>
            UnityEngine.Debug.Log(message);

        static public void Info(Object context, string message) =>
            UnityEngine.Debug.Log(message, context);

        static public void Warning(string message) =>
            UnityEngine.Debug.LogWarning(message);

        static public void Warning(Object context, string message) =>
            UnityEngine.Debug.LogWarning(message, context);

        static public void Error(string message) =>
            UnityEngine.Debug.LogError(message);

        static public void Error(Object context, string message) =>
            UnityEngine.Debug.LogError(message, context);

    }

}
