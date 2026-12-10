/*
 * Widget withs canvas group
 */

using System;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using NaughtyAttributes;

namespace Blep {

    [RequireComponent(typeof(CanvasGroup))]

    public class CanvasWidget : Widget {

        public CanvasGroup canvasGroup => GetComponent<CanvasGroup>();

        public enum TransitionType {
            Fade,
            Scale,
            Slide
        }
        [Foldout("Show/Hide")]
        public TransitionType showTransition = TransitionType.Fade;
        [Foldout("Show/Hide")]
        public TransitionType hideTransition = TransitionType.Fade;
        [Foldout("Show/Hide")]
        [ShowIf("_IsSlideTransition")]
        public Vector2 hiddenPosition;
        [Foldout("Show/Hide")]
        [ShowIf("_IsSlideTransition")]
        public bool isHiddenPositionNormalized;

        private bool _IsSlideTransition() =>
            showTransition == TransitionType.Slide || hideTransition == TransitionType.Slide;

        protected bool initialInteractable;
        protected Vector2 initialPosition;
        private Vector2 _absoluteHiddenPosition =>
            isHiddenPositionNormalized
            ? initialPosition + Vector2.Scale(hiddenPosition, rectTransform.sizeDelta)
            : hiddenPosition;

        public void Awake() {
            initialInteractable = canvasGroup.interactable;
            initialPosition = rectTransform.anchoredPosition;
        }

        private Tween _DOFade(bool showOrHide, float duration) =>
            canvasGroup.DOFade(showOrHide ? 1 : 0,
                               duration);

        private Tween _DOScale(bool showOrHide, float duration) =>
            transform.DOScale(showOrHide ? Vector3.one : Vector3.zero,
                              duration);

        private Tween _DOSlide(bool showOrHide, float duration) =>
            rectTransform.DOAnchorPos(showOrHide ? initialPosition : _absoluteHiddenPosition,
                                      duration);

        private void _PrepFade() {
            canvasGroup.alpha = 0;
            transform.localScale = Vector3.one;
            rectTransform.anchoredPosition = initialPosition;
        }

        private void _PrepScale() {
            canvasGroup.alpha = 1;
            transform.localScale = Vector3.zero;
            rectTransform.anchoredPosition = initialPosition;
        }

        private void _PrepSlide() {
            canvasGroup.alpha = 1;
            transform.localScale = Vector3.one;
            rectTransform.anchoredPosition = _absoluteHiddenPosition;
        }

        protected override Tween DOShowSub(bool showOrHide) {
            var settings = showOrHide ? showSettings : hideSettings;
            var duration = settings.duration;

            var transition = showOrHide ? showTransition : hideTransition;
            var tween = transition switch {
                TransitionType.Fade  => _DOFade(showOrHide, duration),
                TransitionType.Scale => _DOScale(showOrHide, duration),
                TransitionType.Slide => _DOSlide(showOrHide, duration),
                _ => null
            };
            tween.SetEase(settings.ease, overshoot: settings.overshoot);

            // If the show and hide transitions are different, the widget can be
            // left in a weird state if one of the transitions doesn't complete,
            // so make sure to fade/scale/slide in as well.
            if (showOrHide && showTransition != hideTransition) {
                var seq = DOTween.Sequence();
                seq.Join(tween);
                if (hideTransition == TransitionType.Fade ) seq.Join(_DOFade(true, duration));
                if (hideTransition == TransitionType.Scale) seq.Join(_DOScale(true, duration));
                if (hideTransition == TransitionType.Slide) seq.Join(_DOSlide(true, duration));
                tween = seq;
            }

            if (showOrHide) {
                tween.OnComplete(() => canvasGroup.interactable = initialInteractable);
            }
            else {
                tween.OnPlay(() => canvasGroup.interactable = false);
                tween.OnComplete(() => {
                    switch (showTransition) {
                        case TransitionType.Fade : _PrepFade(); break;
                        case TransitionType.Scale: _PrepScale(); break;
                        case TransitionType.Slide: _PrepSlide(); break;
                    }
                });
            }

            return tween;
        }

    }

}
