using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace NewGame.Editor
{
    // Separate product identity and save directory: never seed the real player's saves.
    public static class PlayerInterfaceBuildCheck
    {
        public static void Build()
        {
            string oldCompany=PlayerSettings.companyName,oldProduct=PlayerSettings.productName;
            string oldId=PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Standalone);
            try
            {
                PlayerSettings.companyName="KnightDreamValidation";PlayerSettings.productName="A Little UI Check";
                PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone,"com.knightdream.validation.playerui");
                PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1100;PlayerSettings.defaultScreenHeight=700;
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/CaveStoryOpening.unity"},locationPathName="Builds/PlayerUICheck/A Little UI Check.app",target=BuildTarget.StandaloneOSX,options=BuildOptions.Development});
                if(report.summary.result!=BuildResult.Succeeded)throw new Exception("UI check build failed");
                string directory=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal),"Library/Application Support/KnightDreamValidation/A Little UI Check");Directory.CreateDirectory(directory);
                File.Copy(Path.GetFullPath("../Doc/验证报告/第九阶段第二批/界面验收专用存档.json"),Path.Combine(directory,"cse2-original-v2.json"),true);
                Debug.Log("PLAYER_UI_CHECK_BUILD_OK: isolated validation identity/save directory");
            }
            finally{PlayerSettings.companyName=oldCompany;PlayerSettings.productName=oldProduct;PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Standalone,oldId);}
        }
    }
}
