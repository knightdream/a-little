using System;
using System.IO;

namespace NewGame.CaveStory
{
    // Audio-thread mixer. The bank holds original Org-02 event columns and unsigned PCM.
    public sealed class CaveMixer
    {
        sealed class Track
        {
            public int tuning, wave;
            public int[] time;
            public byte[] key, length, volume, pan;
        }
        sealed class Song
        {
            public int milliseconds, loop, end;
            public Track[] tracks = new Track[16];
            public Song(BinaryReader r)
            {
                if(new string(r.ReadChars(6))!="Org-02")throw new InvalidDataException("Org-02 expected");
                milliseconds=r.ReadUInt16();r.ReadUInt16();
                loop=r.ReadInt32();end=r.ReadInt32();
                for(int i=0;i<16;i++)
                {
                    var t=tracks[i]=new Track();
                    t.tuning=r.ReadUInt16();t.wave=r.ReadByte();r.ReadByte();
                    t.time=new int[r.ReadUInt16()];
                }
                foreach(var t in tracks)
                {
                    int n=t.time.Length;
                    for(int i=0;i<n;i++)t.time[i]=r.ReadInt32();
                    t.key=r.ReadBytes(n);t.length=r.ReadBytes(n);
                    t.volume=r.ReadBytes(n);t.pan=r.ReadBytes(n);
                }
            }
        }
        sealed class Voice
        {
            public int index, remaining, offset, size, stride;
            public double position, step;
            public float left,right,volume;
            public int pan=6;
            public byte[] pcm;
            public bool loop;
        }
        static readonly int[] Pitch={262,277,294,311,330,349,370,392,415,440,466,494};
        static readonly int[] Size={256,256,128,128,64,32,16,8};
        static readonly int[] Pan={0,43,86,129,172,215,256,297,340,383,426,469,512};
        readonly byte[] waves;
        readonly Song[] songs;
        readonly Voice[] effects=new Voice[160];
        readonly Voice[] notes=new Voice[16];
        readonly Voice[] active=new Voice[160];
        readonly int rate;
        int count,previous,previousTick;
        double untilTick;
        bool fading;
        float gain=1;
        public volatile float MusicVolume=.7f, EffectVolume=.7f;
        public int Current {get;private set;}
        public int Tick {get;private set;}
        public int Loops {get;private set;}
        public int LastEffect {get;private set;}
        public int EffectCount {get;private set;}
        public int SongCount=>songs.Length;
        public int End=>songs[Current].end;
        public int LoopStart=>songs[Current].loop;
        public int TickMs=>songs[Current].milliseconds;
        public CaveMixer(byte[] bank,int sampleRate)
        {
            rate=sampleRate;
            using(var r=new BinaryReader(new MemoryStream(bank)))
            {
                waves=r.ReadBytes(25600);
                for(int n=r.ReadInt32();n>0;n--)
                {
                    int id=r.ReadInt32(),size=r.ReadInt32();
                    effects[id]=new Voice{pcm=r.ReadBytes(size),size=size};
                }
                foreach(var v in effects)if(v!=null)EffectCount++;
                songs=new Song[r.ReadInt32()];
                for(int i=0;i<songs.Length;i++)
                {
                    int size=r.ReadInt32();
                    long end=r.BaseStream.Position+size;
                    songs[i]=new Song(r);
                    r.BaseStream.Position=end;
                }
            }
            for(int i=0;i<16;i++)notes[i]=new Voice();
        }
        public void Music(int id)
        {
            lock(notes)
            {
                if(id<0||id>=songs.Length||(id==Current&&id!=0))return;
                previous=Current;previousTick=Tick;
                Seek(id,0);
            }
        }
        public void Recall(){lock(notes)Seek(previous,previousTick);}
        public void Fade(){lock(notes)fading=true;}
        void Seek(int id,int tick)
        {
            Current=id;Tick=0;Loops=0;untilTick=0;fading=false;gain=1;
            foreach(var v in notes){v.index=v.remaining=0;v.volume=0;v.pan=6;}
            // Replay control events to restore pan/volume and sustained notes on recall.
            while(Tick<tick)Advance();
        }
        void Advance()
        {
            var song=songs[Current];
            if(fading)gain=Math.Max(0,gain-.02f);
            for(int i=0;i<16;i++)
            {
                var v=notes[i];var t=song.tracks[i];
                if(v.remaining>0)v.remaining--;
                while(v.index<t.time.Length&&t.time[v.index]==Tick)
                {
                    int j=v.index++,key=t.key[j];
                    if(t.volume[j]!=255)v.volume=(float)Math.Pow(10,(t.volume[j]*100/127-255)*.004);
                    if(t.pan[j]!=255)v.pan=t.pan[j];
                    int pan=Pan[v.pan]-256;
                    v.left=v.volume*(float)Math.Pow(10,-Math.Max(0,pan)*.005);
                    v.right=v.volume*(float)Math.Pow(10,Math.Min(0,pan)*.005);
                    if(key==255)continue;
                    v.position=0;
                    if(i<8)
                    {
                        int oct=key/12;
                        v.size=Size[oct];v.offset=t.wave*256;v.stride=256/v.size;
                        v.step=(v.size*Pitch[key%12]*(1<<oct)/8+t.tuning-1000)/(double)rate;
                        v.remaining=t.length[j];
                    }
                    else
                    {
                        v.pcm=effects[150+i-8]?.pcm;
                        v.remaining=v.pcm==null?0:int.MaxValue;
                        v.step=(key*800+100)/(double)rate;
                    }
                }
            }
            if(++Tick>=song.end)
            {
                Tick=song.loop;Loops++;
                for(int i=0;i<16;i++)
                {
                    int pos=Array.BinarySearch(song.tracks[i].time,Tick);
                    notes[i].index=pos<0?~pos:pos;
                }
            }
        }
        public bool Playing(int id){lock(notes)return Array.IndexOf(active,effects[id],0,count)>=0;}
        public void Sound(int id,int mode=1,int frequency=22050)
        {
            if(id<=0||id>=effects.Length||effects[id]==null)return;
            lock(notes)
            {
                var v=effects[id];
                int i=Array.IndexOf(active,v,0,count);
                if(mode==0){if(i>=0)active[i]=active[--count];return;}
                if(i<0)active[count++]=v;
                if(i<0||mode>0)v.position=0;
                v.loop=mode<0;v.step=frequency/(double)rate;
                LastEffect=id;
            }
        }
        public void Noise(int kind,int frequency=0)
        {
            lock(notes)
            {
                Sound(40,0);Sound(41,0);Sound(58,0);
                if(kind==1){Sound(40,-1,frequency*10+100);Sound(41,-1,frequency*10+1100);}
                if(kind==2)Sound(58,-1);
            }
        }
        public void StopEffects(){lock(notes)count=0;}
        static float Limit(float x)=>Math.Max(-1f,Math.Min(1f,x));
        public void Render(float[] data,int channels)
        {
            lock(notes)
            {
                for(int p=0;p<data.Length;p+=channels)
                {
                    float l=0,r=0,fx=0;
                    if(Current!=0)
                    {
                        if(untilTick<=0){Advance();untilTick+=TickMs*rate/1000.0;}
                        untilTick--;
                        for(int i=0;i<16;i++)
                        {
                            var v=notes[i];if(v.remaining==0)continue;
                            float sample;
                            if(i<8)
                            {
                                sample=unchecked((sbyte)waves[v.offset+(int)v.position*v.stride])/128f;
                                v.position+=v.step;if(v.position>=v.size)v.position%=v.size;
                            }
                            else
                            {
                                sample=(v.pcm[(int)v.position]-128)/128f;
                                v.position+=v.step;if(v.position>=v.pcm.Length)v.remaining=0;
                            }
                            l+=sample*v.left;r+=sample*v.right;
                        }
                    }
                    for(int i=count-1;i>=0;i--)
                    {
                        var v=active[i];fx+=(v.pcm[(int)v.position]-128)/128f;
                        v.position+=v.step;
                        if(v.position>=v.size)
                        {
                            if(v.loop)v.position%=v.size;
                            else active[i]=active[--count];
                        }
                    }
                    float music=gain*MusicVolume;
                    fx*=EffectVolume*.55f;
                    data[p]=Limit(l*music+fx);
                    if(channels>1)data[p+1]=Limit(r*music+fx);
                }
            }
        }
    }
}
