using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace NewGame.CaveStory
{
    [Serializable] public sealed class TeleportPermission {public int slot,ev;}
    public sealed partial class OpeningGame
    {
        public readonly HashSet<int> SeenScenes=new HashSet<int>();
        public void FaceEvent(int target){if(target==0||target==2)Player.Direction=target;else{var a=Actors.Find(n=>n.Alive&&n.Event==target);if(a!=null)Player.Direction=Player.X<a.x?2:0;}}
        public bool Captured,PlayerHidden,WindPush;
        public bool InteractPressed=>interact;
        public int PlayerAnimation=>(int)(clock.Steps/5)%4;
        public void SpawnExperience(int x,int y,int value){while(value>0){int v=value>=20?20:value>=5?5:1;var a=SpawnActor(1,x,y,0,0,0);if(a==null)break;a.exp=v;value-=v;}}
        public int ShakeTicks,BossEvent,Equipment;
        private StageActor cameraTarget;
        public void FocusActor(int ev){cameraTarget=Actors.Find(a=>a.Alive&&a.Event==ev);}
        public void FocusPlayer(){cameraTarget=null;}
        public readonly Dictionary<int,int> Teleports=new Dictionary<int,int>();
        private int pendingEvent=-1;
        public bool TeleportMenu {get;private set;}
        public StageActor Boss=>!bossBarActive?null:stageBossBar&&BossParts!=null&&BossParts[0].Alive&&BossParts[0].life>0?BossParts[0]:Actors.Find(a=>a.Alive&&a.life>0&&a.Event==BossEvent&&(a.bits&512)!=0);
        public void QueueEvent(int ev){if(pendingEvent<0)pendingEvent=ev;}
        public void ResolvePendingEvent(){if(pendingEvent>=0&&!Script.Active){int ev=pendingEvent;pendingEvent=-1;StartEvent(ev);}}
        public StageActor SpawnActor(int type,int x,int y,int vx,int vy,int direction)
        {
            if(Actors.FindAll(a=>a.Alive&&!a.IsStageBoss).Count>=512)return null;
            var actor=StageActor.Spawn(this,type,x,y,vx,vy,direction,doorRoot.transform);Actors.Add(actor);return actor;
        }
        public void RemoveActorType(int type){foreach(var a in Actors)if(a.Type==type)a.Remove();}
        public void AnimateActors(int ev,int state,int direction){foreach(var a in Actors)if(a.Alive&&a.Event==ev)a.Animate(state,direction);}
        public void StepScriptFrame()
        {
            if(Flow!=GameFlow.Playing||!Script.Active)return;
            if(!Script.WorldFrozen){StepActors(false);if(Flow!=GameFlow.Playing)return;if(!Captured&&!PlayerHidden){TickPlayer(false,false,false,false,false,false);ResolveActorSolids();}}
            Script.Tick();FollowCamera();Draw();
        }
        private void StepActors(bool collisions)
        {
            if(ShakeTicks>0)ShakeTicks--;
            StepStageBoss();
            int count=Actors.Count;
            for(int i=0;i<count;i++)
            {
                var a=Actors[i];a.Step(Player,Map.Data);
                if(!collisions||!a.Alive)continue;
                if((a.Type==1||a.Type==87||a.Type==86&&(HasWeapon(5)||HasWeapon(10)))&&a.Touches(Player.X,Player.Y,4*512,7*512))
                {if(a.Type==1)GainExperience(a.exp);else if(a.Type==86){var w=Weapons.Find(n=>n.id==(HasWeapon(10)?10:5));w.ammo=Math.Min(w.capacity,w.ammo+a.exp);}else Heal(a.exp);a.Remove();continue;}
                if(a.Enemy&&(a.bits&128)==0&&(a.bits&8192)==0&&!Captured&&a.Touches(Player.X,Player.Y,4*512,7*512)){Damage(a.damage);if(invincible==128)Player.VX=Player.X<a.x?-512:512;}
                if((a.bits&256)!=0&&a.Touches(Player.X,Player.Y,4*512,7*512))QueueEvent(a.Event);
            }
            for(int i=Actors.Count-1;i>=0;i--)if(!Actors[i].Alive&&!Actors[i].IsStageBoss){Destroy(Actors[i].Renderer.gameObject);Actors.RemoveAt(i);}
        }
        public void ResolveActorSolids()
        {
            foreach(var a in Actors)
            {
                if(!a.Alive)continue;
                if((a.bits&1)!=0)
                {
                    int hit=ResolveSoftActor(a);Player.Flags|=hit;
                    if((a.bits&128)!=0&&(((hit&4)!=0&&a.xm<0)||((hit&1)!=0&&a.xm>0)||((hit&8)!=0&&a.ym<0)||((hit&2)!=0&&a.ym>0)))Damage(a.damage);
                    continue;
                }
                if((a.bits&64)==0||!a.Touches(Player.X,Player.Y,2560,4096))continue;
                int l=Player.X+2560-(a.x-a.hit.back),r=a.x+a.hit.front-(Player.X-2560);
                int u=Player.Y+4096-(a.y-a.hit.top),d=a.y+a.hit.bottom-(Player.Y-4096);
                int m=Math.Min(Math.Min(l,r),Math.Min(u,d));
                if(m==l){Player.X-=l;Player.VX=0;Player.Flags|=4;}
                else if(m==r){Player.X+=r;Player.VX=0;Player.Flags|=1;}
                else if(m==u){Player.Y-=u;Player.VY=Math.Min(0,Player.VY);Player.Flags|=8;}
                else{Player.Y+=d;Player.VY=Math.Max(0,Player.VY);Player.Flags|=2;}
            }
        }
        public void ShowTeleportMenu()
        {
            TeleportMenu=true;ShowMessage(Teleports.Count==0?"No permission to teleport.":"Choose a destination:");
        }
        public bool SelectTeleport(int slot)
        {
            if(!TeleportMenu||!Teleports.TryGetValue(slot,out int ev))return false;
            TeleportMenu=false;dialogue=null;StartEvent(ev);return true;
        }
        private void CancelTeleport(){TeleportMenu=false;dialogue=null;Script.Stop();}
        private void DrawVillageUI()
        {
            if(TeleportMenu)
            {
                GUILayout.BeginArea(new Rect(Screen.width/2-200,Screen.height/2+115,400,150),GUI.skin.box);
                foreach(var pair in Teleports.ToArray())if(GUILayout.Button(pair.Key==1?"Egg Corridor":pair.Key==2?"Grasstown":pair.Key==3?"Sand Zone":"Destination "+pair.Key))SelectTeleport(pair.Key);
                if(GUILayout.Button("Cancel"))CancelTeleport();GUILayout.EndArea();
            }
            var boss=Boss;
            if(boss!=null)
            {
                GUI.Box(new Rect(Screen.width/2-160,40,320,27),BossName(boss)+"  "+Math.Max(0,boss.life)+" / "+boss.MaxLife);
                var old=GUI.color;GUI.color=Color.red;GUI.DrawTexture(new Rect(Screen.width/2-158,69,316*Mathf.Clamp01((float)boss.life/boss.MaxLife),5),Texture2D.whiteTexture);GUI.color=old;
            }
        }
    }
}
