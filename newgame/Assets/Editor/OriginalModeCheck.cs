using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class OriginalModeCheck
 {
  static bool old;static EnterPlayModeOptions options;static double deadline;
  static string Output=>Path.GetFullPath("../Doc/验证报告/第八阶段连续流程");
  static void Check(bool b,string m){if(!b)throw new Exception(m);}
  public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static string Trace(OpeningGame g,bool sprint){var b=new StringBuilder("tick,x,y,vx,vy,flags,stamina\n");for(int i=0;i<180;i++){g.TickPlayer(i>=90,i<90,i%60<20,i%60==0,false,false,sprint);b.AppendLine(i+","+g.Player.X+","+g.Player.Y+","+g.Player.VX+","+g.Player.VY+","+g.Player.Flags+","+g.Stamina);}return b.ToString();}
  static void Tick(){if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Timeout");return;}EditorApplication.update-=Tick;Directory.CreateDirectory(Output);try{
   var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();g.SendMessage("OnApplicationFocus",false);Check(!g.ExtendedMovement,"Default must be original");g.StartNewGame(false);string originalPath=g.SavePath;var original=g.Snapshot();
   string noShift=Trace(g,false);g.Restore(original);string shift=Trace(g,true);Check(noShift==shift&&g.Stamina==150,"Shift changed original physics");File.WriteAllText(Path.Combine(Output,"original-no-shift.csv"),noShift);File.WriteAllText(Path.Combine(Output,"original-shift.csv"),shift);
   g.StartNewGame(true);Check(g.SavePath!=originalPath,"Mode save slots not isolated");string extendedPath=g.SavePath;for(int i=0;i<20;i++){g.Player.Flags=8;g.TickPlayer(false,true,false,false,false,false,true);}Check(g.Stamina==130,"Extension stamina not consumed");var extended=g.Snapshot();string temp=Path.Combine(Output,"mode-roundtrip.json");OpeningSave.Write(temp,extended);g.StartNewGame(false);g.Restore(OpeningSave.Read(temp));Check(g.ExtendedMovement&&g.SavePath==extendedPath&&g.Stamina==130,"Extension restore");g.Restore(original);Check(!g.ExtendedMovement&&g.SavePath==originalPath&&g.Stamina==150,"Original restore");
   extended.version=1;g.Restore(extended);Check(g.ExtendedMovement&&g.Stamina==130,"Legacy v1 migration changed old movement");g.StartNewGame(false);Check(g.Flags.Count==0&&g.Items.Count==0&&!g.HasPolarStar,"Mode change leaked quest state");File.Delete(temp);
   Finish(true,"ORIGINAL_MODE_OK: default original; identical 180-tick traces with/without Shift; extended sprint consumption; separate save paths; v2 mode/stamina roundtrip; legacy v1 remains extended; new-game mode switch clears quests. This proves extension isolation, not CSE2 frame-perfect physics.");
  }catch(Exception e){Finish(false,e.ToString());}}
  static void Finish(bool ok,string text){Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"原版模式.txt"),(ok?"PASS ":"FAIL ")+text);EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(text);EditorApplication.Exit(ok?0:1);}
 }
}
