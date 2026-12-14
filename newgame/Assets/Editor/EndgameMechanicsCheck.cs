using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class EndgameMechanicsCheck
 {
  static bool old;static EnterPlayModeOptions options;static double deadline;static string step;
  public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Check(bool value,string reason){if(!value)throw new Exception(step+": "+reason);}
  static void Tick()
  {
   if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Timeout");return;}EditorApplication.update-=Tick;
   try{
    var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);g.AddMaxHealth(197);
    foreach(string map in new[]{"Oside","Itoh","Cent","Jail1","Momo","Lounge","CentW","Jail2","Blcny1","Priso1","Priso2","Ring1","Ring2","Ring3","Little","Blcny2","Prefa2","Hell1","Hell2","Hell3","Mapi","Hell4","Hell42","Statue","Ballo1","Ostep","Ballo2"}){
     step="NPC lifecycle "+map;g.Enter(map,5,5);for(int t=0;t<200;t++)g.StepWorld();Check(g.Actors.Where(a=>a.Alive&&a.Type>0).All(a=>a.Supported&&a.Renderer!=null),"Unsupported placed actor");
    }
    for(int level=1;level<=3;level++){
     step="Nemesis level "+level;g.Enter("Start",10,8);g.Heal(999);g.GiveWeapon(12,0);g.SelectWeapon(12);g.WeaponLevel=level;Check(g.Combat.Fire(2),"Cannot fire");bool moved=false,visible=false;
     for(int t=0;t<250;t++){g.Combat.Tick();moved|=g.Combat.Shots.Any(s=>s.X!=10*8192+6*512);visible|=g.Combat.Shots.Any(s=>s.Renderer.enabled&&s.Renderer.sprite!=null);}Check(moved&&visible&&g.Combat.Shots.Count==0,"Projectile movement/visual/expiry");
    }
    step="Heavy Press projectile damage";g.Enter("Hell3",10,10);g.StepWorld();g.SetBossAction(100);g.StepWorld();var weak=g.BossParts[3];int hp=g.BossParts[0].life;Check((weak.bits&32)!=0,"Weak point closed");g.Combat.SpawnBullet(34,weak.x,weak.y,1);g.Combat.Tick();Check(g.BossParts[0].life<hp,"Actual Nemesis collision failed to damage shared root");
    step="Carried Curly weapon";g.Enter("Hell2",10,8);var curly=g.SpawnActor(320,g.Player.X,g.Player.Y,0,0,0);g.StepWorld();Check(g.Actors.Any(a=>a.Type==321),"Carried gun missing");g.ShotPressed=true;for(int i=0;i<12;i++)g.StepWorld();Check(g.Combat.Shots.Any(s=>s.Code==43),"Curly shot missing");g.Combat.Tick();Check(g.Combat.Shots.Any(s=>s.Code==43&&s.Renderer.sprite!=null),"Curly shot not rendered");g.ShotPressed=false;
    step="Original spike tile collision";g.Enter("Priso2",5,5);bool spike=false;for(int y=0;y<g.Map.Data.Height&&!spike;y++)for(int x=0;x<g.Map.Data.Width&&!spike;x++)if(g.Map.Data.Attribute(x,y)==0x42){g.Player.Place(x,y);g.Player.Tick(g.Map.Data,false,false,false,false);Check((g.Player.Flags&0x400)!=0,"Spike damage flag missing");spike=true;}Check(spike,"Fixture contains no spike");
    step="Original route gates";g.Flags.Remove(1393);g.Enter("Blcny2",79,73);Check(g.Actors.Any(a=>a.Event==120)&&!g.Actors.Any(a=>a.Event==121),"Secret entry available without rescue");g.StartEvent(120);for(int t=0;t<100&&g.Script.Active;t++){if(g.DialogueOpen)g.Answer(true);g.StepScriptFrame();}Check(g.Map.MapName=="Blcny2"&&!g.Script.Active,"Locked door transferred player");g.Flags.Add(1030);g.Items.Remove(23);g.Enter("Cent",10,10);g.StartEvent(150);for(int t=0;t<100&&g.Script.Active;t++){if(g.DialogueOpen)g.Answer(true);g.StepScriptFrame();}Check(g.Map.MapName=="Priso1","Ordinary last cave route");
    step="Timer/item save roundtrip";g.Enter("Cent",72,77);g.Heal(999);g.Items.Add(39);g.Flags.Add(1046);g.TrialTicks=1234;g.Equipment|=256;var data=g.Snapshot();string save=Path.Combine(Path.GetTempPath(),"endgame-save-check.json");OpeningSave.Write(save,data);g.Restore(OpeningSave.Read(save));Check(g.Items.Contains(39)&&g.Flags.Contains(1046)&&g.TrialTicks==1234&&g.HasWeapon(12),"Endgame save lost state");File.Delete(save);g.StepWorld();Check(g.TrialTicks==1235,"Counter tick");
    Finish(true,"ENDGAME_MECHANICS_OK: 27 map NPC lifecycle checks; Nemesis tiers 1-3; real projectile collision on Heavy Press shared weak point; carried Curly gun and shot; original spike tile collision; timer/items/flags/Nemesis save roundtrip. Controlled fixtures, not frame-perfect comparison.");
   }catch(Exception e){Finish(false,step+"\n"+e);}
  }
  static void Finish(bool ok,string text){EditorApplication.update-=Tick;string dir=Path.GetFullPath("../Doc/验证报告/外壁至终局");Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"战斗与武器.txt"),(ok?"PASS ":"FAIL ")+text);EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(text);EditorApplication.Exit(ok?0:1);}
 }
}
