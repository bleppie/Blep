using DateTime = System.DateTime;
using System.IO;
using System.IO.Compression;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities; // NO DOC FOR THIS, SHAME UNITY
#endif

namespace Blep {

    [RequireComponent(typeof(ActivityMonitor))]

    public class AppBase<C> : Singleton<C> where C : MonoBehaviour {

        [Tooltip("Use this for testing. It is turned off outside the editor.")]
        public bool devMode = false;

        [Tooltip("Force main display resolution. Set to 0,0 to ignore.")]
        public Vector2Int forceResolution;

        // -------------------------------------------------------------------------------

        private ActivityMonitor activityMonitor => GetComponent<ActivityMonitor>();

        public bool isActive => activityMonitor.isActive;
        public void MarkActive() => activityMonitor.MarkActive();
        public void MarkInactive() => activityMonitor.MarkInactive();

        protected virtual void OnActive() {  }
        protected virtual void OnInactive() { }

        // -------------------------------------------------------------------------------

        // Quit the app or stop playing if in the editor
        public static void Quit() {
            Log.Debug("Stopping", Application.productName);
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        private static void _OnQuit() {
            Log.Info($"{Application.productName} quitting");
        }

        protected void LogDisplayInfo() {
            Log.Info($"Screen: {Screen.currentResolution}, {Screen.fullScreenMode}");

            var displayInfos = new List<DisplayInfo>();
            Screen.GetDisplayLayout(displayInfos);

            for (int i = 0; i < displayInfos.Count; i++) {
                var di = displayInfos[i];
                var wa = di.workArea;
                Log.Info($"    Display {i}: '{di.name}' {di.width} x {di.height}" +
                         $", Work Area: {wa.x}, {wa.y} {wa.width} x {wa.height}");
                if (i < Display.displays.Length) {
                    var d = Display.displays[i];
                    Log.Info($"        Rendering Size: {d.renderingWidth} x {d.renderingHeight}" +
                             $", System Size: {d.systemWidth} x {d.systemHeight}");
                }
                else {
                    Log.Info("        No corresponding Display");
                }
            }
        }

        protected void LogAppInfo()  {
            // Log build info
            var appPath = System.Environment.CurrentDirectory;
            var buildDate = Build.date?.ToString() ?? "???";
            Log.Info($"{Application.productName} [{name}]");
            Log.Info($"Build Date: {buildDate}");
            Log.Info($"Path: {appPath}");
        }

        public void ForceResolution(int x, int y) {
            Log.Info($"Forcing resolution to {x} x {y}");
            Screen.SetResolution(x, y, true);
            Display.main.SetRenderingResolution(x, y);
        }

        protected void Awake() {
            // Get notification if app quit normally. This helps differentiate crashes from quits.
            #if ! UNITY_EDITOR
            Application.quitting += _OnQuit;
            #endif

            // Make sure any log widgets are initialized
            // Lame, inactive game objects have no way to init themselves.
            // TODO: Make initable ?
            foreach (var logWidget in
                     GetComponentsInChildren<LogWidget>(includeInactive: true)) {
                logWidget.Awake();
            }

            if (true || ! Application.isEditor) {
                // Prevent clutter by only logging while not editing
                LogAppInfo();

                //  Force resolution if required
                if (forceResolution.x > 0 && forceResolution.y > 0) {
                    ForceResolution(forceResolution.x, forceResolution.y);
                }
            }

            // Turn off editor-only objects when playing in Editor
            foreach (var go in GameObject.FindGameObjectsWithTag("EditorOnly")) {
                go.SetActive(false);
            }

            // Ignore dev mode outside of editor
            devMode = devMode && Application.isEditor;

            // Show cursor in editor
            Cursor.visible = Application.isEditor;

            // Setup activity monitor
            activityMonitor.onActive.AddListener(OnActive);
            activityMonitor.onInactive.AddListener(OnInactive);

#if ENABLE_INPUT_SYSTEM
            // Init input
            EnhancedTouchSupport.Enable();
#endif
        }

#if ENABLE_INPUT_SYSTEM
        public bool KeyReleased(Key code) =>
            Keyboard.current[code].wasReleasedThisFrame;
#else
        public bool KeyReleased(KeyCode code) =>
            Input.GetKeyUp(code);

#endif

        protected virtual void Update() {

#if ENABLE_INPUT_SYSTEM
            var touchCount =
                UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count;
            var keySpace = Key.Space;
            var keyEscape = Key.Escape;
#else
            var touchCount =
                EventSystem.current?.currentInputModule?.input?.touchCount ?? Input.touchCount;
            var keySpace = KeyCode.Space;
            var keyEscape = KeyCode.Escape;
#endif

            // Cursor (RLMG standard)
            if (KeyReleased(keySpace)) Cursor.visible = ! Cursor.visible;

            // Quit (RLMG standard)
            if (KeyReleased(keyEscape)) {
                Log.Info("Escape key pressed, quitting");
                Quit();
            }

        }

    }
}
