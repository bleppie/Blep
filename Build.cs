using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
#endif

// #if UNITY_EDITOR
// using UnityEditor;
// using UnityEditor.Build;
// using UnityEditor.Build.Reporting;

// public class Foo : IPostprocessBuildWithReport,  IProcessSceneWithReport {
//     public int callbackOrder { get { return 0; } }
//     public void OnPostprocessBuild(BuildReport report) {
//         Debug.Log("MyCustomBuildProcessor.OnPostprocessBuild for target " +
//                   report.summary.platform + " at path " + report.summary.outputPath);
//     }
//     public void OnProcessScene(Scene scene, BuildReport report)
//     {
//         Debug.Log("MyCustomBuildProcessor.OnProcessScene " + scene.name);
//     }
// }

// #endif

namespace Blep {

#if UNITY_EDITOR
    public class Build: IPreprocessBuildWithReport {
#else
	  public class Build {
#endif

        public static DateTime? date { get; private set; }

				private const string TimeStampFileName = "_Timestamp.txt";

        static Build() {
            if (Application.isEditor) {
                date =  DateTime.Now;
            }
            else {
								var timePath = Path.Combine(Application.streamingAssetsPath, TimeStampFileName);
                if (File.Exists(timePath)) {
                    date = DateTime.Parse(File.ReadAllText(timePath));
                }
            }
        }

        #if UNITY_EDITOR

        private static void _CopyRecursive(DirectoryInfo fromInfo, DirectoryInfo toInfo) {
            Directory.CreateDirectory(toInfo.FullName);

            // Copy each file into the new directory.
            foreach (var fromFileInfo in fromInfo.GetFiles()) {
                var toFilePath = Path.Combine(toInfo.FullName, fromFileInfo.Name);
                fromFileInfo.CopyTo(toFilePath, true);
            }

            // Copy each subdirectory using recursion.
            foreach (var fromDirInfo in fromInfo.GetDirectories()) {
                var toDirInfo = toInfo.CreateSubdirectory(fromDirInfo.Name);
                _CopyRecursive(fromDirInfo, toDirInfo);
            }
        }

        private static void _CopyResource(string resource, string buildPath) {
            Log.Info($"Copying {resource} to {buildPath}");

            var fromPath = Path.Combine(System.Environment.CurrentDirectory, resource);
            var toPath = Path.Combine(buildPath, resource);
            if (Directory.Exists(fromPath)) {
                var fromInfo = new DirectoryInfo(fromPath);
                var toInfo = new DirectoryInfo(toPath);
                _CopyRecursive(fromInfo, toInfo);
            }
            else if (File.Exists(fromPath)) {
                File.Copy(fromPath, toPath, true);
            }
            else {
                Log.Error($"Can't copy '{fromPath}', it doesn't exist.");
            }
        }

        public static bool IsSceneInBuild(string name) =>
            EditorBuildSettings.scenes
            .Any(scene => scene.enabled && Path.GetFileNameWithoutExtension(scene.path) == name);

        // Cannot get this to work. Tryig to check if active scene is in the build
        // active scene always has empty name and path and doesn't match anything in the build
        //
        // [UnityEditor.Callbacks.PostProcessBuild(0)]
        // public static void CheckActiveSceneInBuild(BuildTarget target, string path) {
        //     var activeScene = EditorSceneManager.GetActiveScene();
        //     if (! EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == activeScene.path)) {
        //         Log.Warning($"Currently active scene '{activeScene.path}' is not in the build");
        //     }
        // }

