using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class LabyrinthMechanicsCheck
 {
  static bool old;static EnterPlayModeOptions options;static double deadline;static string step;
  public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Check(bool value,string reason){if(!value)throw new Exception(step+": "+reason);}
  static void Tick()
  {
   if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Timeout");return;}EditorApplication.update-=Tick;
   try{
    var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);g.AddMaxHealth(197);
    foreach(string map in new[]{"MazeI","MazeH","MazeW","MazeO","MazeD","MazeA","MazeB","MazeS","MazeM","Drain","Almond","River","Pixel","Stream","Eggs2","Cthu2","EggR2","EggX2","Oside","EgEnd2"}){
     step="NPC lifecycle "+map;g.Enter(map,5,5);for(int t=0;t<200;t++)g.StepWorld();Check(g.Actors.Where(a=>a.Alive&&a.Type>0).All(a=>a.Renderer!=null),"Missing renderer");
    }
    foreach(int id in new[]{1,10}){
     for(int level=1;level<=3;level++){
      step="Weapon "+id+" level "+level;g.Enter("Start",10,8);g.GiveWeapon(id,id==4?100:id==10?10:0);g.SelectWeapon(id);g.WeaponLevel=level;
      int ammo=g.Weapons.First(a=>a.id==id).ammo;Check(g.Combat.Fire(2),"Cannot fire");bool moved=false,visible=false;
      for(int t=0;t<250;t++){g.Combat.Tick();moved|=g.Combat.Shots.Any(s=>s.X!=10*8192+6*512);visible|=g.Combat.Shots.Any(s=>s.Renderer.enabled&&s.Renderer.sprite!=null);}
      Check(moved&&visible,"No movement/visual");Check(g.Combat.Shots.Count==0,"Projectile leak");if(ammo>0)Check(g.Weapons.First(a=>a.id==id).ammo==ammo-1,"Ammo not consumed");
     }
    }
    step="Weapon experience";g.SelectedWeapon=1;Check(g.ExperienceThreshold(1)==30&&g.ExperienceThreshold(3)==16,"Snake thresholds");g.SelectedWeapon=10;Check(g.ExperienceThreshold(2)==60,"Super missile thresholds");
    step="Missile trade ammunition";g.TakeWeapon(10);g.GiveWeapon(5,20);g.Weapons.First(w=>w.id==5).ammo=7;Check(g.TradeWeapon(5,10,0)&&g.Weapons.First(w=>w.id==10).ammo==7,"Trade refilled spent ammunition");
    step="Independent Monster X turret health";g.Enter("MazeW",130,13);g.SetBossAction(1);g.StepWorld();var turret=g.BossParts[3];turret.bits|=32;int rootHp=g.BossParts[0].life,hp=turret.life;turret.Hit(4);Check(turret.life==hp-4&&g.BossParts[0].life==rootHp,"Turret incorrectly damages main body");
    step="Shared Core weak-point health";g.Enter("Almond",50,15);g.SetBossAction(210);g.StepWorld();var weak=g.BossParts[11];rootHp=g.BossParts[0].life;weak.Hit(4);Check(g.BossParts[0].life==rootHp-4,"Core damage not forwarded");
    step="Underwater movement";g.Enter("Stream",30,8);g.MovementMode=1;int x=g.Player.X,y=g.Player.Y;for(int i=0;i<8;i++)g.TickPlayer(true,false,false,false,true,false);Check(g.Player.X<x&&g.Player.Y<y&&Math.Abs(g.Player.VX)<=780,"Stream diagonal steering");
    step="Booster 2.0";g.Enter("Almond",50,10);g.Equipment=32;g.Player.Flags=0;x=g.Player.X;g.TickPlayer(false,true,true,true,false,false);Check(g.Player.X>x&&g.Player.BoostFuel==49,"Air dash");g.TickPlayer(false,false,false,false,false,false);Check(g.Player.BoostDirection==-1,"Release cancel");
    step="Curly armed companion";g.Flags.Remove(780);g.Flags.Add(781);g.Enter("MazeM",8,5);var curly=g.Actors.First(a=>a.Type==180);curly.Animate(20,2);g.StepWorld();Check(g.Actors.Any(a=>a.pNpc==curly&&a.Type==181),"Machinegun attachment");curly.count2=10;for(int i=0;i<8;i++)g.StepWorld();Check(g.Combat.Shots.Any(s=>s.Code==12),"Curly did not fire");
    step="Air tank";g.Equipment=16;g.Player.Flags|=256;for(int i=0;i<1200;i++)g.TickAir();Check(g.Air==1000,"Air tank does not prevent drowning");
    Finish(true,"LABYRINTH_MECHANICS_OK: 20 map lifecycle checks; Snake/Super Missile tiers 1-3 movement, visible sprites, expiry and ammunition; independent/shared boss HP; stream steering; booster activation; Curly gun attachment/fire; air tank. Collision and booster handling remain adapted, not frame-perfect parity.");
   }catch(Exception e){Finish(false,step+"\n"+e);}
  }
  static void Finish(bool ok,string text){EditorApplication.update-=Tick;string dir=Path.GetFullPath("../Doc/验证报告/迷宫至外壁");Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,"战斗与武器.txt"),(ok?"PASS ":"FAIL ")+text);EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(text);EditorApplication.Exit(ok?0:1);}
 }
}
