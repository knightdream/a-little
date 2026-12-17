using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class StageActor
    {
        public bool IsStageBoss;
        private int bossCond;
        private int cond {get=>IsStageBoss?bossCond:Alive?128:0;set{bossCond=value;Alive=(value&128)!=0;}}
        private int code_event {get=>Event;set=>Event=value;}
        private int hit_voice;
        public void CopyBoss(StageActor a){cond=a.cond;view=a.view;hit=a.hit;bits=a.bits;x=a.x;y=a.y;direct=a.direct;hit_voice=a.hit_voice;size=a.size;life=a.life;damage=a.damage;exp=a.exp;xm=a.xm;ym=a.ym;xm2=a.xm2;ym2=a.ym2;act_no=a.act_no;act_wait=a.act_wait;ani_no=a.ani_no;ani_wait=a.ani_wait;count1=a.count1;count2=a.count2;tgt_x=a.tgt_x;tgt_y=a.tgt_y;Event=a.Event;rect=a.rect;pNpc=a.pNpc;shock=a.shock;flag=a.flag;}
        public static StageActor CreateBossPart(OpeningGame game,Transform parent,int index)
        {
            var a=new StageActor{Game=game,Type=-1,IsStageBoss=true,Alive=index==0,bossCond=index==0?128:0,sheet="Npcs/"+Art.bosses[game.Map.Stage.boss]};
            a.Renderer=new GameObject("Boss part "+index).AddComponent<SpriteRenderer>();a.Renderer.transform.SetParent(parent);a.Renderer.sortingOrder=-513-index;return a;
        }
        public void HitBoss(int amount)
        {
            var target=(cond&16)!=0?Game.BossParts[0]:this;if(target.life<=0)return;
            target.AccumulateDamage(amount);
            target.life=System.Math.Max(0,target.life-amount);
            if(target.shock==0)Game.Sound.Sound(hit_voice!=0?hit_voice:target.hit_voice);
            target.shock=shock=8;Draw();if(target!=this)target.Draw();
            if(target.life==0){Game.FinishBossBar(target);target.bits&=~32;if((target.bits&512)!=0)Game.QueueEvent(target.Event);else{target.cond=0;target.Draw();}}

        }
    }
    public sealed partial class OpeningGame
    {
        public StageActor[] BossParts {get;private set;}
        private bool stageBossBar,bossBarActive;
        public void FinishBossBar(StageActor actor){if(bossBarActive&&((stageBossBar&&BossParts!=null&&actor==BossParts[0])||(!stageBossBar&&actor.Event==BossEvent)))bossBarActive=false;}
        private void LoadStageBoss()
        {
            bossBarActive=stageBossBar=false;BossParts=null;
            if(Map.Stage.boss<1||Map.Stage.boss>9)return;
            BossParts=new StageActor[20];
            for(int i=0;i<20;i++){BossParts[i]=StageActor.CreateBossPart(this,doorRoot.transform,i);Actors.Add(BossParts[i]);}
            BossParts[0].StepBossSource(Map.Stage.boss);BossParts[0].MaxLife=BossParts[0].life;
        }
        private void StepStageBoss()
        {
            if(BossParts==null)return;
            if(!BossParts[0].Alive){foreach(var part in BossParts)part.Draw();return;}
            BossParts[0].StepBossSource(Map.Stage.boss);
            foreach(var p in BossParts){if(p.Alive&&(p.bits&8)==0)p.Collide(Map.Data);p.StepDamage();p.Draw();}
        }
        public void SetBossAction(int state){if(BossParts!=null){BossParts[0].act_no=state;}}
        public void ShowBossBar(int ev){bossBarActive=true;BossEvent=ev;stageBossBar=ev==0;if(stageBossBar&&BossParts!=null)BossParts[0].MaxLife=System.Math.Max(1,BossParts[0].life);Hud.BindBoss(Boss);}
        public static string BossName(StageActor a)=>a.IsStageBoss?(new[]{"","OMEGA","BALFROG","MONSTER X","CORE","IRONHEAD","TWIN DRAGONS","UNDEAD CORE","HEAVY PRESS","BALLOS"}[a.Game.Map.Stage.boss]):a.Type==36||a.Type==68||a.Type==169?"BALROG":a.Type==118?"CURLY":a.Type==247?"MISERY":a.Type==263?"DOCTOR":a.Type==267?"MUSCLE DOCTOR":a.Type==276?"RED DEMON":a.Type==313?"MA PIGNON":a.Type==340?"BALLOS":a.Type==160?"PUU BLACK":a.Type==140?"TOROKO":"IGOR";
    }
}
