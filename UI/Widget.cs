/*
 * Base class for ui elements.
 */

using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using NaughtyAttributes;

namespace Blep {

    public class Widget : MonoBehaviour {

        protected readonly int ShowHideTweenId = TweenX.id;

        [Foldout("Show/Hide")]
        public bool hideOnStart;
        protected bool hasStarted;

        [Foldout("Show/Hide")]
        public TweenSettings showSettings;
        [Foldout("Show/Hide")]
        public TweenSettings hideSettings;

        // Shortcuts
        public RectTransform rectTransform => (RectTransform) transform;
        public Rect bounds => ((RectTransform) transform).rect;

        protected bool _isShowing = true;
        public virtual bool isShowing {
            get => _isShowing;
            set {
                if (_isShowing != value)
                    Show(value, immediate: true);
            }
        }

        public void Start() {
            hasStarted = true;
            Restart();
        }

        public virtual void Restart(bool deep=false) {
            if (hasStarted) {
                if (hideOnStart) isShowing = false;
                RestartSub();
            }
            if (deep) {
                foreach (var widget in GetComponentsInChildren<Widget>()) {
                    widget.Restart();
                }
            }
        }

        protected virtual void RestartSub() { }

        public void Show(bool showOrHide, bool immediate) {
            var tween = DOShow(showOrHide);
            if (immediate) {
                tween.Complete(true);
            }
        }

        [Button]
        public void Show(bool immediate=false) =>
            Show(true, immediate);

        [Button]
        public void Hide(bool immediate=false) =>
            Show(false, immediate);

        public virtual Tween DOShow(bool showOrHide) {
            DOTween.Kill(ShowHideTweenId);
            var tween = DOShowSub(showOrHide).SetId(ShowHideTweenId);
            tween.onPlay += () => _isShowing = showOrHide;
            if (showOrHide) {
                tween.onPlay += () => gameObject.SetActive(true);
            }
            else {
                tween.onComplete += () => gameObject.SetActive(false);
            }

            return tween;
        }
        public Tween DOShow() => DOShow(true);
        public Tween DOHide() => DOShow(false);

        // Subclasses should override this
        protected virtual Tween DOShowSub(bool showOrHide) =>
            DOTween.Sequence(); // Empty tween

    }
}
