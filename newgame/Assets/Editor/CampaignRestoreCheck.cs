using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;

namespace NewGame.Editor
{
    // Disposable batch project only.
    public static class CampaignRestoreCheck
    {

        static double deadline;

        public static void Run()
        {
            if(!Application.isBatchMode)throw new Exception("Use a disposable batch project");
            EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");
            EditorSettings.enterPlayModeOptionsEnabled=true;
            EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+90;
            EditorApplication.update+=Tick;
            EditorApplication.isPlaying=true;
        }
        static void Tick()
        {
            if(Time.time<1||!EditorApplication.isPlaying){if(EditorApplication.timeSinceStartup>deadline)EditorApplication.Exit(2);return;}
            EditorApplication.update-=Tick;
            try
            {
                Verify(UnityEngine.Object.FindFirstObjectByType<OpeningGame>());
                EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(2);}
        }
        static void Verify(OpeningGame g)
        {
            string root=Path.GetFullPath("../Doc/验证报告/第八阶段连续流程");
            string[] labels={"01-opening","02-village","03-sand","04-outer-wall"};
            string[] maps={"Mimi","EggX","MazeI","Oside"};
            foreach(string route in new[]{"普通路线","推进器2未救援","救援路线"})
            for(int i=0;i<labels.Length;i++)
            {
                var path=Path.Combine(root,route,labels[i]+".json");
                var expected=OpeningSave.Read(path);
                if(expected.stage!=maps[i]||expected.extendedMovement)
                    throw new Exception("Wrong route checkpoint "+path);
                g.StartNewGame(false);
                g.Restore(expected);
                var actual=g.Snapshot();
                if(JsonUtility.ToJson(actual)!=JsonUtility.ToJson(expected))
                {
                    File.WriteAllText("Library/restored.json",JsonUtility.ToJson(actual,true));
                    throw new Exception("State changed after restore "+path);
                }
                Debug.Log($"RESTORE_OK {route} {labels[i]} {actual.stage}");
            }
        }
    }
}
