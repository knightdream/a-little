using UnityEngine;

namespace NewGame.CaveStory
{
    // MycParam and BossLife advance at 50 Hz. IMGUI may repaint several times per tick.
    public sealed class HudState
    {
        struct Trail
        {
            public int value;
            int wait;
            public void Step(int current)
            {
                if(current>=value){value=current;wait=0;}
                else if(++wait>30)value--;
            }
        }
        Trail health,boss;
        StageActor target;
        int flashPhase;
        public int Health=>health.value;
        public int BossHealth=>boss.value;
        public int BossMaximum {get;private set;}
        public int WeaponX {get;private set;}=16;
        public int AirTicks {get;private set;}
        public int ExperienceTicks {get;private set;}
        public bool ExperienceFlash {get;private set;}

        public void Reset(int hp)
        {
            Heal(hp);
            BindBoss(null);
            AirTicks=ExperienceTicks=0;
            ExperienceFlash=false;
            WeaponX=16;
        }
        public void Heal(int hp)=>health=new Trail{value=hp};
        public void BindBoss(StageActor actor)
        {
            target=actor;
            BossMaximum=actor?.life??0;
            boss=new Trail{value=BossMaximum};
        }
        public void StepBoss(StageActor actor)
        {
            if(actor!=target)BindBoss(actor);
            if(actor!=null)boss.Step(actor.life);
        }
        public void Oxygen(bool tank,bool wet)=>AirTicks=tank?0:wet?60:Mathf.Max(0,AirTicks-1);
        internal void TickExperience(){if(ExperienceTicks>0)ExperienceTicks--;}
        public void Experience(int weapon)=>ExperienceTicks=weapon==13?10:30;
        public void Rotate(int direction)=>WeaponX=direction<0?0:32;
        public void StepPlayer(int hp,bool blink)
        {
            WeaponX=(int)Mathf.MoveTowards(WeaponX,16,2);
            ExperienceFlash=false;
            if(!blink)
            {
                health.Step(hp);
                if(ExperienceTicks>0)ExperienceFlash=(flashPhase++&2)!=0;
            }
        }
        public static int Width(int value,int max,int width,int inset=0)=>
            max<=0?0:Mathf.Clamp((int)((long)Mathf.Clamp(value,0,max)*width/max)-inset,0,width);

        public int IconX(int index,int selected,int count)
        {
            int x=(index-selected)*16+WeaponX;
            if(x<8)x+=48+count*16;
            else if(x>=24)x+=48;
            if(x>=72+(count-1)*16)x-=48+count*16;
            if(x>=24&&x<72)x-=48;
            return x;
        }
    }

    public sealed partial class OpeningGame
    {
        public HudState Hud {get;}=new HudState();
        public bool HudBlink=>(invincible&2)!=0;
        Texture2D hudIcons;
        void HudTile(int x,int y,int u,int v,int width)
        {
            if(width>0)Slice(textBox,x,y,u,v,width,8);
        }
        void HudNumber(int x,int y,int value,bool twoDigits=false)
        {
            value=Mathf.Clamp(value,0,9999);
            for(int i=0;i<4;i++)
            {
                HudTile(x+24-i*8,y,value%10*8,56,8);
                value/=10;
                if(value==0&&(!twoDigits||i>=1))break;
            }
        }
        void DrawClock(int ticks,bool running)
        {
            if(!textBox)textBox=Resources.Load<Texture2D>("CaveStory/TextBox");
            var time=new TitleRecord(ticks);
            HudTile(16,8,running&&ticks%30<=10?120:112,104,8);
            HudNumber(16,8,time.Minutes);
            HudNumber(36,8,time.Seconds,true);
            HudNumber(48,8,time.Tenths);
            HudTile(46,8,128,104,32);
        }
        void DrawWeapons()
        {
            int x=Hud.WeaponX;
            int selected=Weapons.FindIndex(w=>w.id==SelectedWeapon);
            var weapon=selected<0?null:Weapons[selected];
            if(weapon!=null&&weapon.capacity>0)
            {
                HudNumber(x+32,16,weapon.ammo);
                HudNumber(x+32,24,weapon.capacity);
            }
            else
            {
                HudTile(x+48,16,80,48,16);
                HudTile(x+48,24,80,48,16);
            }
            if(!HudBlink)
            {
                HudTile(x+32,24,72,48,8);
                HudTile(x,32,80,80,16);
                int level=HasSelectedWeapon?WeaponLevel:0;
                HudNumber(x-8,32,level);
                int threshold=level>0?ExperienceThreshold(level):0;
                HudTile(x+24,32,0,72,40);
                if(level==3&&WeaponExperience==threshold)HudTile(x+24,32,40,72,40);
                else HudTile(x+24,32,0,80,HudState.Width(WeaponExperience,threshold,40));
                if(Hud.ExperienceFlash)HudTile(x+24,32,40,80,40);
            }
            if(!hudIcons)hudIcons=Resources.Load<Texture2D>("CaveStory/ArmsImage");
            if(selected<0&&HasPolarStar&&SelectedWeapon==2)Slice(hudIcons,x,16,32,0,16,16);
            for(int i=0;i<Weapons.Count;i++)
                Slice(hudIcons,Hud.IconX(i,selected,Weapons.Count),16,Weapons[i].id*16,0,16,16);
        }
        void DrawPlayerHud()
        {
            if(!HudBlink)
            {
                HudTile(16,40,0,40,64);
                HudTile(40,40,0,32,HudState.Width(Hud.Health,MaxHealth,40,1));
                HudTile(40,40,0,24,HudState.Width(Health,MaxHealth,40,1));
                HudNumber(8,40,Hud.Health);
            }
            DrawWeapons();
            if((Equipment&16)==0&&Hud.AirTicks>0)
            {
                if(Hud.AirTicks%6<4)HudNumber(152,104,Air/10);
                HudTile(120,104,112,Air%30>10?72:80,32);
            }
        }
        void DrawBossHud(StageActor actor)
        {
            HudTile(32,220,0,0,244);
            HudTile(32,228,0,16,244);
            HudTile(72,224,0,32,HudState.Width(Hud.BossHealth,Hud.BossMaximum,198));
            HudTile(72,224,0,24,HudState.Width(actor.life,Hud.BossMaximum,198));
            HudTile(40,224,0,48,32);
        }
        void DrawHud(Rect viewport,bool bossLayer)
        {
            if(Event.current.type!=EventType.Repaint)return;
            var matrix=GUI.matrix;
            GUI.matrix=matrix*Matrix4x4.TRS(viewport.position,Quaternion.identity,new Vector3(viewport.width/320,viewport.height/240,1));
            GUI.BeginGroup(new Rect(0,0,320,240));
            try
            {
                if(!textBox)textBox=Resources.Load<Texture2D>("CaveStory/TextBox");
                if(bossLayer)
                {
                    var actor=Boss;
                    if(actor!=null)DrawBossHud(actor);
                    return;
                }
                bool control=!Script.Active||Script.FreeControl;
                if((Equipment&256)!=0)DrawClock(TrialTicks,control);
                if(control)DrawPlayerHud();
            }
            finally{GUI.EndGroup();GUI.matrix=matrix;}
        }
    }
}
