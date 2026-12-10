using UnityEngine;
using UnityEngine.UIElements;

namespace Blep {

/// <summary>
/// A Label that shows the average frames-per-second over a sliding window of frame times.
/// Usage (UXML):  <FpsLabel window-size="120" refresh-interval="0.25" />
/// Usage (C#):    root.Add(new FpsLabel { WindowSize = 120 });
/// </summary>
[UxmlElement]
public partial class FpsLabel : Label {
    const int DefaultWindowSize = 60;

    private float[] _samples = new float[DefaultWindowSize]; // ring buffer of frame times (seconds)
    private int _count;                                      // number of valid samples
    private int _head;                                       // index where the next sample is written
    private double _sum;                                     // running sum of valid samples
    private float _timeSinceRefresh;
    private float _refreshInterval = 0.25f;
    private IVisualElementScheduledItem _tick;

    /// <summary>Number of frames averaged. Changing it keeps the most recent samples.</summary>
    [UxmlAttribute]
    public int WindowSize {
        get => _samples.Length;
        set => _Resize(Mathf.Max(1, value));
    }

    /// <summary>How often (in seconds) the displayed text is updated.</summary>
    [UxmlAttribute]
    public float RefreshInterval {
        get => _refreshInterval;
        set => _refreshInterval = Mathf.Max(0f, value);
    }

    /// <summary>Average frames per second over the current window.</summary>
    public float AverageFps => _sum > 0.0 ? (float)(_count / _sum) : 0f;

    /// <summary>Average frame time in milliseconds over the current window.</summary>
    public float AverageFrameTimeMs => _count > 0 ? (float)(_sum / _count * 1000.0) : 0f;

    public FpsLabel() {
        pickingMode = PickingMode.Ignore;
        text = "-- fps";
        RegisterCallback<AttachToPanelEvent>(_OnAttach);
        RegisterCallback<DetachFromPanelEvent>(_OnDetach);
    }

    /// <summary>Clears all recorded frame times.</summary>
    public void Reset() {
        _count = 0;
        _head = 0;
        _sum = 0.0;
        _timeSinceRefresh = 0f;
    }

    private void _OnAttach(AttachToPanelEvent evt) {
        Reset();
        // Runs once per UI update (effectively once per frame).
        _tick = schedule.Execute(_Tick).Every(1);
    }

    private void _OnDetach(DetachFromPanelEvent evt) {
        _tick?.Pause();
        _tick = null;
    }

    private void _Tick() {
        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f) return;

        _AddSample(dt);

        _timeSinceRefresh += dt;
        if (_timeSinceRefresh >= _refreshInterval) {
            _timeSinceRefresh = 0f;
            text = $"{AverageFps:F1} fps";
        }
    }

    private void _AddSample(float dt) {
        if (_count == _samples.Length)
            _sum -= _samples[_head]; // overwrite oldest sample
        else
            _count++;

        _samples[_head] = dt;
        _sum += dt;
        _head = (_head + 1) % _samples.Length;

        // Recompute occasionally so floating-point drift can't accumulate.
        if (_head == 0)
            _RecomputeSum();
    }

    private void _Resize(int newSize) {
        if (newSize == _samples.Length) return;

        var resized = new float[newSize];
        int keep = Mathf.Min(_count, newSize);

        // Copy the most recent `keep` samples in chronological order.
        for (int i = 0; i < keep; i++) {
            int src = (_head - keep + i + _samples.Length * 2) % _samples.Length;
            resized[i] = _samples[src];
        }

        _samples = resized;
        _count = keep;
        _head = keep % newSize;
        _RecomputeSum();
    }

    private void _RecomputeSum() {
        double sum = 0.0;
        for (int i = 0; i < _count; i++)
            sum += _samples[i];
        _sum = sum;
    }
}

}
