using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UIElements;

namespace Blep {

/// <summary>Severity filter for <see cref="LogView"/>. Exceptions and asserts count as Error.</summary>
public enum LogLevel
{
    Log = 0,
    Warning = 1,
    Error = 2,
}

internal readonly struct LogEntry
{
    public readonly long Id;
    public readonly string Message;
    public readonly string StackTrace;
    public readonly LogLevel Level;

    public LogEntry(long id, string message, string stackTrace, LogLevel level)
    {
        Id = id;
        Message = message;
        StackTrace = stackTrace;
        Level = level;
    }
}

/// <summary>
/// Process-wide ring buffer of recent log messages. Capture starts at SubsystemRegistration,
/// the earliest point Unity lets managed code run, so a LogView created later (e.g. when your UI
/// is built) can still show messages logged during startup.
/// </summary>
internal static class LogViewBuffer
{
    static readonly object s_Lock = new object();
    static readonly Queue<LogEntry> s_Entries = new Queue<LogEntry>();
    static long s_LatestId;
    static int s_Capacity = 1000;

    /// <summary>Raised after each message is buffered, on whichever thread logged it.</summary>
    public static event Action EntryAdded;

    public static int Capacity
    {
        get { lock (s_Lock) return s_Capacity; }
        set { lock (s_Lock) s_Capacity = Mathf.Max(1, value); }
    }

