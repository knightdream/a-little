using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class ContinuousCampaignCheck
 {
  public static bool StandardRoute;
  static bool unrescuedBooster2;
  public static bool RescueCurly=>!StandardRoute&&!unrescuedBooster2;
  static bool old;static EnterPlayModeOptions options;static double deadline;
  static string Output=>Path.GetFullPath("../Doc/验证报告/第八阶段连续流程/"+(StandardRoute?"普通路线":unrescuedBooster2?"推进器2未救援":"救援路线"));
  public static void RunStandard(){StandardRoute=true;unrescuedBooster2=false;Begin();}
  public static void RunUnrescuedBooster2(){StandardRoute=false;unrescuedBooster2=true;Begin();}
  public static void Run(){StandardRoute=false;unrescuedBooster2=false;Begin();}
  static void Begin(){EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+180;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Check(bool b,string m){if(!b)throw new Exception(m);}
  public static void Drain(OpeningGame g,bool yes=true){for(int i=0;i<100000&&(g.Script.Active||g.DialogueOpen);i++){if(g.TeleportMenu)return;if(g.DialogueOpen)g.Answer(yes);g.StepScriptFrame();}Check(g.Script.Error==null&&!g.Script.Active,"Event failed "+g.Map.MapName+" "+g.Script.Error);}
  public static void Talk(OpeningGame g,int ev,bool yes=true){Debug.Log("CHAIN "+g.Map.MapName+" talk "+ev);g.StepWorld();var a=g.Actors.FirstOrDefault(n=>n.Alive&&n.Event==ev&&(n.bits&(8192|256))!=0);Check(a!=null,"Missing talk "+g.Map.MapName+" "+ev);if((a.bits&8192)==0){Trigger(g,ev);return;}g.Player.X=a.x;g.Player.Y=a.y;g.Player.Flags=8;Check(g.Interact(),"No interaction");Drain(g,yes);}
  public static void Trigger(OpeningGame g,int ev){Debug.Log("CHAIN "+g.Map.MapName+" touch "+ev);var a=g.Actors.First(n=>n.Alive&&n.Event==ev&&(n.bits&256)!=0);g.Player.X=a.x;g.Player.Y=a.y;g.StepWorld();g.ResolvePendingEvent();Drain(g);}
  public static void BoosterBranch(OpeningGame g){var a=g.Actors.FirstOrDefault(n=>n.Alive&&n.Event==500&&(n.bits&256)!=0);if(a!=null)Trigger(g,500);if(StandardRoute)Talk(g,501);}
  public static void ToMushroom(OpeningGame g){Talk(g,135);Talk(g,150);Check(g.Map.MapName=="Pens1","Plantation return teleporter");Talk(g,102);Talk(g,104);Talk(g,110);Check(g.Map.MapName=="Mapi","Mushroom access");}
  public static void FromMushroom(OpeningGame g){Talk(g,100);Talk(g,100);Talk(g,100);Talk(g,500);Check(g.SelectTeleport(5),"Plantation permission");Drain(g);Talk(g,100);Check(g.Map.MapName=="Cent","Plantation return");}
  public static void ToBalcony(OpeningGame g){for(int i=0;i<4&&g.Map.MapName!="Blcny2";i++)Talk(g,100);Check(g.Map.MapName=="Blcny2","Escape route");}
  public static void KazumaBranch(OpeningGame g)
  {
   var before=g.Snapshot();
   Talk(g,500,true);Check(g.Flags.Contains(960)&&g.Flags.Contains(940),"Kazuma escape choice");
   Talk(g,110);Check(g.Map.MapName=="Oside","Kazuma outer wall");Talk(g,400);
   Check(g.Flags.Contains(960)&&g.PlayerHidden&&!g.Actors.Any(a=>a.Alive&&(a.Event==400||a.Event==420)),"Kazuma escape staging");
   Check(g.EndingKind==3&&!g.CreditsActive&&g.Sound.Current==26&&!g.Script.Active&&g.Script.Error==null&&g.Script.EndingHold&&g.Script.Message.Contains("The End"),"Kazuma final page missing");
   File.AppendAllText(Path.Combine(Output,"验收.txt"),"PASS Kazuma escape: original choice/outer-wall interaction/escape script, hidden player, end page, track 26 and no credit roll.\n");
   g.Restore(before);Check(g.Map.MapName=="EggX2"&&!g.Flags.Contains(960),"Kazuma branch restore");
  }
  static void Checkpoint(OpeningGame g,string label){Check(!g.ExtendedMovement,"Original mode lost");var s=g.Snapshot();OpeningSave.Write(Path.Combine(Output,label+".json"),s);File.AppendAllText(Path.Combine(Output,"验收.txt"),"PASS "+label+" "+g.Map.MapName+" flags="+g.Flags.Count+" items="+string.Join(",",g.Items.OrderBy(x=>x))+"\n");}
  static void Tick(){if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Startup timeout");return;}EditorApplication.update-=Tick;Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"验收.txt"),"");try{
   var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();g.SendMessage("OnApplicationFocus",false);g.ShowTitle();g.SelectMenuMode(false);g.RequestMenuAction(MenuAction.NewGame);Drain(g);Check(g.Flags.Contains(430)&&g.SeenScenes.Contains(5)&&g.Map.MapName=="Start","Prologue");
   File.AppendAllText(Path.Combine(Output,"验收.txt"),"PASS Title New, Start / Shelt transmission, flag 430, skip flag 5, Start return.\n");
   TravelCombatCheck.RunContinuous();Talk(g,100);Checkpoint(g,"01-opening");
   g.AddMaxHealth(899-g.MaxHealth); // Combat fixture only. No quest flags, items or weapons are inserted.
   VillageFlowCheck.RunContinuous();Checkpoint(g,"02-village");Talk(g,100);Talk(g,103);Talk(g,300);Check(g.HasWeapon(5),"Original missile chest");Talk(g,100);Talk(g,100);Check(g.Map.MapName=="Pens1","Egg corridor return");
   GrassSandFlowCheck.RunContinuous();Checkpoint(g,"03-sand");
   LabyrinthFlowCheck.RunContinuous();Checkpoint(g,"04-outer-wall");
   PlantationFlowCheck.RunContinuous();Check(g.EndingKind==(RescueCurly?2:1)&&g.CreditsActive,"Ending missing");
   Finish(true,"CONTINUOUS_CAMPAIGN_OK: one quest-state lineage from new game through the selected ending route; scripted triggers, controlled positions, HP/experience fixtures and AI damage helpers. NOT physical keyboard traversal or movement parity.");
  }catch(Exception e){Finish(false,e.ToString());}}
  static void Finish(bool ok,string m){File.AppendAllText(Path.Combine(Output,"验收.txt"),(ok?"PASS ":"FAIL ")+m+"\n");EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(m);EditorApplication.Exit(ok?0:1);}
 }
}
