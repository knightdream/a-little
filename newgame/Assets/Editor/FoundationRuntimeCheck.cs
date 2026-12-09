using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class FoundationRuntimeCheck
    {
        static double deadline;
        static int phase;
        static long before;
        static FoundationDemo demo;
        static string output;
        static bool previousEnabled;
        static EnterPlayModeOptions previousOptions;
        static T Field<T>(string name)=>(T)typeof(FoundationDemo).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(demo);
        public static void Run()
        {
            output=Path.GetFullPath("../Doc/验证报告");Directory.CreateDirectory(output);
            EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryFoundation.unity");
            previousEnabled=EditorSettings.enterPlayModeOptionsEnabled;previousOptions=EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+60;
            EditorApplication.update+=Tick;Application.logMessageReceived+=Log;
            EditorApplication.isPlaying=true;
        }
        static void Log(string message,string stack,LogType type)
        {if(type==LogType.Exception||type==LogType.Error||type==LogType.Assert)Finish(false,message);}
        static void Finish(bool success,string result)
        {
            EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
            EditorSettings.enterPlayModeOptionsEnabled=previousEnabled;EditorSettings.enterPlayModeOptions=previousOptions;
            File.WriteAllText(Path.Combine(output,"第一阶段场景运行验收.txt"),result);
            Debug.Log(result);EditorApplication.Exit(success?0:1);
        }
        static void Tick()
        {
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Runtime check timed out");
                if(!EditorApplication.isPlaying||Time.time<1)return;
                if(demo==null)demo=UnityEngine.Object.FindFirstObjectByType<FoundationDemo>();
                if(demo==null)throw new Exception("Demo component missing");
                var clock=Field<LogicClock>("clock");
                if(phase==0)
                {
                    demo.SendMessage("OnApplicationFocus",true);
                    before=clock.Steps;phase=1;return;
                }
                if(phase==1&&clock.Steps>=before+50)
                {
                    var visual=Field<Transform>("visual");
                    if(visual.GetComponent<SpriteRenderer>().sprite==null)throw new Exception("Missing probe visual");
                    visual.GetComponent<SpriteRenderer>().enabled=false;before=clock.Steps;phase=2;return;
                }
                if(phase==2&&clock.Steps>=before+50)
                {
                    Field<Transform>("visual").GetComponent<SpriteRenderer>().enabled=true;
                    demo.SendMessage("OnApplicationFocus",false);before=clock.Steps;phase=3;return;
                }
                if(phase==3)
                {
                    if(clock.Steps!=before)throw new Exception("Logic advanced while unfocused");
                    demo.SendMessage("OnApplicationFocus",true);phase=4;return;
                }
                if(phase==4&&clock.Steps>=before+10)
                {
                    var camera=Camera.main;var target=new RenderTexture(960,600,24);
                    camera.targetTexture=target;camera.Render();RenderTexture.active=target;
                    var image=new Texture2D(960,600,TextureFormat.RGB24,false);
                    image.ReadPixels(new Rect(0,0,960,600),0,0);image.Apply();
                    File.WriteAllBytes(Path.Combine(output,"第一阶段场景画面.png"),image.EncodeToPNG());
                    camera.targetTexture=null;RenderTexture.active=null;target.Release();
                    UnityEngine.Object.Destroy(image);UnityEngine.Object.Destroy(target);
                    Finish(true,"PASS: FOUNDATION_RUNTIME_OK\nActual Play Mode: demo loads, clock advances, visual exists, hiding visual preserves clock progression, simulated focus loss pauses and resumes logic. Camera render saved (does not capture IMGUI).\nNot verified: real keyboard events, OS focus switching, monitor refresh rates and interactive GUI buttons.");
                }
            }
            catch(Exception e){Finish(false,"FAIL: "+e);}
        }
    }
}
