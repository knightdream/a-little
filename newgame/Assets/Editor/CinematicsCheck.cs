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
    public static class CinematicsCheck
    {
        static string Output=>Path.GetFullPath("../Doc/验证报告/第十阶段第四批/SYS-16");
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
        static void Intro(OpeningGame g)
        {
            Check(g.IntroActive&&g.Map.MapName=="Kings","boot");
            g.BeginIntro();
            bool raised=false;
            for(int i=0;i<500;i++)
            {
                g.StepIntro();
                if(g.Actors.Any(a=>a.Type==298&&a.act_no==41))raised=true;
            }
            Check(g.IntroFrame==500&&raised&&g.Effects.FadeMode==2,"Kings script "+g.IntroFrame+" "+raised+" "+g.Effects.FadeMode);
            for(int i=0;i<25;i++)g.StepIntro();
            Check(g.Flow==GameFlow.Title,"title");
            g.RequestMenuAction(MenuAction.NewGame);
            Check(g.Effects.Mask&&g.Script.Visible,"Start 200");
            bool shelter=false;
            for(int i=0;i<4000&&g.Script.Active;i++)
            {
                if(g.DialogueOpen)g.Answer(true);
                g.StepScriptFrame();
                if(g.Map.MapName=="Shelt"&&g.Sound.Current==21)shelter=true;
            }
            Check(shelter&&!g.Script.Active&&g.Map.MapName=="Start"&&g.Sound.Current==8&&
                g.Flags.Contains(430)&&g.SeenScenes.Contains(5)&&!g.Effects.Mask,"transmission");
            g.ShowTitle();g.RequestMenuAction(MenuAction.NewGame);
            Check(!g.Script.Visible&&g.Effects.FadeMode==1,"skip seen");
            ContinuousCampaignCheck.Drain(g);
            Check(!g.Flags.Contains(430)&&g.SeenScenes.Contains(5),"SKJ did not branch");
            report.AppendLine("PASS Kings 500 + 25 ticks, title, Start 200, Shelt 500, Start 91, flag 430, session SKJ 5.");
        }

        static void Ending(OpeningGame g,bool rescue)
        {
            string route=rescue?"true":"normal";
            g.StartNewGame(false);
            g.Enter("Island",1,1);
            g.StartEvent(rescue?110:100);
            int frames=rescue?751:900;
            for(int i=1;i<frames;i++)g.StepScriptFrame();
            Check(g.IslandActive&&g.IslandFrame==frames&&g.IslandY==64*512+(rescue?350*51+150*25+100*12:900*51),"island trajectory");
            var trace=new System.Collections.Generic.List<string>();
            var maps=new System.Collections.Generic.HashSet<string>();
            var pictures=new System.Collections.Generic.HashSet<int>();
            bool attached=false;
            for(int i=0;i<30000&&(g.Script.Active||g.CreditsActive&&!g.Roll.Stopped);i++)
            {
                if(g.DialogueOpen)g.Answer(true);
                g.StepScriptFrame();
                if(g.Script.Error!=null)throw new Exception(g.Script.Error);
                if(g.CreditsActive&&!attached){g.Roll.Trace+=trace.Add;attached=true;}
                if(g.CreditsActive)maps.Add(g.Map.MapName);
                if(g.CreditIllustration>0)
                {
                    int id=g.CreditIllustration;
                    if(pictures.Add(id))Check(Resources.Load<Texture2D>("CaveStory/Credits/Credit"+id.ToString("D2"))!=null,"art "+id);
                }
            }
            Check(g.Script.EndingHold&&g.CreditsActive&&g.Roll.Stopped&&g.Roll.Ballos==rescue,"credit end "+route);
            Check(g.CreditIllustration==(rescue?15:16)&&g.Roll.Left==0&&g.Actors.Count(a=>a.Type==352)==7&&g.Actors.Any(a=>a.Type==360),"final group");
            Check(maps.Contains("e_Blcn")==rescue&&maps.Count==(rescue?8:7)&&pictures.Count==(rescue?14:13),"scenes "+string.Join(",",maps)+" pictures "+pictures.Count);
            string[] expected=File.ReadAllLines(Path.Combine(Output,route+".txt"));
            Check(trace.SequenceEqual(expected),route+" credit mismatch at "+trace.Zip(expected,(a,b)=>a==b).TakeWhile(v=>v).Count());
            report.AppendLine($"PASS {route}: {frames} island frames, {pictures.Count} illustrations, {maps.Count} maps, {g.Roll.Lines} lines, {trace.Count} CSE2 events, stop tick {g.Roll.Ticks}, seven characters + end card.");
            g.ShowTitle();
            Check(g.Roll==null&&!g.CreditsActive&&!g.Script.EndingHold&&g.Flow==GameFlow.Title,"reset");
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
                Intro(g);Ending(g,false);Ending(g,true);
                Finish(true,"Controlled event fixtures. Not a keyboard playthrough.");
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
