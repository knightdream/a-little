using System;
using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class StageActor
    {
        public OpeningGame Game;
        public int count1,count2,size,MaxLife,xm2,ym2;
        public StageActor pNpc;
        public struct Frame
        {
            public int left,top,right,bottom;
            public Frame(int l,int t,int r,int b){left=l;top=t;right=r;bottom=b;}
        }
        private Frame rect;private int gSuperXpos {get=>Game.SuperX;set=>Game.SuperX=value;} private int gSuperYpos {get=>Game.SuperY;set=>Game.SuperY=value;}
        private const string BACKGROUND_TYPE_AUTOSCROLL="AUTOSCROLL",BACKGROUND_TYPE_CLOUDS_WINDY="CLOUDS_WINDY";
        private int code_char {get=>Type;set{Type=value;}}
        private uint random=173;
        private int Random(int min,int max){random=random*1664525+1013904223;return min+(int)(random%(uint)(max-min+1));}
        private const int NPC_SHOOTABLE=32,NPC_IGNORE_SOLIDITY=8,NPC_INTERACTABLE=8192,NPC_EVENT_WHEN_TOUCHED=256,NPC_KINGS_SWORD=145,NPC_SMOKE=4;
        private const int NPC_REAR_AND_TOP_DONT_HURT=128,NPC_INVULNERABLE=4,NPC_SOLID_SOFT=1,NPC_SOLID_HARD=64,DIR_RIGHT=2,CARET_EXHAUST=7,CARET_SHOOT=3,CARET_ZZZ=5,EQUIP_MIMIGA_MASK=64,WINDOW_WIDTH=320,WINDOW_HEIGHT=240;
        private const int SOUND_MODE_PLAY=1,CARET_PROJECTILE_DISSIPATION=2,DIR_LEFT=0,FLASH_MODE_FLASH=2,FLASH_MODE_EXPLOSION=1;
        private void PlaySoundObject(int id,int mode)=>Game.Sound.Sound(id,mode);
        private void SetCaret(int x,int y,int kind,int direction)=>Game.Effects.Emit(kind,x,y,direction);
        private void SetQuake(int ticks){Game.ShakeTicks=ticks;}
        private void SetQuake2(int ticks){Game.StrongShakeTicks=ticks;}
        private void SetFlash(int x,int y,int mode)=>Game.Effects.Flash(x,y,mode);
        private void SetDestroyNpChar(int x,int y,int width,int count)=>Game.Burst(x,y,width,count);
        private void SetNpChar(int type,int x,int y,int vx,int vy,int direction,StageActor parent,int index)
        {if(HasPort(type)){var a=Game.SpawnActor(type,x,y,vx,vy,direction,index);if(a!=null)a.pNpc=parent;}}
        private int CountArmsBullet(int weapon)=>Game.Combat==null?0:Game.Combat.Shots.FindAll(s=>s.Weapon==weapon).Count;
        private void VanishNpChar(StageActor a){a.Remove();}
        private void SetExpObjects(int x,int y,int value){Game.SpawnExperience(x,y,value);}
        private void DeleteNpCharCode(int type,bool smoke){Game.RemoveActorType(type);}
        private bool ChangeMapParts(int x,int y,int tile){if(x<0||y<0||x>=Game.Map.Data.Width||y>=Game.Map.Data.Height||Game.Map.Data.Tile(x,y)==tile)return false;Game.Map.ChangeTile(x,y,(byte)tile);return true;}
        private void DamageMyChar(int amount){Game.Damage(amount);}
        private int GetSin(int deg)=>(int)(Math.Sin((deg&255)*6.2831998/256.0)*512.0);
        private int GetCos(int deg)=>GetSin(deg+64);
        // Triangle.cpp rounds toward the next entry in the first octant.
        static readonly int[] tangent=BuildTangent();
        static int[] BuildTangent()
        {
            var table=new int[33];
            for(int i=0;i<table.Length;i++)
            {
                float a=i*6.2831855f/256f;
                table[i]=(int)((float)Math.Sin(a)/(float)Math.Cos(a)*8192f);
            }
            return table;
        }
        private int GetArktan(int x,int y)
        {
            int ax=Math.Abs(x),ay=Math.Abs(y);
            if((ax|ay)==0)return 0;
            int ratio=(int)((long)Math.Min(ax,ay)*8192/Math.Max(ax,ay));
            int a=0;
            while(a<32&&tangent[a]<ratio)a++;
            if(ay>=ax)a=64-a;
            if(x>=0)a=128-a;
            return (y<0?a:-a)&255;
        }
        public void Animate(int state,int direction)
        {
            act_no=state; // ANP preserves timers until the new action resets them.
            if(direction==4)direct=x<Game.Player.X?2:0;else if(direction!=5)direct=direction;
        }
        public static StageActor Spawn(OpeningGame game,int type,int x,int y,int vx,int vy,int direction,Transform parent)
        {
            var a=new StageActor{Game=game,Type=type,x=x,y=y,xm=vx,ym=vy,direct=direction};a.Configure(game.Map.Stage);
            a.Renderer=new GameObject("Spawned NPC "+type).AddComponent<SpriteRenderer>();a.Renderer.transform.SetParent(parent);return a;
        }
        public void Hit(int amount)
        {
            if(!Alive||(bits&32)==0)return;
            if(IsStageBoss){HitBoss(amount);return;}
            if(life<=0)return;
            AccumulateDamage(amount);
            life-=amount;if(life<=0||shock==0)Game.Sound.Sound(life<=0?destroy_voice:hit_voice);shock=16;Draw();
            if(life>0)return;
            Game.FinishBossBar(this);
            if((bits&512)!=0){bits&=~32;Game.Captured=false;Game.QueueEvent(Event);}
            else{Game.Burst(x,y,view.back,size==3?12:size==2?7:3);Remove();if(FlagId!=0)Game.Flags.Add(FlagId);Game.DropReward(this);}
        }
    }
}
