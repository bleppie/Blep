/*
 * RectTransform Extensions
 */

using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace Blep {

    public static class RectTransformX {

        // Makes linq ops clearer
        public static IEnumerable<RectTransform> Children(this RectTransform xform) {
            return xform.Cast<RectTransform>();
        }

        public static Canvas GetCanvas(this RectTransform xform) =>
            xform.GetComponentInParent<Canvas>(true);

        private static Camera GetCanvasCamera(this RectTransform xform) {
            var canvas = xform.GetCanvas();
            return canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null : canvas.worldCamera;
        }


        // Transform a screen space point to a position in the local space of a
        // RectTransform that is on the plane of its rectangle.
        public static Vector2 ScreenPointToLocalPoint
            (this RectTransform xform, Vector2 screenPoint, Camera cam) {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle
                (xform, screenPoint, cam, out localPoint);
            return localPoint;
        }

        public static Vector2 ScreenPointToLocalPoint
            (this RectTransform xform, Vector2 screenPoint) =>
            ScreenPointToLocalPoint(xform, screenPoint, xform.GetCanvasCamera());


        // Transform a screen space point to a position in world space that is
        // on the plane of the given RectTransform.
        public static Vector3 ScreenPointToWorldPoint
            (this RectTransform xform, Vector2 screenPoint, Camera cam) {
            Vector3 localPoint;
            RectTransformUtility.ScreenPointToWorldPointInRectangle
                (xform, screenPoint, cam, out localPoint);
            return localPoint;
        }

        public static Vector2 ScreenPointToWorldPoint
            (this RectTransform xform, Vector2 screenPoint) =>
            ScreenPointToWorldPoint(xform, screenPoint, xform.GetCanvasCamera());


        public static bool ContainsScreenPoint(this RectTransform xform,
                                               Vector2 screenPoint, Camera cam) =>
            RectTransformUtility.RectangleContainsScreenPoint(xform, screenPoint, cam);

        public static bool ContainsScreenPoint(this RectTransform xform,
                                               Vector2 screenPoint) =>
            RectTransformUtility.RectangleContainsScreenPoint(xform, screenPoint);

        // public static bool ContainsScreenPoint
        //     (this RectTransform xform, Vector2 screenPoint, Camera cam) =>
        //     xform.rect.Contains(xform.ScreenPointToLocalPoint(screenPoint, cam));

        // public static bool ContainsScreenPoint
        //     (this RectTransform xform, Vector2 screenPoint) =>
        //     xform.rect.Contains(xform.ScreenPointToLocalPoint(screenPoint, xform.GetCanvasCamera()));

        public static void UpdateAnchoredPosition(this RectTransform xform,
                                                  float? x=null, float? y=null) =>
            xform.anchoredPosition = xform.anchoredPosition.With(x, y);
    }

}
