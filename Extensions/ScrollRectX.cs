/*
 * ScrollRect Extensions
 */

using UnityEngine;
using UnityEngine.UI;

namespace Blep {

    public static class ScrollRectX {

        public static Vector2 Normalize(this ScrollRect scroll, Vector2 pos) =>
            pos / (scroll.content.rect.size - scroll.viewport.rect.size);

        public static float NormalizeX(this ScrollRect scroll, float x) =>
            x / (scroll.content.rect.width - scroll.viewport.rect.width);

        public static float NormalizeY(this ScrollRect scroll, float y) =>
            y / (scroll.content.rect.height - scroll.viewport.rect.height);

        public static Vector2 Denormalize(this ScrollRect scroll, Vector2 pos) =>
            pos * (scroll.content.rect.size - scroll.viewport.rect.size);

        public static float DenormalizeX(this ScrollRect scroll, float x) =>
            x * (scroll.content.rect.width - scroll.viewport.rect.width);

        public static float DenormalizeY(this ScrollRect scroll, float y) =>
            y * (scroll.content.rect.height - scroll.viewport.rect.height);


        public static float GetHorizontalPosition(this ScrollRect scroll) =>
            scroll.DenormalizeX(scroll.horizontalNormalizedPosition);

        public static void SetHorizontalPosition(this ScrollRect scroll, float x) =>
            scroll.horizontalNormalizedPosition = scroll.NormalizeX(x);

        public static void AdjustHorizontalPosition(this ScrollRect scroll, float x) =>
            scroll.horizontalNormalizedPosition = scroll.horizontalNormalizedPosition + scroll.NormalizeX(x);


        public static float GetVerticalPosition(this ScrollRect scroll) =>
            scroll.DenormalizeY(scroll.verticalNormalizedPosition);

        public static void SetVerticalPosition(this ScrollRect scroll, float y) =>
            scroll.verticalNormalizedPosition = scroll.NormalizeY(y);

        public static void AdjustVerticalPosition(this ScrollRect scroll, float y) =>
            scroll.verticalNormalizedPosition = scroll.verticalNormalizedPosition + scroll.NormalizeY(y);

    }

}
