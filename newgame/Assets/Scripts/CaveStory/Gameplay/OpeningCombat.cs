using System;
using System.Collections.Generic;
using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class OpeningCombat
    {
        public sealed partial class Shot {public int X,Y,DX,DY,Age,Level,Weapon=2;public SpriteRenderer Renderer;}
        public readonly List<Shot> Shots=new List<Shot>();
        readonly OpeningGame game;readonly Transform parent;
        public OpeningCombat(OpeningGame game,Transform parent){this.game=game;this.parent=parent;}
        public bool Fire(int direction)
        {
            if(game.SelectedWeapon!=2)return FireOther(direction);
            if(!game.HasPolarStar||Shots.FindAll(s=>s.Weapon==2).Count>=2||game.Health==0)return false;
            var p=game.Player;int side=p.Direction==0?-1:1;
            var shot=new Shot{Level=game.WeaponLevel,X=p.X+(direction==1||direction==3?side:direction==0?-6:6)*512,Y=p.Y+(direction==1?-8:direction==3?8:3)*512,DX=direction==0?-4096:direction==2?4096:0,DY=direction==1?-4096:direction==3?4096:0};
            shot.Renderer=new GameObject("Polar Star bullet").AddComponent<SpriteRenderer>();shot.Renderer.transform.SetParent(parent);shot.Renderer.sortingOrder=2;
            shot.Renderer.sprite=NewGame.CaveArt.Get("Bullet",(shot.Level==2?160:128)+(shot.DY!=0?16:0),shot.Level==3?48:32,16,16);Shots.Add(shot);Muzzle(direction);game.Sound.Sound(shot.Level==3?49:32);Draw(shot);return true;
        }
        static void Draw(Shot s){s.Renderer.transform.position=new Vector3(s.X/8192f,-s.Y/8192f,0);}
        public void Tick()
        {
            for(int i=Shots.Count-1;i>=0;i--)
            {
                var s=Shots[i];if(s.Weapon!=2||s.Code!=0){TickOther(s);if(s.cond==0){UnityEngine.Object.Destroy(s.Renderer.gameObject);Shots.RemoveAt(i);}continue;}bool remove=++s.Age>(s.Level==1?8:s.Level==2?12:16);
                if(remove)game.Effects.Emit(3,s.X,s.Y);
                bool terrain=true;
                // Bullet's first logic frame initializes it, subsequent frames move 8 pixels.
                if(!remove&&s.Age>1)
                for(int step=0;step<8&&!remove;step++)
                {
                    s.X+=s.DX/8;s.Y+=s.DY/8;
                    int tx=(s.X+4096)/8192,ty=(s.Y+4096)/8192;
                    if(tx<0||ty<0||tx>=game.Map.Data.Width||ty>=game.Map.Data.Height){remove=true;break;}
                    int attr=game.Map.Data.Attribute(tx,ty);
                    if(attr==0x43){game.BreakTile(s.X,s.Y,tx,ty);terrain=false;game.Map.ChangeTile(tx,ty,(byte)(game.Map.Data.Tile(tx,ty)-1));remove=true;break;}
                    if(attr==0x41||attr==0x61){remove=true;break;}
                    int slope=attr>=0x70&&attr<=0x77?attr-0x20:attr;
                    if(slope>=0x50&&slope<=0x57)
                    {
                        int dx=s.X-tx*8192,dy=s.Y-ty*8192;
                        int[] heights={-dx/2+2048,-dx/2-2048,dx/2-2048,dx/2+2048,dx/2-2048,dx/2+2048,-dx/2+2048,-dx/2-2048};
                        if(slope<0x54?dy<heights[slope-0x50]:dy>heights[slope-0x50]){remove=true;break;}
                    }
                    foreach(var a in game.Actors.ToArray())
                    {
                        if((a.bits&(32|4))==0||(a.bits&(32|8192))==(32|8192)||!a.Touches(s.X,s.Y,s.DX==0?1024:3072,s.DY==0?1024:3072))continue;
                        Impact(a,s);terrain=false;
                        a.Hit(s.Level==1?1:s.Level==2?2:4);remove=true;
                        break;
                    }
                }
                if(remove&&terrain&&s.Age<=(s.Level==1?8:s.Level==2?12:16))game.WallHit(s.X,s.Y,0);
                if(remove){UnityEngine.Object.Destroy(s.Renderer.gameObject);Shots.RemoveAt(i);}else Draw(s);
            }
            game.ResolvePendingEvent();
        }
    }
}
