using System;
using System.Collections.Generic;
using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class StageActor
    {
        public int Type,Event,FlagId,bits,life,damage,exp,x,y,xm,ym,flag,direct,act_no,act_wait,ani_no,ani_wait,tgt_x,tgt_y,shock;
        public bool Alive=true;
        public struct Bounds {public int back,top,front,bottom;}
        public Bounds hit,view;
        public SpriteRenderer Renderer;
        public bool Enemy=>damage>0||Type==59||Type==64||Type==65||Type==68||Type==88;
        public bool Supported=>IsStageBoss||HasPort(Type);
        public int Slot {get;private set;}
        internal void AssignSlot(int slot)
        {
            Slot=slot;
            if(Renderer!=null)Renderer.sortingOrder=slot-512;
        }
        private string sheet;
        public static List<StageActor> Load(StageEntry stage,HashSet<int> flags,Transform parent,OpeningGame game=null)
        {
            var bytes=Resources.Load<TextAsset>("CaveStory/Maps/"+stage.map+"_pxe").bytes;
            var overrides=new Dictionary<int,RoomEdits.Edit>();
            var room=RoomEdits.Load(stage.map,bytes);
            if(room!=null)foreach(var edit in room.edits)overrides[edit.index]=edit;
            var list=new List<StageActor>();
            if(bytes.Length<8||bytes[0]!='P'||bytes[1]!='X'||bytes[2]!='E'||bytes.Length!=8L+BitConverter.ToInt32(bytes,4)*12)throw new ArgumentException("Invalid PXE");
            for(int o=8;o<bytes.Length;o+=12)
            {
                var a=new StageActor{Game=game,x=Word(bytes,o)*8192,y=Word(bytes,o+2)*8192,FlagId=Word(bytes,o+4),Event=Word(bytes,o+6),Type=Word(bytes,o+8),bits=Word(bytes,o+10)};
                a.direct=(a.bits&4096)!=0?2:0;a.Configure(stage);
                if(overrides.TryGetValue((o-8)/12,out var custom))
                {
                    if(custom.hp>=0)a.life=a.MaxLife=custom.hp;
                    if(custom.damage>=0)a.damage=custom.damage;
                }
                if((a.bits&2048)!=0?!flags.Contains(a.FlagId):(a.bits&16384)!=0&&flags.Contains(a.FlagId))continue;
                // Save/refill stations have their own animation component.
                if(a.Type==16&&a.Event==16||a.Type==17&&a.Event==17)continue;
                a.Renderer=new GameObject("NPC "+a.Type+" event "+a.Event).AddComponent<SpriteRenderer>();a.Renderer.transform.SetParent(parent);a.AssignSlot(170+(o-8)/12);
                a.random+=(uint)a.Slot;
                a.Draw();list.Add(a);
            }
            return list;
        }
        static int Word(byte[] b,int o)=>b[o]|b[o+1]<<8;
        internal static int TypeCount => Resources.Load<TextAsset>("CaveStory/NpcTable").bytes.Length/24;
        private void Configure(StageEntry stage)
        {
            var b=Resources.Load<TextAsset>("CaveStory/NpcTable").bytes;int n=b.Length/24;
            if(Type>=n)throw new ArgumentException("NPC table index");
            destroy_voice=b[n*5+Type];hit_voice=b[n*6+Type];
            bits|=Word(b,Type*2);life=Word(b,n*2+Type*2);MaxLife=life;size=b[n*7+Type];exp=BitConverter.ToInt32(b,n*8+Type*4);damage=BitConverter.ToInt32(b,n*12+Type*4);
            hit=ReadBounds(b,n*16+Type*4);view=ReadBounds(b,n*20+Type*4);
            sheet=Art.sheets[Type];
        }

        [Serializable]
        private sealed class ActorArt
        {
            public string[] sheets=null, bosses=null, alternate=null;
            public PreviewFrame[] standalone=null;
        }
        [Serializable]
        private sealed class PreviewFrame
        {
            public int type=0;
            public int[] left=null, right=null;
        }
        private static ActorArt art;
        private static ActorArt Art => art ?? (art=JsonUtility.FromJson<ActorArt>(
            Resources.Load<TextAsset>("CaveStory/ActorSheets").text));

        // The two cage orientations use different tilesets.
        private string DisplaySheet()
        {
            if (Type==239 && direct==2) return Art.alternate[0];
            return sheet;
        }
        static Bounds ReadBounds(byte[] b,int i)=>new Bounds{back=b[i]*512,top=b[i+1]*512,front=b[i+2]*512,bottom=b[i+3]*512};
        // Linked parts placed directly via PXE have no controller to animate them.
        private bool ShowStandalone()
        {
            if (IsStageBoss || pNpc!=null) return false;
            if ((Type==283 || Type==284) && Game?.Map?.Stage?.boss==7 && Game.BossParts!=null) return false;
            foreach (var entry in Art.standalone)
            {
                if (entry.type!=Type) continue;
                var r=direct==2?entry.right:entry.left;
                rect=new Frame(r[0],r[1],r[2],r[3]);
                return true;
            }
            return false;
        }
        public void Change(int type,int direction,StageEntry stage)
        {
            pendingDamage=0;Type=type;bits&=~0x80ff;act_no=act_wait=ani_no=ani_wait=count1=count2=xm=ym=shock=0;rect=new Frame();Configure(stage);
            if(direction==4)direct=x<Game.Player.X?2:0;else if(direction!=5)direct=direction;
            if(HasPort(Type)&&!ShowStandalone())RunPort();Draw();
        }
        public void Remove(){Alive=false;Renderer.enabled=false;}
        public void Step(CavePlayer player,MapData map)
        {
            if(!Alive||IsStageBoss)return;
            if(pNpc!=null&&!pNpc.Alive){Remove();return;}
            if(HasPort(Type)&&ShowStandalone()){StepDamage();Draw();return;}
            if(HasPort(Type)){RunPort();if(Alive&&(bits&8)==0)Collide(map);}
            StepDamage();Draw();
        }
        public void Draw()
        {
            if(Renderer==null)return;Renderer.enabled=Alive;if(!Alive)return;
            // Dormant boss parts sit above the map in ending scenes whose atlas has no boss frames.
            // The original blitter clips these off-screen parts before sampling their source rectangle.
            if(IsStageBoss&&y+view.bottom<0){Renderer.enabled=false;return;}
            int sx=rect.left,sy=rect.top,w=rect.right-sx,h=rect.bottom-sy;
            if(w<=0||h<=0){Renderer.enabled=false;return;}
            int jitter=shock==0?0:2*((shock/2)%2)-1;
            int left=(x-(direct==0?view.front:view.back))/512+jitter;
            int top=(y-view.top)/512;
            Renderer.sprite=NewGame.CaveArt.Get(DisplaySheet(),sx,sy,w,h);
            Renderer.transform.position=new Vector3((left+w*.5f)/16f,-(top+h*.5f)/16f,0);
        }
        public bool Touches(int px,int py,int hx,int hy)=>Alive&&px+hx>x-(direct==0?hit.front:hit.back)&&px-hx<x+(direct==0?hit.back:hit.front)&&py+hy>y-hit.top&&py-hy<y+hit.bottom;
    }
}
