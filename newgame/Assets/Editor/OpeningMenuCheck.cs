using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class OpeningMenuCheck
    {
        static bool old; static EnterPlayModeOptions options;
        static double deadline, waitUntil; static int phase; static OpeningGame game;
        static int x,y,ticks,actorX; static string temp;
        static string Output=>Path.GetFullPath("../Doc/验证报告/第九阶段菜单");
        static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
        public static void Run()
        {
            phase=0;EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");
            old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;
            EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+180;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;
        }
        static void Tick()
        {
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timeout");
                if(!EditorApplication.isPlaying||Time.time<1)return;
                if(phase==0)
                {
                    game=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();
                    Check(game.IntroActive,"Boot intro");
                    game.SkipIntro();
                    for(int i=0;i<25;i++)game.StepIntro();
                    Check(game.Flow==GameFlow.Title&&!game.Map.View.enabled,"Title after intro");
                    temp=Path.Combine(Path.GetTempPath(),"cse2-menu-"+Guid.NewGuid());Directory.CreateDirectory(temp);game.TestSaveDirectory=temp;
                    game.SendMessage("OnApplicationFocus",true);game.RefreshMenuSave();
                    Check(!game.MenuSaveAvailable,"Isolated directory must have no save");game.MoveMenuSelection(1-game.MenuSelection);game.ActivateMenuSelection();
                    Check(game.Flow==GameFlow.Title&&!game.MenuSaveAvailable,"No-save continue should stay on title");
                    game.SelectMenuMode(true);game.RequestMenuAction(MenuAction.NewGame);
                    ContinuousCampaignCheck.Drain(game);
                    Check(game.Flow==GameFlow.Playing&&game.ExtendedMovement&&game.Health==3,"Extended new game");
                    game.Flags.Add(301);game.Flags.Add(431);game.GiveWeapon(2,0);OpeningSave.Write(game.SavePath,game.Snapshot());string bytes=File.ReadAllText(game.SavePath);
                    game.PauseGame();game.RequestMenuAction(MenuAction.NewGame);Check(game.Flow==GameFlow.Confirm&&game.MenuSelection==1,"Restart must default to cancel");game.ConfirmMenuAction(false);
                    Check(game.Flow==GameFlow.Paused&&game.Flags.Contains(301),"Cancel restart mutated progress");
                    game.RequestMenuAction(MenuAction.Title);game.ConfirmMenuAction(false);Check(game.Flow==GameFlow.Paused,"Cancel return title");
                    game.RequestMenuAction(MenuAction.Quit);game.ConfirmMenuAction(false);Check(game.Flow==GameFlow.Paused&&EditorApplication.isPlaying,"Cancel quit");
                    game.RequestMenuAction(MenuAction.Title);game.ConfirmMenuAction(true);game.SelectMenuMode(false);game.RequestMenuAction(MenuAction.NewGame);
                    ContinuousCampaignCheck.Drain(game);
                    Check(!game.ExtendedMovement&&!game.Flags.Contains(301)&&File.ReadAllText(Path.Combine(temp,"cse2-opening-v1.json"))==bytes,"New original game overwrote extension save");
                    OpeningSave.Write(game.SavePath,game.Snapshot());game.PauseGame();game.RequestMenuAction(MenuAction.Title);game.ConfirmMenuAction(true);
                    game.SelectMenuMode(true);game.RequestMenuAction(MenuAction.Continue);
                    Check(!game.Script.Active,"Continue replayed prologue");
                    Check(game.Flow==GameFlow.Playing&&game.ExtendedMovement&&game.Flags.Contains(301),"Title continue mode/progress");
                    game.Damage(999);Check(game.Script.Active&&game.Health==0,"Death event");PlayerFeedbackCheck.Retry(game,true);
                    Check(game.Flow==GameFlow.Playing&&game.Health==3&&game.Flags.Contains(301),"Death continue");
                    var legacy=game.Snapshot();legacy.version=1;OpeningSave.Write(game.SavePath,legacy);
                    game.ShowTitle();game.RequestMenuAction(MenuAction.Continue);Check(game.Flow==GameFlow.Playing&&game.ExtendedMovement,"Legacy save continue");
                    game.PauseGame();string before=JsonUtility.ToJson(game.Snapshot());File.WriteAllText(game.SavePath,"{\"version\":99}");
                    game.RequestMenuAction(MenuAction.Continue);game.ConfirmMenuAction(true);
                    Check(game.Flow==GameFlow.Paused&&JsonUtility.ToJson(game.Snapshot())==before&&!game.MenuSaveAvailable,"Bad save mutated game");
                    game.ShowTitle();game.RequestMenuAction(MenuAction.Continue);Check(game.Flow==GameFlow.Title&&!game.MenuSaveAvailable,"Bad save title continue");
                    File.Delete(game.SavePath);game.StartNewGame(false);game.Flags.Add(431);game.Damage(999);File.Delete(game.SavePath);PlayerFeedbackCheck.Retry(game,true);
                    Check(game.Flow==GameFlow.Dead&&!game.MenuSaveAvailable,"Death without save");game.RequestMenuAction(MenuAction.NewGame);game.ConfirmMenuAction(true);
                    Check(game.Flow==GameFlow.Playing&&game.Health==3&&!game.InventoryOpen,"Death new game");
                    game.Enter("Cave",37,11);game.Equipment|=256;game.StepWorld();game.PauseGame();
                    x=game.Player.X;y=game.Player.Y;ticks=game.TrialTicks;actorX=game.Actors[0].x;
                    waitUntil=EditorApplication.timeSinceStartup+.6;phase=1;return;
                }
                if(phase==1)
                {
                    if(EditorApplication.timeSinceStartup<waitUntil)return;
                    Check(game.Player.X==x&&game.Player.Y==y&&game.TrialTicks==ticks&&game.Actors[0].x==actorX,"Paused Update advanced world");
                    game.RequestMenuAction(MenuAction.Resume);waitUntil=EditorApplication.timeSinceStartup+.6;phase=2;return;
                }
                if(phase==2)
                {
                    if(EditorApplication.timeSinceStartup<waitUntil)return;
                    Check(game.TrialTicks>ticks,"Resume failed to advance world");game.ShowTitle();ticks=game.TrialTicks;
                    waitUntil=EditorApplication.timeSinceStartup+.5;phase=3;return;
                }
                if(EditorApplication.timeSinceStartup<waitUntil)return;
                Check(game.TrialTicks==ticks,"Title advanced timer");
                var title=Resources.Load<Texture2D>("CaveStory/Title");var pixel=Resources.Load<Texture2D>("CaveStory/Pixel");
                Check(title!=null&&title.width==320&&title.filterMode==FilterMode.Point&&pixel!=null,"Title art import");
                Finish(true,"Boot intro skip; title; navigation; original/extended new games; no-save/valid/corrupt/legacy continue; independent saved files; restart/title/quit cancellation; death continue/restart/no-save; real Update pause/resume/title timer freeze; title assets. Programmatic menu actions, not physical keyboard or standalone quit verification.");
            }
            catch(Exception e){Finish(false,e.ToString());}
        }
        static void Finish(bool ok,string message)
        {
            EditorApplication.update-=Tick;EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;
            Directory.CreateDirectory(Output);File.WriteAllText(Path.Combine(Output,"菜单自动验收.txt"),(ok?"PASS ":"FAIL ")+message+"\n");
            if(temp!=null&&Directory.Exists(temp))Directory.Delete(temp,true);
            Debug.Log(message);EditorApplication.Exit(ok?0:1);
        }
    }
}
