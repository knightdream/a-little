using System;
using System.IO;

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class DialogueCheck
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
    g.StartNewGame(false);
    var script=g.Script;
    g.Enter("Mimi",10,10);
    g.StartEvent(104);
    Check(script.Visible&&script.Face==9&&script.Message=="I"&&!script.WorldFrozen,"Jack initial letter");
    for(int i=0;i<3;i++)script.Tick();
    Check(script.Message=="I"&&script.FaceOffset==24,"early letter or portrait slide");
    script.Tick();
    Check(script.Message=="I'm".Substring(0,2),"second letter");
    script.Accelerate=true;
    ToPrompt();
    Check(script.Message=="I'm Jack,","first line");
    g.Answer(true);ToPrompt();
    Check(script.Message.Contains("Jack,\nthe number-two"),"continued line");
    g.Enter("Mimi",10,10);g.StartEvent(500);
    Check(script.Waiting&&script.Message.Contains("Yamashita")&&script.Face==0,"instant sign");
    g.Enter("Mimi",10,10);g.StartEvent(200);
    Check(script.WorldFrozen,"PRI");
    ToPrompt();g.Answer(true);ToPrompt();
    Check(script.Gift==1002&&g.Items.Contains(2),"map icon");
    Drain();
    Check(!script.WorldFrozen&&!script.Visible&&script.Gift==0,"reset");
    g.Enter("Pole",5,5);g.StartEvent(200);ToPrompt();
    Check(!g.HasPolarStar&&script.Message.Contains("Opened"),"premature gift");
    g.Answer(true);
    for(int i=0;i<500&&script.WaitTicks==0;i++)script.Tick();
    Check(script.GiftOffset==0&&script.Gift==2&&script.WaitTicks==160&&script.Message.Contains("Polar Star")&&g.HasPolarStar,"weapon WAI");
    for(int i=0;i<160;i++)script.Tick();
    Check(!script.Waiting&&script.WaitTicks==0,"WAI length");
    script.Tick();Check(script.Waiting,"missing NOD");
    g.Enter("Start",10,8);g.StartEvent(16);ToPrompt();
    Check(script.ChoicePending&&script.WorldFrozen&&script.ChoiceDelay==16,"save choice");
    for(int i=0;i<16;i++)g.StepScriptFrame();
    Check(script.ChoiceDelay==0&&script.ChoicePending,"choice guard");
    g.Answer(false);Drain();
    Check(!g.Flags.Contains(431),"cancel wrote save");
    string temp=Path.Combine(Path.GetTempPath(),"tsc-save-"+Guid.NewGuid());
    g.TestSaveDirectory=temp;
    try
    {
        g.Player.Place(15,7);g.Player.Flags=8;
        Check(g.Interact(),"station");
        ToPrompt();
        for(int i=0;i<16;i++)g.StepScriptFrame();
        g.Answer(true);ToPrompt();
        var saved=OpeningSave.Read(g.SavePath);
        Check(saved.hasMusic&&saved.music==g.Sound.Current&&saved.flags!=null&&Array.IndexOf(saved.flags,431)>=0,"station save");
        g.Answer(true);Drain();
    }
    finally{g.TestSaveDirectory=null;if(Directory.Exists(temp))Directory.Delete(temp,true);}
    g.Enter("Hell2",3,3);g.StartEvent(900);ToPrompt();
    Check(script.Top&&script.Framed&&script.WorldFrozen,"MS3");
    g.Answer(true);script.Tick();Check(script.Scroll==16,"scroll start");
    for(int n=12;n>=0;n-=4){script.Tick();Check(script.Scroll==n,"scroll speed");}
    g.Enter("Almond",3,3);g.StartEvent(1101);ToPrompt();
    Check(script.Top&&!script.Framed&&script.Face==0,"MS2");
    foreach(var name in new[]{"Face","TextBox","ItemImage","ArmsImage"})
        Check(Resources.Load<Texture2D>("CaveStory/"+name)!=null,"missing "+name);
    VerifyInput();
    Finish(true,"Mimi 104 portrait and 4-tick letters, acceleration and retained lines, 500 instant sign, 200 PRI and item, Pole 200 weapon and 160 ticks, station save, Head 16 cancel and 16 tick choice guard, MS2/MS3, 4 tick scroll, 4 textures loaded. Simulated keys: guard, held Z, X ignored on original YNJ, right, simultaneous left+confirm, extended cancel, held jump/fire isolation. Event fixtures, no physical input.");
   }catch(Exception e){Finish(false,e.ToString());}
  }
  static void VerifyInput()
  {
    var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
    var controls=(GameControls)typeof(OpeningGame).GetField("controls",flags).GetValue(g);
    controls.Reset(false);
    void Keys(params KeyCode[] keys)
    {
        controls.Sample(0,0,k=>Array.IndexOf(keys,k)>=0);
        g.SendMessage("HandleDialogue");
    }
    string temp=Path.Combine(Path.GetTempPath(),"input-"+Guid.NewGuid());
    g.TestSaveDirectory=temp;
    try
    {
        g.StartNewGame(false);
        g.StartEvent(16);ToPrompt();
        int x=g.Player.X,y=g.Player.Y;
        Keys(KeyCode.Z);
        Check(g.Script.ChoicePending,"early confirm");
        for(int i=0;i<16;i++)g.StepScriptFrame();
        Keys(KeyCode.Z);
        Check(g.Script.ChoicePending&&x==g.Player.X&&y==g.Player.Y,"held confirm or PRI moved");
        Keys(KeyCode.X);
        Check(g.Script.ChoicePending,"original X skipped choice");
        Keys(KeyCode.RightArrow);
        Check(g.Script.SelectNo,"select No");
        Keys(KeyCode.LeftArrow,KeyCode.Z);
        Check(!g.Script.ChoicePending,"confirm previous selection");
        Drain();
        Check(!File.Exists(g.SavePath)&&!g.Flags.Contains(431),"unexpected save");
        controls.Sample(0,0,k=>k==KeyCode.Z||k==KeyCode.X);
        Check(!controls.Held(Command.Jump)&&controls.Pressed(Command.Fire),"held jump blocked new fire");
        g.ShowMessage("test");
        Keys();Keys(KeyCode.X);
        Check(!g.DialogueOpen,"X did not advance message");
        controls.Sample(0,0,k=>k==KeyCode.X||k==KeyCode.Z);
        Check(!controls.Held(Command.Fire)&&controls.Pressed(Command.Jump),"held fire blocked new jump");
        g.StartNewGame(true);g.StartEvent(16);ToPrompt();
        for(int i=0;i<16;i++)g.StepScriptFrame();
        Keys();Keys(KeyCode.X);
        Check(!g.Script.ChoicePending,"extended cancel");
        Drain();
        Check(!File.Exists(g.SavePath),"cancel saved");
    }
    finally{g.TestSaveDirectory=null;if(Directory.Exists(temp))Directory.Delete(temp,true);}
  }
  static void ToPrompt()
  {
   for(int i=0;i<2000&&g.Script.Active&&!g.DialogueOpen;i++)g.Script.Tick();
   Check(g.DialogueOpen&&g.Script.Waiting,"no prompt "+g.Script.Error);
  }
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"对白验收.txt"),(ok?"PASS ":"FAIL ")+message+"\n");Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
