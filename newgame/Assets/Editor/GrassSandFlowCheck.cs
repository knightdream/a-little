using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class GrassSandFlowCheck
 {
        static bool continuous;
        public static void RunContinuous(){continuous=true;try{Tick();}finally{continuous=false;}}

  static bool old;static EnterPlayModeOptions options;static double deadline;static string step;
  static List<string> lines=new List<string>();static string Output=>Path.GetFullPath("../Doc/验证报告/草原与沙区");
  static void Check(bool b,string reason){if(!b)throw new Exception(step+": "+reason);}
  public static void Run(){lines.Clear();EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+180;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void FinishEvent(OpeningGame g,bool yes=true)
  {
   for(int t=0;t<20000&&(g.Script.Active||g.DialogueOpen);t++){if(g.TeleportMenu)return;if(g.DialogueOpen)g.Answer(yes);g.StepScriptFrame();}
   Check(g.Script.Error==null,"Script "+g.Map.MapName+": "+g.Script.Error);Check(!g.Script.Active&&!g.DialogueOpen,"Event timeout");
  }
  static void Talk(OpeningGame g,int ev,bool yes=true)
  {
   step=g.Map.MapName+" interaction "+ev;
   var a=g.Actors.FirstOrDefault(n=>n.Alive&&n.Event==ev&&((n.bits&8192)!=0||n.Type==126));Check(a!=null,"Missing interactive actor");
   g.Player.X=a.x;g.Player.Y=a.y;g.Player.Flags=8;Check(g.Interact(),"Interact failed");FinishEvent(g,yes);
  }
  static void Touch(OpeningGame g,int ev)
  {
   step=g.Map.MapName+" touch "+ev;var a=g.Actors.First(n=>n.Alive&&n.Event==ev&&(n.bits&256)!=0);
   g.Player.X=a.x;g.Player.Y=a.y;g.StepWorld();g.ResolvePendingEvent();FinishEvent(g);
  }
  static void Snap(OpeningGame g,string name)
  {
   for(int i=0;i<90;i++)g.SendMessage("FollowCamera");g.SendMessage("Draw");g.Map.View.Render();var rt=g.Map.View.targetTexture;RenderTexture.active=rt;
   var im=new Texture2D(320,240,TextureFormat.RGB24,false);im.ReadPixels(new Rect(0,0,320,240),0,0);im.Apply();File.WriteAllBytes(Path.Combine(Output,name+".png"),im.EncodeToPNG());RenderTexture.active=null;UnityEngine.Object.Destroy(im);
  }
  static void Kill(OpeningGame g,StageActor a,bool answer=true)
  {
   // Damage check is isolated from the AI phase probe. Uses the real Polar Star projectile collision.
   step=g.Map.MapName+" defeat "+a.Type;g.SelectWeapon(2);g.WeaponLevel=3;
   for(int i=0;i<1000&&a.Alive&&a.life>0;i++)
   {
    g.Player.X=a.x;g.Player.Y=a.y;g.Player.Direction=2;
    g.Combat.Fire(2);for(int t=0;t<18;t++)g.Combat.Tick();
   }
   Check(!a.Alive||a.life<=0||g.Script.Active,"Projectile defeat failed");FinishEvent(g,answer);
  }
  static void BossProbeAndKill(OpeningGame g,int type,string name,bool answer=true)
  {
   step=name;var boss=g.Boss;Check(boss!=null&&(type<0?boss.IsStageBoss:boss.Type==type),"Boss missing");int initial=boss.life;
   var phases=new HashSet<int>();int spawns=g.Actors.Count;g.Player.X=boss.x-48*512;g.Player.Y=boss.y;
   for(int i=0;i<500;i++){
    if(boss.IsStageBoss)g.StepWorld();else boss.Step(g.Player,g.Map.Data);
    phases.Add(boss.act_no);
   }
   Check(phases.Count>=3,"AI did not progress");g.Heal(999);if(name=="Omega"){for(int t=0;t<500&&boss.act_no!=60;t++)g.StepWorld();}Snap(g,name);
   if(boss.IsStageBoss)
   {
    // Opening windows are exercised by the source AI; wait until a shootable component is available.
    for(int guard=0;guard<30000&&boss.life>0;guard++)
    {
     g.StepWorld();g.Heal(999);var target=g.BossParts.FirstOrDefault(a=>a.Alive&&(a.bits&32)!=0);
     if(target!=null){g.Player.X=target.x;g.Player.Y=target.y;g.Player.Direction=2;g.Combat.Fire(2);}
     g.Combat.Tick();g.ResolvePendingEvent();if(g.Script.Active)break;
    }
    Check(boss.life==0,"Stage boss weak-point damage/death");FinishEvent(g,answer);
   }
   else Kill(g,boss,answer);
   lines.Add("PASS "+name+" initial HP "+initial+", source AI states "+string.Join(",",phases)+", projectile defeat and original post-battle event.");
  }
  static void Tick()
  {
   if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Startup timeout");return;}
   EditorApplication.update-=Tick;Directory.CreateDirectory(Output);
   try{
    var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);
    // Fixture begins at the previous milestone, after the Egg 00 conversation.
    if(!continuous){g.Flags.UnionWith(new[]{120,154,155,329,324,360,390,327,301,302,320,321});g.GiveWeapon(2,0);g.AddMaxHealth(197);g.Enter("Pens1",17,8);}
    Talk(g,102);Check(g.Map.MapName=="Mimi"&&!g.Flags.Contains(155),"Return-village scene");Talk(g,600);Check(g.Teleports.ContainsKey(2),"Grasstown permission");Talk(g,100);Talk(g,500);Check(g.SelectTeleport(2),"Grasstown selection");FinishEvent(g);Check(g.Map.MapName=="Weed","Grasstown arrival");
    Talk(g,200);Touch(g,502);Talk(g,101);Talk(g,500);Check(g.HasWeapon(3),"Fireball reward");Talk(g,100);
    Talk(g,103);Talk(g,200);Check(g.Flags.Contains(261),"Jelly quest");Talk(g,100);
    var jelly=g.Actors.First(a=>a.Type==94);for(int i=0;i<20;i++)jelly.Step(g.Player,g.Map.Data);Kill(g,jelly);Talk(g,202);Check(g.Items.Contains(8),"Jelly juice");
    Talk(g,103);Talk(g,200);Check(g.Map.MapName=="Weed"&&g.Flags.Contains(213)&&!g.Items.Contains(8),"Chaco fireplace gate");
    Talk(g,220);Talk(g,230);Check(g.Items.Contains(9),"Rusty key");Talk(g,220);Check(g.Flags.Contains(216),"Rusty door inspected");Talk(g,104);Check(g.Map.MapName=="Malco","Power room key");Talk(g,200);BossProbeAndKill(g,36,"动力室Balrog");Check(g.Flags.Contains(482)&&!g.Flags.Contains(480),"Power room victory");
    Talk(g,300);Check(g.Flags.Contains(484),"Malco bomb quest");Talk(g,100);Talk(g,230);Check(g.Items.Contains(10),"Gum key");Talk(g,109);Talk(g,200);BossProbeAndKill(g,-1,"Balfrog");Check(g.Items.Contains(11)&&!g.Flags.Contains(500),"Gum reward and unlocked exit");Talk(g,100);
    // Repeatable jelly is acquired through enemy death, not inserted into inventory.
    jelly=g.Actors.First(a=>a.Type==94);for(int i=0;i<20;i++)jelly.Step(g.Player,g.Map.Data);Kill(g,jelly);Talk(g,202);
    Talk(g,101);Talk(g,300);Check(g.Items.Contains(12),"Charcoal");Talk(g,100);
    jelly=g.Actors.First(a=>a.Type==94);for(int i=0;i<20;i++)jelly.Step(g.Player,g.Map.Data);Kill(g,jelly);Talk(g,202);
    Talk(g,104);Talk(g,303);Check(g.Items.Contains(13)&&!g.Items.Contains(8)&&!g.Items.Contains(11)&&!g.Items.Contains(12),"Bomb ingredients consumed");Talk(g,100);Talk(g,220);Check(g.Map.MapName=="Shelt"&&g.Flags.Contains(525),"Kazuma rescue");Talk(g,100);Check(g.Map.MapName=="Weed"&&g.Flags.Contains(219),"Scooter scene");Talk(g,100);Check(g.Map.MapName=="Pens1"&&g.Flags.Contains(156),"Return and reunion");Talk(g,625);Check(g.Teleports.ContainsKey(3),"Sand Zone permission");
    lines.Add("PASS original village -> Grasstown quest chain; keys, fire, jelly, three-material bomb, Kazuma/Booster rescue and Sand Zone permission.");
    Talk(g,500);Check(g.SelectTeleport(3),"Sand selection");FinishEvent(g);Talk(g,101);Touch(g,300);BossProbeAndKill(g,118,"Curly",false);Check(g.Flags.Contains(562)&&g.HasPolarStar,"Curly reconciliation/refuse trade");
    Talk(g,200);Check(g.Flags.Contains(564),"Puppy quest hint");Talk(g,101);Talk(g,400);Check(g.Items.Contains(14),"First puppy");Talk(g,100);Talk(g,100);Touch(g,200);BossProbeAndKill(g,-1,"Omega");Check(g.Flags.Contains(272),"Omega trigger persisted");Touch(g,220);Check(g.Flags.Contains(273),"Sunstones moved");
    Talk(g,103);Talk(g,200);Check(g.Flags.Contains(590)&&!g.Items.Contains(14),"First puppy delivered");Talk(g,100);
    Talk(g,401);Talk(g,103);Talk(g,200);Check(g.Flags.Contains(591),"Second puppy");Talk(g,100);
    Talk(g,402);Talk(g,103);Talk(g,200);Check(g.Flags.Contains(592),"Third puppy");Talk(g,100);
    Talk(g,104);Talk(g,400);Talk(g,100);Talk(g,103);Talk(g,200);Check(g.Flags.Contains(593),"Fourth puppy");Talk(g,100);
    Talk(g,412);Touch(g,340);Check(g.Flags.Contains(280),"Fifth puppy story gate");Talk(g,103);Check(g.Map.MapName=="Jenka2"&&g.Flags.Contains(278),"Key theft");Talk(g,220);Check(g.Flags.Contains(594)&&g.Items.Contains(15),"Final puppy and life pot");Talk(g,100);Talk(g,230);Check(g.Map.MapName=="Gard","Storehouse entry");BossProbeAndKill(g,140,"狂暴Toroko");Check(g.Flags.Contains(623),"Toroko aftermath");Talk(g,505);Talk(g,505);Check(g.HasWeapon(9)&&!g.Flags.Contains(621),"King's Blade and exit");
    lines.Add("PASS Sand Zone: Curly battle/reconciliation, Omega and Sunstones, all five original puppy locations, stolen key, Toroko and King's Blade.");
    var save=g.Snapshot();string file=Path.Combine(Output,"isolated-save.json");OpeningSave.Write(file,save);g.Restart();g.Restore(OpeningSave.Read(file));File.Delete(file);Check(g.HasWeapon(3)&&g.HasWeapon(9)&&g.Flags.Contains(623)&&g.Teleports.ContainsKey(3),"Save restore");
    Talk(g,100);Check(g.Map.MapName=="MazeI","Original exile to Labyrinth I");
    Finish(true,"GRASS_SAND_OK. Script/AI/projectile integration; trigger positions and combat player position are controlled fixtures, with increased HP. Not a complete human keyboard traversal or frame-for-frame parity test.");
   }catch(Exception e){Finish(false,step+"\n"+e);}
  }
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;Directory.CreateDirectory(Output);lines.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Path.Combine(Output,"验收.txt"),lines);if(continuous){if(!ok)throw new Exception(message);return;}EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
