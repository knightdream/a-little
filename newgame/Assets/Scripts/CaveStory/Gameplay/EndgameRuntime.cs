using System;
using System.Linq;
using UnityEngine;
namespace NewGame.CaveStory
{
 public sealed partial class StageActor
 {
  private int undeadPreviousLife;
  private const int DIR_DOWN=3,DIR_UP=1,CARET_BUBBLE=1;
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
  public void ResetWeaponLevels(){foreach(var w in Weapons){w.level=1;w.experience=0;}WeaponLevel=1;WeaponExperience=0;}
  public bool UseItem(int id){if(!Items.Contains(id)||Script.Active)return false;ItemInspection=InventoryOpen;InventoryOpen=false;SelectedItemId=id;ClearMenuInput();Script.StartItem(id);return true;}
  public void RecordTime(){if(TrialTicks>0&&(BestTrialTicks==0||TrialTicks<BestTrialTicks)){BestTrialTicks=TrialTicks;if(!Application.isBatchMode){PlayerPrefs.SetInt("CaveStoryBestTrialTicks",BestTrialTicks);PlayerPrefs.Save();}}}
  void DrawTimer()
  {
   if((Equipment&256)!=0)GUI.Label(new Rect(Screen.width-180,50,175,24),"TIME "+(TrialTicks/50f).ToString("0.00"));
  }
 }
}
