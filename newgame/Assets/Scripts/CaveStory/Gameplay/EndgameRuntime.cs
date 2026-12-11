using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
namespace NewGame.CaveStory
{
 public sealed partial class StageActor
 {
  private int undeadPreviousLife;
  private const int DIR_DOWN=3,DIR_UP=1,CARET_BUBBLE=0;
  private int code_flag {get=>FlagId;set=>FlagId=value;}
  private bool IsActiveSomeBullet()=>Game.Combat.Shots.Count>0;
  private void DeleteMapParts(int x,int y){Game.Map.ChangeTile(x,y,0);}
  private int CountBulletNum(int code)=>Game.Combat.Shots.Count(s=>s.Code==code);
 }
 public sealed partial class OpeningGame
 {
  public bool AimingUp=>up;
  public bool AimingDown=>aimDown;
  public bool ShotPressed;
  public bool InventoryOpen,CreditsActive;
  public int EndingKind,CreditIllustration,TrialTicks,BestTrialTicks;
  private float creditsStart;
  private string creditText;
  private Vector2 inventoryScroll;
  public void ResetWeaponLevels(){foreach(var w in Weapons){w.level=1;w.experience=0;}WeaponLevel=1;WeaponExperience=0;}
  public bool UseItem(int id){if(!Items.Contains(id)||Script.Active)return false;InventoryOpen=false;Script.StartItem(id);return true;}
  public void RecordTime(){if(TrialTicks>0&&(BestTrialTicks==0||TrialTicks<BestTrialTicks)){BestTrialTicks=TrialTicks;if(!Application.isBatchMode){PlayerPrefs.SetInt("CaveStoryBestTrialTicks",BestTrialTicks);PlayerPrefs.Save();}}}
  public void BeginCredits(){CreditsActive=true;creditsStart=Time.unscaledTime;creditText=string.Join("\n",Regex.Matches(StageScript.Decode(Resources.Load<TextAsset>("CaveStory/Credit").bytes),@"\[([^\]]*)\]").Cast<Match>().Select(m=>m.Groups[1].Value));}
  static string ItemLabel(int id)=>id==26?"Sue's letter":id==33?"Mushroom Badge":id==18?"Booster v0.8":id==23?"Booster v2.0":id==24?"Mimiga Mask":id==30?"Tow Rope":id==34?"Ma Pignon":id==39?"Iron Bond":"Item "+id;
  void DrawEndgameUI()
  {
   if((Equipment&256)!=0)GUI.Label(new Rect(Screen.width-180,50,175,24),"TIME "+(TrialTicks/50f).ToString("0.00"));
   if(InventoryOpen){GUILayout.BeginArea(new Rect(Screen.width/2-180,Screen.height/2-200,360,400),GUI.skin.box);if(GUILayout.Button(ExtendedMovement?"New ORIGINAL game (resets current progress)":"New EXTENDED game (resets current progress)"))StartNewGame(!ExtendedMovement);GUILayout.Label("Inventory — select to inspect/use (I closes)");inventoryScroll=GUILayout.BeginScrollView(inventoryScroll);foreach(int id in Items.OrderBy(i=>i).ToArray())if(GUILayout.Button(ItemLabel(id)))UseItem(id);GUILayout.EndScrollView();GUILayout.EndArea();}
   if(CreditsActive){GUI.BeginGroup(new Rect(Screen.width/2,0,Screen.width/2,Screen.height));float y=Screen.height-(Time.unscaledTime-creditsStart)*22;GUI.Label(new Rect(16,y,Screen.width/2-32,10000),creditText);GUI.EndGroup();}
   if(CreditIllustration>0){var t=Resources.Load<Texture2D>("CaveStory/Credits/Credit"+CreditIllustration.ToString("D2"));if(t!=null)GUI.DrawTexture(new Rect(0,Screen.height/4,Screen.width/2,Screen.height/2),t,ScaleMode.ScaleToFit);}
  }
 }
}
