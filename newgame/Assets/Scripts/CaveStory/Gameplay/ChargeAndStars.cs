using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        public int StarCount {get;private set;}
        public void StepTrigger(bool held,bool pressed,int direction)
        {
            StepWeaponRecharge(held);
            Combat.UpdateTrigger(held,pressed,direction);
        }
    }

    public sealed partial class OpeningCombat
    {
        public bool TriggerHeld {get;private set;}
        public int Aim {get;private set;}
        int chargeTicks,bubbleWait,starPhase;
        public void ResetTrigger()
        {
            TriggerHeld=false;
            bubbleWait=0;automaticWait=6;
            if(game.SelectedWeapon==13){game.WeaponLevel=1;game.WeaponExperience=0;}
        }

        public void UpdateTrigger(bool held,bool pressed,int direction)
        {
            bool released=TriggerHeld&&!held;
            TriggerHeld=held;
            Aim=direction;
            if(game.SelectedWeapon==13)
            {
                int level=game.WeaponLevel;
                bool full=level==3&&game.WeaponExperience>=200;
                if(held)
                {
                    game.GainExperience((game.Equipment&8)!=0?3:2);
                    if(!full&&game.WeaponLevel==3&&game.WeaponExperience>=200)game.Sound.Sound(65);
                    else if(!full&&++chargeTicks%4==0)game.Sound.Sound(58+level);
                }
                else {game.WeaponLevel=1;game.WeaponExperience=0;}
                if(pressed||released&&level>1)
                    FireSpur(direction,level==1?6:level==2?37:full?39:38);
            }
            else if(game.SelectedWeapon==7&&game.WeaponLevel>1)
            {
                if(!held)bubbleWait=0;
                else if(bubbleWait--<=0){Fire(direction);bubbleWait=6;}
            }
            else if(game.SelectedWeapon==4)HeldFire(held,direction);
            else if(pressed)Fire(direction);
        }

        bool FireSpur(int direction,int code)
        {
            if(Shots.Exists(s=>s.Weapon==13||s.Weapon==14))return false;
            var p=game.Player;
            int dx=direction==0?-6:direction==2?6:p.Direction==0?-1:1;
            int dy=direction==1?-8:direction==3?8:3;
            if(SpawnBullet(code,p.X+dx*512,p.Y+dy*512,direction)==null)return false;
            Muzzle(direction);
            game.Sound.Sound(code==6?49:code+25);
            return true;
        }

        // Star.cpp uses a chain of three accelerations and one rotating contact slot.
        readonly Vector2Int[] positions=new Vector2Int[3];
        readonly Vector2Int[] speeds={new Vector2Int(1024,-512),new Vector2Int(-512,1024),new Vector2Int(512,512)};
        readonly SpriteRenderer[] stars=new SpriteRenderer[3];
        bool initialized;
        public void StepStars()
        {
            var target=new Vector2Int(game.Player.X,game.Player.Y);
            starPhase=(starPhase+1)%3;
            for(int i=0;i<3;i++)
            {
                if(!initialized)positions[i]=new Vector2Int(game.Player.X,game.Player.Y);
                var p=positions[i];var v=speeds[i];
                v.x=Mathf.Clamp(v.x+(target.x<p.x?-128:128),-2560,2560);
                v.y=Mathf.Clamp(v.y+(target.y<p.y?-170:170),-2560,2560);
                speeds[i]=v;target=positions[i]=p+v;
                bool active=(game.Equipment&128)!=0&&i<game.StarCount&&!game.PlayerHidden;
                if(!active){if(stars[i]!=null)stars[i].enabled=false;continue;}
                if(stars[i]==null)
                {
                    var r=stars[i]=new GameObject("Following star").AddComponent<SpriteRenderer>();
                    r.transform.SetParent(parent);r.sortingOrder=5;
                    r.sprite=NewGame.CaveArt.Get("Player",192,i*8,8,8);
                }
                stars[i].enabled=true;
                stars[i].transform.position=new Vector3(target.x/8192f,-target.y/8192f,0);
                if(i==starPhase)SpawnBullet(45,target.x,target.y,0);
            }
            initialized=true;
        }
    }
}
