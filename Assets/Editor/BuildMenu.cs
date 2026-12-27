using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RunicArcana.Editor
{
    /// <summary>
    /// One-click release builds, zipped and ready to upload to itch.io. They land in the Builds folder, which git ignores.
    /// </summary>
    public static class BuildMenu
    {
        private const string OutputFolder = "Builds";
        private const string GameName = "Runic Arcana";

        [MenuItem("Runic Arcana/Build for Windows")]
        public static void BuildWindows()
        {
            string folder = Path.Combine(OutputFolder, "Windows", GameName);
            Build(BuildTarget.StandaloneWindows64, folder, Path.Combine(folder, $"{GameName}.exe"), $"{GameName} Windows.zip", keepRootFolder: true);
        }

        [MenuItem("Runic Arcana/Build for Browser")]
        public static void BuildBrowser()
        {
            PlayerSettings.WebGL.template = "PROJECT:RunicArcana";
            // itch.io serves .br files with the right headers, so the browser unpacks them itself.
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.dataCaching = true;
            // Loading a damaged save relies on catching an exception.
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Medium);
            PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
            // Set by name so this still compiles for teammates without the Web module installed.
            EditorUserBuildSettings.SetPlatformSettings("WebGL", "CodeOptimization", "disksize");
            AssetDatabase.SaveAssets();

            string folder = Path.Combine(OutputFolder, "Browser");
            // itch.io needs index.html at the top of the zip.
            Build(BuildTarget.WebGL, folder, folder, $"{GameName} Browser.zip", keepRootFolder: false);
        }

        private static void Build(BuildTarget target, string folder, string location, string zipName, bool keepRootFolder)
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, true);

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                target = target,
                targetGroup = BuildPipeline.GetBuildTargetGroup(target),
                locationPathName = location,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"{target} build failed with {report.summary.totalErrors} errors.");
                return;
            }

            // Unity's debugging leftovers say "DoNotShip" for a reason.
            foreach (var leftover in Directory.GetDirectories(folder).Where(path => path.EndsWith("_DoNotShip") || path.EndsWith("_ButDontShipItWithYourGame")))
                Directory.Delete(leftover, true);

            string zip = Path.Combine(OutputFolder, zipName);
            if (File.Exists(zip)) File.Delete(zip);
            ZipFile.CreateFromDirectory(folder, zip, System.IO.Compression.CompressionLevel.Optimal, keepRootFolder);
            Debug.Log($"Built {zip} ({new FileInfo(zip).Length / 1048576f:0.0} MB)");
        }
    }
}
