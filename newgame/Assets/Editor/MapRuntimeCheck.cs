using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class MapRuntimeCheck
    {
        static int phase,frame;
        static double deadline;
        static MapPreview preview;
        static bool oldEnabled;static EnterPlayModeOptions oldOptions;
        static string output;
        static readonly List<string> report=new List<string>();
        static void Check(bool value,string reason){if(!value)throw new Exception(reason);}
        public static void Run()
        {
            phase=0;report.Clear();output=Path.GetFullPath("../Doc/验证报告");Directory.CreateDirectory(output);
            EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryMaps.unity");
            oldEnabled=EditorSettings.enterPlayModeOptionsEnabled;oldOptions=EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+90;
            EditorApplication.update+=Tick;Application.logMessageReceived+=Log;EditorApplication.isPlaying=true;
        }
        static void Log(string message,string stack,LogType type)
        {if(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)Finish(false,message);}
        static void Finish(bool success,string message)
        {
            EditorApplication.update-=Tick;Application.logMessageReceived-=Log;
            report.Add((success?"PASS: ":"FAIL: ")+message);File.WriteAllLines(Path.Combine(output,"第二阶段交互运行验收.txt"),report);
            EditorSettings.enterPlayModeOptionsEnabled=oldEnabled;EditorSettings.enterPlayModeOptions=oldOptions;
            Debug.Log(message);EditorApplication.Exit(success?0:1);
        }
        static byte[] Render(string name)
        {
            var camera=preview.View;var oldTarget=camera.targetTexture;float aspect=camera.aspect;
            var rt=new RenderTexture(960,720,24);camera.targetTexture=rt;camera.aspect=960f/720;camera.Render();
            RenderTexture.active=rt;var texture=new Texture2D(960,720,TextureFormat.RGB24,false);
            texture.ReadPixels(new Rect(0,0,960,720),0,0);texture.Apply();var bytes=texture.EncodeToPNG();
            File.WriteAllBytes(Path.Combine(output,name+".png"),bytes);camera.targetTexture=oldTarget;camera.aspect=aspect;RenderTexture.active=null;
            rt.Release();UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(texture);return bytes;
        }
        static void Tick()
        {
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timeout");
                if(!EditorApplication.isPlaying||Time.time<1)return;
                if(preview==null)preview=UnityEngine.Object.FindFirstObjectByType<MapPreview>();
                Check(preview!=null,"Preview missing");
                if(phase<6)
                {
                    if(Time.frameCount==frame)return;frame=Time.frameCount;
                    if(phase>0)Check(preview.transform.childCount==1,"Deferred map root not released");
                    string name=new[]{"Oside","Weed","Stream","Almond","Cave","Start"}[phase];preview.Load(name);
                    Check(preview.MapName==name&&preview.TileCount>0,"Wrong map after switching");
                    phase++;return;
                }
                if(phase==6)
                {
                    if(Time.frameCount==frame)return;
                    Check(preview.transform.childCount==1,"Map roots leaked");report.Add("PASS six map switches across clouds, parallax, autoscroll, water and black backgrounds; old roots released after frame boundary.");
                    var before=preview.View.transform.position;float size=preview.View.orthographicSize;
                    preview.Pan(Vector2.right,.5f);Check(Mathf.Abs(preview.View.transform.position.x-before.x-size*.5f)<.001,"Pan");
                    preview.Zoom(1000);Check(preview.View.orthographicSize==2,"Minimum zoom");preview.Zoom(-1000);Check(preview.View.orthographicSize==80,"Maximum zoom");
                    preview.Fit();Check(Vector3.Distance(before,preview.View.transform.position)<.001,"Fit center");
                    var camera=preview.View;var a=camera.WorldToViewportPoint(new Vector3(-.5f,.5f));var b=camera.WorldToViewportPoint(new Vector3(preview.Data.Width-.5f,-preview.Data.Height+.5f));
                    Check(a.x>=0&&a.y<=1&&b.x<=1&&b.y>=0,"Fit clips map");report.Add("PASS pan, zoom clamps and whole-map fit.");
                    var screen=camera.WorldToScreenPoint(new Vector3(10,-10));preview.SelectScreen(screen);Check(preview.SelectedCell==new Vector2Int(10,10),"Cell selection");
                    preview.SelectScreen(new Vector2(30,Screen.height-30));Check(preview.SelectedCell==new Vector2Int(10,10),"Panel click leaks into map");
                    preview.SelectScreen(camera.WorldToScreenPoint(new Vector3(-2,-2)));Check(preview.SelectedCell.x==-1,"Outside selection");report.Add("PASS cell picking, out-of-map clear, control-panel click exclusion.");
                    var plain=Render("第二阶段-运行无网格");preview.ToggleGrid();Check(preview.GridVisible,"Grid flag");var grid=Render("第二阶段-运行网格");
                    Check(!Convert.ToBase64String(plain).Equals(Convert.ToBase64String(grid)),"Grid render unchanged");
                    preview.ToggleAttributes();Check(preview.AttributesVisible,"Attribute toggle");preview.Zoom(4);preview.SelectScreen(camera.WorldToScreenPoint(new Vector3(10,-10)));
                    Render("第二阶段-运行局部");phase=7;frame=Time.frameCount;return;
                }
                if(phase==7&&Time.frameCount>frame+5)
                {
                    Check(File.Exists(Path.Combine(output,"第二阶段-运行局部.png")),"Camera screenshot missing");
                    preview.ToggleAttributes();preview.ToggleGrid();Check(!preview.AttributesVisible&&!preview.GridVisible,"Overlay disable");
                    report.Add("PASS grid produces rendered pixels; attributes toggle; camera screenshot saved (IMGUI excluded); overlays disable.");
                    Finish(true,"MAP_RUNTIME_OK. Commands exercised in actual Play Mode through the same methods used by input/UI. Physical keyboard/mouse event delivery and attribute-label visual layout not verified.");
                }
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
    }
}
