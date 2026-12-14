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
 public static class PlantationFlowCheck
 {
        static bool continuous;
        public static void RunContinuous(){continuous=true;try{Tick();}finally{continuous=false;}}

  static bool old;static EnterPlayModeOptions options;static double deadline;static string step;
  static Queue<bool> answers=new Queue<bool>();
  static List<string> lines=new List<string>();static string Output=>Path.GetFullPath("../Doc/验证报告/外壁至终局");
  static void Check(bool b,string reason){if(!b)throw new Exception(step+": "+reason);}
  public static void Run(){lines.Clear();EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+180;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void FinishEvent(OpeningGame g,bool yes=true)
  {
   for(int t=0;t<100000&&(g.Script.Active||g.DialogueOpen);t++){if(g.TeleportMenu)return;if(g.DialogueOpen)g.Answer(g.Script.ChoicePending&&answers.Count>0?answers.Dequeue():yes);g.StepScriptFrame();}
   Check(g.Script.Error==null,"Script "+g.Map.MapName+": "+g.Script.Error);Check(!g.Script.Active&&!g.DialogueOpen,"Event timeout");
  }
  static void Talk(OpeningGame g,int ev,bool yes=true)
  {
   step=g.Map.MapName+" interaction "+ev;Debug.Log(step);
   var a=g.Actors.FirstOrDefault(n=>n.Alive&&n.Event==ev&&((n.bits&8192)!=0||n.Type==126||(n.bits&256)!=0));Check(a!=null,"Missing interactive actor");
   g.Player.X=a.x;g.Player.Y=a.y;g.Player.Flags=8;if((a.bits&8192)==0&&(a.bits&256)!=0){g.StepWorld();g.ResolvePendingEvent();}else Check(g.Interact(),"Interact failed");FinishEvent(g,yes);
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
   step=name;Debug.Log(step);var boss=g.Boss;Check(boss!=null&&(type<0?boss.IsStageBoss:boss.Type==type),"Boss missing");int initial=boss.life;
   bool emittedPressAttack=false;var phases=new HashSet<int>();int spawns=g.Actors.Count;g.Player.X=boss.x-48*512;g.Player.Y=boss.y;
   for(int i=0;i<800;i++){
    if(boss.IsStageBoss)g.StepWorld();else boss.Step(g.Player,g.Map.Data);
    phases.Add(boss.act_no);emittedPressAttack|=g.Actors.Any(a=>a.Type==325||a.Type==323);
   }
   Check(phases.Count>=2||(name=="HeavyPress"&&boss.act_no==101&&emittedPressAttack),"AI did not progress state="+boss.act_no);g.Heal(999);if(name=="Omega"){for(int t=0;t<500&&boss.act_no!=60;t++)g.StepWorld();}Snap(g,name);
   if(boss.IsStageBoss)
   {
    // Opening windows are exercised by the source AI; wait until a shootable component is available.
    for(int guard=0;guard<30000&&boss.life>0;guard++)
    {
     g.StepWorld();g.Heal(999);var target=g.Map.Stage.boss==7?g.BossParts[11]:g.Actors.FirstOrDefault(a=>a.Alive&&a.Type==342&&(a.bits&32)!=0)??g.BossParts.FirstOrDefault(a=>a.Alive&&(a.bits&32)!=0);
     if(target!=null&&(target.bits&32)!=0)target.Hit(4);
     g.Combat.Tick();g.ResolvePendingEvent();if(g.Script.Active)break;
    }
    Check(boss.life==0,"Stage boss weak-point damage/death state="+boss.act_no+" hp="+boss.life);FinishEvent(g,answer);
   }
   else Kill(g,boss,answer);
   lines.Add("PASS "+name+" initial HP "+initial+", source AI states "+string.Join(",",phases)+", vulnerable-component damage and original post-battle event.");
  }
  static void Tick()
  {
   if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Startup timeout");return;}
   EditorApplication.update-=Tick;Directory.CreateDirectory(Output);
   try{
    var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);if(!continuous){g.AddMaxHealth(896);g.GiveWeapon(2,0);g.GiveWeapon(10,20);g.GiveWeapon(9,0);g.Items.UnionWith(new[]{23,21,30});g.Equipment=48;
    g.Flags.UnionWith(new[]{103,120,159,161,162,201,202,324,623,680,741,744,800,801,830,835,838,940,1042});g.Enter("Oside",4,165);}
    Talk(g,120);Check(g.Map.MapName=="Itoh","Outer wall storehouse");Talk(g,110);Check(g.Map.MapName=="Cent","Plantation arrival");Talk(g,130);Talk(g,250);Talk(g,100);Talk(g,260);Talk(g,265);Check(g.Items.Contains(25),"Teleporter key");Talk(g,135);Talk(g,150);Check(g.Map.MapName=="Jail1"&&g.Items.Contains(26),"Capture and Sue letter");Talk(g,200);Talk(g,200);step="Read Sue letter";Check(g.UseItem(26),"Item script unavailable");FinishEvent(g);Check(g.Flags.Contains(1024),"Letter password");Talk(g,100);Talk(g,120);Check(g.Map.MapName=="Momo","Password hideout");Talk(g,200,false);Check(g.Items.Contains(24)&&(g.Equipment&64)!=0&&!g.Items.Contains(23),"Borrow Booster and Mimiga mask");Talk(g,100);Talk(g,250);Talk(g,415);Check(g.Items.Contains(28),"Broken sprinkler");Talk(g,130);Talk(g,200);Check(g.Items.Contains(29)&&!g.Items.Contains(28),"Sprinkler replacement");Talk(g,100);Talk(g,120);Talk(g,200);Check(g.Flags.Contains(1102),"Rocket battery");Talk(g,100);Talk(g,100);Talk(g,400);Check(g.Items.Contains(27),"Itoh controller");Talk(g,110);Talk(g,120);Talk(g,200);Talk(g,280);Check(g.Flags.Contains(1030),"Rocket ready");Talk(g,100);Talk(g,370);Check(g.Items.Contains(continuous&&ContinuousCampaignCheck.StandardRoute?18:23)&&!g.Items.Contains(24),"Booster returned and mask removed");if(!continuous||ContinuousCampaignCheck.RescueCurly){Talk(g,320);Talk(g,310);Check(g.Flags.Contains(1044),"Curly amnesia quest");if(continuous)ContinuousCampaignCheck.ToMushroom(g);else g.Enter("Mapi",3,8);answers=new Queue<bool>(new[]{true,true,false,true,true,false});Talk(g,400);Check(g.Items.Contains(33),"Mushroom badge choice sequence");Check(g.UseItem(33),"Inspect badge");FinishEvent(g);Check(g.Flags.Contains(1563),"Fake badge revealed");Talk(g,400);BossProbeAndKill(g,313,"MaPignon");Check(g.Items.Contains(34),"Memory mushroom");if(continuous)ContinuousCampaignCheck.FromMushroom(g);else g.Enter("Cent",110,103);Talk(g,320);Talk(g,320);Check(g.Items.Contains(39)&&g.Flags.Contains(1046),"Curly memory and Iron Bond");}Talk(g,480);Snap(g,"PlantationRocket");Talk(g,150);Check(g.Map.MapName==(continuous&&ContinuousCampaignCheck.StandardRoute?"Priso1":"Priso2"),"Last cave branch");if(g.Map.MapName=="Priso2")Check(g.WeaponLevel==1,"Black wind weapon reset");
    if(!continuous||!ContinuousCampaignCheck.StandardRoute){Touch(g,241);BossProbeAndKill(g,276,"RedDemon");Talk(g,251);Check(g.Items.Contains(31),"Red demon reward");}Talk(g,110);Talk(g,110);Check(g.Map.MapName=="Ring1","Throne room");Touch(g,500);BossProbeAndKill(g,247,"Misery");Talk(g,110);Touch(g,500);BossProbeAndKill(g,263,"Doctor");BossProbeAndKill(g,267,"MuscleDoctor");Talk(g,110);Touch(g,441);Touch(g,500);BossProbeAndKill(g,-1,"UndeadCore");Check(g.Flags.Contains(1341),"Core defeated");
    // Original escape cutscene transfers through Balcony to the healing Black Space scene.
    if(g.Map.MapName=="Ring3"&&g.Actors.Exists(a=>a.Alive&&a.Event==1010))Touch(g,1010);
    var escape=g.Snapshot();lines.Add("PASS plantation key/capture/letter/password/mask/sprinkler/controller/rocket and final cave/main boss chain.");
    // Drive the normal ending through its original escape trigger, not a substituted ending.
    if(continuous)ContinuousCampaignCheck.ToBalcony(g);else g.Enter("Blcny2",7,74);if(continuous)ContinuousCampaignCheck.Trigger(g,400);else g.StartEvent(400);FinishEvent(g);Check(g.EndingKind==1&&g.CreditsActive&&g.Script.EndingHold&&g.CreditIllustration==16&&!g.Roll.Ballos,"Normal ending/credits");Snap(g,"NormalEnding");if(continuous&&!ContinuousCampaignCheck.RescueCurly){g.Restore(escape);ContinuousCampaignCheck.ToBalcony(g);Check(!g.Flags.Contains(1393)&&!g.Items.Contains(39),"Unrescued route unlocked sanctuary");Talk(g,120);Check(g.Map.MapName=="Blcny2","Closed sanctuary entered");ContinuousCampaignCheck.Trigger(g,400);FinishEvent(g);Check(g.EndingKind==1&&g.CreditsActive&&g.Script.EndingHold&&g.CreditIllustration==16&&!g.Roll.Ballos,"Normal ending replay");Finish(true,"UNRESCUED_ROUTE_OK: Booster "+(ContinuousCampaignCheck.StandardRoute?"0.8 / ordinary last cave":"2.0 / hidden last cave")+", no Curly rescue, normal ending and locked sanctuary.");return;}
    g.Restore(escape);g.CreditsActive=false;g.CreditIllustration=0;Check(g.Flags.Contains(1393),"Secret gate enabled by original rescue chain");if(continuous)ContinuousCampaignCheck.ToBalcony(g);else g.Enter("Blcny2",79,73);Talk(g,121);Talk(g,110);Check(g.Map.MapName=="Hell1","Sacred ground entrance");Talk(g,500);Talk(g,110);Check(g.Map.MapName=="Hell2","Curly rope passage");Talk(g,110);Check(g.Map.MapName=="Hell3","Sacred ground B3");Touch(g,300);BossProbeAndKill(g,-1,"HeavyPress");for(int i=0;i<400;i++)g.StepWorld();
    Touch(g,110);Check(g.Map.MapName=="Hell42","Passage after Heavy Press");Talk(g,120);Talk(g,100);Check(g.Map.MapName=="Hell42","Statue passage");Talk(g,130);Talk(g,110);Check(g.Map.MapName=="Ballo1","Ballos chamber");Touch(g,500);BossProbeAndKill(g,340,"BallosHuman");BossProbeAndKill(g,-1,"BallosRolling");BossProbeAndKill(g,-1,"BallosFinal");Check(g.EndingKind==2&&g.CreditsActive&&g.Script.EndingHold&&g.CreditIllustration==15&&g.Roll.Ballos,"True ending/credits");
    Finish(true,"PLANTATION_ENDGAME_OK. Original event branches and AI damage windows with controlled trigger positions and increased HP; not a human keyboard full traversal or frame-perfect comparison.");
   }catch(Exception e){Finish(false,step+"\n"+e);}
  }
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;Directory.CreateDirectory(Output);lines.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Path.Combine(Output,"验收.txt"),lines);if(continuous){if(!ok)throw new Exception(message);return;}EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
