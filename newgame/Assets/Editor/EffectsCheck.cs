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
    public static class EffectsCheck
    {
        static string Output=>Path.GetFullPath("../Doc/验证报告/第十阶段第四批/SYS-15");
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
        static void Reference()
        {
            var fx=new SceneEffects();
            var records=new StringBuilder();
            for(int mode=1;mode<=2;mode++)for(int dir=0;dir<5;dir++)
            {
                fx.Fade(mode==1,dir);
                for(int i=0;i<38;i++)
                {
                    records.Append($"F,{mode},{dir},{i},{fx.FadeMode},{(fx.Mask?1:0)},");
                    for(int y=0;y<15;y++)for(int x=0;x<20;x++)
                        records.Append("0123456789abcdef"[fx.Tile(x,y)]);
                    records.Append('\n');fx.AdvanceFade();
                }
            }
            for(int mode=1;mode<=2;mode++)
            {
                fx.Flash(177*512+32,105*512+160,mode);
                for(int i=1;i<=120;i++)
                {
                    fx.AdvanceFlash(17*512,15*512);
                    records.Append($"L,{mode},{i},{(fx.FlashMode!=0?1:0)},{fx.Vertical.xMin},{fx.Vertical.xMax},{fx.Horizontal.yMin},{fx.Horizontal.yMax}\n");
                }
            }
            File.WriteAllText(Path.Combine(Output,"Unity.csv"),records.ToString());
            var expected=File.ReadAllLines(Path.Combine(Output,"CSE2.csv"));
            var actual=File.ReadAllLines(Path.Combine(Output,"Unity.csv"));
            Check(expected.Length==620&&actual.Length==620,"trace length");
            for(int i=0;i<expected.Length;i++)Check(expected[i]==actual[i],"native mismatch line "+(i+1));
            report.AppendLine("PASS 380 fade states / 114000 cells and 240 flash states match CSE2.");
        }
        static void Events(OpeningGame g)
        {
            var fx=g.Effects;
            g.StartNewGame(false);g.StartEvent(100);
            Check(fx.FadeMode==2&&g.Script.WorldFrozen,"Start 100 PRI fade");
            for(int i=0;i<37;i++)g.StepScriptFrame();
            Check(fx.Mask&&g.Map.MapName=="Start","premature TRA");
            g.StepScriptFrame();
            Check(g.Map.MapName=="Cave"&&fx.Mask&&fx.FadeMode==1,"transfer mask");
            for(int i=0;i<38;i++)g.StepScriptFrame();
            Check(!g.Script.Active&&!fx.Mask&&fx.FadeMode==0,"arrival");
            g.Enter("MazeB",3,3);g.StartEvent(500);
            for(int i=0;i<38;i++)g.Script.Tick();
            Check(fx.FlashMode==2&&g.Script.WaitTicks==50,"MazeB FLA");
            g.Enter("Sand",216,16);g.SetBossAction(150);
            g.BossParts[0].act_wait=100;g.StepWorld();
            Check(g.BossParts[0].act_no==160&&fx.FlashMode==1&&g.ShakeTicks>0&&fx.Count(12)>0,"Omega explosion and quake");
            report.AppendLine("PASS Start 100 to Cave 91, PRI, mask, MazeB 500 FLA, Omega 150 to 160 with shake and explosion.");
        }
        static void Combat(OpeningGame g)
        {
            var fx=g.Effects;
            g.Enter("Cave",46,9);
            Check(fx.Count(12)==0&&fx.FlashMode==0,"map reset");
            g.GiveWeapon(2,0);g.Player.Direction=2;
            Check(g.Combat.Fire(2)&&fx.Count(3)==1,"muzzle");
            for(int i=0;i<9;i++)g.Combat.Tick();
            Check(g.Map.Data.Tile(47,9)==66&&fx.Count(2)>0&&g.Actors.Count(a=>a.Type==4)>=4,"breakable tile");
            var door=g.Actors.Single(a=>a.Type==59);
            door.bits|=32768;
            g.Player.X=door.x-24*512;g.Player.Y=door.y;
            for(int j=0;j<6;j++)
            {
                Check(g.Combat.Fire(2),"door shot");
                for(int i=0;i<9;i++)g.Combat.Tick();
            }
            Check(!door.Alive&&fx.Count(11)>=3&&fx.Count(12)>0&&fx.Value(door)==-6,"damage and destruction");
            for(int i=0;i<12;i++)fx.Step(0,0);
            Check(fx.Count(3)==0&&fx.Count(12)==0&&fx.Count(11)>0,"particle timing");
            for(int i=12;i<81;i++)fx.Step(0,0);
            Check(fx.Count(11)==0&&fx.Value(door)==0,"damage expiry");
            g.Enter("Start",10,8);g.Damage(1);fx.AddValue(g.Player,-2);fx.AddValue(g.Player,4);
            Check(fx.Value(g.Player)==-3&&fx.Value(g.Player,false)==4,"signed aggregation");
            g.Player.Place(10,10);g.Player.Y+=7*512;g.Player.VY=900;
            g.TickPlayer(false,false,false,false,false,false);
            Check(g.Actors.Count(a=>a.Type==73)==8,"splash");
            g.TickPlayer(false,false,false,false,false,false);
            Check(g.Actors.Count(a=>a.Type==73)==8,"duplicate splash");
            g.Enter("Cave",37,11);
            Check(fx.Value(g.Player)==0&&!g.Actors.Any(a=>a.Type==73),"retained after transfer");
            foreach(string name in new[]{"Caret","TextBox","Fade"})
                Check(Resources.Load<Texture2D>("CaveStory/"+name)!=null,"texture "+name);
            report.AppendLine("PASS Polar Star impact, 4 smoke, door destruction, 3 hit particles, signed damage, lifetime, 8 water drops, no duplicate splash, map cleanup, textures.");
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
                report.Clear();Reference();
                var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();
                Events(g);Combat(g);
                Finish(true,"Controlled event and combat fixtures. Not a keyboard playthrough.");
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
