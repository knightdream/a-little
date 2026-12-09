using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class FoundationCheck
    {
        private static void Require(bool condition,string reason){if(!condition)throw new Exception(reason);}
        [MenuItem("New Game/Foundation/Create Demo Scene")]
        public static void CreateScene()
        {
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("Foundation").AddComponent<FoundationDemo>();
            EditorSceneManager.SaveScene(scene,"Assets/Scenes/CaveStoryFoundation.unity");
        }
        private static List<string> Replay(double[] intervals,bool present)
        {
            var clock=new LogicClock();var probe=new Probe();var input=new InputBuffer();var trace=new List<string>();int frame=0;
            while(trace.Count<500)
            {
                Require(frame<10000,"Clock failed to progress");
                clock.Advance(intervals[frame++%intervals.Length],()=>{
                    int n=trace.Count;if(n>=500)return;
                    var buttons=n<100?Buttons.Right:n<150?Buttons.None:n<250?Buttons.Left:n<300?Buttons.Left|Buttons.Right:Buttons.None;
                    if(n>=50&&n<54)buttons|=Buttons.Jump;
                    input.Sample(buttons);var command=input.Consume();probe.Tick(command);
                    trace.Add($"{n},{(int)command.Held},{(int)command.Pressed},{(int)command.Released},{probe.Snapshot()}");
                });
                if(present){float screenX=Coordinates.World(probe.X);Require(!float.IsNaN(screenX),"Invalid presentation conversion");}
            }
            Require(probe.X==0&&probe.JumpPresses==1,"Unexpected replay result");return trace;
        }
        [MenuItem("New Game/Foundation/Run Acceptance Checks")]
        public static void RunChecks()
        {
            var report=new List<string>{"Foundation acceptance / "+DateTimeOffset.Now.ToString("O")};
            string directory=Path.GetFullPath("../Doc/验证报告");Directory.CreateDirectory(directory);
            try
            {
                Require(Coordinates.Pixels(-3)==-1536&&Coordinates.World(8192)==1,"Coordinate conversion");
                int sum=0;for(int i=0;i<10000;i++)sum+=512;Require(sum==5120000,"Integer accumulation");
                report.Add("PASS: signed fixed-point units, world conversion, integer accumulation");
                var clock=new LogicClock();int count=0;
                clock.Advance(.019,()=>count++);Require(count==0,"Early tick");
                clock.Advance(.001,()=>count++);Require(count==1,"Missing tick");
                clock.Advance(.5,()=>count++);Require(count==9,"Catch-up cap");
                while(clock.PendingSeconds>=.02-1e-10)clock.Advance(0,()=>count++);
                Require(count==26,"Dropped backlog");clock.DiscardPending();Require(clock.PendingSeconds==0,"Pause backlog");
                report.Add("PASS: 20ms timing, remainder, catch-up cap, backlog retention and explicit pause reset");
                var buffer=new InputBuffer();buffer.Sample(Buttons.Jump);buffer.Sample(Buttons.None);
                var tap=buffer.Consume();Require(tap.Pressed==Buttons.Jump&&tap.Released==Buttons.Jump&&tap.Held==Buttons.None,"Short tap lost");
                Require(buffer.Consume().Pressed==Buttons.None,"Duplicate edge");buffer.Sample(Buttons.Right);buffer.Consume();
                Require(buffer.Consume().Held==Buttons.Right,"Held lost");buffer.Clear();Require(buffer.Consume().Held==Buttons.None,"Focus clear");
                report.Add("PASS: buffered short tap, edge consumed once, held persists, focus clear");
                var reference=Replay(new[]{1.0/50},false);
                var schedules=new[]{new[]{1.0/30},new[]{1.0/60},new[]{1.0/144},new[]{.005,.033,.12,.5,.007}};
                foreach(var schedule in schedules)
                {
                    var actual=Replay(schedule,true);
                    for(int i=0;i<500;i++)Require(reference[i]==actual[i],"Replay diverged at step "+i);
                }
                File.WriteAllLines(Path.Combine(directory,"foundation-trace.csv"),new[]{"step,held,pressed,released,x,y,vx,jumpPresses"});
                File.AppendAllLines(Path.Combine(directory,"foundation-trace.csv"),reference);
                report.Add("PASS: 500-step traces identical at simulated 30/60/144 FPS and irregular frame intervals, with/without presentation conversion");
                ResourceCatalog.Texture("Player",200,64);ResourceCatalog.Texture("Terrain",256,80);
                bool missing=false;try{ResourceCatalog.Texture("__missing__",1,1);}catch(InvalidOperationException e){missing=e.Message.Contains("Missing texture");}
                Require(missing,"Missing asset diagnostic");
                bool wrong=false;try{ResourceCatalog.Texture("Player",1,1);}catch(InvalidOperationException){wrong=true;}Require(wrong,"Size mismatch diagnostic");
                report.Add("PASS: resource loading, dimensions, missing-resource and wrong-size diagnostics");
                report.Add("PASS: FOUNDATION_ACCEPTANCE_OK. These checks do not validate CSE2 player physics or OS key events between rendered frames.");
            }
            catch(Exception e){report.Add("FAIL: "+e);throw;}
            finally{File.WriteAllLines(Path.Combine(directory,"第一阶段运行底座验收.txt"),report);}
            Debug.Log("FOUNDATION_ACCEPTANCE_OK");
        }
        public static void Batch(){CreateScene();RunChecks();AssetDatabase.SaveAssets();}
    }
}
