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
    public static class TravelCombatCheck
    {
        static bool continuous;
        public static void RunContinuous(){continuous=true;try{Tick();}finally{continuous=false;}}

        static double deadline;static bool old;static EnterPlayModeOptions options;
        static readonly List<string> report=new List<string>();
        static string output=>Path.GetFullPath("../Doc/验证报告/传送与战斗");
        static void Check(bool v,string m){if(!v)throw new Exception(m);}
        public static void Run()
        {
            report.Clear();EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");
            old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;
        }
        static void SetPosition(OpeningGame g,int x,int y){g.Player.Place(x,y);g.Player.Flags=8;}
        static void FinishEvent(OpeningGame g)
        {
            for(int n=0;n<10000&&(g.Script.Active||g.DialogueOpen);n++){if(g.DialogueOpen)g.Answer(true);g.Script.Tick();}
            Check(!g.Script.Active&&!g.DialogueOpen,"Script did not finish");Check(g.Script.Error==null,"Script error: "+g.Script.Error);
        }
        // Gameplay advances NPCs before handling interaction; loaded NPCs have a one-time initialization step.
        static void Interact(OpeningGame g,int x,int y){g.StepWorld();SetPosition(g,x,y);Check(g.Interact(),"No interaction at "+g.Map.MapName+" "+x+","+y);FinishEvent(g);}
        static void Render(OpeningGame g,string name)
        {
            for(int i=0;i<80;i++)g.SendMessage("FollowCamera");g.SendMessage("Draw");g.Map.View.Render();var rt=g.Map.View.targetTexture;RenderTexture.active=rt;
            var im=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);im.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);im.Apply();File.WriteAllBytes(Path.Combine(output,name+".png"),im.EncodeToPNG());RenderTexture.active=null;UnityEngine.Object.Destroy(im);
        }
        static void Tick()
        {
            if(!EditorApplication.isPlaying||Time.time<1){if(EditorApplication.timeSinceStartup>deadline)Finish(false,"Timeout");return;}
            EditorApplication.update-=Tick;Directory.CreateDirectory(output);
            try
            {
                var g=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(g!=null&&(g.IntroActive||g.Flow==GameFlow.Title))g.StartNewGame(false);g.SendMessage("OnApplicationFocus",false);
                Check(!g.HasPolarStar&&!g.Combat.Fire(2),"Unarmed shot");
                Interact(g,10,3);Check(g.Map.MapName=="Cave"&&g.Player.X==37*8192,"Start to Cave");
                int critters=g.Actors.Count(a=>a.Type==64),bats=g.Actors.Count(a=>a.Type==65);
                Check(critters==5&&bats==6,"Unexpected initial enemy counts: "+critters+","+bats);
                Interact(g,37,11);Check(g.Map.MapName=="Start","Cave to Start");Interact(g,10,3);
                Interact(g,55,9);Check(g.Map.MapName=="Cave"&&!g.Flags.Contains(302),"Exit gate bypassed");
                // The locked event overlaps the 4-damage door. Leave its contact box before the next simulated tick.
                SetPosition(g,53,36);
                Interact(g,53,36);Check(g.Map.MapName=="Pole","Invisible PXE entrance was ignored");
                Interact(g,14,9);Check(g.Map.MapName=="Pole"&&g.HasPolarStar&&g.Flags.Contains(1640)&&g.Player.X==14*8192,"Polar Star acquisition/transmission return");
                Render(g,"北极星房间");int weapons=g.Weapons.Count;Interact(g,14,9);Check(g.Map.MapName=="Pole"&&g.Weapons.Count==weapons,"Chest granted twice");Check(g.Actors.Single(a=>a.Event==201).y==9*8192,"Open chest first-frame position");
                Interact(g,7,9);Check(g.Map.MapName=="Cave"&&g.Player.X==53*8192,"Pole return");
                Interact(g,6,24);Check(g.MaxHealth==6&&g.Flags.Contains(304),"Life capsule");
                g.Enter("Cave",54,9);Check(!g.Actors.Any(a=>a.Type==32),"Capsule respawned");
                g.Player.Place(46,9);g.Player.Direction=2;Render(g,"最初洞窟敌人");
                Check(g.Combat.Fire(2)&&g.Combat.Fire(2)&&!g.Combat.Fire(2),"Two-bullet limit");for(int i=0;i<9;i++)g.Combat.Tick();
                Check(g.Map.Data.Tile(47,9)==66&&g.Map.Data.Attribute(47,9)!=0x43,"Breakable tile did not change");
                var door=g.Actors.Single(a=>a.Type==59);g.Player.X=door.x-24*512;g.Player.Y=door.y;g.Player.Direction=2;
                for(int shot=0;shot<6;shot++){Check(g.Combat.Fire(2),"Cannot fire");for(int tick=0;tick<9;tick++)g.Combat.Tick();}
                Check(!door.Alive&&g.Flags.Contains(301),"Six level-1 shots did not kill door");
                report.Add("PASS original Start/Cave/Pole transfers; invisible entrances; locked exit; Polar Star chest, transmission return, capsule persistence; door has 6 HP and sets flag 301 on death.");
                Interact(g,55,9);Check(g.Map.MapName=="Mimi"&&g.Flags.Contains(302)&&g.Player.X==13*8192&&g.Player.Y==22*8192,"First village arrival script");
                Render(g,"咪咪卡村抵达");
                var snapshot=g.Snapshot();string path=Path.Combine(output,"test-save.json");OpeningSave.Write(path,snapshot);g.Restart();g.Restore(OpeningSave.Read(path));File.Delete(path);
                Check(g.Map.MapName=="Mimi"&&g.HasPolarStar&&g.Flags.Contains(301)&&g.Flags.Contains(302),"Progress save lost");
                Interact(g,8,6);Check(g.Map.MapName=="Cave","Village return");Check(!g.Actors.Any(a=>a.Type==59),"Door respawned");Interact(g,55,9);Check(g.Map.MapName=="Mimi"&&g.Player.X==8*8192,"Repeat village entrance replayed intro");
                Interact(g,16,53);Check(g.Map.MapName=="Mimi","Arthur's locked door bypassed");
                Interact(g,24,34);Check(g.Map.MapName=="MiBox","Village save room transfer");
                report.Add("PASS destination events, first/repeat village branches, return travel, locked Arthur door, additional village exit; flags and weapon survive disk save/restore.");
                if(continuous){Finish(true,"CONTINUOUS_OPENING_OK");return;}
                g.Enter("Cave",37,11);var critter=g.Actors.First(a=>a.Type==64);g.Player.X=critter.x-24*512;g.Player.Y=critter.y;
                bool jumped=false,landed=false;
                for(int i=0;i<250;i++){critter.Step(g.Player,g.Map.Data);if(critter.act_no==3&&critter.ym<0)jumped=true;if(jumped&&critter.act_no==1)landed=true;}
                Check(jumped&&landed,"Critter jump/landing");
                var bat=g.Actors.First(a=>a.Type==65);int anchor=bat.tgt_y;bool above=false,below=false;
                for(int i=0;i<200;i++){bat.Step(g.Player,g.Map.Data);above|=bat.y<anchor;below|=bat.y>anchor;}
                Check(above&&below,"Bat oscillation");
                g.Player.X=critter.x;g.Player.Y=critter.y;int hp=g.Health;g.StepWorld();Check(g.Health==hp-1,"Contact damage");g.Damage(1);Check(g.Health==hp-1,"Invulnerability");
                g.Enter("Cave",37,11);g.Damage(999);Check(g.Health==0&&!g.Combat.Fire(2),"Death/fire lock");g.Restart();Check(g.Health==3&&!g.HasPolarStar&&g.Flags.Count==0,"Restart state");
                report.Add("PASS Critter proximity jump/landing, bat vertical oscillation, contact damage, invulnerability, death and restart. No manual full keyboard traversal; cutscene choreography/audio and later enemy types remain incomplete.");
                Finish(true,"TRAVEL_COMBAT_OK");
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Finish(bool ok,string text)
        {
            EditorApplication.update-=Tick;Directory.CreateDirectory(output);report.Add((ok?"PASS ":"FAIL ")+text);File.WriteAllLines(Path.Combine(output,"验收.txt"),report);
            if(continuous){if(!ok)throw new Exception(text);return;}EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;Debug.Log(text);EditorApplication.Exit(ok?0:1);
        }
    }
}
