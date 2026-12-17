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
        public bool Supported=>IsStageBoss||HasPort(Type)||Type==59||Type==64||Type==65||Type==0||Type==15||Type==18||Type==21||Type==30||Type==32||Type==37||Type==39||Type==119||Type==60||Type==61||Type==62;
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
                if(a.Type==16||a.Type==17)continue;
                a.Renderer=new GameObject("NPC "+a.Type+" event "+a.Event).AddComponent<SpriteRenderer>();a.Renderer.transform.SetParent(parent);a.Renderer.sortingOrder=1;
                if(a.Type==64){a.y+=3*512;a.act_no=1;}
                if(a.Type==65){a.tgt_x=a.x;a.tgt_y=a.y;a.act_no=1;a.act_wait=(o/12*17)%51;}
                if(a.Type==30&&a.direct==2)a.y+=8192; // Ported type 21 applies its own one-time offset.
                if(a.Type==62){a.x-=4*512;a.y+=8192;}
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
            else if(Type==64)
            {
                if(act_no==1)
                {
                    direct=x>player.X?0:2;if(tgt_x<100)tgt_x++;
                    if(act_wait>=8&&Near(player,112,80,80))ani_no=1;else{if(act_wait<8)act_wait++;ani_no=0;}
                    if(shock>0||(act_wait>=8&&tgt_x>=100&&Near(player,64,80,48))){act_no=2;ani_no=0;act_wait=0;}
                }
                else if(act_no==2){if(++act_wait>8){act_no=3;ani_no=2;ym=-1535;xm=direct==0?-256:256;}}
                else if(act_no==3&&(flag&8)!=0){xm=0;act_wait=0;ani_no=0;act_no=1;}
                ym=Math.Min(1535,ym+64);x+=xm;y+=ym;Collide(map);
            }
            else if(Type==65)
            {
                if(act_no==1){if(++act_wait>=50){act_wait=0;act_no=2;ym=768;}}
                else{direct=player.X<x?0:2;if(tgt_y<y)ym-=16;if(tgt_y>y)ym+=16;ym=Math.Max(-768,Math.Min(768,ym));}
                x+=xm;y+=ym;Collide(map);if(++ani_wait>1){ani_wait=0;ani_no=(ani_no+1)%3;}
            }
            else if(Type==59)
            {
                bool near=Near(player,64,64,64);
                if(act_no==0)act_no=1;
                if(act_no==1&&near){act_no=2;ani_wait=0;}
                else if(act_no==2&&++ani_wait>2){ani_wait=0;if(++ani_no==2)act_no=3;}
                else if(act_no==3&&!near){act_no=4;ani_wait=0;}
                else if(act_no==4&&++ani_wait>2){ani_wait=0;if(--ani_no==0)act_no=1;}
            }
            else if(Type==32){if(++ani_wait>2){ani_wait=0;ani_no=(ani_no+1)%2;}}
            StepDamage();Draw();
        }
        bool Near(CavePlayer p,int dx,int up,int down)=>x-dx*512<p.X&&x+dx*512>p.X&&y-up*512<p.Y&&y+down*512>p.Y;
        public void Draw()
        {
            if(Renderer==null)return;Renderer.enabled=Alive;if(!Alive)return;
            // Dormant boss parts sit above the map in ending scenes whose atlas has no boss frames.
            // The original blitter clips these off-screen parts before sampling their source rectangle.
            if(IsStageBoss&&y+view.bottom<0){Renderer.enabled=false;return;}
            int sx=0,sy=0,w=16,h=16;
            if(IsStageBoss||HasPort(Type)){sx=rect.left;sy=rect.top;w=rect.right-rect.left;h=rect.bottom-rect.top;if(w<=0||h<=0){Renderer.enabled=false;return;}}
            else switch(Type)
            {
                case 64:sx=ani_no*16;sy=direct==0?0:16;break;
                case 65:sx=32+ani_no*16;sy=direct==0?32:48;break;
                case 59:int frame=shock>0?3:ani_no;sx=frame==0?224:192+frame*16;sy=frame==0?16:80;h=24;break;
                case 18:sx=direct==0?224:192;sy=direct==0?16:112;h=24;break;
                case 15:sx=240;break;
                case 21:sx=224;sy=40;h=8;break;
                case 30:sx=direct==0?48:0;sy=direct==0?0:32;break;
                case 62:sx=272;sy=192;h=24;break;
                case 32:sx=32+ani_no*16;sy=96;break;
                case 37:sx=192;sy=16;break;
                case 39:sx=192;sy=0;break;
                case 119:sx=248;sy=184;w=24;break;
                case 60:sx=0;sy=direct==0?64:80;break;
                case 61:sx=224;sy=direct==0?32:48;break;
                default:Renderer.enabled=false;return;
            }
            Renderer.sprite=NewGame.CaveArt.Get(DisplaySheet(),sx,sy,w,h);
            Renderer.transform.position=new Vector3((x/512-(direct==0?view.front:view.back)/512+w*.5f)/16f,-(y/512-view.top/512+h*.5f)/16f,0);
            Renderer.color=shock>0?new Color(1,.65f,.65f):Color.white;
        }
        public bool Touches(int px,int py,int hx,int hy)=>Alive&&px+hx>x-(direct==0?hit.front:hit.back)&&px-hx<x+(direct==0?hit.back:hit.front)&&py+hy>y-hit.top&&py-hy<y+hit.bottom;
    }
}
