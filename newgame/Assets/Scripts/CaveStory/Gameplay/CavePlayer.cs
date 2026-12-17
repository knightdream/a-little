using System;
namespace NewGame.CaveStory
{
    public sealed partial class CavePlayer
    {
        public int X,Y,VX,VY,Flags,Direction;
        public bool Left,Right;
        public void Place(int x,int y){X=x*8192;Y=y*8192;VX=VY=Flags=0;}
        public void Tick(MapData map,bool left,bool right,bool jump,bool pressed,int booster=0,bool running=false,bool windPush=false,int releasedBoost=-1)
        {
            Left=left;Right=right;bool ground=(Flags&0x38)!=0;int divisor=(Flags&0x100)!=0?2:1;
            int max=(running?1160:812)/divisor,resist=51/divisor,accel=(ground?85:32)/divisor;
            if(left&&VX>-max)VX-=accel;if(right&&VX<max)VX+=accel;
            if(left)Direction=0;if(right)Direction=2;
            // Air steering precedes the Booster 2.0 release brake.
            if(releasedBoost==0||releasedBoost==2)VX/=2;
            else if(releasedBoost==1)VY/=2;
            if(ground&&!windPush){if(VX<0)VX=Math.Min(0,VX+resist);if(VX>0)VX=Math.Max(0,VX-resist);}
            if(pressed&&ground&&(Flags&0x2000)==0)VY=-1280/divisor;
            if((Flags&0x1000)!=0)VX-=136;if((Flags&0x2000)!=0)VY-=128;if((Flags&0x4000)!=0)VX+=136;if((Flags&0x8000)!=0)VY+=85;
            if(booster==2){
                if(BoostDirection==0||BoostDirection==2){if((Flags&5)!=0)VY=-256;VX+=Direction==0?-32:32;}
                else if(BoostDirection==1)VY-=32;
            }
            else if(booster==1&&(Flags&0x2000)==0&&VY>-1024){VY-=32;if((Flags&2)!=0)VY=512;}
            else VY+=((Flags&0x2000)==0&&VY<0&&jump?32:80)/divisor;
            if(!pressed)
            {
                if((Flags&0x10)!=0&&VX<0)VY=-VX;if((Flags&0x20)!=0&&VX>0)VY=VX;
                if((Flags&8)!=0&&(((Flags&0x80000)!=0&&VX<0)||((Flags&0x10000)!=0&&VX>0)||(Flags&0x60000)==0x60000))VY=1024;
            }
            int cap=divisor==2&&(Flags&0xf000)==0?767:1535;VX=Math.Max(-cap,Math.Min(cap,VX));VY=Math.Max(-cap,Math.Min(cap,VY));
            if(VX>resist||VX< -resist)X+=VX;Y+=VY;
            ResolveMap(map);
        }
        internal int ImpactVelocity;
        private void ResolveMap(MapData map)
        {
            ImpactVelocity=VY;Flags=0;int bx=X/8192,by=Y/8192;
            for(int i=0;i<4;i++)
            {
                int x=bx+i%2,y=by+i/2;if(x<0||y<0||x>=map.Width||y>=map.Height)continue;
                int a=map.Attribute(x,y),solid=a;
                if(a>=0x70&&a<=0x77)solid=a-0x20;
                switch(solid)
                {
                    case 0x05:case 0x41:case 0x43:case 0x46:case 0x61:Flags|=JudgeHitMyCharBlock(x,y);break;
                    case 0x50:Flags|=JudgeHitMyCharTriangleA(x,y);break;case 0x51:Flags|=JudgeHitMyCharTriangleB(x,y);break;
                    case 0x52:Flags|=JudgeHitMyCharTriangleC(x,y);break;case 0x53:Flags|=JudgeHitMyCharTriangleD(x,y);break;
                    case 0x54:Flags|=JudgeHitMyCharTriangleE(x,y);break;case 0x55:Flags|=JudgeHitMyCharTriangleF(x,y);break;
                    case 0x56:Flags|=JudgeHitMyCharTriangleG(x,y);break;case 0x57:Flags|=JudgeHitMyCharTriangleH(x,y);break;
                }
                if((a==0x42||a==0x62)&&Math.Abs(X-x*8192)<8*512&&Math.Abs(Y-y*8192)<7*512)Flags|=a==0x62?0xD00:0x400;
                if((a>=0x80&&a<=0x83||a>=0xa0&&a<=0xa3)&&Math.Abs(X-x*8192)<11*512&&Math.Abs(Y-y*8192)<14*512)Flags|=0x1000<<(a&3);
                if((a>=0xa0&&a<=0xa3)||a==0x02||a==0x60||a==0x61||(a>=0x70&&a<=0x77))Flags|=JudgeHitMyCharWater(x,y);
            }
        }
    }
}
