using System.Collections.Generic;
using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed class OpeningStation
    {
        public int X,Y,Type,Event;
        public SpriteRenderer Renderer;
        private int tick,wait,state,animation;
        private uint random=17;
        private int Random(int min,int max){random=random*1664525+1013904223;return min+(int)(random%(uint)(max-min+1));}
        public void Step()
        {
            if(Type==16){if(++tick>2){tick=0;animation=(animation+1)%8;}Renderer.sprite=NewGame.CaveArt.Get("Items",96+animation*16,16,16,16);}
            else
            {
                if(state==0){int a=Random(0,30);state=a<10?1:a<25?2:3;wait=Random(16,64);tick=0;}
                animation=state==1?0:state==3?1:(++tick%2==1?0:1);
                if(--wait==0)state=0;
                Renderer.sprite=NewGame.CaveArt.Get("Items",288+animation*16,0,16,16);
            }
        }
        public static List<OpeningStation> Load(string name,Transform parent,HashSet<int> flags=null)
        {
            var bytes=Resources.Load<TextAsset>("CaveStory/Maps/"+name+"_pxe").bytes;
            var list=new List<OpeningStation>();
            for(int i=8;i+11<bytes.Length;i+=12)
            {
                int type=bytes[i+8]|bytes[i+9]<<8,ev=bytes[i+6]|bytes[i+7]<<8;
                int bits=bytes[i+10]|bytes[i+11]<<8,flagId=bytes[i+4]|bytes[i+5]<<8;
                if(flags!=null&&((bits&2048)!=0?!flags.Contains(flagId):(bits&16384)!=0&&flags.Contains(flagId)))continue;
                if(!((type==16&&ev==16)||(type==17&&ev==17)))continue;
                var station=new OpeningStation{X=bytes[i]|bytes[i+1]<<8,Y=bytes[i+2]|bytes[i+3]<<8,Type=type,Event=ev};
                station.Renderer=new GameObject(type==16?"Save point":"Health refill").AddComponent<SpriteRenderer>();
                station.Renderer.transform.SetParent(parent,false);station.Renderer.transform.localPosition=new Vector3(station.X,-station.Y,0);station.Renderer.sortingOrder=170+(i-8)/12-512;
                station.Step();list.Add(station);
            }
            return list;
        }
    }
}