    public static long LatestId
    {
        get { lock (s_Lock) return s_LatestId; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void StartCapture()
    {
        // Unsubscribe first so this is safe with Enter Play Mode "Reload Domain" disabled.
        Application.logMessageReceivedThreaded -= OnLogMessage;
        Application.logMessageReceivedThreaded += OnLogMessage;

        lock (s_Lock)
        {
            s_Entries.Clear();
            s_LatestId = 0;
        }
    }

    // May be called from any thread.
    static void OnLogMessage(string condition, string stackTrace, LogType type)
    {
        var level = type switch
        {
            LogType.Warning => LogLevel.Warning,
            LogType.Error => LogLevel.Error,
            LogType.Assert => LogLevel.Error,
            LogType.Exception => LogLevel.Error,
            _ => LogLevel.Log,
        };

        lock (s_Lock)
        {
            s_Entries.Enqueue(new LogEntry(++s_LatestId, condition, stackTrace, level));
            while (s_Entries.Count > s_Capacity)
                s_Entries.Dequeue();
        }

        // Outside the lock, so handlers can safely call back into the buffer.
        EntryAdded?.Invoke();
    }

    /// <summary>
    /// Appends entries newer than <paramref name="afterId"/> and at or above <paramref name="minLevel"/>
    /// to <paramref name="into"/>. Returns the newest id seen, whether or not it passed the filter.
    /// </summary>
    public static long CopyNewEntries(long afterId, LogLevel minLevel, List<LogEntry> into)
    {
        lock (s_Lock)
        {
            if (s_LatestId <= afterId)
                return afterId;

            foreach (var entry in s_Entries)
            {
                if (entry.Id > afterId && entry.Level >= minLevel)
                    into.Add(entry);
            }

            return s_LatestId;
        }
    }
}

/// <summary>
/// Displays Unity console messages in a scroll view.
/// Layout is applied inline so the element works without a stylesheet; all cosmetics
/// (colors, padding, borders, fonts) are left to USS via the class names below.
/// See LogView.uss for an optional default look.
/// </summary>
[UxmlElement]
public partial class LogView : VisualElement
{
    public const string ussClassName = "log-view";
    public const string headerUssClassName = ussClassName + "__header";
    public const string titleUssClassName = ussClassName + "__title";
    public const string closeButtonUssClassName = ussClassName + "__close-button";
    public const string scrollUssClassName = ussClassName + "__scroll";
    public const string messageUssClassName = ussClassName + "__message";
    public const string messageLogUssClassName = messageUssClassName + "--log";
    public const string messageWarningUssClassName = messageUssClassName + "--warning";
    public const string messageErrorUssClassName = messageUssClassName + "--error";

    /// <summary>
    /// How many recent messages are remembered process-wide for views that appear later.
    /// Keep this at or above any view's maxMessages.
    /// </summary>
    public static int historyCapacity
    {
        get => LogViewBuffer.Capacity;
        set => LogViewBuffer.Capacity = value;
    }

    readonly ScrollView _scroll;
    readonly List<LogEntry> _batch = new List<LogEntry>();
    IVisualElementScheduledItem _fallbackPump;   // only used if we can't marshal to the main thread
    SynchronizationContext _mainContext;
    int _drainQueued;                            // 1 while a Drain is already posted to the main thread

    long _lastSeenId;        // newest buffer entry this view has processed
    long _clearedBeforeId;   // entries up to this id were removed with Clear() and stay hidden

    int _maxMessages = 200;
    LogLevel _minLogLevel = LogLevel.Log;

    /// <summary>Maximum number of messages kept. Oldest messages are dropped first.</summary>
    [UxmlAttribute]
    public int maxMessages
    {
        get => _maxMessages;
        set
        {
            _maxMessages = Mathf.Max(1, value);
            Trim();
        }
    }

    /// <summary>
    /// Messages below this level are not shown. Changing it re-filters the buffered history.
    /// </summary>
    [UxmlAttribute]
    public LogLevel minLogLevel
    {
        get => _minLogLevel;
        set
        {
            if (_minLogLevel == value)
                return;

            _minLogLevel = value;
            Rebuild();
        }
    }

    public LogView()
    {
        AddToClassList(ussClassName);
        style.flexDirection = FlexDirection.Column;
        style.minHeight = 80;

        // Header: "Log" on the left, close button on the right.
        var header = new VisualElement();
        header.AddToClassList(headerUssClassName);
        header.style.flexDirection = FlexDirection.Row;
        header.style.justifyContent = Justify.SpaceBetween;
        header.style.alignItems = Align.Center;
        header.style.flexShrink = 0;

        var title = new Label("Log");
        title.AddToClassList(titleUssClassName);

        var closeButton = new Button(() => style.display = DisplayStyle.None) { text = "X" };
        closeButton.AddToClassList(closeButtonUssClassName);

        header.Add(title);
        header.Add(closeButton);
        Add(header);

        _scroll = new ScrollView(ScrollViewMode.Vertical);
        _scroll.AddToClassList(scrollUssClassName);
        _scroll.style.flexGrow = 1;
        Add(_scroll);

        RegisterCallback<AttachToPanelEvent>(OnAttach);
        RegisterCallback<DetachFromPanelEvent>(OnDetach);
    }

    /// <summary>Removes all displayed messages. They won't reappear if the log level changes.</summary>
    public new void Clear()
    {
        _clearedBeforeId = LogViewBuffer.LatestId;
        _lastSeenId = _clearedBeforeId;
        _scroll.contentContainer.Clear();
    }

    void OnAttach(AttachToPanelEvent evt)
    {
        // Attach events arrive on the main thread, so this is Unity's context.
        _mainContext = SynchronizationContext.Current;

        LogViewBuffer.EntryAdded += OnEntryAdded;

        // Pull in everything buffered since startup (or since we were last attached).
        Drain();

        if (_mainContext == null)
        {
            // No way to marshal to the main thread, so fall back to polling.
            if (_fallbackPump == null)
                _fallbackPump = schedule.Execute(Drain).Every(100);
            else
                _fallbackPump.Resume();
        }
    }

    void OnDetach(DetachFromPanelEvent evt)
    {
        LogViewBuffer.EntryAdded -= OnEntryAdded;
        _fallbackPump?.Pause();
    }

    // Runs on whichever thread logged the message, so it must not touch the UI directly.
    void OnEntryAdded()
    {
        var context = _mainContext;

        // Coalesce: at most one Drain is queued at a time, however many messages arrive.
        if (context == null || Interlocked.Exchange(ref _drainQueued, 1) == 1)
            return;

        // Always Post, even from the main thread. That defers the work to the next update, which
        // batches bursts and avoids re-entering Drain if UI code itself logs.
        context.Post(_ =>
        {
            // Reset first so messages logged during Drain queue another pass.
            Volatile.Write(ref _drainQueued, 0);

            if (panel != null)
                Drain();
        }, null);
    }

    // Re-read the buffered history through the current filter.
    void Rebuild()
    {
        _scroll?.contentContainer.Clear();
        _lastSeenId = _clearedBeforeId;
    }

    void Drain()
    {
        _batch.Clear();
        _lastSeenId = LogViewBuffer.CopyNewEntries(_lastSeenId, _minLogLevel, _batch);

        if (_batch.Count == 0)
            return;

        // Only follow new output if the user is already scrolled to the bottom.
        var scroller = _scroll.verticalScroller;
        bool wasAtBottom = scroller.value >= scroller.highValue - 2f;

        // If more arrived than we can keep, don't create labels that would be trimmed immediately.
        int start = Mathf.Max(0, _batch.Count - _maxMessages);
        for (int i = start; i < _batch.Count; i++)
            _scroll.Add(CreateLabel(_batch[i]));

        Trim();

        if (wasAtBottom && _scroll.contentContainer.childCount > 0)
        {
            var last = _scroll.contentContainer[_scroll.contentContainer.childCount - 1];
            // Wait a frame so layout knows the new content size.
            schedule.Execute(() =>
            {
                if (last.parent != null)
                    _scroll.ScrollTo(last);
            });
        }
    }

    static Label CreateLabel(LogEntry entry)
    {
        var label = new Label(entry.Message);
        label.AddToClassList(messageUssClassName);
        label.AddToClassList(entry.Level switch
        {
            LogLevel.Warning => messageWarningUssClassName,
            LogLevel.Error => messageErrorUssClassName,
            _ => messageLogUssClassName,
        });

        // Long messages should wrap rather than force horizontal scrolling.
        label.style.whiteSpace = WhiteSpace.Normal;
        label.selection.isSelectable = true;

        // Hover to see the stack trace.
        if (!string.IsNullOrEmpty(entry.StackTrace))
            label.tooltip = entry.StackTrace;

        return label;
    }

    void Trim()
    {
        var content = _scroll?.contentContainer;
        if (content == null)
            return;

        while (content.childCount > _maxMessages)
            content.RemoveAt(0);
    }
}

} // namespace
