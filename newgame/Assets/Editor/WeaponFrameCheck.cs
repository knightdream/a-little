using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;

namespace NewGame.Editor
{
    // Disposable batch project only.
    public static class WeaponFrameCheck
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;

        static double deadline;

        public static void Run()
        {
            if(!Application.isBatchMode)throw new Exception("Use a disposable batch project");
            EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");
            EditorSettings.enterPlayModeOptionsEnabled=true;
            EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;
            deadline=EditorApplication.timeSinceStartup+90;
            EditorApplication.update+=Tick;
            EditorApplication.isPlaying=true;
        }
        static void Tick()
        {
            if(Time.time<1||!EditorApplication.isPlaying){if(EditorApplication.timeSinceStartup>deadline)EditorApplication.Exit(2);return;}
            EditorApplication.update-=Tick;
            try
            {
                Verify(UnityEngine.Object.FindFirstObjectByType<OpeningGame>());
                EditorApplication.Exit(0);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(2);}
        }
        static void Verify(OpeningGame g)
        {
            var p=g.Player;
            var map=new MapData(new byte[]{80,88,77,16,64,0,32,0}.Concat(new byte[64*32]).ToArray(),
                Enumerable.Range(0,256).Select(x=>(byte)x).ToArray());
            int errors=0,count=0;
            StageActor target=null;
            WeaponState weapon=null;
            var seen=new System.Collections.Generic.HashSet<string>();
            using var output=new StreamWriter("Library/weapons.csv");
            foreach(string line in File.ReadLines("Tools/framecheck/weapons.csv"))
            {
                var r=Array.ConvertAll(line.Split(','),int.Parse);
                int id=r[0],level=r[1],t=r[2];
                if(t==0)
                {
                    g.StartNewGame(false);
                    g.Actors.Clear();
                    typeof(MapPreview).GetProperty("Data").SetValue(g.Map,map);
                    typeof(OpeningCombat.Shot).GetField("random",BindingFlags.NonPublic|BindingFlags.Static).SetValue(null,47u);
                    foreach(string name in new[]{"rechargeTicks","bubbleRecharge","bubbleFastRecharge"})
                        typeof(OpeningGame).GetField(name,Private).SetValue(g,0);
                    g.GiveWeapon(id,60);g.SelectWeapon(id);g.WeaponLevel=level;
                    weapon=g.Weapons.Single();weapon.ammo=40;
                    g.Equipment=level==2?8:0;
                    p.Place(24,14);p.Direction=2;
                    target=new StageActor{Game=g,life=5000,x=p.X+36*512,y=p.Y,
                        hit=new StageActor.Bounds{back=4096,front=4096,top=4096,bottom=4096}};
                    g.Actors.Add(target);
                }
                string got;
                if(t<0)
                {
                    g.Heal(500);if(g.MaxHealth<500)g.AddMaxHealth(500-g.MaxHealth);
                    typeof(OpeningGame).GetField("invincible",Private).SetValue(g,0);
                    g.WeaponLevel=level;g.WeaponExperience=0;g.Equipment=r[3];
                    g.Damage(r[4]);
                    got=string.Join(",",id,level,t,r[3],r[4],g.WeaponLevel,g.WeaponExperience);
                }
                else
                {
                    p.Direction=r[3]==0?0:2;
                    target.Alive=t>=6&&t<150;target.bits=t>=55&&t<78?4:32;
                    for(int y=0;y<32;y++)map.SetTile(28,y,(byte)(t>=90&&t<145?65:0));
                    g.Combat.PrepareHits();g.StepTrigger(r[4]!=0,r[5]!=0,r[3]);g.Combat.Tick();
                    int hash=0;
                    foreach(var b in g.Combat.Shots)
                        foreach(int v in new[]{b.Code,b.X,b.Y,b.DX,b.DY,b.life,b.damage,b.count1})
                            hash=unchecked(hash*31+v);
                    var first=g.Combat.Shots.FirstOrDefault();
                    got=string.Join(",",r.Take(6).Concat(new[]{weapon.ammo,g.WeaponLevel,g.WeaponExperience,p.VY,target.life,
                        g.Combat.Shots.Count,first?.Code??0,first==null?0:first.X-p.X,first==null?0:first.Y-p.Y,hash}));
                }
                output.WriteLine(got);
                count++;
                if(got==line)continue;
                errors++;
                if(seen.Add(id+"/"+level+"/"+(t<0)))Debug.Log("WEAPON_DIFF "+line+" got "+got);
            }
            Debug.Log($"WEAPON_RESULT {count} errors={errors}");
            if(count!=6840||errors!=0)throw new Exception("Weapon reference mismatch");
        }
    }
}
