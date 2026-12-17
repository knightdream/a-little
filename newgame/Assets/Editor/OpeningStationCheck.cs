using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class OpeningStationCheck
 {
  static double deadline;static bool old;static EnterPlayModeOptions options;
  public static void Run(){EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+60;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Check(bool ok,string why){if(!ok)throw new Exception(why);}
  static void Tick()
  {
   if(!EditorApplication.isPlaying||Time.time<2){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Timeout");return;}
   string temp=Path.Combine(Path.GetTempPath(),"opening-save-check-"+Guid.NewGuid()+".json");
   try
   {
    var game=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(game!=null&&(game.IntroActive||game.Flow==GameFlow.Title))game.StartNewGame(false);Check(game!=null,"Missing game");
    Check(game.Stations.Count==2,"Station count");
    Check(game.Stations[0].Type==16&&game.Stations[0].X==15&&game.Stations[0].Y==7,"Save position");
    Check(game.Stations[1].Type==17&&game.Stations[1].X==14&&game.Stations[1].Y==7,"Refill position");
    var station=game.Stations[0];var initial=station.Renderer.sprite;for(int i=0;i<3;i++)station.Step();Check(station.Renderer.sprite!=initial,"Save animation");
    game.Player.Place(14,7);game.Player.Flags=8;game.Damage(2);Check(game.Health==1,"Damage setup");
    Check(game.Interact()&&game.Health==3&&game.Script.Visible,"Refill interaction");
    for(int i=0;i<500&&!game.DialogueOpen;i++)game.StepScriptFrame();
    Check(game.DialogueOpen&&game.Script.Message.Contains("体力得到了回复"),"refill prompt");
    game.Answer(true);game.StepScriptFrame();Check(!game.DialogueOpen,"Dismiss refill");
    game.Player.Place(15,7);game.Player.Flags=8;Check(game.Interact()&&game.Script.Visible,"Save interaction");
    for(int i=0;i<500&&!game.DialogueOpen;i++)game.StepScriptFrame();
    Check(game.Script.ChoicePending,"Save question");game.Answer(false);game.StepScriptFrame();Check(!game.DialogueOpen,"Cancel save");
    var snapshot=game.Snapshot();OpeningSave.Write(temp,snapshot);OpeningSave.Write(temp,snapshot); // overwrite path exercised
    game.Enter("Cave",37,11);game.Damage(1);game.Restore(OpeningSave.Read(temp));
    Check(game.Map.MapName=="Start"&&game.Player.X==15*8192&&game.Player.Y==7*8192&&game.Health==3,"Save restore");
    game.StartNewGame(true); // Sprint is an explicit extension, never the original baseline.
    for(int i=0;i<20;i++){game.Player.Flags=8;game.TickPlayer(false,true,false,false,false,false,true);}
    Check(game.Stamina==OpeningGame.MaxStamina-20,"Sprint stamina consumption");
    var tired=game.Snapshot();
    game.Player.Flags=8;game.TickPlayer(false,false,false,false,false,false);
    Check(game.Stamina==OpeningGame.MaxStamina-19,"Rest recovers stamina");
    OpeningSave.Write(temp,tired);game.Restore(OpeningSave.Read(temp));
    Check(game.Stamina==OpeningGame.MaxStamina-20,"Saved stamina restore");
    game.Restore(snapshot);
    game.Damage(2);Check(game.Health==1&&game.LowHealth,"Starting HP warning");game.Restore(snapshot);
    game.AddMaxHealth(9);game.Damage(game.Health-1);
    Check(game.LowHealth,"Low health warning missing after damage");
    game.Heal(game.MaxHealth);Check(!game.LowHealth,"Low health warning persisted after healing");
    Check(game.WeaponStatus()=="Unarmed","Unexpected initial weapon");
    game.GiveWeapon(5,2);game.SelectWeapon(5);
    Check(game.SpendAmmo()&&game.SpendAmmo()&&!game.SpendAmmo()&&game.WeaponStatus().Contains("Ammo 0 / 2"),"Empty weapon status");
    game.RefillWeapons();Check(game.WeaponStatus().Contains("Ammo 2 / 2"),"Refilled weapon status");
    game.GainExperience(9);Check(game.WeaponExperienceStatus()=="1 XP to level 2","Upgrade remaining XP");
    game.GainExperience(1);game.GainExperience(20);Check(game.WeaponExperienceStatus()=="Max level","Maximum level status");
    game.GiveWeapon(2,0);game.SelectWeapon(2);
    Check(game.WeaponStatus().Contains("Unlimited ammo")&&game.WeaponExperienceStatus()=="10 XP to level 2","Switch weapon status");
    game.Restore(snapshot);
    var invalid=game.Snapshot();
    invalid.items=new[]{789};
    invalid.teleports=new TeleportPermission[]{null};
    try{game.Restore(invalid);throw new Exception("Accepted missing teleport entry");}catch(InvalidDataException){}
    Check(!game.Items.Contains(789),"Rejected restore modified inventory");
    invalid.teleports=new[]{new TeleportPermission{slot=1,ev=100},new TeleportPermission{slot=1,ev=200}};
    try{game.Restore(invalid);throw new Exception("Accepted duplicate teleport slot");}catch(InvalidDataException){}
    File.WriteAllText(temp,"{\"version\":99}");bool rejected=false;try{OpeningSave.Read(temp);}catch(Exception){rejected=true;}Check(rejected,"Invalid save accepted");
    game.Map.View.Render();RenderTexture.active=game.Map.View.targetTexture;var image=new Texture2D(320,240,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,320,240),0,0);image.Apply();
    Directory.CreateDirectory(Path.GetFullPath("../Doc/验证报告"));File.WriteAllBytes(Path.GetFullPath("../Doc/验证报告/起点存档补给.png"),image.EncodeToPNG());RenderTexture.active=null;UnityEngine.Object.Destroy(image);
    Finish(true,"Station positions and save animation; refill and dialogue; save cancellation; isolated save write/replace/read; cross-stage restore; invalid-save rejection. Existing user saves untouched. Full physical keyboard route and save-confirmation button not manually tested.");
   }catch(Exception e){Finish(false,e.ToString());}finally{if(File.Exists(temp))File.Delete(temp);if(File.Exists(temp+".tmp"))File.Delete(temp+".tmp");}
  }
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Directory.CreateDirectory(Path.GetFullPath("../Doc/验证报告"));File.WriteAllText(Path.GetFullPath("../Doc/验证报告/起点存档补给验收.txt"),(ok?"PASS ":"FAIL ")+message);Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
