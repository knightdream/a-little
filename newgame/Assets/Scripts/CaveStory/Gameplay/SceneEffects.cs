using System;
using UnityEngine;

namespace NewGame.CaveStory
{
    // Coordinates stay in 1/512 pixels until drawing. Presentation never advances from OnGUI.
    public sealed class SceneEffects
    {
        public int FadeMode {get;private set;}
        public int FadeTick {get;private set;}
        public bool Mask {get;private set;}
        private int direction;
        public void Cover(){Mask=true;}
        public void Fade(bool opening,int dir)
        {
            FadeMode=opening?1:2;
            Mask=opening;
            direction=dir;
            FadeTick=0;
        }
        public int Tile(int x,int y)
        {
            if(FadeMode==0)return Mask?15:0;
            int start;
            switch(direction)
            {
                case 0:start=19-x;break;
                case 1:start=14-y;break;
                case 2:start=x;break;
                case 3:start=y;break;
                default:
                    start=Math.Min(x,19-x)+Math.Min(y,14-y);
                    if(FadeMode==1)start=19-start;
                    break;
            }
            int phase=Mathf.Clamp(FadeTick-start,0,15);
            return FadeMode==1?15-phase:phase;
        }
        public void AdvanceFade()
        {
            if(FadeMode==0)return;
            Mask=false;
            if(++FadeTick>36){Mask=FadeMode==2;FadeMode=0;}
        }

        public int FlashMode {get;private set;}
        public int FlashAge {get;private set;}
        public RectInt Vertical,Horizontal;
        int flashX,flashY,radius;
        bool shrinking;
        public void Flash(int x,int y,int mode)
        {
            FlashMode=mode;flashX=x;flashY=y;
            FlashAge=radius=0;shrinking=false;
            Vertical=Horizontal=default;
        }
        public void AdvanceFlash(int cameraX,int cameraY)
        {
            if(FlashMode==0)return;
            FlashAge++;
            if(FlashMode==2)
            {
                Horizontal=FlashAge/2%2==1?new RectInt(0,0,320,240):default;
                if(FlashAge>20)FlashMode=0;
                return;
            }
            if(shrinking)
            {
                radius-=radius/8;
                if(radius<256)FlashMode=0;
                Vertical=default;
            }
            else
            {
                radius+=FlashAge*512;
                int left=Math.Max(0,(flashX-cameraX-radius)/512);
                int right=Math.Min(320,(flashX-cameraX+radius)/512);
                Vertical=new RectInt(left,0,right-left,240);
            }
            int top=Math.Max(0,(flashY-cameraY-radius)/512);
            int bottom=Math.Min(240,(flashY-cameraY+radius)/512);
            Horizontal=new RectInt(0,top,320,bottom-top);
            if(radius>320*512*4){shrinking=true;radius=240*512;}
        }

        struct Particle
        {
            public int kind,x,y,vx,vy,dir,age,limit;
        }
        struct Number
        {
            public object target;
            public int age,offset,value;
        }
        readonly Particle[] particles=new Particle[64];
        readonly Number[] numbers=new Number[16];
        int nextNumber;
        readonly System.Random random=new System.Random(713);
        public int Count(int kind)
        {
            int n=0;
            foreach(var p in particles)if(p.kind==kind)n++;
            return n;
        }
        public int Value(object target,bool negative=true)
        {
            foreach(var n in numbers)if(n.target==target&&(n.value<0)==negative)return n.value;
            return 0;
        }
        public void Reset(bool preserveMask=false)
        {
            Array.Clear(particles,0,particles.Length);
            Array.Clear(numbers,0,numbers.Length);
            nextNumber=FadeMode=FadeTick=FlashMode=0;
            Mask=preserveMask&&Mask;
        }
        public void AddValue(object target,int value)
        {
            if(value==0)return;
            for(int i=0;i<numbers.Length;i++)
            {
                ref var n=ref numbers[i];
                if(n.target!=target||(n.value<0)!=(value<0))continue;
                n.age=32;n.value+=value;return;
            }
            numbers[nextNumber]=new Number{target=target,value=value};
            nextNumber=(nextNumber+1)%numbers.Length;
        }
        public void Emit(int kind,int x,int y,int dir=0)
        {
            int i=0;
            while(i<particles.Length&&particles[i].kind!=0)i++;
            if(i==particles.Length)return;
            ref var p=ref particles[i];
            p=new Particle{kind=kind,x=x,y=y,dir=dir,limit=12};
            switch(kind)
            {
                case 1:p.limit=24;p.vx=random.Next(-1024,1025);p.vy=random.Next(-1024,1);break;
                case 2:p.limit=dir==0?24:dir==1?25:12;break;
                case 5:p.limit=35;p.vx=128;p.vy=-128;break;
                case 7:p.limit=14;p.vx=dir==0?-1024:dir==2?1024:0;p.vy=dir==1?-1024:dir==3?1024:0;break;
                case 9:p.limit=32;break;
                case 10:p.limit=80;break;
                case 11:
                    p.limit=21;
                    double angle=random.Next(256)*Math.PI/128;
                    p.vx=(int)(Math.Cos(angle)*512)*2;p.vy=(int)(Math.Sin(angle)*512)*2;
                    break;
                case 12:p.limit=6;break;
                case 13:
                    p.limit=21;
                    p.vx=dir==0?random.Next(-1536,1537):dir==5?-2048:0;
                    p.vy=dir==0?random.Next(-512,513):dir==1?-512*random.Next(1,4):0;
                    break;
            }
        }
        public void Step(int cameraX,int cameraY)
        {
            AdvanceFlash(cameraX,cameraY);
            for(int i=0;i<particles.Length;i++)
            {
                ref var p=ref particles[i];
                if(p.kind==0)continue;
                if(++p.age>=p.limit){p.kind=0;continue;}
                if(p.kind==9&&p.age<5)p.y-=2048;
                if(p.kind==10&&p.age<20)p.y-=p.dir==0?1024:512;
                if(p.kind==1)p.vy+=64;
                if(p.kind==2&&p.dir==0)p.vy-=16;
                if(p.kind==13&&p.dir==0){p.vx=p.vx*4/5;p.vy=p.vy*4/5;}
                p.x+=p.vx;p.y+=p.vy;
            }
            for(int i=0;i<numbers.Length;i++)
            {
                ref var n=ref numbers[i];
                if(n.target==null)continue;
                if(++n.age<32)n.offset-=256;
                if(n.age>80)n=default;
            }
        }