				// Sign the Mac Build
				// See https://docs.unity3d.com/2021.3/Documentation/Manual/macos-building-notarization.html
				public static void SignMacBuild(string appPath) {
            var appName = Path.GetFileName(appPath); // Foo.app
            var appNameNoExt = Path.GetFileNameWithoutExtension(appPath); // Foo
            var appDir = Path.GetDirectoryName(appPath); // bin


            Log.Info("Signing Mac build.");

						var entitlementsName = $"{appNameNoExt}.entitlements";
						var entitlementsPath = Path.Combine(appDir, entitlementsName);
						if (! File.Exists(entitlementsPath)) {
								using (StreamWriter file = new StreamWriter(entitlementsPath)) {
										file.Write(@"<?xml version=""1.0"" encoding=""UTF-8""?>
															 <!DOCTYPE plist PUBLIC ""-//Apple//DTD PLIST 1.0//EN"" ""http://www.apple.com/DTDs/PropertyList-1.0.dtd"">
															 <plist version=""1.0"">
															 <dict>
															 <key>com.apple.security.cs.disable-library-validation</key>
															 <true/>
															 <key>com.apple.security.cs.disable-executable-page-protection</key>
															 <true/>
															 </dict>
															 </plist>");
								}
						}

            try {
                using (var proc = new System.Diagnostics.Process()) {
                    proc.StartInfo.UseShellExecute = false;
                    proc.StartInfo.FileName = "/usr/bin/codesign";
                    proc.StartInfo.Arguments = $"--deep --force --timestamp --options runtime --entitlements \"{entitlementsPath}\" -s \"Blep Code Signature\" \"{appPath}\"";
                    proc.StartInfo.CreateNoWindow = true;
                    proc.StartInfo.RedirectStandardOutput = true;
                    proc.StartInfo.RedirectStandardError = true;

                    proc.OutputDataReceived += (s, e) => Log.Info(e.Data);
                    proc.ErrorDataReceived += (s, e) => Log.Error(e.Data);

                    proc.Start();
                    proc.WaitForExit(350000);
                    if (! proc.HasExited) {
                        Log.Error("Unable to sign Mac build, timed out.");
                        Log.Error($"    {proc.StartInfo.FileName} {proc.StartInfo.Arguments}");
                        proc.Kill();
                    }
                    else if (proc.ExitCode != 0) {
                        Log.Error($"Signing Mac build returned {proc.ExitCode}");
                        Log.Error($"    {proc.StartInfo.FileName} {proc.StartInfo.Arguments}");
                    }
                }
            }
            catch (Exception e) {
                Log.Error($"Unable to sign Mac build, {e}");
            }
        }

				public int callbackOrder => 0;
				public void OnPreprocessBuild(BuildReport report) {
						Log.Info("Saving build time");

						var path = Application.streamingAssetsPath;
						if (! Directory.Exists(path)) {
								Directory.CreateDirectory(path);
						}

						var timePath = Path.Combine(path, TimeStampFileName);
						File.WriteAllText(timePath, DateTime.Now.ToString("O"));
				}

        public static void PostProcessBuild(BuildTarget target, string appPath,
                                            IEnumerable<string> resourcesToCopy = null,
                                            bool appendDate = true,
                                            bool compress = true) {

            var appName = Path.GetFileName(appPath); // Foo.app
            var appNameNoExt = Path.GetFileNameWithoutExtension(appPath); // Foo
            var appDir = Path.GetDirectoryName(appPath); // bin

            // Windows builds are in a directory, OSX builds are not, so create one.
            if (target == BuildTarget.StandaloneOSX) {
                SignMacBuild(appPath);

                Log.Info("Creating self-contained directory for Mac build.");
                appDir = Path.Combine(appDir, appNameNoExt + "_Mac"); // bin/Foo_Mac
                Directory.CreateDirectory(appDir);
                Directory.Move(appPath, Path.Combine(appDir, appName)); // bin/Foo.app -> bin/Foo_Mac/Foo.app
            }

            // Add date to directory
            if (appendDate) {
                Log.Info("Adding date to build directory and making unique.");
                var datedAppDir = appDir + "_" + DateTime.Now.ToString("yyMMdd");

                // Find unique name
                var appDirUnique = datedAppDir;
                int i = (int) 'b';
                while (Directory.Exists(appDirUnique) ||
                       (compress && File.Exists(appDirUnique + ".zip"))) {
                    appDirUnique = datedAppDir + ((Char) i++); //
                }
                Directory.Move(appDir, appDirUnique);
                appDir = appDirUnique;
            }

            // Copy resources
            if (resourcesToCopy != null) {
                foreach (var resource in resourcesToCopy) {
                    _CopyResource(resource, appDir);
                }
            }

            // Compress
            if (compress) {
                if (target == BuildTarget.StandaloneOSX) {
                    // No idea why, but if I zip here, the extracted app won't run
                    Log.Warning("Can not compress build on OSX, you must do this yourself.");
                }
                else {
                    Log.Info("Compressing build");
                    var zippedPath = appDir + ".zip";
                    if (File.Exists(zippedPath)) { // This shouldn't be the case
                        File.Delete(zippedPath);
                    }
                    ZipFile.CreateFromDirectory(appDir, zippedPath);
                }
            }

            Log.Info($"Final build in {appDir}");
        }
        #endif
    }
}
