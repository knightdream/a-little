using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class VillageFlowCheck
    {
        static bool continuous;
        public static void RunContinuous(){continuous=true;try{Tick();}finally{continuous=false;}}

        static bool old;static EnterPlayModeOptions options;static double deadline;
        static readonly List<string> report=new List<string>();
        static string Output=>Path.GetFullPath("../Doc/验证报告/村庄与Boss");
        static void Check(bool b,string message){if(!b)throw new Exception(message);}
        public static void Run()
        {
            report.Clear();EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+180;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;
        }
        static void FinishEvent(OpeningGame g,bool answer=true)
        {
            for(int t=0;t<16000&&(g.Script.Active||g.DialogueOpen);t++)
            {
                if(g.TeleportMenu)return;
                if(g.DialogueOpen)g.Answer(answer);
                g.StepScriptFrame();
            }
            Check(g.Script.Error==null,"Event error in "+g.Map.MapName+": "+g.Script.Error);
            Check(!g.Script.Active&&!g.DialogueOpen,"Event timeout "+g.Map.MapName);
        }
        static void Talk(OpeningGame g,int ev,bool answer=true)
        {
            var a=g.Actors.FirstOrDefault(a=>a.Alive&&a.Event==ev&&(a.bits&8192)!=0);
            Check(a!=null,"No interactive event "+ev+" in "+g.Map.MapName);
            g.Player.X=a.x;g.Player.Y=a.y;g.Player.Flags=8;Check(g.Interact(),"Interaction failed");FinishEvent(g,answer);
        }
        static void Touch(OpeningGame g,int ev)
        {
            var a=g.Actors.First(a=>a.Alive&&a.Event==ev);g.Player.X=a.x;g.Player.Y=a.y;
            g.StepWorld();g.ResolvePendingEvent();FinishEvent(g);
        }
        static void Render(OpeningGame g,string name)
        {
            for(int i=0;i<90;i++)g.SendMessage("FollowCamera");g.SendMessage("Draw");g.Map.View.Render();var rt=g.Map.View.targetTexture;RenderTexture.active=rt;
            var image=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);image.Apply();File.WriteAllBytes(Path.Combine(Output,name+".png"),image.EncodeToPNG());RenderTexture.active=null;UnityEngine.Object.Destroy(image);
        }
        static void BeatBoss(OpeningGame g,int type)
        {
            var boss=g.Actors.First(a=>a.Alive&&a.Type==type);int initial=boss.life;
            g.Player.Direction=0;g.Player.X=boss.x+24*512;g.Player.Y=boss.y;
            int guard=0;
            while(boss.Type==type&&boss.life>0&&guard++<initial+5)
            {
                Check(g.Combat.Fire(0),"Boss shooting failed");for(int t=0;t<18;t++)g.Combat.Tick();
            }
            Check(boss.Type!=type||boss.life<=0,"Boss not defeated");FinishEvent(g);
        }
        static void Tick()
        {
            if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Timeout");return;}
            EditorApplication.update-=Tick;Directory.CreateDirectory(Output);
            try
            {
                var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);
                if(!continuous){g.HasPolarStar=true;g.Flags.UnionWith(new[]{301,302,320,321});g.Enter("Mimi",8,6);}
                Talk(g,103);Check(g.Map.MapName=="Pool","Reservoir transfer");Talk(g,300);
                Check(g.Items.Contains(4)&&g.Flags.Contains(370),"Locket not obtained");Touch(g,400);Talk(g,100);Check(g.Map.MapName=="Mimi","Reservoir exit");
                Talk(g,105);Check(g.Map.MapName=="Barr","Shack entry");Touch(g,290);
                var toroko=g.Actors.First(a=>a.Alive&&a.Type==63);
                g.Player.X=toroko.x+48*512;g.Player.Y=toroko.y;
                for(int t=0;t<100;t++)toroko.Step(g.Player,g.Map.Data);
                Check((toroko.bits&32)!=0,"Toroko never becomes shootable");toroko.Hit(1);
                for(int t=0;t<180;t++)toroko.Step(g.Player,g.Map.Data);
                Check((toroko.bits&8192)!=0&&toroko.Alive,"Toroko surrender");
                Talk(g,1000);Check(g.Boss!=null&&g.Boss.Type==68&&g.Boss.life==60&&g.Flags.Contains(361),"Balrog fight start");
                g.Player.X=9*8192;g.Player.Y=9*8192;Render(g,"棚屋Balrog");
                var balrog=g.Boss;g.Player.Y=(g.Map.Data.Height+20)*8192;g.Player.X=14*8192;bool charged=false,leapt=false;
                for(int t=0;t<700;t++){balrog.Step(g.Player,g.Map.Data);charged|=balrog.act_no==3;leapt|=balrog.act_no==4;}
                Check(charged&&leapt,"Balrog charge/jump phases");
                balrog.x=8*8192;balrog.y=9*8192;balrog.act_no=3;balrog.act_wait=9;balrog.direct=2;
                g.Player.X=balrog.x+512;g.Player.Y=balrog.y;balrog.Step(g.Player,g.Map.Data);Check(g.Captured,"Balrog grab");
                for(int t=0;t<200&&g.Captured;t++)balrog.Step(g.Player,g.Map.Data);
                Check(!g.Captured&&Math.Abs(g.Player.VX)==1535,"Balrog release/throw");g.Heal(999);
                balrog.x=5*8192;balrog.y=8*8192;balrog.Change(68,2,g.Map.Stage);
                // Defeat uses real projectile hits; AI phases above run without replacing their behavior.
                BeatBoss(g,68);Check(!g.Flags.Contains(361)&&!g.Flags.Contains(362)&&g.Flags.Contains(360),"Balrog death event did not unlock exit");
                if(!continuous){var victory=g.Snapshot();g.Flags.Clear();g.Flags.Add(370);g.Enter("Barr",9,9);g.StartEvent(1000);FinishEvent(g,false);
                Check(g.Boss==null&&!g.Flags.Contains(361)&&!g.Flags.Contains(362),"Balrog refusal branch");
                g.Restore(victory);}Talk(g,continuous?100:102);Check(g.Map.MapName=="Mimi","Shack exit after victory");
                report.Add(continuous?"PASS reservoir pendant -> Toroko trigger/surrender -> kidnapping scene -> Balrog fight -> original death event and existing door exit (no room reload).":"PASS reservoir pendant -> Toroko trigger/surrender -> kidnapping scene -> Balrog 60 HP, charge/jump/grab/throw, fight and refusal branches -> original death event and reloaded broken exit.");
                Talk(g,104);Check(g.Flags.Contains(327),"Jack not informed");Talk(g,104);Check(g.Map.MapName=="Cemet","Graveyard entry");
                Check(g.Actors.Count(a=>a.Type==69)==12&&g.Actors.Any(a=>a.Type==80)&&g.Actors.Any(a=>a.Type==81),"Graveyard enemies");
                Talk(g,300);Check(g.Items.Contains(1)&&g.Flags.Contains(390),"Arthur key");Talk(g,100);Talk(g,100);Check(g.Map.MapName=="Pens1"&&g.Flags.Contains(324),"Arthur house key gate");
                Talk(g,500);Check(g.TeleportMenu&&g.Teleports.Count==0,"Locked teleporter");g.Answer(false);
                Talk(g,200,false);Check(!g.Flags.Contains(153)&&g.Teleports.Count==0,"YNJ0000 cancel ignored");
                Talk(g,200);Check(g.Teleports.TryGetValue(1,out int ev)&&ev==6001,"Computer permission");
                var saved=g.Snapshot();string file=Path.Combine(Output,"test-save.json");OpeningSave.Write(file,saved);g.Restart();g.Restore(OpeningSave.Read(file));File.Delete(file);
                Check(g.Teleports.ContainsKey(1)&&g.Items.Contains(1)&&g.Flags.Contains(360),"Persistent quest/teleporter state");
                Talk(g,500);Check(g.SelectTeleport(1),"Menu selection");FinishEvent(g);Check(g.Map.MapName=="Eggs","Egg Corridor arrival");
                report.Add("PASS Jack/graveyard access, original graveyard enemies, Arthur key/door, permission refusal and acceptance, teleporter selection and persisted quest state.");
                for(int t=0;t<10;t++)g.StepScriptFrame();
                Check(new[]{2,5,6,7,8}.All(id=>g.Actors.Any(a=>a.Type==id)),"Egg corridor enemy types");
                var shield=g.Actors.First(a=>a.Type==13);g.Player.X=shield.x-4*512;g.Player.Y=shield.y;g.ResolveActorSolids();Check(g.Player.X<=shield.x-shield.hit.back-2560,"Shield can be walked through");
                Touch(g,107);Check(g.Map.MapName=="Egg1","Egg 1 entrance");Talk(g,200);Check(!g.Flags.Contains(470),"ID gate bypassed");Talk(g,100);
                Touch(g,101);Check(g.Map.MapName=="Egg6","Egg 6 entrance");Talk(g,200);Check(g.Items.Contains(7),"ID card chest");Talk(g,100);
                Touch(g,107);Talk(g,200);Check(g.Flags.Contains(470),"Shield flag missing");Talk(g,100);Check(!g.Actors.Any(a=>a.Type==13),"Shield remained after return");
                // Original intro is a touch-triggered event, not a direct fabricated boss spawn.
                Touch(g,600);Check(g.Boss!=null&&g.Boss.Type==88&&g.Boss.life==300,"Igor fight start");
                g.Player.X=285*8192;g.Player.Y=8*8192;Render(g,"Igor战斗");
                var igor=g.Boss;g.Player.X=igor.x-80*512;g.Player.Y=igor.y;bool walk=false,jump=false,shot=false;
                igor.life=150; // Branch probe only; restore full HP before defeat check.
                for(int t=0;t<900;t++){igor.Step(g.Player,g.Map.Data);walk|=igor.act_no==3;jump|=igor.act_no==7;shot|=g.Actors.Any(a=>a.Type==11);}
                Check(walk&&jump&&shot,"Igor phases missing");igor.life=300;
                // Place back on the original arena floor after the isolated phase probe.
                igor.x=289*8192;igor.y=7*8192;igor.xm=igor.ym=0;
                g.GainExperience(10);g.GainExperience(20);Check(g.WeaponLevel==3,"Polar Star progression");BeatBoss(g,88);
                Check(g.Flags.Contains(103),"Igor death did not set unlock flag");
                Check(g.Actors.Any(a=>a.Alive&&a.Type==89),"Igor death presentation missing");
                Check(g.Boss==null,"Igor death presentation revived boss bar");
                Talk(g,108);Check(g.Map.MapName=="EggX","Egg 00 room");Talk(g,200);Check(g.Flags.Contains(120)&&g.Flags.Contains(154)&&g.Flags.Contains(155),"Sue follow-up flags");
                report.Add("PASS corridor enemy presence, physical shield, ID-card conditional route, Igor 300 HP / walking-jump-projectile phases / projectile defeat, Egg 00 unlock and Sue conversation progression.");
                Check(g.Script.Error==null,"Final script error");Finish(true,"VILLAGE_BOSSES_OK. Script/AI/projectile integration in Play Mode; characters positioned at original triggers by test, not a full human keyboard traversal.");
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Finish(bool ok,string message)
        {
            EditorApplication.update-=Tick;Directory.CreateDirectory(Output);report.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Path.Combine(Output,"验收.txt"),report);
            if(continuous){if(!ok)throw new Exception(message);return;}EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(message);EditorApplication.Exit(ok?0:1);
        }
    }
}
