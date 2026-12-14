using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class ProgressionCombatCheck
 {
  static bool old;static EnterPlayModeOptions options;static double deadline;static string step;
  public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Check(bool value,string reason){if(!value)throw new Exception(step+": "+reason);}
  static void Tick()
  {
   if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Timeout");return;}EditorApplication.update-=Tick;
   try{
    var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);g.AddMaxHealth(197);
    foreach(string map in new[]{"Weed","Santa","Chako","Malco","Frog","Sand","Curly","CurlyS","Jenka1","Jenka2","Dark","Gard","SandE","MazeI"}){
     step="NPC lifecycle "+map;g.Enter(map,5,5);for(int t=0;t<200;t++)g.StepWorld();Check(g.Actors.Where(a=>a.Alive&&a.Type>0).All(a=>a.Renderer!=null),"Missing renderer");
    }
    for(int id=3;id<=9;id++){if(id==6||id==7||id==8)continue;
     for(int level=1;level<=3;level++){
      step="Weapon "+id+" level "+level;g.Enter("Start",10,8);g.GiveWeapon(id,id==4?100:id==5?10:0);g.SelectWeapon(id);g.WeaponLevel=level;
      int ammo=g.Weapons.First(a=>a.id==id).ammo;Check(g.Combat.Fire(2),"Cannot fire");bool moved=false,visible=false;
      for(int t=0;t<250;t++){g.Combat.Tick();moved|=g.Combat.Shots.Any(s=>s.X!=10*8192+6*512);visible|=g.Combat.Shots.Any(s=>s.Renderer.enabled&&s.Renderer.sprite!=null);}
      Check(moved&&visible,"No movement/visual");Check(g.Combat.Shots.Count==0,"Projectile leak");if(ammo>0)Check(g.Weapons.First(a=>a.id==id).ammo==ammo-1,"Ammo not consumed");
     }
    }
    step="Balfrog late phase";g.Enter("Frog",10,13);g.SetBossAction(10);g.StepWorld();g.SetBossAction(120);bool leap=false,smallFrog=false,bigFrog=false;
    for(int t=0;t<400;t++){g.StepWorld();g.Heal(999);leap|=g.BossParts[0].act_no==124;smallFrog|=g.Actors.Any(n=>n.Type==110);bigFrog|=g.Actors.Any(n=>n.Type==104);}Check(leap&&smallFrog&&bigFrog,"Leap/add spawn phases");
    step="Omega low-life phase";g.Enter("Sand",219,12);g.BossParts[0].life=200;g.SetBossAction(20);bool jump=false;
    for(int t=0;t<600;t++){g.StepWorld();g.Heal(999);jump|=g.BossParts[0].act_no==140;}Check(jump,"Low-life jump phase");
    step="Machine gun recoil/refill";g.SelectWeapon(4);g.WeaponLevel=3;g.Player.VY=512;g.Combat.Fire(3);Check(g.Player.VY<0,"No downward recoil");g.RefillWeapons();Check(g.Weapons.All(w=>w.ammo==w.capacity),"Ammo refill");
    step="Curly weapon trade";g.Enter("Curly",12,9);g.GiveWeapon(2,0);g.SelectWeapon(2);g.StartEvent(515);
    for(int t=0;t<3000&&(g.Script.Active||g.DialogueOpen);t++){if(g.DialogueOpen)g.Answer(true);g.StepScriptFrame();}
    Check(g.Script.Error==null&&!g.HasPolarStar&&g.SelectedWeapon==4&&g.HasWeapon(4),"TAM exchange failed");
    step="NPC parent lifecycle";g.Enter("Sand",100,10);var a=g.SpawnActor(54,100*8192,10*8192,0,0,0);g.StepWorld();Check(g.Actors.Any(n=>n.pNpc==a),"Skullstep child missing");a.Remove();for(int t=0;t<10;t++)g.StepWorld();Check(!g.Actors.Any(n=>n.Alive&&n.pNpc==a),"Orphan child");
    step="Spawn capacity reuse";g.Enter("Start",10,8);for(int i=0;i<600;i++){var smoke=g.SpawnActor(4,10*8192,8*8192,0,0,0);Check(smoke!=null,"Exhausted retired actor slots");smoke.Remove();g.StepWorld();}
    Finish(true,"PROGRESSION_COMBAT_OK: 14 stage actor lifecycle checks; Fireball/Machine Gun/Missile/Blade levels 1-3 motion, visible frames, expiry and ammunition; level-3 machine-gun recoil; refill; attached actor retirement; more than 512 sequential spawns. Original movement functions with adapted collision, not exact CSE2 bullet collision parity.");
   }catch(Exception e){Finish(false,step+"\n"+e);}
  }
  static void Finish(bool ok,string text){EditorApplication.update-=Tick;string dir=Path.GetFullPath("../Doc/验证报告/草原与沙区");Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"战斗与武器.txt"),(ok?"PASS ":"FAIL ")+text);EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(text);EditorApplication.Exit(ok?0:1);}
 }
}
