/*
 * RawImage that shows the first frame of a video
 */

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Blep {

    [RequireComponent(typeof(VideoPlayer))]

    public class VideoImage : RawImage {

        // public bool showFirstFrame = true;

        VideoPlayer _video;

        new void Awake() {
            texture = null;
            base.Awake();
            _video = GetComponent<VideoPlayer>();
            _video.renderMode = VideoRenderMode.RenderTexture;
            _video.prepareCompleted += _OnVideoPrepared;
        }

        void _SetupTexture(int width, int height) {
            if (texture == null ||
                width != texture.width || height != texture.height) {
                width  = Mathf.Max(64, width);
                height = Mathf.Max(48, height);
                var renderTexture = new RenderTexture(width, height, 0);
                _video.targetTexture = renderTexture;
                texture = renderTexture;
            }
        }

        // IEnumerator _ShowFirstFrame() {
        //     _video.time = 0;
        //     _video.Play();
        //     // Works on mac, but on windows need to wait for refresh
        //     //yield return null;
        //     yield return new WaitForEndOfFrame();
        //     _video.Pause();
        // }

        void _OnVideoPrepared(VideoPlayer vp) {
            _SetupTexture((int) vp.width, (int) vp.height);
            // if (showFirstFrame && ! vp.isPlaying) {
            //     StartCoroutine(_ShowFirstFrame());
            // }
        }
    }
}
