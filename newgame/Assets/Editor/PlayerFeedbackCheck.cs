using System;
using System.IO;
using System.Linq;
using UnityEngine;
using NewGame.CaveStory;

namespace NewGame.Editor
{
    public static class PlayerFeedbackCheck
    {
        static void Check(bool ok,string reason){if(!ok)throw new Exception("Feedback: "+reason);}
        public static void Retry(OpeningGame g,bool yes,bool drowned=false)
        {
            void WaitPrompt()
            {
                for(int n=0;n<400&&!g.DialogueOpen;n++)g.StepScriptFrame();
                Check(g.DialogueOpen&&g.Script.Error==null,"prompt "+g.Script.Error);
            }
            WaitPrompt();
            Check(g.Script.Message.Contains(drowned?"溺毙":"死掉"),"death text "+g.Script.Message);
            g.Answer(true);WaitPrompt();
            Check(g.Script.ChoicePending,"retry choice");
            while(g.Script.ChoiceDelay>0)g.StepScriptFrame();
            g.Answer(yes);
            for(int n=0;n<250&&g.Health==0&&g.Flow==GameFlow.Playing;n++)g.StepScriptFrame();
            Check(g.Script.Error==null,"retry script "+g.Script.Error);
        }

        public static void Verify(OpeningGame g)
        {
            string dir=Path.Combine(Path.GetTempPath(),"feedback-"+Guid.NewGuid());
            Directory.CreateDirectory(dir);
            string previous=g.TestSaveDirectory;
            g.TestSaveDirectory=dir;
            try
            {
                g.StartNewGame(false);
                var p=g.Player;
                p.Flags=8;
                Check(!g.Interact()&&g.Effects.Count(9)==1,"miss");
                for(int i=0;i<32;i++)g.Effects.Step(0,0);
                Check(g.Effects.Count(9)==0,"question expiry");
                p.Place(14,7);p.Flags=8;p.X-=7*512;
                Check(!g.Interact(),"outside refill");
                p.X++;Check(g.Interact()&&g.Script.Visible,"inside refill");
                g.Restart();
                p.Place(10,8);p.VY=-1400;
                for(int i=0;i<40&&(p.Flags&2)==0;i++)g.TickPlayer(false,false,true,false,false,false);
                Check(g.Effects.Count(13)==2,"ceiling");
                for(int d=0;d<4;d++)
                {
                    g.Restart();g.Equipment=32;
                    g.TickPlayer(d==0,d==2,true,true,d==1,d==3);
                    Check(p.BoostDirection==d&&g.Effects.Count(7)==1,"booster 2 direction "+d);
                }
                g.Restart();g.Equipment=1;
                for(int i=0;i<2;i++)g.TickPlayer(false,false,true,i==0,false,false);
                Check(g.Effects.Count(7)==1,"booster 0.8");
                g.Restart();g.Equipment=16;p.Flags=256;g.TickAir();g.SendMessage("Draw");
                var bubble=GameObject.Find("Water overlay").GetComponent<SpriteRenderer>();
                Check(bubble.enabled&&bubble.sprite.rect.width==24&&g.Air==1000,"tank");
                var first=bubble.sprite;
                var pose=typeof(OpeningGame).GetMethod("StepPose",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                for(int i=0;i<2;i++)pose.Invoke(g,new object[]{false,false});
                g.SendMessage("Draw");Check(bubble.sprite!=first,"bubble animation");
                g.Equipment=0;g.MovementMode=1;g.Air=2;
                for(int i=0;i<5;i++){p.Flags=256;g.TickAir();g.TickPlayer(false,false,false,false,true,false);}
                g.SendMessage("Draw");
                Check(g.Health>0&&g.Air==2&&!g.AimingUp&&bubble.enabled,"stream");
                g.Restart();Check(!bubble.enabled,"reset bubble");
                g.Damage(999);
                Check(g.Actors.Count(a=>a.Type==4)>=64&&g.Health==0&&g.Script.Active,"death burst");
                Retry(g,true);Check(g.Health==3&&g.Flow==GameFlow.Playing,"new game");
                g.Restart();g.Flags.Add(431);g.Flags.Add(301);
                OpeningSave.Write(g.SavePath,g.Snapshot());
                g.Flags.Remove(301);p.Flags=256;g.Air=1;g.TickAir();
                Check(g.Health==0&&bubble.enabled&&bubble.sprite.rect.width==16,"drown");
                Retry(g,true,true);Check(g.Health==3&&g.Flags.Contains(301)&&!bubble.enabled,"restore");
                g.Damage(999);Retry(g,false);Check(g.Flow==GameFlow.Title,"decline");
                g.StartNewGame(false);g.Flags.Add(431);File.Delete(g.SavePath);g.Damage(999);Retry(g,true);
                Check(g.Flow==GameFlow.Dead&&!g.MenuSaveAvailable,"missing save fallback");
                g.StartNewGame(false);
                g.Enter("Cave",55,9);g.StepWorld();
                Check(g.Health==0&&g.Script.Active&&!g.Interact(),"door contact death blocks interaction");
                g.StartNewGame(false);
                Debug.Log("V5_FEEDBACK_PASS");
            }
            finally{g.TestSaveDirectory=previous;Directory.Delete(dir,true);}
        }
    }
}
