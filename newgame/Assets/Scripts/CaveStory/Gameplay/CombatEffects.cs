using System;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        public SceneEffects Effects {get;}=new SceneEffects();
        // Visual randomness must not consume the enemy AI or reward generator's state.
        readonly Random visualRandom=new Random(309);

        internal void Burst(int x,int y,int width,int count,bool up=false)
        {
            int w=Math.Max(0,width/512);
            for(int i=0;i<count;i++)
            {
                var smoke=SpawnActor(4,x+visualRandom.Next(-w,w+1)*512,
                    y+visualRandom.Next(-w,w+1)*512,0,0,up?1:0);
                if(smoke==null)break;
                smoke.SeedSmoke(visualRandom.Next());
            }
            Effects.Emit(12,x,y);
        }

        internal void BreakTile(int x,int y,int tx,int ty)
        {
            Sound.Sound(12);
            Effects.Emit(2,x,y);
            for(int i=0;i<4;i++)SpawnActor(4,tx*8192,ty*8192,0,0,0)?.SeedSmoke(visualRandom.Next());
        }

        internal void WallHit(int x,int y,int code)
        {
            if(code>=37&&code<=39)Effects.Emit(2,x,y,1);
            else Sound.Sound(28);
            Effects.Emit(2,x,y,2);
        }

        void Splash()
        {
            bool falling=(Player.Flags&8)==0&&Player.VY>512;
            if(!falling&&Math.Abs(Player.VX)<=512)return;
            for(int i=0;i<8;i++)
                SpawnActor(73,Player.X+visualRandom.Next(-8,9)*512,Player.Y,
                    Player.VX+visualRandom.Next(-512,513),
                    visualRandom.Next(-512,129)-(falling?Player.VY/2:0),(Player.Flags&2048)!=0?2:0);
            Sound.Sound(56);
        }
    }

    public sealed partial class StageActor
    {
        int pendingDamage;
        internal void SeedSmoke(int seed){random=(uint)seed;}
        void AccumulateDamage(int amount)
        {
            if((bits&32768)==0||amount<=0)return;
            pendingDamage-=amount;
            if(life<=amount)FlushDamage();
        }
        void FlushDamage()
        {
            if(pendingDamage==0)return;
            Game.Effects.AddValue(this,pendingDamage);
            pendingDamage=0;
        }
        internal void StepDamage()
        {
            if(shock>0)shock--;
            if(shock==0)FlushDamage();
        }
    }

    public sealed partial class OpeningCombat
    {
        void Muzzle(int dir)
        {
            // Shoot.cpp places the flash independently of the projectile spawn point.
            var player=game.Player;
            int id=game.SelectedWeapon,level=game.WeaponLevel;
            if(id==9)return;
            int dx,dy;
            if(dir==1||dir==3)
            {
                int side=id==3?4:id==1||id==4||(id==7&&level>1)?3:1;
                int reach=id==1?10:id==7?(level==1?2:16):id==12?12:8;
                dx=player.Direction==0?-side:side;
                dy=dir==1?-reach:reach;
            }
            else
            {
                dx=(dir==0?-1:1)*(id==12?16:12);
                dy=id==5||id==10?(level==3?1:0):id==1||id==3?2:3;
            }
            game.Effects.Emit(3,player.X+dx*512,player.Y+dy*512);
        }

        void Impact(StageActor actor,Shot shot)
        {
            int x=actor.IsStageBoss?shot.X:(actor.x+shot.X)/2;
            int y=actor.IsStageBoss?shot.Y:(actor.y+shot.Y)/2;
            if((actor.bits&32)==0){game.Effects.Emit(2,x,y,2);return;}
            if(actor.shock<14)for(int i=0;i<3;i++)game.Effects.Emit(11,x,y);
        }
    }
}
