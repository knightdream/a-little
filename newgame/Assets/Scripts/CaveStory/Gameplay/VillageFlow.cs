using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace NewGame.CaveStory
{
    [Serializable] public sealed class TeleportPermission {public int slot,ev;}
    public sealed partial class OpeningGame
    {
        public readonly HashSet<int> MappedStages=new HashSet<int>();
        // INP addresses inactive NPCs by event, even after the actor cleanup pass.
        readonly List<StageActor> inactiveEvents=new List<StageActor>();
        internal void RestoreCheckable(int ev,int type,int direction)
        {
            for(int i=inactiveEvents.Count-1;i>=0;i--)
            {
                var actor=inactiveEvents[i];
                if(actor.Event!=ev)continue;
                Actors.Add(actor);
                inactiveEvents.RemoveAt(i);
            }
            foreach(var actor in Actors.ToArray())
            {
                if(actor.Alive||actor.IsStageBoss||actor.Event!=ev)continue;
                if(npcSlots[actor.Slot]?.Alive==true)
                {
                    int slot=Array.FindIndex(npcSlots,a=>a==null||!a.Alive);
                    while(slot>=0&&stationSlots[slot])slot=Array.FindIndex(npcSlots,slot+1,a=>a==null||!a.Alive);
                    if(slot<0)continue;
                    actor.AssignSlot(slot);
                }
                npcSlots[actor.Slot]=actor;
                actor.Alive=true;
                actor.bits|=8192;
                actor.Change(type,direction,Map.Stage);
            }
        }
        public readonly HashSet<int> SeenScenes=new HashSet<int>();
        public void FaceEvent(int target){SetBackPose(target==3);if(target==3)return;if(target==0||target==2)Player.Direction=target;else{var a=Actors.Find(n=>n.Alive&&n.Event==target);if(a!=null)Player.Direction=Player.X<a.x?2:0;}}
        public bool Captured,PlayerHidden,WindPush;
        public bool InteractPressed=>interact;
        public void SpawnExperience(int x,int y,int value){while(value>0){int v=value>=20?20:value>=5?5:1;var a=SpawnActor(1,x,y,0,0,0);if(a==null)break;a.exp=v;value-=v;}}
        public int ShakeTicks,BossEvent,Equipment;
        private StageActor cameraTarget;
        private int focusSpeed=16;
        public void FocusActor(int ev,int speed=8)
        {
            var actor=Actors.Find(a=>!a.IsStageBoss&&a.Event==ev);
            if(actor==null)return;
            focusSpeed=Math.Max(1,speed);
            cameraTarget=actor;
        }
        public void FocusPlayer(int speed=16){focusSpeed=Math.Max(1,speed);cameraTarget=null;}
        public readonly Dictionary<int,int> Teleports=new Dictionary<int,int>();
        private int pendingEvent=-1;
        public bool TeleportMenu {get;private set;}
        public StageActor Boss=>!bossBarActive?null:stageBossBar&&BossParts!=null&&BossParts[0].Alive&&BossParts[0].life>0?BossParts[0]:Actors.Find(a=>a.Alive&&a.life>0&&a.Event==BossEvent&&(a.bits&512)!=0);
        public void QueueEvent(int ev){if(pendingEvent<0)pendingEvent=ev;}
        public void ResolvePendingEvent(){if(pendingEvent>=0&&!Script.Active){int ev=pendingEvent;pendingEvent=-1;StartEvent(ev);}}
        readonly StageActor[] npcSlots=new StageActor[512];
        readonly bool[] stationSlots=new bool[512];
        void IndexActors()
        {
            Array.Clear(npcSlots,0,npcSlots.Length);
            Array.Clear(stationSlots,0,stationSlots.Length);
            foreach(var a in Actors)if(a.Alive&&!a.IsStageBoss)npcSlots[a.Slot]=a;
            foreach(var station in Stations)stationSlots[station.Renderer.sortingOrder+512]=true;
        }
        public StageActor SpawnActor(int type,int x,int y,int vx,int vy,int direction,int start=0)
        {
            int slot=start;
            while(slot<512&&(stationSlots[slot]||npcSlots[slot]?.Alive==true))slot++;
            if(slot>=512)return null;
            var actor=StageActor.Spawn(this,type,x,y,vx,vy,direction,doorRoot.transform);
            actor.AssignSlot(slot);
            npcSlots[slot]=actor;
            Actors.Add(actor);
            return actor;
        }
        public void RemoveActorType(int type){foreach(var a in Actors)if(a.Type==type)a.Remove();}
        public void AnimateActors(int ev,int state,int direction){Actors.Find(a=>a.Alive&&a.Event==ev)?.Animate(state,direction);}
        public void StepScriptFrame()
        {
            if(Flow!=GameFlow.Playing||InventoryOpen||AreaMapOpen||TeleportMenu)return;
            if(ItemInspection){Script.Tick();CompleteItemInspection();return;}
            if(IslandActive){StepIsland();return;}
            AdvanceMapName();
            if(CreditsActive)Roll.Step(this);
            if(!Script.Active)return;
            if(!Script.WorldFrozen){if(Health>0)StepPlayerTimers();StepActors(false);Effects.Step(frameX,frameY);if(Flow!=GameFlow.Playing)return;if(Health>0&&!CreditsActive&&!Captured&&!PlayerHidden){TickPlayer(false,false,false,false,false,false,control:false);ResolveActorSolids();up=aimDown=false;StepPose(false,false);}FollowCamera();}
            Hud.StepBoss(Boss);
            Script.Tick();Draw();
        }
        private void StepActors(bool collisions)
        {
            IndexActors();
            // Newly spawned actors only run this tick if their slot is still ahead.
            for(int i=0;i<npcSlots.Length;i++)npcSlots[i]?.Step(Player,Map.Data);
            StepStageBoss();
            Map.AdvanceScene();
            int count=Actors.Count;
            for(int i=0;i<count;i++)
            {
                var a=Actors[i];
                if(collisions&&Health==0)break;
                if(!collisions||!a.Alive)continue;
                if((a.Type==1||a.Type==87||a.Type==86&&(HasWeapon(5)||HasWeapon(10)))&&a.Touches(Player.X,Player.Y,4*512,7*512))
                {Sound.Sound(a.Type==1?14:a.Type==86?42:20);if(a.Type==1){GainExperience(a.exp);}else if(a.Type==86){var w=Weapons.Find(n=>n.id==(HasWeapon(10)?10:5));w.ammo=Math.Min(w.capacity,w.ammo+a.exp);}else Heal(a.exp);a.Remove();continue;}
                if(a.Enemy&&(a.bits&128)==0&&(a.bits&8192)==0&&!Captured&&a.Touches(Player.X,Player.Y,4*512,7*512)){Damage(a.damage);}
                if((a.bits&256)!=0&&a.Touches(Player.X,Player.Y,4*512,7*512))QueueEvent(a.Event);
            }
            for(int i=Actors.Count-1;i>=0;i--)if(!Actors[i].Alive&&!Actors[i].IsStageBoss){
                var actor=Actors[i];
                if(actor.Event!=0)inactiveEvents.Add(actor);
                else Destroy(actor.Renderer.gameObject);
                Actors.RemoveAt(i);
            }
        }
        private StageActor solidInteraction;
        public void ResolveActorSolids()
        {
            solidInteraction=null;
            foreach(var a in Actors)
            {
                if(!a.Alive)continue;
                int hit;
                if((a.bits&1)!=0)hit=ResolveSoftActor(a);
                else if((a.bits&64)!=0)hit=ResolveHardActor(a);
                else continue;
                if(hit!=0&&(a.bits&8192)!=0)solidInteraction=a;
                Player.Flags|=hit;
                if((a.bits&128)==0||a.damage<=0||Captured)continue;
                if(!a.IsStageBoss&&((a.bits&8192)!=0||Script.Active&&!Script.FreeControl))continue;
                bool side=(hit&4)!=0&&a.xm<0||(hit&1)!=0&&a.xm>0;
                bool vertical=(hit&8)!=0&&a.ym<0||(hit&2)!=0&&a.ym>0;
                // HitMyCharBoss only tests horizontal motion for directional damage.
                if(side||(!a.IsStageBoss&&vertical))Damage(a.damage);
            }
        }
        public void ShowTeleportMenu()
        {
            TeleportSelection=0;TeleportMenu=true;ClearMenuInput();ShowMessage(Teleports.Count==0?"尚未取得传送许可。":"请选择目的地");
        }
        public bool SelectTeleport(int slot)
        {
            if(!TeleportMenu||!Teleports.TryGetValue(slot,out int ev))return false;
            TeleportMenu=false;dialogue=null;ClearMenuInput();StartEvent(ev);return true;
        }
        public void CancelTeleport(){TeleportMenu=false;dialogue=null;ClearMenuInput();StartEvent(0);}

    }
}