        Texture2D caret,box,fade;
        static void Blit(Texture2D tex,int x,int y,int u,int v,int w,int h)
        {
            if(h<=0||x>=320||y>=240||x+w<=0||y+h<=0)return;
            GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),tex,
                new Rect((float)u/tex.width,1f-(float)(v+h)/tex.height,(float)w/tex.width,(float)h/tex.height));
        }
        static void Fill(RectInt r)
        {
            if(r.width>0&&r.height>0)GUI.DrawTexture(new Rect(r.x,r.y,r.width,r.height),Texture2D.whiteTexture);
        }
        void DrawParticle(Particle p,int cx,int cy)
        {
            int t=p.age,u=0,v=0,w=8;
            switch(p.kind)
            {
                case 1:u=t/6*8+(p.dir==0?0:64);v=p.dir==0?64:24;break;
                case 2:
                    w=16;
                    if(p.dir==2)u=176+t/3*16;
                    else{v=32;u=p.dir==1?(3-t/2%3)%3*16:t/6*16;}
                    break;
                case 3:w=16;v=48;u=t/3*16;break;
                case 5:u=t<10?32:40;v=64+t/5%2*8;break;
                case 7:u=56+t/2*8;break;
                case 9:w=16;v=80;break;
                case 10:Blit(caret,p.x/512-cx-28,p.y/512-cy-8,0,(p.dir==0?0:96)+t/2%2*16,56,16);return;
                case 11:u=56+t/3*8;v=8;break;
                case 12:u=112+t/3*32;w=32;break;
                case 13:if(t/2%2!=0)return;u=56;v=24;break;
                case 15:v=72;u=t/3*8;break;
                default:return;
            }
            Blit(caret,(p.x-w*256)/512-cx,(p.y-w*256)/512-cy,u,v,w,w);
        }
        void DrawNumber(Number n,int cx,int cy)
        {
            int x,y;
            if(n.target is StageActor a){x=a.x;y=a.y;}
            else if(n.target is CavePlayer player){x=player.X;y=player.Y;}
            else return;
            int value=Math.Min(9999,Math.Abs(n.value));
            int divisor=value>=1000?1000:value>=100?100:value>=10?10:1;
            x=x/512-cx-(divisor==1000?20:divisor==100?16:divisor==10?12:8);
            y=y/512+n.offset/512-4-cy;
            int crop=Math.Max(0,n.age-72);
            Blit(box,x,y,n.value<0?40:32,48+crop,8,8-crop);
            for(;divisor>0;divisor/=10)
                Blit(box,x+=8,y,value/divisor%10*8,(n.value<0?64:56)+crop,8,8-crop);
        }
        public void Draw(Rect viewport,int cx,int cy,bool transition)
        {
            if(Event.current.type!=EventType.Repaint)return;
            if(transition&&FadeMode==0&&!Mask)return;
            var matrix=GUI.matrix;var color=GUI.color;
            GUI.matrix=matrix*Matrix4x4.TRS(viewport.position,Quaternion.identity,new Vector3(viewport.width/320,viewport.height/240,1));
            GUI.BeginGroup(new Rect(0,0,320,240));
            try
            {
                if(transition)
                {
                    if(Mask){GUI.color=new Color32(0,0,32,255);Fill(new RectInt(0,0,320,240));return;}
                    if(!fade)fade=Resources.Load<Texture2D>("CaveStory/Fade");
                    for(int y=0;y<15;y++)for(int x=0;x<20;x++)
                    {
                        int tile=Tile(x,y);
                        if(tile!=0)Blit(fade,x*16,y*16,tile*16,0,16,16);
                    }
                    return;
                }
                if(FlashMode!=0)
                {
                    GUI.color=new Color32(255,255,254,255);
                    Fill(Vertical);Fill(Horizontal);GUI.color=color;
                }
                if(!caret)caret=Resources.Load<Texture2D>("CaveStory/Caret");
                if(!box)box=Resources.Load<Texture2D>("CaveStory/TextBox");
                foreach(var p in particles)if(p.kind!=0)DrawParticle(p,cx,cy);
                foreach(var n in numbers)if(n.target!=null)DrawNumber(n,cx,cy);
            }
            finally{GUI.EndGroup();GUI.matrix=matrix;GUI.color=color;}
        }
    }
}
