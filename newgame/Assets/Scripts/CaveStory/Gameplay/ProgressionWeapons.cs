using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace NewGame.CaveStory
{
    [Serializable] public sealed class WeaponState {public int id,level=1,experience,ammo,capacity;}
    public sealed partial class OpeningGame
    {
        public List<WeaponState> Weapons=new List<WeaponState>();
        public int SelectedWeapon=2;
        private int rechargeTicks,bubbleRecharge;
        public bool HasWeapon(int id)=>id==2?HasPolarStar:Weapons.Exists(w=>w.id==id);
        public bool HasSelectedWeapon=>HasWeapon(SelectedWeapon);
        public static string WeaponName(int id)=>id==7?"泡泡枪":id==13?"突波":id==12?"复仇女神":id==1?"蛇枪":id==10?"超级飞弹":id==2?"北极星":id==3?"火球":id==4?"机枪":id==5?"飞弹":id==9?"剑":"武器";
        public bool GiveWeapon(int id,int ammo)
        {
            if(id!=7&&id!=13&&id!=12&&id!=1&&id!=10&&id!=2&&id!=3&&id!=4&&id!=5&&id!=9)return false;
            if(id==2)HasPolarStar=true;
            var w=Weapons.Find(a=>a.id==id);if(w==null){w=new WeaponState{id=id};Weapons.Add(w);}w.capacity+=ammo;w.ammo=w.capacity;
            if(!HasSelectedWeapon)SelectWeapon(id);return true;
        }
        public void TakeWeapon(int id){if(id==2)HasPolarStar=false;Weapons.RemoveAll(w=>w.id==id);if(SelectedWeapon==id){SelectedWeapon=0;if(Weapons.Count>0)SelectWeapon(Weapons[0].id);}}
        public bool SelectWeapon(int id)
        {
            if(!HasWeapon(id))return false;if(id!=SelectedWeapon){Hud.Rotate(1);Combat?.ResetTrigger();Sound.Sound(4);}StoreWeaponProgress();SelectedWeapon=id;
            var w=Weapons.Find(a=>a.id==id);WeaponLevel=w==null?1:w.level;WeaponExperience=w==null?0:w.experience;return true;
        }
        public void CycleWeapon(int step)
        {
            if(HasPolarStar&&!Weapons.Exists(w=>w.id==2))Weapons.Insert(0,new WeaponState{id=2,level=WeaponLevel,experience=WeaponExperience});
            if(Weapons.Count==0)return;int i=Weapons.FindIndex(w=>w.id==SelectedWeapon);SelectWeapon(Weapons[(i+step+Weapons.Count)%Weapons.Count].id);Hud.Rotate(step);
        }
        public WeaponState[] SaveWeapons(){StoreWeaponProgress();return Weapons.Select(w=>new WeaponState{id=w.id,level=w.level,experience=w.experience,ammo=w.ammo,capacity=w.capacity}).ToArray();}
        private void StoreWeaponProgress(){var w=Weapons.Find(a=>a.id==SelectedWeapon);if(w!=null){w.level=WeaponLevel;w.experience=WeaponExperience;}}
        public void RefillWeapons(){foreach(var w in Weapons)w.ammo=w.capacity;}
        public bool SpendAmmo(){var w=Weapons.Find(a=>a.id==SelectedWeapon);if(w==null||w.capacity==0)return true;if(w.ammo==0){Sound.Sound(37);return false;}w.ammo--;return true;}
        public int ExperienceThreshold(int level)=>SelectedWeapon==7?new[]{10,20,5}[level-1]:SelectedWeapon==13?new[]{40,60,200}[level-1]:SelectedWeapon==12?1:SelectedWeapon==1?new[]{30,40,16}[level-1]:SelectedWeapon==10?new[]{30,60,10}[level-1]:SelectedWeapon==3?new[]{10,20,20}[level-1]:SelectedWeapon==4?new[]{30,40,10}[level-1]:SelectedWeapon==5?new[]{10,20,10}[level-1]:SelectedWeapon==9?new[]{30,60,0}[level-1]:new[]{10,20,10}[level-1];
        private void StepWeaponRecharge(bool held)
        {
            if(SelectedWeapon==7){
                if(!held&&++bubbleRecharge>(WeaponLevel==1?20:1)){
                    bubbleRecharge=0;var bubble=Weapons.Find(a=>a.id==7);
                    if(bubble!=null)bubble.ammo=Math.Min(bubble.capacity,bubble.ammo+1);
                }
                return;
            }
            if(SelectedWeapon!=4)return;if(held){rechargeTicks=0;return;}
            if(++rechargeTicks>((Equipment&8)!=0?1:4)){rechargeTicks=0;var w=Weapons.Find(a=>a.id==4);if(w!=null)w.ammo=Math.Min(w.capacity,w.ammo+1);}
        }
    }
    public sealed partial class OpeningCombat
    {
        private int automaticWait;
        public void HeldFire(bool held,int direction){if(!held){automaticWait=6;return;}if(++automaticWait>=6){automaticWait=0;Fire(direction);}}
        public sealed partial class Shot
        {
            internal OpeningCombat owner;
            public int Code,cond=128,flag,life,life_count,bbits,damage,enemyXL,enemyYL,blockXL,blockYL;
            public int act_no,act_wait,ani_no,ani_wait,count1,count2,tgt_x,tgt_y,direct;
            public StageActor.Frame rect;
            public int x{get=>X;set=>X=value;}public int y{get=>Y;set=>Y=value;}public int xm{get=>DX;set=>DX=value;}public int ym{get=>DY;set=>DY=value;}
            private static uint inc,random=47;
            private const int DIR_LEFT=0,DIR_UP=1,DIR_RIGHT=2,DIR_DOWN=3,SOUND_MODE_PLAY=1,CARET_EXHAUST=7,CARET_SHOOT=3,CARET_PROJECTILE_DISSIPATION=2,CARET_PROJECTILE_DISSIPATION_TINY=15;
            private int Random(int lo,int hi){random=random*1664525+1013904223;return lo+(int)(random%(uint)(hi-lo+1));}
            private void SetCaret(int x,int y,int type,int dir)=>owner.game.Effects.Emit(type,x,y,dir);
            private void Vanish(){if(cond!=0)owner.game.WallHit(X,Y,Code);cond=0;}
            private void PlaySoundObject(int sound,int mode)=>owner.game.Sound.Sound(sound,mode);
            private void SetNpChar(int type,int x,int y,int vx,int vy,int dir,object parent,int index){if(StageActor.HasPort(type))owner.game.SpawnActor(type,x,y,vx,vy,dir);}
            private void SetDestroyNpCharUp(int x,int y,int width,int count)=>owner.game.Burst(x,y,width,count,true);
            private void SetBullet(int code,int x,int y,int dir){owner.SpawnBullet(code,x,y,dir);}
        }
        public Shot SpawnBullet(int code,int x,int y,int direction)
        {
            if(Shots.Count>=64)return null;var t=Shot.BulletTable[code];
            var s=new Shot{owner=this,Code=code,Weapon=(code+2)/3,Level=(code-1)%3+1,X=x,Y=y,direct=direction,damage=t[0],life=t[1],life_count=t[2],bbits=t[3],enemyXL=t[4]*512,enemyYL=t[5]*512,blockXL=t[6]*512,blockYL=t[7]*512};
            s.Renderer=new GameObject("Projectile "+code).AddComponent<SpriteRenderer>();s.Renderer.transform.SetParent(parent);s.Renderer.sortingOrder=2;Shots.Add(s);return s;
        }
        private bool FireOther(int direction)
        {
            int id=game.SelectedWeapon,level=game.WeaponLevel;
            if(!game.HasSelectedWeapon||game.Health==0)return false;
            int count=Shots.FindAll(s=>s.Weapon==id).Count;
            if(id==13)return FireSpur(direction,6);
            int limit=id==1?4:id==7?(level==1?4:16):id==3?level+1:id==4?5:id==9?1:id==12?2:level==3?4:level;
            if(count>=limit||((id==5||id==10)&&Shots.FindAll(s=>s.Weapon==id+1).Count>=limit))return false;
            if(Shots.Count+((id==5||id==10)&&level==3?3:1)>64||!game.SpendAmmo())return false;
            int side=game.Player.Direction==0?-1:1;
            bool missile=id==5||id==10;
            int verticalOffset=id==4?3:missile?1:id==7?(level==1?1:3):id==1?3:4;
            int horizontalOffset=id==4?12:6;
            int x=game.Player.X+(direction==1||direction==3?side*verticalOffset:direction==0?-horizontalOffset:horizontalOffset)*512;
            int reach=id==7&&level==1?2:id==1?10:8;
            int y=game.Player.Y+(direction==1?-reach:direction==3?reach:missile?(level==3?1:0):id==1?2:3)*512;
            int code=(id-1)*3+level;
            game.Sound.Sound(id==1?33:id==3||id==9?34:id==4&&level==3?49:id==7?48:id==12?(level==1?117:level==2?49:60):32);
            Muzzle(direction);
            SpawnBullet(code,x,y,direction);
            if(missile&&level==3){
                int px=game.Player.X,py=game.Player.Y;
                if(direction%2==1){SpawnBullet(code,px+1536,py,direction);SpawnBullet(code,px-1536,py,direction);}
                else {SpawnBullet(code,px,py-4096,direction);SpawnBullet(code,px+(direction==0?2048:-2048),py-512,direction);}
            }
            if(id==4&&level==3){if(direction==1)game.Player.VY+=256;if(direction==3){if(game.Player.VY>0)game.Player.VY/=2;if(game.Player.VY> -1024)game.Player.VY=Math.Max(-1024,game.Player.VY-512);}}
            return true;
        }
        private void TickOther(Shot s)
        {
            s.StepSource();if(s.cond==0)return;
            if((s.bbits&4)==0)s.HitTerrain();
            if(s.cond==0)return;
            foreach(var a in game.Actors.ToArray())
            {
                if(!a.Alive||(a.bits&(32|4))==0||(a.bits&(32|8192))==(32|8192)||!a.Touches(s.X,s.Y,s.enemyXL,s.enemyYL))continue;
                if(s.damage<=0&&s.Weapon==14||s.damage<0)continue;
                if(s.damage>0)Impact(a,s);
                if((a.bits&32)!=0){a.Hit(s.damage);s.life--;}
                else if(s.Weapon!=6&&s.Weapon!=11)s.life=0;
                if(s.Weapon==5||s.Weapon==10){s.life=0;break;}
                if(s.life<=0){s.cond=0;break;}
            }
            int w=s.rect.right-s.rect.left,h=s.rect.bottom-s.rect.top;
            s.Renderer.enabled=w>0&&h>0;if(s.Renderer.enabled)s.Renderer.sprite=NewGame.CaveArt.Get("Bullet",s.rect.left,s.rect.top,w,h);
            Draw(s);
        }
    }
}
