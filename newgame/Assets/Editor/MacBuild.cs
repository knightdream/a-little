using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NewGame.Editor
{
    public static class MacBuild
    {
        [MenuItem("New Game/Build Windowed Mac App")]
        public static void Build()=>BuildPlayer(BuildOptions.Development, BuildTarget.StandaloneOSX);

        [MenuItem("New Game/Build Windowed Mac Release")]
        public static void BuildRelease()=>BuildPlayer(BuildOptions.None, BuildTarget.StandaloneOSX);

        [MenuItem("New Game/Build Windowed Windows Release")]
        public static void BuildWindowsRelease()=>BuildPlayer(BuildOptions.None, BuildTarget.StandaloneWindows64);

        private static void BuildPlayer(BuildOptions options, BuildTarget target)
        {
            PlayerSettings.productName = "A Little";
            PlayerSettings.companyName = "KnightDream";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone, "com.knightdream.alittle");
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1100;
            PlayerSettings.defaultScreenHeight = 700;
            PlayerSettings.resizableWindow = true;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/CaveStoryOpening.unity" },
                locationPathName = target == BuildTarget.StandaloneWindows64 ? "Builds/Windows/A Little.exe" : "Builds/macOS/A Little.app",
                target = target,
                options = options
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new System.Exception(target + " build failed: " + report.summary.result);
            Debug.Log(target == BuildTarget.StandaloneWindows64 ? "NEWGAME_WINDOWS_BUILD_OK" : "NEWGAME_MAC_BUILD_OK");
        }
    }
}
