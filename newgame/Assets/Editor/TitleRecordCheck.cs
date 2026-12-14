using System;
using System.IO;
using System.Linq;
using System.Text;
using NewGame.CaveStory;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace NewGame.Editor
{
    public static class TitleRecordCheck
    {
        static string Output=>Path.GetFullPath("../Doc/验证报告/第十阶段第四批/SYS-04.6");
        static bool old;
        static EnterPlayModeOptions options;
        static double deadline;
        static readonly StringBuilder report=new StringBuilder();
        static void Check(bool ok,string description)
        {
            if(!ok)throw new Exception(description);
        }
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");
            old=EditorSettings.enterPlayModeOptionsEnabled;
            options=EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled=true;
            EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+180;
            EditorApplication.update+=Tick;
            EditorApplication.isPlaying=true;
        }
        static void Verify(OpeningGame g)
        {
            void Test(int ticks,TitleCharacter character,int music,int y,int x0,int x1,int x3)
            {
                g.BestTrialTicks=ticks;
                g.ShowTitle();
                var r=new TitleRecord(ticks);
                Check(r.Character==character&&g.Sound.Current==music,"tier "+ticks);
                var tex=Resources.Load<Texture2D>("CaveStory/"+r.Sheet);
                Check(tex&&tex.filterMode==FilterMode.Point,"sheet "+r.Sheet);
                int[] offsets={x0,x1,x0,x3};
                for(int i=0;i<=40;i++)
                {
                    int x=offsets[i%40/10];
                    Check(r.Cursor(i)==new Rect(x,y,16,16)&&tex.width>=x+16&&tex.height>=y+16,"frame "+i);
                }
                int valid=ticks>0&&ticks<=300000?ticks:0;
                Check(r.Ticks==valid&&r.Minutes*600+r.Seconds*10+r.Tenths==valid/5,"time "+ticks);
                string time=valid==0?"hidden":$"{r.Minutes}:{r.Seconds:D2}.{r.Tenths}";
                report.AppendLine($"PASS {ticks} {time} {character} track={music} frames={x0},{x1},{x0},{x3} y={y}");
            }
            foreach(int t in new[]{-1,0,18000,18001,300000,300001})Test(t,TitleCharacter.Quote,24,16,0,16,32);
            foreach(int t in new[]{15000,15001,17999})Test(t,TitleCharacter.Curly,36,112,0,16,32);
            foreach(int t in new[]{12000,12001,14999})Test(t,TitleCharacter.Toroko,40,80,64,80,96);
            foreach(int t in new[]{9000,9001,11999})Test(t,TitleCharacter.King,41,48,224,288,304);
            foreach(int t in new[]{1,3050,8999})Test(t,TitleCharacter.Sue,2,16,0,32,48);
            g.BestTrialTicks=0;
            g.StartNewGame(false);
            g.TrialTicks=8000;g.RecordTime();Check(g.BestTrialTicks==0,"unequipped");
            g.Equipment|=256;g.TrialTicks=0;g.RecordTime();Check(g.BestTrialTicks==0,"zero");
            g.TrialTicks=300000;g.StepWorld();Check(g.TrialTicks==300000,"cap");
            g.TrialTicks=15000;g.RecordTime();
            g.TrialTicks=16000;g.RecordTime();Check(g.BestTrialTicks==15000,"slower");
            g.Enter("Ballo1",5,5);g.TrialTicks=8999;g.StartEvent(1001);
            for(int i=0;i<210&&!g.IslandActive;i++)g.StepScriptFrame();
            Check(g.IslandActive&&g.BestTrialTicks==8999,"Ballo1 STC");
            for(int i=0;i<751;i++)g.StepScriptFrame();
            Check((g.Equipment&256)==0&&g.TrialTicks==0&&g.BestTrialTicks==8999,"counter removal");
            g.ShowTitle();g.SelectMenuMode(true);
            Check(g.Sound.Current==2&&g.BestTrialTicks==8999,"return to title");
            g.StartNewGame(true);
            Check(g.BestTrialTicks==8999&&g.TrialTicks==0,"new game reset");
        }

        static void Tick()
        {
            if(!EditorApplication.isPlaying||Time.time<1)
            {
                if(EditorApplication.timeSinceStartup>deadline)Finish(false,"timeout");
                return;
            }
            try
            {
                report.Clear();
                var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();
                g.SendMessage("OnApplicationFocus",false);
                Verify(g);
                Finish(true,"Controlled Ballo1 1001 STC, cap, unequipped, zero, slower, faster, counter removal, title and mode switch. Batch mode does not write user preferences.");
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Finish(bool ok,string message)
        {
            EditorApplication.update-=Tick;
            EditorSettings.enterPlayModeOptionsEnabled=old;
            EditorSettings.enterPlayModeOptions=options;
            Directory.CreateDirectory(Output);
            report.AppendLine((ok?"PASS ":"FAIL ")+message);
            File.WriteAllText(Path.Combine(Output,"验收.txt"),report.ToString());
            Debug.Log(report.ToString());EditorApplication.Exit(ok?0:1);
        }
    }
}
