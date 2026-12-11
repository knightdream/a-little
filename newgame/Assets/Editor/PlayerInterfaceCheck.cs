using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class PlayerInterfaceCheck
 {
  static bool old;static EnterPlayModeOptions options;static double deadline,until;static int phase,x,y,ticks,mode;
  static OpeningGame g;static string temp;static string Output=>Path.GetFullPath("../Doc/验证报告/第九阶段第二批");
  static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
  public static void Run(){phase=0;EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+180;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Drain(bool yes=true){for(int i=0;i<100000&&(g.Script.Active||g.DialogueOpen);i++){if(g.DialogueOpen)g.Answer(yes);g.StepScriptFrame();}Check(g.Script.Error==null&&!g.Script.Active,"Script failed: "+g.Script.Error);}
  static void SelectItem(int id){Check(g.OpenInventory()||g.InventoryOpen,"Inventory not opened");Check(!g.InventoryWeapons,"Item section expected");for(int i=0;i<50&&g.SelectedItemId!=id;i++){int before=g.InventorySelection;g.MoveInventory(1,0);if(g.InventorySelection==before)g.MoveInventory(-50,0);}Check(g.SelectedItemId==id,"Item selection "+id);Check(g.ActivateInventory(),"Item activation "+id);}
  static void Tick(){try{
   if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timeout");if(!EditorApplication.isPlaying||Time.time<1)return;
   if(phase==0){
    g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();g.StartNewGame(false);g.SendMessage("OnApplicationFocus",true);
    temp=Path.Combine(Path.GetTempPath(),"cse2-player-ui-"+Guid.NewGuid());Directory.CreateDirectory(temp);g.TestSaveDirectory=temp;
    Check(!g.OpenAreaMap()&&!g.UseItem(26),"Unowned map/item allowed");
    Check(g.OpenInventory(),"Empty inventory");Check(!g.ActivateInventory(),"Empty inventory activated");g.SwitchInventorySection();Check(!g.ActivateInventory(),"Empty weapons activated");g.CloseInventory();
    g.Enter("Mimi",10,10);g.StartEvent(200);Drain();Check(g.Items.Contains(2)&&(g.Equipment&2)!=0,"Original map chest acquisition");
    SelectItem(2);Check(g.AreaMapOpen,"Item MLP did not open map");g.CloseAreaMap();Drain();Check(g.InventoryOpen,"Map inspection did not return inventory");g.CloseInventory();
    Check(g.OpenAreaMap(),"Map hotkey path");Check(g.AreaMapPlayerCell.x==(g.Player.X/512+8)/16,"Map player rounding");
    foreach(var pair in new[]{Tuple.Create((byte)0,0),Tuple.Create((byte)68,1),Tuple.Create((byte)96,1),Tuple.Create((byte)87,2),Tuple.Create((byte)255,3)})Check(OpeningGame.MiniMapPalette(pair.Item1)==pair.Item2,"Map palette rule");g.CloseAreaMap();
    // Interface fixtures: later-game quest items; their actions execute the original item scripts.
    g.Items.UnionWith(new[]{18,23,26,33,15,39});g.GiveWeapon(2,0);g.GiveWeapon(5,20);g.GiveWeapon(9,0);
    SelectItem(26);Drain(false);Check(!g.Flags.Contains(1024),"Letter cancel granted password");SelectItem(26);Drain();Check(g.Flags.Contains(1024),"Letter keyboard activation did not unlock password");
    SelectItem(33);Drain();Check(g.Flags.Contains(1563),"Badge inspection flag");
    SelectItem(23);Drain();Check((g.Equipment&32)!=0&&g.Flags.Contains(743),"Booster 2 equip");SelectItem(23);Drain();Check((g.Equipment&32)==0&&!g.Flags.Contains(743),"Booster 2 unequip");SelectItem(18);Drain();Check((g.Equipment&1)!=0,"Booster 0.8 equip");
    g.CloseInventory();g.OpenInventory();g.SwitchInventorySection();g.MoveInventory(1,0);Check(g.ActivateInventory()&&g.SelectedWeapon==5&&!g.InventoryOpen,"Weapon selection");g.GainExperience(12);g.SpendAmmo();
    g.Enter("Pens1",5,5);g.Teleports.Clear();g.Teleports[5]=6005;g.Teleports[1]=6001;g.Teleports[2]=6002;
    g.ShowTeleportMenu();Check(g.AvailableTeleportSlots().SequenceEqual(new[]{1,2,5}),"Teleport order");Check(!g.SelectTeleport(3),"Unpermitted teleport");g.MoveTeleport(1);g.ConfirmTeleportSelection();Drain();Check(g.Map.MapName=="Weed","Selected teleport instead of first");
    g.Enter("Pens1",5,5);g.ShowTeleportMenu();g.CancelTeleport();Drain();Check(g.Map.MapName=="Pens1"&&!g.TeleportMenu,"Teleport cancel moved stage");g.Teleports.Clear();g.ShowTeleportMenu();Check(!g.ConfirmTeleportSelection(),"Empty teleport confirmation");g.CancelTeleport();Drain();
    // Save a non-default selection, each weapon's separate experience/ammo, equipment, quest and timer state.
    g.Teleports[2]=6002;g.SelectWeapon(9);g.GainExperience(17);g.SelectWeapon(5);g.TrialTicks=1234;g.BestTrialTicks=1000;g.MovementMode=1;g.Damage(1);
    var snap=g.Snapshot();OpeningSave.Write(Path.Combine(temp,"roundtrip.json"),snap);g.Restart();g.Restore(OpeningSave.Read(Path.Combine(temp,"roundtrip.json")));
    Check(g.SelectedWeapon==5&&g.Weapons.First(w=>w.id==5).ammo==19&&g.Weapons.First(w=>w.id==9).experience==17&&g.Flags.Contains(1024)&&g.Flags.Contains(1563)&&g.Teleports[2]==6002&&(g.Equipment&1)!=0&&g.TrialTicks==1234&&g.BestTrialTicks==1000&&g.MovementMode==1&&g.SelectedItemId==snap.selectedItem&&g.Health==snap.health&&g.Player.VX==0&&g.Player.VY==0&&g.Air==1000,"State roundtrip");
    g.SpendAmmo();Check(snap.weapons.First(w=>w.id==5).ammo==19,"Restore aliased snapshot weapons");g.Restore(snap);g.SpendAmmo();Check(snap.weapons.First(w=>w.id==5).ammo==19,"Direct snapshot alias");
    Check(g.TradeWeapon(5,10,0)&&!g.HasWeapon(5)&&g.HasWeapon(10),"Missile replacement");var upgraded=g.Snapshot();g.Restart();g.Restore(upgraded);Check(g.SelectedWeapon==10&&g.HasWeapon(10)&&!g.HasWeapon(5),"Replacement save restore");
    var legacy=g.Snapshot();legacy.version=2;g.Restore(legacy);Check(g.MovementMode==0&&!g.ExtendedMovement,"v2 migration");legacy.version=1;g.Restore(legacy);Check(g.ExtendedMovement,"v1 migration");
    var bad=g.Snapshot();bad.trialTicks=-1;string before=JsonUtility.ToJson(g.Snapshot());try{g.Restore(bad);throw new Exception("Negative timer accepted");}catch(InvalidDataException){}Check(JsonUtility.ToJson(g.Snapshot())==before,"Bad save mutated state");
    bad=g.Snapshot();bad.selectedWeapon=13;try{g.Restore(bad);throw new Exception("Unowned selection accepted");}catch(InvalidDataException){}
    g.StartNewGame(false);g.Enter("Mimi",10,10);g.StartEvent(200);Drain();g.Items.UnionWith(new[]{18,23,26,33});g.GiveWeapon(2,0);g.GiveWeapon(5,20);g.Teleports[1]=6001;g.Teleports[2]=6002;g.Teleports[5]=6005;
    g.Enter("Pens1",5,8);Directory.CreateDirectory(Output);OpeningSave.Write(Path.Combine(Output,"界面验收专用存档.json"),g.Snapshot());
    Check(Resources.Load<Texture2D>("CaveStory/ItemImage")!=null&&PlayerUiText.ItemName(26)=="Sue's Letter"&&PlayerUiText.Destination(5)=="Plantation","UI resources / metadata");
    g.Equipment|=256;mode=0;BeginFreeze();return;
   }
   if(EditorApplication.timeSinceStartup<until)return;
   Check(g.Player.X==x&&g.Player.Y==y&&g.TrialTicks==ticks,"Interface advanced player/timer mode="+mode);
   if(mode==0)g.CloseInventory();else if(mode==1)g.CloseAreaMap();else {g.CancelTeleport();Drain();}
   if(++mode<3){BeginFreeze();return;}
   Finish(true,"Inventory empty/owned items and weapons; original Mimi map chest and MLP; map palette/marker; Sue letter yes/no, badge, booster equip/unequip; selected/permitted/empty/cancel teleport; v3 deep-copy save, separate weapon XP/ammo, equipment, quest flags, permissions, movement mode, timer and best-time preservation; v1/v2 compatibility; invalid saves leave state intact; real Update freezes inventory/map/teleport. Later-game item fixtures are not a legal full playthrough.");
  }catch(Exception e){Finish(false,e.ToString());}}
  static void BeginFreeze(){if(mode==0)g.OpenInventory();else if(mode==1)g.OpenAreaMap();else g.ShowTeleportMenu();x=g.Player.X;y=g.Player.Y;ticks=g.TrialTicks;until=EditorApplication.timeSinceStartup+.5;phase=1;}
  static void Finish(bool ok,string message){EditorApplication.update-=Tick;EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"界面与存档自动验收.txt"),(ok?"PASS ":"FAIL ")+message+"\n");if(temp!=null&&Directory.Exists(temp))Directory.Delete(temp,true);Debug.Log(message);EditorApplication.Exit(ok?0:1);}
 }
}
