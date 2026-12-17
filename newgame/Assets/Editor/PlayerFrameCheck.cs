using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;

namespace NewGame.Editor
{
    // Batch mode only. Generate the reference with Tools/framecheck/reference.py.
    public static class PlayerFrameCheck
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static readonly Dictionary<string,int> failures=new();
        static double deadline;
        static StreamWriter output;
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
                using(output=new StreamWriter("Library/player-frames.csv"))
                    Verify(UnityEngine.Object.FindFirstObjectByType<OpeningGame>());
                EditorApplication.Exit(failures.Count==0?0:1);
            }
            catch(Exception e){Debug.LogException(e);EditorApplication.Exit(2);}
        }
        static void Compare(int[] row,int start,params int[] values)
        {
            output.WriteLine(string.Join(",",row.Take(start).Concat(values)));
            if(row.Skip(start).SequenceEqual(values))return;
            string key=string.Join("/",row.Take(row[0]==1?3:2));
            if(!failures.ContainsKey(key))
            {
                failures[key]=0;
                Debug.Log("FIRST "+string.Join(",",row)+" got "+string.Join(",",values));
            }
            failures[key]++;
        }
        static void Verify(OpeningGame g)
        {
            g.StartNewGame(false);
            var p=g.Player;
            var game=typeof(OpeningGame);
            var step=game.GetMethod("StepPose",Private);
            var actorTick=typeof(StageActor).GetMethod("RunPort",Private);
            var rect=typeof(StageActor).GetField("rect",Private);
            var numbers=typeof(SceneEffects).GetField("numbers",Private);
            var shock=game.GetField("invincible",Private);
            StageActor a=null,b=null;
            int[] totals=new int[5];
            foreach(var line in File.ReadLines("Tools/framecheck/reference.csv"))
            {
                var r=Array.ConvertAll(line.Split(','),int.Parse);
                int id=r[1],t=r[2];totals[r[0]]++;
                if(r[0]==0)
                {
                    if(t==0)
                    {
                        var bytes=new byte[8+64*32];
                        Array.Copy(new byte[]{80,88,77,16,64,0,32,0},bytes,8);
                        var map=new MapData(bytes,Enumerable.Range(0,256).Select(x=>(byte)x).ToArray());
                        typeof(MapPreview).GetProperty("Data").SetValue(g.Map,map);
                        g.Actors.Clear();g.WindPush=false;g.Equipment=id==2?32:id==3?1:0;
                        game.GetMethod("ResetPose",Private).Invoke(g,null);
                        p.Place(24,12);p.Flags=8;p.Direction=2;
                        if(id<5)for(int x=0;x<64;x++)map.SetTile(x,13,65);
                        if(id>=5&&id<=20)
                        {
                            int tile=(id-5)%8+80+(id>12?32:0);
                            map.SetTile(24,12,(byte)tile);
                            p.X-=3600;p.VX=510;p.Flags=0;p.Y+=tile%8<4?5400:-5400;p.VY=tile%8<4?-900:900;
                        }
                        if(id>=21)
                        {
                            a=new StageActor{bits=id==23?1:id==24?80:64,hit=new StageActor.Bounds{front=8192,back=8192,top=4096,bottom=4096}};
                            g.Actors.Add(a);
                        }
                    }
                    if(id==4&&t<10){g.WindPush=true;p.VX-=32;}
                    if(id>=21){a.x=r[5];a.y=r[6];a.xm=r[7];a.ym=r[8];}
                    int k=r[3];
                    g.TickPlayer((k&1)!=0,(k&2)!=0,(k&16)!=0,(r[4]&16)!=0,false,false);
                    g.ResolveActorSolids();
                    step.Invoke(g,new object[]{(k&3)!=0,true});
                    Compare(r,9,p.X,p.Y,p.VX,p.VY,p.Flags,p.Direction,g.PlayerAnimation);
                }
                else if(r[0]==1)
                {
                    int v=r[2];
                    if(r[3]==0)
                    {
                        g.Actors.Clear();g.Equipment=v>=2?64:0;
                        a=g.SpawnActor(id,5000,5000,0,0,id==352?v*100:id==355?v:v%2*2);
                        b=new StageActor{Event=123};a.Event=123;a.pNpc=b;g.Actors.Add(b);
                    }
                    b.x=30000+r[3]*50;b.y=10000-r[3]*20;a.flag=r[5];
                    if(r[4]>=0)g.AnimateActors(123,r[4],5);
                    actorTick.Invoke(a,null);
                    var f=(StageActor.Frame)rect.GetValue(a);
                    Compare(r,6,a.x,a.y,a.ym,a.act_no,a.act_wait,a.ani_no,a.ani_wait,f.left,f.top,f.right,f.bottom,a.Alive?1:0,b.act_no);
                }
                else if(r[0]==3)
                {
                    if(t==0)
                    {
                        var bytes=new byte[8+64*32];
                        Array.Copy(new byte[]{80,88,77,16,64,0,32,0},bytes,8);
                        var map=new MapData(bytes,Enumerable.Range(0,256).Select(x=>(byte)x).ToArray());
                        typeof(MapPreview).GetProperty("Data").SetValue(g.Map,map);
                        g.Actors.Clear();g.Equipment=0;
                        p.Place(id==6?29:24,12);p.Flags=8;
                        if(id==7||id==8)
                        {
                            p.Flags=0;p.VY=id==7?850:1050;
                            a=new StageActor{x=p.X,y=p.Y+8192,ym=id==7?-200:200,bits=64,
                                hit=new StageActor.Bounds{front=4096,back=4096,top=4608,bottom=4096}};
                            g.Actors.Add(a);
                        }
                        else if(id<5)
                        {
                            a=g.SpawnActor(id==0?25:186,p.X-(id==0?4096:0),p.Y+8192,0,0,id==0?0:id-1);
                            if(id>0)a.act_no=10;
                        }
                        else
                        {
                            for(int x=0;x<64;x++)map.SetTile(x,13,65);
                            for(int x=25;x<=28;x++)map.SetTile(x,13,(byte)(84+x-25));
                            a=new StageActor{x=24*8192,y=13*8192,act_no=10};
                        }
                    }
                    typeof(CaveMixer).GetProperty("LastEffect").SetValue(g.Sound,0);
                    g.TickPlayer(id==6,id==5,false,false,false,false);
                    if(id<5)a.Step(p,g.Map.Data);
                    g.ResolveActorSolids();
                    Compare(r,3,p.X,p.Y,p.VX,p.VY,p.Flags,a.x,a.y,a.act_no,a.ani_no,g.Sound.LastEffect==23?1:0);
                }
                else if(r[0]==4)
                {
                    g.Restart();g.GiveWeapon(4,100);g.SelectWeapon(4);g.WeaponLevel=3;
                    p.Direction=id==0?0:2;p.VY=t;
                    if(!g.Combat.Fire(id))throw new Exception("Machine gun shot missing");
                    var shot=g.Combat.Shots.Single();
                    Compare(r,3,p.VY,shot.X-p.X,shot.Y-p.Y);
                }
                else
                {
                    if(t==0){g.Restart();g.Actors.Clear();g.GiveWeapon(id,0);g.SelectWeapon(id);}
                    if(t==2)shock.SetValue(g,12);
                    if(r[3]>0)g.SpawnActor(1,p.X,p.Y,0,0,0).exp=r[3];
                    g.StepWorld();
                    int value=g.Effects.Value(p,false),age=0,offset=0;
                    foreach(var n in (Array)numbers.GetValue(g.Effects))
                    {
                        var type=n.GetType();
                        if(type.GetField("target").GetValue(n)!=p)continue;
                        age=(int)type.GetField("age").GetValue(n);offset=(int)type.GetField("offset").GetValue(n);
                    }
                    Compare(r,4,g.WeaponLevel,g.WeaponExperience,g.Hud.ExperienceTicks,g.Hud.ExperienceFlash?1:0,value,age,offset);
                }
            }
            foreach(var pair in failures)Debug.Log("DIFF "+pair.Key+" "+pair.Value);
            Debug.Log("FRAME_RESULT "+string.Join("/",totals)+" mismatches="+failures.Values.Sum());
            if(!totals.SequenceEqual(new[]{2500,5712,660,1472,20}))throw new Exception("Incomplete reference trace");
        }
    }
}
