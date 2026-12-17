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
    public static class HudCheck
    {
        static string Output=>Path.GetFullPath("../Doc/验证报告/第十阶段第四批/SYS-19");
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
            var h=g.Hud;
            g.StartNewGame(false);
            Check(h.Health==3&&!g.HasSelectedWeapon,"new game");
            g.AddMaxHealth(17);g.Damage(19);
            Check(g.LowHealth&&h.Health==20&&g.Health==1,"hurt");
            for(int i=0;i<30;i++)h.StepPlayer(1,false);
            Check(h.Health==20,"30-tick hold");
            h.StepPlayer(1,true);Check(h.Health==20,"blink hold");
            h.StepPlayer(1,false);Check(h.Health==19,"decay");
            g.Heal(8);Check(h.Health==9,"heal");
            Check(HudState.Width(1,20,40,1)==1&&HudState.Width(20,20,40,1)==39&&HudState.Width(1,0,40)==0,"life widths");
            report.AppendLine("PASS Low life, 30 visible ticks, blink, decay, heal, clamped widths.");

            g.GiveWeapon(2,0);g.GiveWeapon(5,2);g.GiveWeapon(4,100);
            Check(g.SpendAmmo()&&g.Weapons[0].capacity==0,"unlimited");
            g.CycleWeapon(1);
            Check(h.WeaponX==32&&g.SelectedWeapon==5&&g.SpendAmmo()&&g.SpendAmmo()&&!g.SpendAmmo(),"empty");
            for(int i=0;i<8;i++)h.StepPlayer(9,false);
            Check(h.WeaponX==16&&h.IconX(1,1,3)==16&&h.IconX(2,1,3)==80&&h.IconX(0,1,3)==96,"icons");
            g.CycleWeapon(-1);Check(h.WeaponX==0&&g.SelectedWeapon==2,"reverse");
            g.GainExperience(9);Check(HudState.Width(g.WeaponExperience,g.ExperienceThreshold(1),40)==36,"XP width");
            g.GainExperience(1);Check(g.WeaponLevel==2&&g.Effects.Count(10)==1&&h.ExperienceTicks==30,"level up");
            for(int i=0;i<3;i++)h.StepPlayer(9,false);
            Check(h.ExperienceFlash,"flash");
            g.GainExperience(50);Check(g.WeaponLevel==3&&g.WeaponExperience==0,"no overflow carry");
            g.GainExperience(10);Check(g.WeaponLevel==3&&g.WeaponExperience==g.ExperienceThreshold(3),"max XP");
            g.Enter("Start",10,8);g.Damage(6);Check(g.WeaponLevel==2&&g.Effects.Count(10)==1,"level down");
            report.AppendLine("PASS Unlimited and depleted ammo, 3 icons, forward/reverse, XP, flash, level up/down and MAX.");

            g.Player.Flags=256;g.TickAir();Check(g.Air==999&&h.AirTicks==60,"submerged");
            g.Player.Flags=0;g.TickAir();Check(g.Air==1000&&h.AirTicks==59,"surface");
            for(int i=0;i<59;i++)g.TickAir();
            Check(h.AirTicks==0,"surface expiry");
            g.Player.Flags=256;g.Equipment|=16;g.TickAir();Check(h.AirTicks==0&&g.Air==1000,"tank");
            g.Equipment|=256;g.StepWorld();int t=g.TrialTicks;
            g.PauseGame();g.StepWorld();Check(g.TrialTicks==t&&t==1,"pause timer");
            g.RequestMenuAction(MenuAction.Resume);
            report.AppendLine("PASS Water, surface recovery, air tank, timer and pause.");

            g.Enter("Ballo1",5,5);
            var a=g.BossParts[0];a.life=800;g.ShowBossBar(0);
            Check(g.Boss==a&&h.BossMaximum==800,"first phase");
            a.life=400;
            for(int i=0;i<30;i++)h.StepBoss(g.Boss);
            Check(h.BossHealth==800&&HudState.Width(a.life,h.BossMaximum,198)==99,"boss trail");
            h.StepBoss(g.Boss);Check(h.BossHealth==799,"boss decay");
            a.life=1200;g.ShowBossBar(0);
            Check(h.BossMaximum==1200&&h.BossHealth==1200,"second phase");
            g.FinishBossBar(a);h.StepBoss(g.Boss);Check(h.BossMaximum==0,"finish");
            g.Enter("Start",10,8);
            var npc=g.SpawnActor(36,0,0,0,0,0);
            npc.bits|=512;npc.Event=501;npc.life=42;g.ShowBossBar(501);
            Check(g.Boss==npc&&h.BossMaximum==42,"NPC boss");
            g.Enter("Cave",37,11);Check(g.Boss==null&&h.BossMaximum==0,"transfer");
            report.AppendLine("PASS Controlled stage boss 800 -> 400 -> 1200, NPC boss, bar cleanup.");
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
                Finish(true,"Controlled HUD fixtures, not a keyboard playthrough.");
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
