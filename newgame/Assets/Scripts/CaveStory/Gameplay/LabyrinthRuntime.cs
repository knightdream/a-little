using System;
using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class StageActor
    {
        private int flash,destroy_voice;
        private const int DIR_AUTO=4,CARET_TINY_PARTICLES=13;
        private int gCurlyShoot_wait {get=>Game.CurlyTargetWait;set=>Game.CurlyTargetWait=value;}
        private int gCurlyShoot_x {get=>Game.CurlyTargetX;set=>Game.CurlyTargetX=value;}
        private int gCurlyShoot_y {get=>Game.CurlyTargetY;set=>Game.CurlyTargetY=value;}
        private int gWaterY {get=>Game.WaterY;set=>Game.WaterY=value;}
        private bool GetNPCFlag(int id)=>Game.Flags.Contains(id);
        private void SetBullet(int code,int x,int y,int direction){Game.Combat.SpawnBullet(code,x,y,direction);}
        private void LoseNpChar(StageActor actor,bool sound){actor.Remove();if(actor.FlagId!=0)Game.Flags.Add(actor.FlagId);Game.DropReward(actor);}
        private void SetDestroyNpCharUp(int x,int y,int width,int count)=>Game.Burst(x,y,width,count,true);
        private void CutNoise()=>Game.Sound.Noise(0);
        private void SetNoise(int value,int frequency)=>Game.Sound.Noise(value,frequency);
    }
    public sealed partial class OpeningGame
    {
        public int CurlyTargetWait,CurlyTargetX,CurlyTargetY,SuperX,SuperY;
        public int WaterY=int.MaxValue,Air=1000,MovementMode;
        public bool PlayerInvincible=>invincible>0;
        public void FocusBoss(int index,int speed=16)
        {
            if(BossParts==null||index<0||index>=BossParts.Length)return;
            cameraTarget=BossParts[index];
            focusSpeed=Math.Max(1,speed);
        }
        public void ResetLabyrinthState(){InventoryOpen=false;WaterY=int.MaxValue;Air=1000;MovementMode=0;CurlyTargetWait=SuperX=SuperY=0;Player.BoostFuel=50;Player.BoostDirection=-1;}
        public void TickAir()
        {
            if((long)Player.Y>WaterY+2048L)Player.Flags|=0x100;
            if(Health<=0)return;
            if(MovementMode==1){Hud.Oxygen(true,false);return;}
            Hud.Oxygen((Equipment&16)!=0,(Player.Flags&0x100)!=0);
            if((Equipment&16)!=0||(Player.Flags&0x100)==0){Air=1000;return;}
            if(--Air>0)return;Air=0;
            if(Flags.Contains(4000)){Air=1000;StartEvent(1100);}
            else BeginDeath(true);
        }
        public bool TradeWeapon(int oldId,int newId,int extra)
        {
            if(!HasWeapon(oldId)||(newId!=7&&newId!=13&&newId!=12&&newId!=1&&newId!=2&&newId!=3&&newId!=4&&newId!=5&&newId!=9&&newId!=10))return false;
            var old=Weapons.Find(w=>w.id==oldId);if(old==null){old=new WeaponState{id=oldId};Weapons.Add(old);}
            old.id=newId;old.capacity+=extra;old.ammo+=extra;old.level=1;old.experience=0;
            if(oldId==2)HasPolarStar=false;if(newId==2)HasPolarStar=true;
            if(SelectedWeapon==oldId){SelectedWeapon=newId;WeaponLevel=1;WeaponExperience=0;}return true;
        }
        public bool ExtendedMovement {get;private set;}
        public string SavePath=>ModeSavePath(ExtendedMovement);
        public void StartNewGame(bool extended){ExtendedMovement=extended;Restart();}
        public const int MaxStamina=150;
        public int Stamina { get; private set; }=MaxStamina;
        public void TickPlayer(bool left,bool right,bool jump,bool pressed,bool upKey,bool downKey,bool sprintHeld=false,bool control=true)
        {
            bool grounded=(Player.Flags&0x38)!=0;
            int oldFlags=Player.Flags,oldX=Player.X,oldY=Player.Y,oldVY=Player.VY;
            sprintHeld=ExtendedMovement&&sprintHeld;
            bool running=sprintHeld&&left!=right&&grounded&&!pressed&&(Player.Flags&0x100)==0&&MovementMode==0&&Stamina>0;
            if(running)Stamina--;
            else if(grounded&&(!sprintHeld||left==right))Stamina=Math.Min(MaxStamina,Stamina+1);
            if(MovementMode==1)
            {
                up=aimDown=false;
                Player.TickStream(Map.Data,left,right,upKey,downKey,control);
            }
            else Player.TickBoosted(Map.Data,left,right,jump,pressed,upKey,downKey,Equipment,running,WindPush);
            WindPush=false;
            if((long)Player.Y>WaterY+2048L)Player.Flags|=0x100;
            if(MovementMode==0)
            {
                TrackPlayer(oldX,oldY,upKey,downKey);
                if(pressed&&grounded&&Player.VY<0)Sound.Sound(15);
                BoostFeedback(oldX,oldY,oldVY,oldFlags,pressed);
            }
            ImpactFeedback(Player.ImpactVelocity,Player.Flags);
            if((oldFlags&256)==0&&(Player.Flags&256)!=0&&MovementMode==0)Splash();

        }
    }
    public sealed partial class CavePlayer
    {
        public int BoostFuel=50,BoostDirection=-1;
        public void TickStream(MapData map,bool left,bool right,bool up,bool down,bool control=true)
        {
            Left=left;Right=right;
            int Drift(int speed)=>speed<128&&speed>(control?-128:-64)?0:speed-Math.Sign(speed)*128;
            VX=control&&(left||right)?VX+(left?-256:0)+(right?256:0):Drift(VX);
            VY=control&&(up||down)?VY+(up?-256:0)+(down?256:0):Drift(VY);
            VX=Math.Max(-1024,Math.Min(1024,VX));VY=Math.Max(-1024,Math.Min(1024,VY));
            if(up||down){if(left)VX=Math.Max(-780,VX);if(right)VX=Math.Min(780,VX);}
            if(left||right){if(up)VY=Math.Max(-780,VY);if(down)VY=Math.Min(780,VY);}
            X+=VX;Y+=VY;ResolveMap(map);
        }
        public void TickBoosted(MapData map,bool left,bool right,bool jump,bool pressed,bool up,bool down,int equipment,bool running=false,bool windPush=false)
        {
            bool grounded=(Flags&0x38)!=0;
            if(grounded){BoostFuel=50;BoostDirection=-1;}
            bool v2=(equipment&32)!=0,v1=(equipment&1)!=0;
            int released=-1;
            if(!jump||BoostFuel==0){if(v2)released=BoostDirection;BoostDirection=-1;}
            if(!grounded&&pressed&&BoostFuel>0&&(v1||v2)){BoostDirection=v2?(up?1:left?0:right?2:down?3:1):1;if(v1&&VY>256)VY/=2;if(v2){VX=BoostDirection==0?-1535:BoostDirection==2?1535:0;VY=BoostDirection==1?-1535:BoostDirection==3?1535:0;}}
            bool active=BoostDirection>=0&&jump&&BoostFuel>0;
            if(active)BoostFuel--;
            Tick(map,left,right,jump,pressed,active?(v2?2:1):0,running,windPush,released);
        }
    }
}
