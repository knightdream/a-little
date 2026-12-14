using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        private Texture2D textBox, portraits, giftItems, giftWeapons;
        private GUIStyle dialogueFont;

        private void FinishDialogueInput()
        {
            controls.SuppressHeld(Command.Jump);
            controls.SuppressHeld(Command.Fire);
            Script.Accelerate=false;
        }

        private void HandleDialogue()
        {
            input.Clear();
            interact=fire=false;
            downWas=controls.Held(Command.Down);
            Script.Accelerate=!Script.FreeControl && (controls.Held(Command.Jump)||controls.Held(Command.Fire));
            if(DialogueOpen && (!Script.ChoicePending || Script.ChoiceDelay==0))
            {
                bool confirm=controls.Pressed(Command.Jump)||Input.GetKeyDown(KeyCode.Return);
                bool cancel=controls.Pressed(Command.Pause)||Input.GetKeyDown(KeyCode.N)||controls.Pressed(Command.Fire);
                bool shortcuts=!Script.ChoicePending||ExtendedMovement;
                // CSE2 TextScr mode 6 checks confirm before left/right. Cancel only advances NOD.
                if(confirm) Answer(!Script.ChoicePending||!Script.SelectNo);
                else if(shortcuts && cancel) Answer(false);
                else if(shortcuts && Input.GetKeyDown(KeyCode.Y)) Answer(true);
                else if(Script.ChoicePending)
                {
                    if(controls.Pressed(Command.Left)){Script.SelectNo=false;Sound.Sound(1);}
                    else if(controls.Pressed(Command.Right)){Script.SelectNo=true;Sound.Sound(1);}
                }
            }
            clock.Advance(Time.unscaledDeltaTime,StepScriptFrame);
            if(!DialogueOpen && (!Script.Active||Script.FreeControl)) FinishDialogueInput();
        }

        private static void Slice(Texture2D tex,int x,int y,int u,int v,int w,int h)
        {
            if(!tex||u+w>tex.width||v+h>tex.height)return;
            GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),tex,
                new Rect((float)u/tex.width,1f-(float)(v+h)/tex.height,(float)w/tex.width,(float)h/tex.height));
        }

        // Snap shared edges once in screen space. IMGUI rounds each scaled strip independently.
        private void DrawFrame(Rect viewport,int top)
        {
            float scale=viewport.height/240f;
            float Edge(int y)=>(Mathf.Round(viewport.y+y*scale)-viewport.y)/scale;
            float start=Edge(top);
            for(int i=0;i<8;i++)
            {
                float end=Edge(top+(i+1)*8);
                int v=i==0?0:i==7?16:8;
                GUI.DrawTextureWithTexCoords(new Rect(38,start,244,end-start),textBox,
                    new Rect(0,1f-(v+8f)/textBox.height,244f/textBox.width,8f/textBox.height));
                start=end;
            }
        }

        private void DrawDialogue(Rect viewport)
        {
            if(!textBox||!portraits||!giftItems||!giftWeapons)
            {
                textBox=Resources.Load<Texture2D>("CaveStory/TextBox");
                portraits=Resources.Load<Texture2D>("CaveStory/Face");
                giftItems=Resources.Load<Texture2D>("CaveStory/ItemImage");
                giftWeapons=Resources.Load<Texture2D>("CaveStory/ArmsImage");
            }
            if(dialogueFont==null)
            {
                dialogueFont=new GUIStyle {font=Chinese.Font,fontSize=10,alignment=TextAnchor.MiddleLeft};
                dialogueFont.normal.textColor=Color.white;
            }
            var old=GUI.matrix;
            GUI.matrix=old*Matrix4x4.TRS(viewport.position,Quaternion.identity,new Vector3(viewport.width/320,viewport.height/240,1));
            try
            {
                int y=Script.Top?32:184;
                if(Script.Framed && textBox)DrawFrame(viewport,y-10);
                int face=Script.Face;
                if(face!=0)Slice(portraits,52,y,face%6*48+Script.FaceOffset,face/6*48+3,48-Script.FaceOffset,45);
                int left=face==0?52:108;
                var lines=Script.Message.Split('\n');
                int first=Mathf.Max(0,lines.Length-3);
                GUI.BeginGroup(new Rect(left,y,268-left,48));
                for(int i=Script.Scroll>0?Mathf.Max(0,first-1):first;i<lines.Length;i++)
                {
                    var line=new GUIContent(lines[i]);
                    dialogueFont.fontSize=10;
                    while(dialogueFont.fontSize>7&&dialogueFont.CalcSize(line).x>268-left)dialogueFont.fontSize--;
                    int lineY=Script.Scroll+(i-first)*16;
                    if(!Script.Framed)
                    {
                        dialogueFont.normal.textColor=Color.black;
                        GUI.Label(new Rect(1,lineY+1,268-left,15),line,dialogueFont);
                        dialogueFont.normal.textColor=Color.white;
                    }
                    GUI.Label(new Rect(0,lineY,268-left,15),line,dialogueFont);
                }
                GUI.EndGroup();
                int id=Script.Gift;
                if(id!=0)
                {
                    Slice(textBox,120,128,0,0,72,16);
                    Slice(textBox,120,144,0,8,72,16);
                    for(int i=0;i<4;i++)Slice(textBox,192,128+i*8,240,i==0?0:i==3?16:8,4,8);
                    if(id<1000)Slice(giftWeapons,148,136-Script.GiftOffset,id%16*16,id/16*16,16,16);
                    else Slice(giftItems,140,136-Script.GiftOffset,(id-1000)%8*32,(id-1000)/8*16,32,16);
                }
                if(Script.ChoicePending)
                {
                    int top=144+Mathf.Max(0,Script.ChoiceDelay-14)*4;
                    var choiceStyle=new GUIStyle(GUI.skin.button){fontSize=11,padding=new RectOffset()};
                    GUI.Box(new Rect(216,top,46,32),"是",choiceStyle);
                    GUI.Box(new Rect(262,top,46,32),"否",choiceStyle);
                    if(Script.ChoiceDelay>0)return;
                    Slice(textBox,Script.SelectNo?252:211,154,112,88,16,16);
                    if(GUI.Button(new Rect(216,144,46,32),"",GUIStyle.none))Answer(true);
                    else if(GUI.Button(new Rect(262,144,46,32),"",GUIStyle.none))Answer(false);
                }
                else if(DialogueOpen)
                {
                    if((int)(Time.unscaledTime*50)%20>12)
                    {
                        float cursor=left+dialogueFont.CalcSize(new GUIContent(lines[lines.Length-1])).x;
                        GUI.DrawTexture(new Rect(Mathf.Min(cursor,267),y+(lines.Length-first-1)*16+2,5,11),Texture2D.whiteTexture);
                    }
                    if(GUI.Button(new Rect(38,y-10,244,64),"",GUIStyle.none))Answer(true);
                }
            }
            finally{GUI.matrix=old;}
        }
    }
}
