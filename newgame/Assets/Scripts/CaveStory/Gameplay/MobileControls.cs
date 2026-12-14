#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        private void OnApplicationPause(bool paused)
        {
            if(!paused)return;
            touches=0;
            resetFocus=true;
            ClearMenuInput();
            if(Flow==GameFlow.Playing&&!IntroActive&&!Script.Active&&!PlayerInterfaceOpen&&!DialogueOpen)
                PauseGame();
        }

        // Use the same safe-area layout for hit testing and rendering (top-left origin).
        static Rect SafeScreen
        {
            get
            {
                Rect r=Screen.safeArea;
                return new Rect(r.x,Screen.height-r.yMax,r.width,r.height);
            }
        }
        static float Rail(Rect r) => Mathf.Min(.34f*r.height,.19f*r.width);
        static Rect MobileViewport()
        {
            Rect r=SafeScreen;
            float scale=Mathf.Min((r.width-2*Rail(r))/320f,r.height/240f);
            return new Rect(r.center.x-160*scale,r.center.y-120*scale,320*scale,240*scale);
        }

        static readonly string[] touchLabels={"<",">","^","v","Z","X","上一个","下一个","背包","地图","冲刺","II"};
        GUIStyle touchStyle;
        int touches;
        bool TouchVisible(Command c) => c!=Command.Sprint || ExtendedMovement;
        static Rect TouchRect(Command c,Rect area)
        {
            float w=Rail(area);
            float x=area.x, right=area.xMax-w;
            float y=area.yMax-.06f*area.height;
            float h=Mathf.Min(area.height*.14f,w*.49f);
            float top=area.y+.05f*area.height;
            switch(c)
            {
                case Command.Left: return new Rect(x,y-2*h,w*.5f,h);
                case Command.Right: return new Rect(x+w*.5f,y-2*h,w*.5f,h);
                case Command.Up: return new Rect(x+w*.2f,y-3*h,w*.6f,h);
                case Command.Down: return new Rect(x+w*.2f,y-h,w*.6f,h);
                case Command.Jump: return new Rect(right,y-1.35f*h,w*.62f,1.35f*h);
                case Command.Fire: return new Rect(right+w*.38f,y-2.7f*h,w*.62f,1.35f*h);
                case Command.Sprint: return new Rect(right,y-3.8f*h,w,h);
                case Command.Map: return new Rect(x,top,w*.5f,h);
                case Command.Inventory: return new Rect(x+w*.5f,top,w*.5f,h);
                case Command.Previous: return new Rect(right,top+1.15f*h,w*.5f,h);
                case Command.Next: return new Rect(right+w*.5f,top+1.15f*h,w*.5f,h);
                default: return new Rect(right,top,w,h);
            }
        }
        int ReadTouches()
        {
            touches=0;
            if(Flow!=GameFlow.Playing)return 0;
            Rect area=SafeScreen;
            for(int i=0;i<Input.touchCount;i++)
            {
                Touch t=Input.GetTouch(i);
                if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)continue;
                var p=new Vector2(t.position.x,Screen.height-t.position.y);
                for(int j=0;j<touchLabels.Length;j++)
                    if(TouchVisible((Command)j)&&TouchRect((Command)j,area).Contains(p))
                        touches|=1<<j;
            }
            return touches;
        }
        void DrawTouches()
        {
            if(Flow!=GameFlow.Playing||Event.current.type!=EventType.Repaint)return;
            Rect area=SafeScreen;
            touchStyle??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,padding=new RectOffset()};
            var old=GUI.color;
            for(int i=0;i<touchLabels.Length;i++)
            {
                if(!TouchVisible((Command)i))continue;
                var r=TouchRect((Command)i,area);
                float margin=r.height*.045f;
                r.xMin+=margin;r.xMax-=margin;r.yMin+=margin;r.yMax-=margin;
                Color fill=(touches&(1<<i))!=0 ? new Color(.14f,.55f,.59f) : new Color(.10f,.15f,.24f);
                GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,fill,0,r.height*.23f);
                GUI.color=Color.white;
                touchStyle.normal.textColor=Color.white;
                touchStyle.fontSize=Mathf.RoundToInt(Mathf.Min(r.height*.47f,r.width/(touchLabels[i].Length+.5f)));
                GUI.Label(r,touchLabels[i],touchStyle);
            }
            GUI.color=old;
        }
    }
}
#endif
