using System;
using System.IO;
using System.Reflection;
using System.Text;
using NewGame.CaveStory;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NewGame.Editor
{
    public static class SettingsCheck
    {
        static string Output=>Path.GetFullPath("../Doc/验证报告/第十阶段第四批/SYS-18");
        static bool old;
        static EnterPlayModeOptions options;
        static double deadline;
        static readonly StringBuilder report=new StringBuilder();
        static void Check(bool ok,string description)
        {
            if(!ok)throw new Exception(description);
        }
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");
            old=EditorSettings.enterPlayModeOptionsEnabled;
            options=EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled=true;
            EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+180;
            EditorApplication.update+=Tick;
            EditorApplication.isPlaying=true;
        }
        static void Verify(OpeningGame g)
        {
            var c=new GameControls();
            c.Sample(.49f,-.49f,k=>false);
            Check(!c.Held(Command.Down)&&!c.Held(Command.Right),"dead zone");
            c.Sample(.9f,-.6f,k=>k==KeyCode.JoystickButton0);
            Check(c.Pressed(Command.Jump)&&c.Held(Command.Down)&&c.Held(Command.Right),"diagonal");
            c.Sample(.9f,-.6f,k=>k==KeyCode.JoystickButton0);
            Check(!c.Pressed(Command.Jump)&&c.Held(Command.Jump),"edge");
            c.SuppressHeld();
            c.Sample(.9f,-.6f,k=>k==KeyCode.JoystickButton0||k==KeyCode.X);
            Check(!c.Held(Command.Jump)&&!c.Held(Command.Right)&&c.Pressed(Command.Fire),"focus");
            c.Sample(0,0,k=>false);
            c.Sample(0,0,k=>k==KeyCode.Space);
            Check(c.Pressed(Command.Jump),"release");
            report.AppendLine("PASS stick threshold, diagonal, hold, focus suppression, release and fresh action.");
            int right=1<<(int)Command.Right, jump=1<<(int)Command.Jump;
            c.Sample(0,0,k=>false);
            c.Sample(0,0,k=>false,right|jump);
            Check(c.Pressed(Command.Right)&&c.Pressed(Command.Jump),"touch diagonal jump");
            c.Sample(0,0,k=>false,right);
            Check(c.Held(Command.Right)&&!c.Pressed(Command.Right)&&!c.Held(Command.Jump),"independent finger release");
            c.SuppressHeld();
            c.Sample(0,0,k=>k==KeyCode.X,right);
            Check(!c.Held(Command.Right)&&c.Pressed(Command.Fire),"touch focus and keyboard");
            report.AppendLine("PASS touch masks, simultaneous move and jump, independent release, focus and keyboard.");
            Check(!c.Bind(0,KeyCode.R)&&!c.BindButton(0,20),"invalid bindings");
            c.Bind(4,KeyCode.X);c.BindButton(4,1);
            Check(c.Key(5)==KeyCode.Z&&c.Button(5)==0,"swap");
            string prefix=Guid.NewGuid().ToString();
            try
            {
                c.Save(prefix);PlayerPrefs.Save();
                var restored=new GameControls();restored.Load(prefix);
                for(int i=0;i<c.Count;i++)
                    Check(c.Key(i)==restored.Key(i)&&c.Button(i)==restored.Button(i),"roundtrip");
                restored.Sample(0,0,k=>k==KeyCode.JoystickButton1||k==KeyCode.Z);
                Check(restored.Pressed(Command.Jump)&&restored.Pressed(Command.Fire),"rebound");
                restored.Reset(true);restored.Reset(false);
                Check(restored.Key(4)==KeyCode.Z&&restored.Button(4)==0,"defaults");
            }
            finally
            {
                for(int i=0;i<c.Count;i++){PlayerPrefs.DeleteKey(prefix+"key"+i);PlayerPrefs.DeleteKey(prefix+"pad"+i);}
                PlayerPrefs.Save();
            }
            report.AppendLine("PASS invalid bindings, conflict swap, isolated PlayerPrefs roundtrip, reset.");
            // Feed simulated device states through the same handlers used by Update.
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var live=(GameControls)typeof(OpeningGame).GetField("controls",flags).GetValue(g);
            live.Reset(true);live.Reset(false);
            void Press(string handler,KeyCode key)
            {
                live.Sample(0,0,k=>false);
                live.Sample(0,0,k=>k==key);
                typeof(OpeningGame).GetMethod(handler,flags).Invoke(g,null);
            }
            g.ShowTitle();g.MoveMenuSelection(-g.MenuSelection);
            Press("HandleMenuInput",KeyCode.UpArrow);
            Press("HandleMenuInput",KeyCode.JoystickButton0);
            Check(g.SettingsOpen&&g.Flow==GameFlow.Title,"title settings");
            Press("SettingsInput",KeyCode.JoystickButton1);
            Check(!g.SettingsOpen&&g.MenuSelection==2,"title back");
            g.StartNewGame(false);g.PauseGame();
            Press("HandleMenuInput",KeyCode.JoystickButton14);
            Press("HandleMenuInput",KeyCode.Z);
            Check(g.SettingsOpen&&g.Flow==GameFlow.Paused,"pause settings");
            Press("SettingsInput",KeyCode.Escape);
            Press("HandleMenuInput",KeyCode.JoystickButton7);
            Check(g.Flow==GameFlow.Playing&&!g.SettingsOpen,"resume");
            Press("HandlePlayerInterfaceInput",KeyCode.JoystickButton3);
            Check(g.InventoryOpen,"pad inventory");
            Press("HandlePlayerInterfaceInput",KeyCode.JoystickButton5);
            Check(g.InventoryWeapons,"pad section");
            Press("HandlePlayerInterfaceInput",KeyCode.JoystickButton1);
            Check(!g.InventoryOpen,"pad back");
            g.ShowMessage("Test");
            live.BindButton(4,6);
            Press("HandleDialogue",KeyCode.JoystickButton6);
            Check(!g.DialogueOpen,"pad dialogue");
            report.AppendLine("PASS keyboard and simulated controller through title, pause, settings, resume, inventory, section switch and remapped dialogue confirm.");
        }

        static void Tick()
        {
            if(!EditorApplication.isPlaying||Time.time<1)
            {
                if(EditorApplication.timeSinceStartup>deadline)Finish(false,"timeout");
                return;
            }
            try
            {
                report.Clear();
                var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();
                g.SendMessage("OnApplicationFocus",false);
                Verify(g);
                Finish(true,"Simulated inputs. Physical devices require manual verification.");
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Finish(bool ok,string message)
        {
            EditorApplication.update-=Tick;
            EditorSettings.enterPlayModeOptionsEnabled=old;
            EditorSettings.enterPlayModeOptions=options;
            Directory.CreateDirectory(Output);
            report.AppendLine((ok?"PASS ":"FAIL ")+message);
            File.WriteAllText(Path.Combine(Output,"验收.txt"),report.ToString());
            Debug.Log(report.ToString());EditorApplication.Exit(ok?0:1);
        }
    }
}
