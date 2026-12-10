/*
 *
 */

using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Blep {

public class SpriteAnimation : CanvasWidget {

    public Image image;

    // Location of the sprites in the resources folder
    public string resourceLocation;

    public int startFrame = 0;
    public int endFrame = -1;
    private int _lastFrame => endFrame >= 0 ? endFrame
        : (sprites == null ? -1 : sprites.Length - 1);

    public float startTime {
        get => startFrame / frameRate;
        set => startFrame = Mathf.RoundToInt(value * frameRate);
    }

    public float endTime {
        get => endFrame >= 0 ? endFrame / frameRate : -1;
        set => endFrame = value >= 0 ? Mathf.RoundToInt(value * frameRate) : -1;
    }

    public float time {
        get => frame / frameRate;
        set => frame = Mathf.RoundToInt(value * frameRate);
    }

    public float frameRate = 30;
    public float speed = 1;
    public bool loop;
    public bool playOnAwake;

    public bool isPlaying { get; private set; }
    public int frameCount => _lastFrame - startFrame + 1;
    public float frameDuration => 1.0f / (speed * frameRate);
    public float duration => frameCount * frameDuration;

    public Sprite[] sprites { get; set; }
    private float _deltaTime = 0;

    private int _frame = -1;
    public int frame {
        get => _frame;
        set {
            if (_frame != value) {
								if (sprites == null || sprites.Length == 0) {
										_frame = 0;
										image.sprite = null;
								}
								else {
										_frame = Mathf.Clamp(value, 0, sprites.Length - 1);
										image.sprite = sprites[_frame];
								}
            }
        }
    }

    protected virtual void LoadSprites() {
        if (! string.IsNullOrEmpty(resourceLocation)) {
            sprites = ResourcesUtility.LoadAll<Sprite>(resourceLocation);
        }
    }

    public new void Awake () {
				base.Awake();
        LoadSprites();
        frame = startFrame;
    }

    public void OnEnable() {
         if (playOnAwake) {
             frame = startFrame;
             Play();
        }
    }

    public void Play() => isPlaying = true;

    public void Play(int start, int end=-1) {
        frame = start;
        startFrame = start;
        endFrame = end;
        Play();
    }

    public void PlayByTime(float start, float end=-1) {
        startTime = start;
        endTime = end;
        frame = startFrame;
        Play();
    }

    public void Pause() => isPlaying = false;

    public void Stop() {
        Pause();
        Rewind();
    }

    public void Rewind() {
        frame = startFrame;
        _deltaTime = 0;
    }

    public void Update () {
        if (isPlaying && frameCount > 0) {
            _deltaTime += Time.deltaTime;

            int curFrame = frame;
            while (_deltaTime >= frameDuration) {
                _deltaTime -= frameDuration;
                curFrame++;
            }
            if (curFrame > _lastFrame) {
                if (loop) {
                    curFrame = ((curFrame - startFrame) % frameCount) + startFrame;
                }
                else {
                    curFrame = _lastFrame;
                    isPlaying = false;
                }
            }
            frame = curFrame;
        }
    }
}
}
