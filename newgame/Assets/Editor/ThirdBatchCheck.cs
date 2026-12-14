using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class ThirdBatchCheck
 {
  static bool old;static EnterPlayModeOptions options;static double deadline;
  static OpeningGame g;static string Output=>Path.GetFullPath("../Doc/验证报告/第九阶段第三批");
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
    Trace();
    CheckItems();
    CheckCombat();
    CheckRoutes();
    CheckHits();
    Audit();
    Finish(true,"2070 matching frames, 480 map ticks, side quests, 10 weapon families, damage and penetration probes, recharge, charge, release, stars, drops, platform, 95 stage placement audit, 4 rendered scenes. Controlled fixtures.");
   }catch(Exception e){Finish(false,e.ToString());}
  }
  static void Trace()
  {
   var pxm=new byte[8+64*40];pxm[0]=80;pxm[1]=88;pxm[2]=77;pxm[3]=16;pxm[4]=64;pxm[6]=40;
   var map=new MapData(pxm,Enumerable.Range(0,256).Select(i=>(byte)i).ToArray());
   for(int i=0;i<64;i++)map.SetTile(i,20,65);
   var p=new CavePlayer();int last=0,errors=0;string first="";
   var lines=File.ReadAllLines(Path.Combine(Output,"CSE2.csv"));
   Check(lines.Length==2070,"missing trace");
   using(var writer=new StreamWriter(Path.Combine(Output,"Unity.csv")))
   foreach(var line in lines){
    var a=line.Split(',').Select(int.Parse).ToArray();
    int n=a[0],tile=a[2],k=a[3];
    if(a[1]==0){
     last=0;p=new CavePlayer();p.Place(20,19);p.Flags=8;map.SetTile(20,19,(byte)tile);
     if(tile>=80&&tile<=87){p.Y+=tile<84?5000:-5000;p.VY=tile<84?-1200:1200;p.Flags=0;}
    }
    p.TickBoosted(map,(k&1)!=0,(k&2)!=0,(k&4)!=0,(k&~last&4)!=0,false,false,n==4?1:n==5?32:0);
    last=k;
    string actual=string.Join(",",n,a[1],tile,k,p.X,p.Y,p.VX,p.VY,p.Flags);
    writer.WriteLine(actual);
    if(actual!=line&&errors++==0)first=line+" vs "+actual;
   }
   Check(errors==0,errors+" differences "+first);
  }
  static void CheckItems()
  {
   g.Enter("Comu",5,5);g.StartEvent(300);Drain();Check(!g.HasWeapon(7),"juice required");
   g.Items.Add(8);g.StartEvent(300);Drain(false);Check(g.Items.Contains(8)&&!g.HasWeapon(7),"refusal");
   g.StartEvent(300);Drain();Check(g.HasWeapon(7)&&!g.Items.Contains(8)&&g.Flags.Contains(442),"Bubbler");
   g.SelectWeapon(7);
   for(int level=1;level<=3;level++){
    g.Enter("Start",10,8);g.WeaponLevel=level;g.StepTrigger(true,true,2);
    Check(g.Combat.Shots.Single().Code==18+level,"bubble level");
    for(int i=0;i<7;i++)g.StepTrigger(true,false,2);
    Check(g.Combat.Shots.Count==(level==1?1:2),"bubble cadence");
    g.StepTrigger(false,false,1);g.Combat.Tick();
    if(level==3)Check(g.Combat.Shots.Any(s=>s.Code==22&&s.direct==1),"spines");
   }
   g.Enter("Pole",6,6);g.GiveWeapon(2,0);g.SelectWeapon(2);g.StartEvent(301);Drain();
   Check(g.HasWeapon(13)&&!g.HasWeapon(2)&&g.Flags.Contains(1644),"Spur exchange");
   g.Enter("MazeA",5,5);g.StartEvent(400);Drain();
   Check(g.Items.Contains(38)&&(g.Equipment&128)!=0,"star quest");
   foreach(int frames in new[]{1,20,50,150}){
    g.Enter("Start",10,8);g.SelectWeapon(13);
    for(int i=0;i<frames;i++)g.StepTrigger(true,i==0,2);
    g.StepTrigger(false,false,2);
    int code=frames==1?6:frames==20?37:frames==50?38:39;
    Check(g.Combat.Shots.Last().Code==code,"charge "+frames);
    g.Combat.Tick();if(code>6)Check(g.Combat.Shots.Any(s=>s.Code==code+3),"trail");
   }
   Check(g.StarCount==1,"max charge star");
   g.StepTrigger(true,true,2);g.SelectWeapon(7);g.SelectWeapon(13);Check(g.WeaponLevel==1&&g.WeaponExperience==0,"cancel");
   for(int i=0;i<3;i++)g.Combat.StepStars();
   Check(g.Combat.Shots.Any(s=>s.Code==45),"star attack");
   var save=g.Snapshot();g.Damage(1);Check(g.StarCount==0,"lost star");g.Restore(save);
   Check(g.StarCount==1&&g.HasWeapon(7)&&g.SelectedWeapon==13,"restore");
   g.StartNewGame(false);
   var enemy=new StageActor{x=g.Player.X,y=g.Player.Y,exp=7};
   for(int i=0;i<20;i++)g.DropReward(enemy);
   Check(!g.Actors.Any(a=>a.Type==86),"unowned ammo");
   foreach(int id in new[]{5,10}){
    g.Enter("Start",10,8);if(id==5)g.GiveWeapon(5,10);else g.TradeWeapon(5,10,0);
    var w=g.Weapons.Single(a=>a.id==id);w.ammo=0;
    foreach(int exp in new[]{6,7}){
     enemy.exp=exp;
     for(int i=0;i<80&&!g.Actors.Any(a=>a.Type==86);i++)g.DropReward(enemy);
     Check(g.Actors.First(a=>a.Type==86).exp==(exp==6?1:3),"drop size");
     g.StepWorld();Check(w.ammo==(exp==6?1:4),"pickup "+w.ammo);
    }
    w.ammo=w.capacity;g.SpawnActor(86,g.Player.X,g.Player.Y,0,0,0).exp=3;g.StepWorld();Check(w.ammo==10,"capacity");
   }
   g.Enter("Start",10,8);var p=g.Player;int x=p.X;
   g.Actors.Add(new StageActor{bits=64,x=x,y=p.Y+7900,xm=150,hit=new StageActor.Bounds{back=8192,top=4096}});
   p.VY=80;p.Flags=0;g.ResolveActorSolids();Check(p.X==x+150&&(p.Flags&8)!=0,"platform");
   g.Actors.RemoveAt(g.Actors.Count-1);
  }
  static void CheckCombat()
  {
   g.StartNewGame(false);
   foreach(int id in new[]{1,2,3,4,5,7,9,10,12,13}){
    g.GiveWeapon(id,id==4||id==5||id==7||id==10?100:0);
    g.SelectWeapon(id);
    for(int level=1;level<=3;level++){
     g.Enter("Start",10,8);g.WeaponLevel=level;
     Check(g.Combat.Fire(2),"fire "+id);
     Check(g.Combat.Shots[0].Level==(id==13?3:level),"tier "+id);
     for(int i=0;i<160;i++)g.Combat.Tick();
     Check(g.Combat.Shots.Count==0,"expired "+id);
    }
   }
   foreach(int barrier in new[]{0,4}){
    g.Enter("Start",10,8);g.Equipment=barrier;g.SelectWeapon(2);g.WeaponLevel=2;g.WeaponExperience=0;
    g.Damage(1);Check(g.WeaponLevel==1&&g.WeaponExperience==(barrier==0?8:9),"barrier");
   }
   g.Enter("Pool",5,5);
   var fish=g.SpawnActor(71,g.Player.X,g.Player.Y,0,0,0);int start=fish.y;
   for(int i=0;i<6;i++)fish.Step(g.Player,g.Map.Data);
   Check(fish.y!=start&&fish.ani_no==1&&fish.Renderer.enabled,"Pool animation");
  }
  static void CheckHits()
  {
   g.StartNewGame(false);
   foreach(int code in new[]{19,20,21,22,37,38,39,45}){
    g.Enter("Start",10,8);
    g.StepTrigger(true,false,2);
    int x=g.Player.X,y=g.Player.Y-8192;
    var target=g.SpawnActor(4,x,y,0,0,0);
    target.bits=32;target.life=100;target.hit=new StageActor.Bounds{front=4096,back=4096,top=4096,bottom=4096};
    var shot=g.Combat.SpawnBullet(code,x,y,2);
    int damage=code==19||code==45?1:code==22?3:code<22?2:(code-36)*4;
    g.Combat.Tick();
    Check(target.life==100-damage,"hit "+code+" hp "+target.life);
    if(code>=37&&code<=39)Check(shot.life==damage-1&&shot.cond!=0,"beam penetration");
   }
   g.StartNewGame(false);
   g.GiveWeapon(7,100);g.SelectWeapon(7);g.StepTrigger(true,true,2);
   for(int i=0;i<21;i++)g.StepTrigger(false,false,2);
   Check(g.Weapons.Single().ammo==100,"bubble recharge");
   foreach(string name in new[]{"Start","Pool","Oside","Hell3"}){
    g.Enter(name,name=="Oside"?40:name=="Hell3"?81:10,name=="Oside"?104:name=="Hell3"?11:8);g.StepWorld();g.SendMessage("Draw");
    var camera=g.Map.View;
    var before=RenderTexture.active;camera.Render();RenderTexture.active=camera.targetTexture;
    var image=new Texture2D(320,240,TextureFormat.RGB24,false);
    image.ReadPixels(new Rect(0,0,320,240),0,0);image.Apply();
    File.WriteAllBytes(Path.Combine(Output,name+".png"),image.EncodeToPNG());
    RenderTexture.active=before;UnityEngine.Object.Destroy(image);
   }
  }
  static void CheckRoutes()
  {
   g.StartNewGame(false);
   using(var w=new StreamWriter(Path.Combine(Output,"走图.csv"))){
    w.WriteLine("map,tick,x,y,vx,vy,flags");
    foreach(var name in new[]{"Start","Cave","Pool","Stream","Almond","Hell3"}){
     g.Enter(name,name=="Almond"?49:name=="Stream"?30:name=="Cave"?53:name=="Hell3"?81:10,
             name=="Almond"?13:name=="Cave"?36:name=="Hell3"?11:8);
     if(name=="Stream")g.MovementMode=1;
     g.Equipment=name=="Almond"?32:name=="Cave"?1:0;
     var p=g.Player;int x=p.X,y=p.Y;
     for(int i=0;i<80;i++){
      g.TickPlayer(i>=40,i<40,i>=8&&i<20||i>=26&&i<38,i==8||i==26,i>=26&&i<38,false);
      g.ResolveActorSolids();
      w.WriteLine(string.Join(",",name,i,p.X,p.Y,p.VX,p.VY,p.Flags));
     }
     Check(x!=p.X||y!=p.Y,"no movement "+name);
    }
   }
  }
  static void Audit()
  {
   using(var w=new StreamWriter(Path.Combine(Output,"实体.csv"))){
    w.WriteLine("stage,boss,background,placed,unsupported");
    foreach(var stage in StageCatalog.Entries){
     var bytes=Resources.Load<TextAsset>("CaveStory/Maps/"+stage.map+"_pxe").bytes;
     var ids=Enumerable.Range(0,(bytes.Length-8)/12).Select(i=>(int)BitConverter.ToUInt16(bytes,16+i*12)).Distinct().OrderBy(i=>i).ToArray();
     var missing=ids.Where(id=>id!=16&&id!=17&&!new StageActor{Type=id}.Supported);
     Check(!missing.Any(),"unsupported "+stage.map);
     w.WriteLine(string.Join(",",stage.map,stage.boss,stage.backgroundType,string.Join(" ",ids),string.Join(" ",missing)));
    }
   }
  }
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"第三批自动验收.txt"),(ok?"PASS ":"FAIL ")+message+"\n");Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
