/*
 * Extensions to DOTween
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.Animations;
using DG.Tweening;
using TMPro;

namespace Blep {

    [System.Serializable]
    public class TweenSettings {
        public float duration = 0.2f;
        public Ease ease = Ease.OutQuad;
				public float overshoot = 1.7f; // Amplitude for elastic types
				public float period = 0;
    }

    // This doesn't work because DOTween.Kill takes an object and the implicit
    // int-conversion doesn't happen?
    // public struct DOTweenId {
    //     private static int __id = 0;
    //     private int _id;

    //     public DOTweenId(int _=0) {
    //         _id = __id++;
    //     }
    //     // Implicitly converts ShaderId to int. Let's you write:
    //     //    material.SetColor(shadowColorId, Color.white);
    //     static public implicit operator int(DOTweenId dtid) => dtid._id;
    // }

    public static class TweenX {

        private static int _id = 0;
        public static int id => _id++;

        public static bool IsBack(this Ease ease) =>
            ease == Ease.InBack || ease == Ease.OutBack || ease == Ease.InOutBack;
        public static bool IsElastic(this Ease ease) =>
            ease == Ease.InElastic || ease == Ease.OutElastic || ease == Ease.InOutElastic;
        public static bool IsFlash(this Ease ease) =>
            ease == Ease.Flash || ease == Ease.InFlash || ease == Ease.OutFlash || ease == Ease.InOutFlash;

        // OnComplete *replaces* the current cb
        public static Tween AddOnComplete(this Tween tween, TweenCallback callback) {
            tween.onComplete += callback;
            return tween;
        }

        public static Tween KillAndSetId(this Tween tween, object id) {
            // Killing while previewing doesn't work
            if (Application.isPlaying) DOTween.Kill(id);
            return tween.SetId(id);
        }

        public static Tween KillAndSetId(this Tween tween, string id) {
            // Killing while previewing doesn't work
            if (Application.isPlaying) DOTween.Kill(id);
            return tween.SetId(id);
        }

        public static Tween KillAndSetId(this Tween tween, int id) {
            // Killing while previewing doesn't work
            if (Application.isPlaying) DOTween.Kill(id);
            return tween.SetId(id);
        }

        // Convenience for setting ease from settings
        public static Tween SetEase(this Tween tween, TweenSettings settings) {
            if (settings.ease.IsBack()) {
                return tween.SetEase(settings.ease, overshoot: settings.overshoot);
            }
            return tween.SetEase(settings.ease, amplitude: settings.overshoot, period: settings.period);
        }

        // If this is a sequnce, return it, otherwise create a single-element sequence.
        // NOTE: this will probably mess up OnComplete and similar callbacks
        // So know what you're doing!
        public static Sequence AsSequence(this Tween tween) =>
            tween as Sequence ?? DOTween.Sequence().Append(tween);
    }

    public static class SequenceX {

        public static Sequence KillAndSetId(this Sequence seq, object id) {
            // Killing while previewing doesn't work
            if (Application.isPlaying) DOTween.Kill(id);
            return seq.SetId(id);
        }

        public static Sequence KillAndSetId(this Sequence seq, string id) {
            // Killing while previewing doesn't work
            if (Application.isPlaying) DOTween.Kill(id);
            return seq.SetId(id);
        }

        public static Sequence KillAndSetId(this Sequence seq, int id) {
            // Killing while previewing doesn't work
            if (Application.isPlaying) DOTween.Kill(id);
            return seq.SetId(id);
        }

        public static Sequence InsertRelative(this Sequence seq, float atPosition, Tween tween) =>
            seq.Insert(seq.Duration() + atPosition, tween);
    }

    public static class TweenShortcutsX {

        // LineRenderer

        public static Tweener DOColor(this LineRenderer lr, Color color, float duration) =>
            DOTween.To(() => lr.startColor,
                       x => lr.startColor = lr.endColor = x,
                       color, duration);

        public static Tweener DOFade(this LineRenderer lr, float alpha, float duration) =>
            DOTween.To(() => lr.startColor.a,
                       x => lr.startColor = lr.endColor = lr.startColor.With(a: x),
                       alpha, duration);

        // VideoPlayer

        public static Tween DOFade(this VideoPlayer player, float alpha, float duration) =>
            DOTween.To(() => player.targetCameraAlpha,
                       a => player.targetCameraAlpha = a,
                       alpha, duration);

        // RectTransform

        public static Tween DOOffsetMin(this RectTransform xf, Vector2 offset, float duration) =>
            DOTween.To(() => xf.offsetMin, x => xf.offsetMin = x, offset, duration);

        public static Tween DOOffsetMax(this RectTransform xf, Vector2 offset, float duration) =>
            DOTween.To(() => xf.offsetMax, x => xf.offsetMax = x, offset, duration);

        // TextMeshProUGUI

        public static Tween DOFadeText(this TextMeshProUGUI text, string to, float duration) =>
            DOTween.Sequence()
                // Fade out
                .Append(text.DOFade(0, duration * 0.5f))
                // Change text
                .AppendCallback(() => text.text = to)
                // Fade in
                .Append(text.DOFade(1, duration * 0.5f))
                ;

        // Material

        public static Tween DOInterpolate(this Material m, Material fromMaterial, Material toMaterial,
                                          float duration) {
            float t = 0.0f;
            return DOTween.To(() => t,
                              (newT) => {
                                  t = newT;
                                  m.Lerp(fromMaterial, toMaterial, t);
                              },
                              1.0f,
                              duration);
        }

        // CanvasGroup

        public static Tween DOShow(this CanvasGroup cg, bool show, float duration=0.3f) =>
            cg.DOFadeAndEnable(show ? 1 : 0, duration);

        public static Tween DOShow(this CanvasGroup cg, float duration=0.3f) =>
            cg.DOShow(true, duration);

        public static Tween DOHide(this CanvasGroup cg, float duration=0.3f) =>
            cg.DOShow(false, duration);

        // Fade a canvas group and enable or disable it based on its alpha
        public static Tween DOFadeAndEnable(this CanvasGroup cg, float alpha, float duration) {
            var seq = DOTween.Sequence();
            if (alpha > 0) {
                seq
                    .AppendCallback(() => cg.gameObject.SetActive(true))
                    .Join(cg.DOFade(alpha, duration))
                    .AppendCallback(() => cg.interactable = true)
                    ;
            }
            else {
                seq
                    .AppendCallback(() => cg.interactable = false)
                    .Join(cg.DOFade(alpha, duration))
                    .AppendCallback(() => cg.gameObject.SetActive(false))
                    ;
            }
            return seq;
        }

        // Constraint

        public static Tween DOWeight(this IConstraint constraint, float to, float duration) =>
            DOTween.To(() => constraint.weight,
                       (w) => constraint.weight = w,
                       to, duration);

				// Misc Widgets

				// public static Tween DOShow(this Image image, bool onOrOff, float duration=0.3f) =>
				// 		image.DOFade(onOrOff ? 1.0f : 0.0f, duration);
				// public static Tween DOShow(this Image image, float duration=0.3f) =>
				// 		image.DOFade(true, duration);
				// public static Tween DOHide(this Image image, float duration=0.3f) =>
				// 		image.DOShow(false, duration);
    }

}
