using System;
using System.Collections.Generic;
using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        public bool IntroActive {get;private set;}
        public int IntroFrame {get;private set;}
        public int IslandFrame {get;private set;}
        public int IslandY {get;private set;}
        public bool IslandActive {get;private set;}
        public CreditRoll Roll {get;private set;}
        internal bool transmissionSeen;
        Texture2D island;

        void ResetCinema()
        {
            IntroActive=IslandActive=CreditsActive=false;
            Roll=null;
            IntroFrame=IslandFrame=CreditIllustration=EndingKind=0;
        }

        public void BeginIntro()
        {
            Enter("Kings",3,3);
            IntroActive=true;
            Sound.Music(0);
            Effects.Cover();
            Script.Start(100);
            Draw();
        }

        public void SkipIntro()
        {
            if(IntroActive)IntroFrame=500;
        }

        public void StepIntro()
        {
            if(!IntroActive)return;
            if(IntroFrame<500)
            {
                AdvanceMapName();
                StepActors(false);
                Effects.Step(frameX,frameY);
                FollowCamera();
                Script.Tick();
                Draw();
            }
            if(++IntroFrame>=525)ShowTitle();
        }

        // The menu runs the prologue. Gameplay probes can still start directly in Start.
        void BeginStory(bool extended)
        {
            StartNewGame(extended);
            Player.Direction=2;
            FocusPlayer(16);
            if(transmissionSeen)SeenScenes.Add(5);
            Effects.Cover();
            Sound.Music(0);
            StartEvent(200);
        }

        public void BeginIsland(int mode)
        {
            EndingKind=mode==1?2:1;
            PlayerHidden=true;
            IslandFrame=0;
            IslandY=64*512;
            IslandActive=true;
            if(!island)island=Resources.Load<Texture2D>("CaveStory/Npcs/Island");
            StepIsland();
        }

        void StepIsland()
        {
            if(IslandFrame>=(EndingKind==1?900:751))
            {
                IslandActive=false;
                Script.Tick();
                return;
            }
            if(EndingKind==1||IslandFrame<350)IslandY+=512/10;
            else if(IslandFrame<500)IslandY+=512/20;
            else if(IslandFrame<600)IslandY+=512/40;
            IslandFrame++;
        }

        public void BeginCredits()
        {
            Roll=new CreditRoll(StageScript.Decode(Resources.Load<TextAsset>("CaveStory/Credit").bytes));
            CreditsActive=true;
            PlayerHidden=true;
        }

        public void ShowIllustration(int id)
        {
            CreditIllustration=id;
            Roll?.Slide(id);
        }

        public void HideIllustration()
        {
            CreditIllustration=0;
            Roll?.Slide(0);
        }

        internal static void Crop(Texture2D t,int x,int y,int u,int v,int w,int h)
        {
            GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),t,
                new Rect((float)u/t.width,1f-(float)(v+h)/t.height,(float)w/t.width,(float)h/t.height));
        }

        // Use an opaque fill to keep the underlying map out of the cinematic frame.
        internal static void Blackout(Rect bounds)
        {
            var old=GUI.color;
            GUI.color=Color.black;
            GUI.DrawTexture(bounds,Texture2D.whiteTexture);
            GUI.color=old;
        }

        void DrawCinema(Rect viewport)
        {
            if(IntroActive&&IntroFrame>=500)Blackout(viewport);
            if(!IslandActive&&!CreditsActive)return;
            var matrix=GUI.matrix;
            GUI.matrix=matrix*Matrix4x4.TRS(viewport.position,Quaternion.identity,new Vector3(viewport.width/320,viewport.height/240,1));
            GUI.BeginGroup(new Rect(0,0,320,240));
            try
            {
                if(IslandActive)
                {
                    Blackout(new Rect(0,0,320,240));
                    GUI.BeginGroup(new Rect(80,80,160,80));
                    try
                    {
                        Crop(island,0,0,0,0,160,80);
                        Crop(island,68,IslandY/512-92,160,0,40,24);
                        Crop(island,0,48,160,48,160,32);
                    }
                    finally{GUI.EndGroup();}
                }
                else Roll.Draw();
            }
            finally{GUI.EndGroup();GUI.matrix=matrix;}
            if(IslandActive)DrawHud(viewport,false);
        }
    }

    // Credit.tsc advances separately from the map script, one command per 20 ms.
    public sealed class CreditRoll
    {
        sealed class Strip
        {
            public int x,y,cast;
            public string text;
        }
        readonly List<Strip> strips=new List<Strip>(16);
        readonly string source;
        readonly Texture2D casts;
        Texture2D illustration;
        GUIStyle font;
        int pos,wait,x,slide;
        public int Left {get;private set;}=-160;
        public event Action<string> Trace;
        public int Lines {get;private set;}
        public int Ticks {get;private set;}
        public bool Stopped {get;private set;}
        public bool Ballos {get;private set;}
        public string LastLine {get;private set;}

        public CreditRoll(string script)
        {
            source=script;
            casts=Resources.Load<Texture2D>("CaveStory/Casts");
        }
        public void Slide(int id)
        {
            if(id!=0)illustration=Resources.Load<Texture2D>("CaveStory/Credits/Credit"+id.ToString("D2"));
            slide=id==0?-40:40;
        }
        int Number()
        {
            int n=int.Parse(source.Substring(pos,4));
            pos+=4;
            return n;
        }
        void Jump(int label)
        {
            int found=source.IndexOf("l"+label.ToString("D4"),pos,StringComparison.Ordinal);
            if(found<0)throw new FormatException("Missing credit label "+label);
            pos=found+5;
        }
        void Read(OpeningGame game)
        {
            while(pos<source.Length)
            {
                switch(source[pos++])
                {
                    case '[':
                        int end=source.IndexOf(']',pos);
                        string referenceLine=source.Substring(pos,end-pos);
                        LastLine=Chinese.Credit(source,pos-1);
                        pos=end+1;
                        int cast=Number();
                        if(cast==110)Ballos=true;
                        if(strips.Count<16)strips.Add(new Strip{x=x,y=248*512,text=LastLine,cast=cast});
                        Trace?.Invoke($"{Ticks},S,{cast},{x},[{referenceLine}]");
                        Lines++;
                        return;
                    case '-':wait=Number();return;
                    case '+':x=Number();return;
                    case '!':int song=Number();game.Sound.Music(song);Trace?.Invoke($"{Ticks},M,{song}");return;
                    case '~':game.Sound.Fade();Trace?.Invoke($"{Ticks},F,0");return;
                    case 'j':Jump(Number());return;
                    case 'f':
                        int flag=Number();
                        pos++;
                        int label=Number();
                        if(game.Flags.Contains(flag))Jump(label);
                        return;
                    case '/':Stopped=true;Trace?.Invoke($"{Ticks},E,0");return;
                }
            }
            Stopped=true;
        }
        public void Step(OpeningGame game)
        {
            Left=Mathf.Clamp(Left+slide,-160,0);
            if(Stopped)return;
            Ticks++;
            if(wait>0)wait--;
            else Read(game);
            if(Stopped)return;
            for(int i=strips.Count-1;i>=0;i--)
            {
                strips[i].y-=256;
                if(strips[i].y<=-16*512)strips.RemoveAt(i);
            }
        }
        public void Draw()
        {
            OpeningGame.Blackout(new Rect(0,0,160,240));
            if(illustration&&Left>-160)GUI.DrawTexture(new Rect(Left,0,160,240),illustration);
            if(font==null)font=new GUIStyle(GUI.skin.label){fontSize=9,padding=new RectOffset(),wordWrap=false,richText=false};
            font.normal.textColor=Color.white;
            foreach(var line in strips)
            {
                int y=line.y/512;
                GUI.Label(new Rect(line.x,y,320,16),line.text,font);
                OpeningGame.Crop(casts,line.x-24,y-8,line.cast%13*24,line.cast/13*24,24,24);
            }
        }
    }
}
