using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;

namespace NewGame.Editor
{
    // Disposable batch project only.
    public static class ScriptParityCheck
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;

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
        static void Check(bool ok,string label)
        {
            if(!ok)throw new Exception(label);
            Debug.Log("TSC_OK "+label);
        }
        static void Verify(OpeningGame g)
        {
            g.StartNewGame(false);
            g.StartEvent(90);
            Check(g.MapNameTicks==161,"Start #0090 MNA");
            for(int i=0;i<160;i++)
                if(g.Script.Active)g.StepScriptFrame();else g.StepWorld();
            Check(g.MapNameTicks==1,"MNA last frame");
            g.StepWorld();
            Check(g.MapNameTicks==0,"MNA timeout");
            g.StartEvent(91);
            g.Enter("Cave",37,11,true);
            Check(g.MapNameTicks==0,"MNA clear on transfer");
            g.StartNewGame(false);
            void Run(string commands,bool jump)
            {
                typeof(OpeningGame).GetProperty("RoomScript").SetValue(g,
                    "#9000\n"+commands+"<WAI0010<END\n#9001\n<WAI0020<END");
                g.StartEvent(9000);
                Check(g.Script.Error==null&&g.Script.WaitTicks==(jump?20:10),commands);
                g.Script.Stop();
            }
            Run("<UNI0001<UNJ0001:9001",true);
            Run("<UNI0000<UNJ0001:9001",false);
            Run("<SK+0005<SK-0005<SKJ0005:9001",false);
            Run("<SK+0005<SKJ0005:9001",true);
            Run("<SK-0005<MPJ9001",false);
            Run("<MP+"+g.Map.Stage.id.ToString("D4")+"<MPJ9001",true);
            string path=Path.GetFullPath("Library/script-test.json");
            OpeningSave.Write(path,g.Snapshot());
            g.Enter("Cave",37,11,true);
            Run("<MPJ9001",false);
            g.StartNewGame(false);
            Run("<MPJ9001",false);
            var save=OpeningSave.Read(path);
            g.Restore(save);
            Run("<MPJ9001",true);
            save.mappedStages=null;
            g.Restore(save);
            Run("<MPJ9001",false);
            Run("<SNP0056:0003:0004:0002",false);
            var actor=g.Actors[g.Actors.Count-1];
            Check(actor.Type==56&&actor.x==3*8192&&actor.y==4*8192&&actor.direct==2,"SNP spawn");
            actor.Event=7654;
            Run("<ECJ7654:9001",true);
            Run("<DNP7654<ECJ7654:9001",false);
            g.StepWorld();
            Run("<INP7654:0018:0005<ECJ7654:9001",true);
            Check(actor.Alive&&actor.Type==18&&actor.direct==2&&(actor.bits&8192)!=0,"INP restore");
            Run("<INP7654:0015:0000",false);
            Check(actor.Type==18,"INP ignores live target");
            var up=typeof(OpeningGame).GetField("up",Private);
            var shock=typeof(OpeningGame).GetField("invincible",Private);
            up.SetValue(g,true);
            g.Damage(1);
            Run("<PRI",false);
            Check((int)shock.GetValue(g)==0&&(bool)up.GetValue(g),"PRI clears shock only");
            g.Damage(1);
            Run("<KEY",false);
            Check(g.Health==1&&(int)shock.GetValue(g)==0&&!(bool)up.GetValue(g),"KEY clears shock and aim");
            Debug.Log("TSC_PARITY_PASS");
        }
    }
}
