using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Blep {

    public static class TextureX {

        public static void ReadPixels(this Texture2D tex, RenderTexture rtex,
                                      Rect source, int destX=0, int destY=0,
                                      bool recalculateMipMaps=true) {
            var oldActive = RenderTexture.active;
            RenderTexture.active = rtex;
            tex.ReadPixels(source, destX, destY, recalculateMipMaps);
            tex.Apply();
            RenderTexture.active = oldActive;
        }

        public static void ReadPixels(this Texture2D tex, RenderTexture rtex,
                                      bool recalculateMipMaps=true) =>
            ReadPixels(tex, rtex, new Rect(0, 0, tex.width, tex.height),
                       recalculateMipMaps: recalculateMipMaps);

        public static Sprite ToSprite(this Texture2D tex, bool tight=true) =>
            Sprite.Create(tex,
                          new Rect(0.0f, 0.0f, tex.width, tex.height),
                          new Vector2(0.5f, 0.5f),
                          pixelsPerUnit: 100, extrude: 0,
                          tight ? SpriteMeshType.Tight : SpriteMeshType.FullRect);

    }

}
