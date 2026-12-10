using System;
using UnityEngine;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Configuration;

namespace Blep {

    internal class SerilogUnitySink : ILogEventSink {

        readonly IFormatProvider _formatProvider;

        public SerilogUnitySink(IFormatProvider formatProvider) {
            _formatProvider = formatProvider;
        }

        public void Emit(LogEvent logEvent) {
            var msg = logEvent.RenderMessage(_formatProvider);

            if (logEvent.Level == LogEventLevel.Fatal ||
                logEvent.Level == LogEventLevel.Error) {
                Debug.LogError(msg);
            }
            else if (logEvent.Level == LogEventLevel.Warning) {
                Debug.LogWarning(msg);
            }
            else {
                Debug.Log(msg);
            }
        }
    }

    public static class SerilogUnitySinkX {
        public static LoggerConfiguration Unity
            (this LoggerSinkConfiguration loggerConfiguration,
             IFormatProvider formatProvider = null) {
            return loggerConfiguration.Sink(new SerilogUnitySink(formatProvider));
        }
    }
}
