using System;
using System.IO;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class AudioCheck
 {
  static bool old;static EnterPlayModeOptions options;static double deadline;
  static OpeningGame g;static string Output=>Path.GetFullPath("../Doc/验证报告/第十阶段第四批");
  static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
  public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+180;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Drain(bool yes=true){for(int i=0;i<100000&&(g.Script.Active||g.DialogueOpen);i++){if(g.DialogueOpen)g.Answer(yes);g.StepScriptFrame();}Check(g.Script.Error==null&&!g.Script.Active,"Script failed: "+g.Script.Error);}
  static void Tick()
  {
   try{
    if(EditorApplication.timeSinceStartup>deadline)throw new Exception("timeout");
    if(!EditorApplication.isPlaying||Time.time<1)return;
    g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();
    if(g.IntroActive)g.ShowTitle();
    var m=g.Sound;
    Check(m.Current==24&&m.EffectCount==86&&m.SongCount==42,"bank or title");
    Check(g.GetComponent<AudioSource>().isPlaying&&g.DisplayCamera.GetComponent<AudioListener>()!=null,"source/listener");
    if(g.OutputPeak==0&&Time.time<6){m.MusicVolume=.7f;return;}
    float peak=g.OutputPeak;
    Check(peak>0,"no Unity audio output");
    g.StartNewGame(false);
    Check(m.Current==8,"start");
    g.Enter("River",2,2);g.StartEvent(90);
    Check(m.Current==38&&m.Playing(40)&&m.Playing(41),"waterway");
    g.Enter("Mimi",10,10);g.StartEvent(90);
    Check(m.Current==9&&!m.Playing(40)&&!m.Playing(41),"village");
    var save=g.Snapshot();
    g.Enter("MazeW",4,4);g.StartEvent(302);Check(m.Current==7,"boss");
    g.Enter("Sand",4,4);g.StartEvent(210);
    for(int i=0;i<251;i++)g.Script.Tick();
    Check(m.Current==15,"victory");
    g.Restore(save);Check(m.Current==9,"restore");
    g.GiveWeapon(2,0);Check(g.Combat.Fire(2)&&m.LastEffect==32,"shot");
    g.Damage(1);Check(m.LastEffect==16,"hurt");
    var reward=g.SpawnActor(1,g.Player.X,g.Player.Y,0,0,0);
    reward.exp=1;g.StepWorld();Check(!reward.Alive&&m.LastEffect==14,"pickup");
    g.ShowTitle();g.MoveMenuSelection(1);Check(m.LastEffect==1,"menu");
    Finish(true,"Unity filter peak "+peak+" at "+AudioSettings.outputSampleRate+" Hz. Title, Start, River 90, Mimi 90, MazeW 302, Sand 210, restore, shot, hurt, pickup, menu. Controlled events.");
   }catch(Exception e){Finish(false,e.ToString());}
  }
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"音频验收.txt"),(ok?"PASS ":"FAIL ")+message+"\n");Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
