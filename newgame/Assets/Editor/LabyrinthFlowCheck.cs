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
 public static class LabyrinthFlowCheck
 {
        static bool continuous;
        public static void RunContinuous(){continuous=true;try{Tick();}finally{continuous=false;}}

  static bool old;static EnterPlayModeOptions options;static double deadline;static string step;
  static List<string> lines=new List<string>();static string Output=>Path.GetFullPath("../Doc/验证报告/迷宫至外壁");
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
   step=g.Map.MapName+" defeat "+a.Type;
   for(int i=0;i<20000&&a.Alive&&a.life>0;i++){g.StepWorld();g.Heal(999);if((a.bits&32)!=0)a.Hit(4);g.ResolvePendingEvent();if(g.Script.Active)break;}
   Check(!a.Alive||a.life<=0||g.Script.Active,"Damage during AI openings failed");FinishEvent(g,answer);
  }
  static void BossProbeAndKill(OpeningGame g,int type,string name,bool answer=true)
  {
   step=name;var boss=g.Boss;Check(boss!=null&&(type<0?boss.IsStageBoss:boss.Type==type),"Boss missing");int initial=boss.life;
   var phases=new HashSet<int>();int spawns=g.Actors.Count;g.Player.X=boss.x-48*512;g.Player.Y=boss.y;
   for(int i=0;i<(name=="Sisters"?1500:500);i++){
    if(boss.IsStageBoss)g.StepWorld();else boss.Step(g.Player,g.Map.Data);
    phases.Add(boss.act_no);
   }
   Check(phases.Count>=3,"AI did not progress");g.Heal(999);if(name=="Omega"){for(int t=0;t<500&&boss.act_no!=60;t++)g.StepWorld();}Snap(g,name);
   if(boss.IsStageBoss)
   {
    // Opening windows are exercised by the source AI; wait until a shootable component is available.
    for(int guard=0;guard<30000&&boss.life>0;guard++)
    {
     g.StepWorld();g.Heal(999);var target=g.Map.Stage.boss==4?g.BossParts[11]:g.BossParts.FirstOrDefault(a=>a.Alive&&(a.bits&32)!=0);
     if(target!=null&&(target.bits&32)!=0)target.Hit(4);
     g.Combat.Tick();g.ResolvePendingEvent();if(g.Script.Active)break;
    }
    Check(boss.life==0,"Stage boss weak-point damage/death");FinishEvent(g,answer);
   }
   else Kill(g,boss,answer);
   lines.Add("PASS "+name+" initial HP "+initial+", source AI states "+string.Join(",",phases)+", vulnerable-component damage and original post-battle event.");
  }
  static void Tick()
  {
   if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Startup timeout");return;}
   EditorApplication.update-=Tick;Directory.CreateDirectory(Output);
   try{
    var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);
    if(!continuous){g.Flags.UnionWith(new[]{623,201,324,120,103});g.Teleports[1]=6001;g.GiveWeapon(2,0);g.GiveWeapon(5,20);g.GiveWeapon(9,0);g.AddMaxHealth(496);g.Enter("MazeI",5,5);}
    Talk(g,402);Check(g.Flags.Contains(641),"Labyrinth switch");Talk(g,202);Check(g.Map.MapName=="MazeH","MazeH");Talk(g,101);
    Talk(g,102);Talk(g,300);Talk(g,320);Check(g.Items.Contains(17),"Clinic key");Talk(g,100);Talk(g,103);Talk(g,200);BossProbeAndKill(g,160,"PuuBlack");Check(g.Items.Contains(16)&&!g.Flags.Contains(710),"Clinic victory");Talk(g,100);Talk(g,102);Talk(g,300);Talk(g,320);Check(g.Flags.Contains(760),"Curly recovering");Talk(g,100);
    Touch(g,301);Touch(g,302);BossProbeAndKill(g,-1,"MonsterX");Check(g.Flags.Contains(680),"Monster X aftermath");
    Talk(g,110);Check(g.Map.MapName=="MazeB","Booster room");if(continuous)ContinuousCampaignCheck.BoosterBranch(g);Talk(g,110);Check(g.Map.MapName=="MazeS","Boulder room");Talk(g,300);Talk(g,320);BossProbeAndKill(g,169,"BalrogMissiles");Check(g.Flags.Contains(764)&&g.Flags.Contains(765),"Boulder moved");int missileCapacity=g.Weapons.First(w=>w.id==5).capacity;Talk(g,200);Check(g.HasWeapon(10)&&!g.HasWeapon(5)&&g.Weapons.Find(w=>w.id==10).capacity==missileCapacity,"Super missile replacement");Talk(g,110);Check(g.Map.MapName=="MazeM","MazeM");Check(g.Actors.Exists(a=>a.Type==180),"Curly companion");
    Talk(g,330);Check(g.Flags.Contains(782),"MazeM switch");Talk(g,110);Talk(g,110);Check(g.Map.MapName=="Almond","Core arrival");
    Talk(g,200);Kill(g,g.Actors.First(a=>a.Event==340));Talk(g,200);Talk(g,210);Touch(g,350);if(!continuous||ContinuousCampaignCheck.RescueCurly){Talk(g,240);Check(g.Items.Contains(30),"Tow rope");}Talk(g,450);BossProbeAndKill(g,-1,"Core");Check(g.Flags.Contains(4000),"Core drowning branch armed");
    step="Core oxygen rescue";g.Player.Y=g.WaterY+8192;g.Player.Flags|=256;for(int i=0;i<1000&&!g.Script.Active;i++)g.TickAir();FinishEvent(g);Check(g.Items.Contains(21)&&(g.Equipment&16)!=0&&g.Flags.Contains(159),"Air tank and ruined-world flags");if(!continuous||ContinuousCampaignCheck.RescueCurly){Talk(g,306);Check(g.Flags.Contains(835)&&g.Flags.Contains(836),"Curly tied to player");}Talk(g,100);Talk(g,121);Check(g.Map.MapName=="River","Waterway");
    if(!continuous||ContinuousCampaignCheck.RescueCurly){Talk(g,120);Check(g.Map.MapName=="Pixel","Waterway cabin");Talk(g,250);Talk(g,200);Talk(g,221);Talk(g,250);Talk(g,250);Talk(g,250,false);Check(g.Flags.Contains(1444)&&g.Flags.Contains(836),"Curly drained and retrieved");Talk(g,100);}Touch(g,110);Check(g.MovementMode==1,"Underwater controls");BossProbeAndKill(g,-1,"Ironhead");Check(g.Map.MapName=="Pool"&&g.MovementMode==0,"Ironhead return to reservoir");
    Talk(g,100);Check(g.Map.MapName=="Mimi","Return village");Talk(g,100);Check(g.Map.MapName=="Pens1","Arthur house");if(!continuous||!ContinuousCampaignCheck.StandardRoute){Touch(g,651);Check(g.Items.Contains(23)&&g.Teleports.ContainsKey(4),"Booster 2.0 and Labyrinth teleport");}else Check(g.Items.Contains(18)&&!g.Items.Contains(23),"Booster 0.8 branch");Talk(g,500);Check(g.SelectTeleport(1),"Egg corridor teleport");FinishEvent(g);Check(g.Map.MapName=="Eggs2","Ruined corridor selected by original flag");Talk(g,101);Check(g.Map.MapName=="EggR2","Ruined observation room");Talk(g,302);Touch(g,304);BossProbeAndKill(g,-1,"Sisters");Check(!g.Flags.Contains(921),"Sisters exit unlocked");Talk(g,100);
    Talk(g,108);Check(g.Map.MapName=="EggX2","Ruined egg00");if(continuous)ContinuousCampaignCheck.KazumaBranch(g);Talk(g,500,false);Check(g.Flags.Contains(940),"Kazuma refuses escape branch opens outer wall");Talk(g,110);Check(g.Map.MapName=="Oside","Outer wall arrival");Snap(g,"OuterWall");
    var save=g.Snapshot();string file=Path.Combine(Output,"isolated-save.json");OpeningSave.Write(file,save);g.Restart();g.Restore(OpeningSave.Read(file));File.Delete(file);Check(g.HasWeapon(10)&&g.Flags.Contains(940)&&g.Items.Contains(21),"Post-Core save roundtrip");
    Finish(true,"LABYRINTH_OK: source events/AI integration with controlled trigger positions and increased HP. Not a complete human keyboard traversal or frame parity test.");
   }catch(Exception e){Finish(false,step+"\n"+e);}
  }
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;Directory.CreateDirectory(Output);lines.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Path.Combine(Output,"验收.txt"),lines);if(continuous){if(!ok)throw new Exception(message);return;}EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
