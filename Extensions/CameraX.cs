/*
 * Camera Extensions
 */

using UnityEngine;

namespace Blep {

    public static class CameraX {

        // Force camera to render to letterboxed part of viewport
        // NOTE: Make sure to limit the required aspect ratio in Project Settings
        public static void Letterbox(this Camera cam, float aspect) {
            Rect rect = cam.rect;
            float screenAspect = (float) Screen.width / (float) Screen.height;
            if (screenAspect > aspect) {
                float camWH = aspect / screenAspect;
                rect.width = camWH;
                rect.height = 1.0f;
                rect.x = 0.5f - camWH * 0.5f;
                rect.y = 0;
            }
            else {
                float camWH = screenAspect / aspect;
                rect.width = 1.0f;
                rect.height = camWH;
                rect.x = 0.0f;
                rect.y = 0.5f - camWH * 0.5f;
            }
            cam.rect = rect;
        }

        public static void ViewOrthographic(this Camera cam, Vector2 center, float height) {
            var pos = cam.transform.position;
            pos.x = center.x;
            pos.y = center.y;
            cam.transform.position = pos;
            cam.orthographicSize = height / 2;
        }

        public static void ViewOrthographic(this Camera cam, RectTransform rectTransform) {
            var corners = new Vector3[4];
            rectTransform.GetWorldCorners(corners);
            var center = (corners[0] + corners[1] + corners[2] + corners[3]) / 4;
            var size = rectTransform.sizeDelta;
            var height = Mathf.Max(size.y, size.x * Screen.height / Screen.width);

            cam.ViewOrthographic(center, height);
        }

        public static Vector3 ScreenToWorldPoint(this Camera cam, Vector2 point, float depth) {
            var screenPoint = new Vector3(point.x, point.y, depth);
            return cam.ScreenToWorldPoint(screenPoint);
        }

        public static Vector3 ScreenToWorldPoint(this Camera cam, Vector2 point) =>
            ScreenToWorldPoint(cam, point, cam.nearClipPlane);


        public static Vector2 WorldToCanvasPoint(this Camera cam, Canvas canvas, Vector3 point) {
            var rectTransform = canvas.GetComponent<RectTransform>();


            // Vector position (percentage from 0 to 1) considering camera size.
            // For example (0,0) is lower left, middle is (0.5,0.5)
            Vector2 res = cam.WorldToViewportPoint(point);

            // Calculate position considering our percentage, using our canvas size
            // So if canvas size is (1100,500), and percentage is (0.5,0.5),
            // current value will be (550,250)
            res.x *= rectTransform.sizeDelta.x;
            res.y *= rectTransform.sizeDelta.y;

            // The result is ready, but, this result is correct if canvas
            // recttransform pivot is 0,0 - left lower corner. But in reality
            // its middle (0.5,0.5) by default, so we remove the amount
            // considering cavnas rectransform pivot. We could multiply with
            // constant 0.5, but we will actually read the value, so if custom
            // rect transform is passed(with custom pivot) , returned value
            // will still be correct.

            res.x -= rectTransform.sizeDelta.x * rectTransform.pivot.x;
            res.y -= rectTransform.sizeDelta.y * rectTransform.pivot.y;

            // Log.Debug(point, cam.WorldToViewportPoint(point),
            //           rectTransform.sizeDelta, rectTransform.pivot, res);


            return res;
        }
    }
}
