using System.Collections.Generic;
using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class OpeningCombat
    {
        public sealed partial class Shot
        {
            public int X,Y,DX,DY,Level,Weapon;
            public SpriteRenderer Renderer;
            internal bool fresh;
        }
        public readonly List<Shot> Shots=new List<Shot>();
        // A secondary shot in a later slot acts this tick, an earlier slot waits.
        readonly Shot[] slots=new Shot[64];
        readonly OpeningGame game;
        readonly Transform parent;
        bool prepared,firing;
        public OpeningCombat(OpeningGame game,Transform parent){this.game=game;this.parent=parent;}
        public bool Fire(int direction)
        {
            firing=true;
            try{return FireOther(direction);}
            finally{firing=false;}
        }

        static bool Overlap(StageActor a,Shot b,int w,int h)=>
            a.x-a.hit.back<b.X+w && a.x+a.hit.back>b.X-w &&
            a.y-a.hit.top<b.Y+h && a.y+a.hit.bottom>b.Y-h;

        void HitActor(StageActor a)
        {
            if(!a.Alive||(a.bits&36)==0||(!a.IsStageBoss&&(a.bits&8224)==8224))return;
            foreach(var b in slots)
            {
                if(b==null||b.cond==0||b.fresh||b.damage<0)continue;
                bool shootable=(a.bits&32)!=0;
                if(!(shootable&&Overlap(a,b,b.enemyXL,b.enemyYL))&&
                   !((a.bits&4)!=0&&Overlap(a,b,b.blockXL,b.blockYL)))continue;
                if(shootable)
                {
                    if(b.damage>0){Impact(a,b);a.Hit(b.damage);}
                    if(--b.life<1&&a.IsStageBoss)b.cond=0;
                    if(!a.Alive||(a.bits&32)==0)break;
                }
                else if(b.Weapon==5||b.Weapon==10)b.life--;
                else if((b.bbits&16)==0)
                {
                    Impact(a,b);game.Sound.Sound(31);
                    if(a.IsStageBoss)b.cond=0;else b.life=0;
                }
                else if(!a.IsStageBoss)b.life--;
            }
        }

        // Game.cpp: terrain, NPCs, boss parts, player firing, then bullet actions.
        public void PrepareHits()
        {
            if(prepared)return;
            prepared=true;
            if(Shots.Count==0)return;
            foreach(var b in slots)
            {
                if(b==null||b.fresh)continue;
                b.flag=0;
                if((b.bbits&4)==0)b.HitTerrain();
            }
            int count=game.Actors.Count;
            for(int i=0;i<count;i++)if(!game.Actors[i].IsStageBoss)HitActor(game.Actors[i]);
            if(game.BossParts!=null)foreach(var part in game.BossParts)HitActor(part);
            for(int i=0;i<slots.Length;i++)if(slots[i]?.cond==0)Remove(i);
        }

        void Remove(int i)
        {
            var b=slots[i];
            Object.Destroy(b.Renderer.gameObject);
            Shots.Remove(b);
            slots[i]=null;
        }

        public void Tick()
        {
            PrepareHits();
            prepared=false;
            for(int i=0;i<slots.Length;i++)
            {
                var s=slots[i];
                if(s==null)continue;
                s.fresh=false;
                if(s.life>0)s.StepSource();
                if(slots[i]!=s)continue; // Bubble transformed in its own slot.
                if(s.cond==0||s.life<1){Remove(i);continue;}
                int w=s.rect.right-s.rect.left,h=s.rect.bottom-s.rect.top;
                s.Renderer.enabled=w>0&&h>0;
                if(!s.Renderer.enabled)continue;
                s.Renderer.sprite=NewGame.CaveArt.Get("Bullet",s.rect.left,s.rect.top,w,h);
                var table=Shot.BulletTable[s.Code];
                int dx=s.direct==0?table[10]:s.direct==2?table[8]:table[9];
                int dy=s.direct==1?table[10]:s.direct==3?table[8]:table[9];
                s.Renderer.transform.position=new Vector3((s.X/512-dx+w*.5f)/16f,-(s.Y/512-dy+h*.5f)/16f,0);
            }
            game.ResolvePendingEvent();
        }
    }
}
