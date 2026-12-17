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
    public static class TerrainFrameCheck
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
            var game=typeof(OpeningGame);
            var follow=game.GetMethod("FollowCamera",Private);
            var clamp=game.GetMethod("ClampFrame",Private);
            var fx=game.GetField("frameX",Private);
            var fy=game.GetField("frameY",Private);
            var strong=game.GetField("StrongShakeTicks");
            var seed=game.GetField("quakeSeed",Private);
            var p=g.Player;
            var act=typeof(StageActor).GetMethod("RunPort",Private);
            StageActor block=null;
            int errors=0,count=0;
            var seen=new System.Collections.Generic.HashSet<string>();
            using var output=new StreamWriter("Library/terrain.csv");
            foreach(string line in File.ReadLines("Tools/framecheck/terrain.csv"))
            {
                var r=Array.ConvertAll(line.Split(','),int.Parse);
                int id=r[1],t=r[2],k=r[3];
                int[] actual;
                if(r[0]==0)
                {
                    if(t==0)
                    {
                        g.StartNewGame(false);
                        int w=id==3?17:64,h=id==3?12:32;
                        var bytes=new byte[8+w*h];
                        Array.Copy(new byte[]{80,88,77,16,(byte)w,0,(byte)h,0},bytes,8);
                        var map=new MapData(bytes,Enumerable.Range(0,256).Select(x=>(byte)x).ToArray());
                        typeof(MapPreview).GetProperty("Data").SetValue(g.Map,map);
                        if(id>=5)
                        {
                            int attr=new[]{2,96,128,129,130,131,160,161,162,163,97}[id-5];
                            for(int y=11;y<=15;y++)for(int x=20;x<=28;x++)map.SetTile(x,y,(byte)attr);
                        }
                        for(int x=0;x<w;x++)map.SetTile(x,id==3?8:15,65);
                        g.Actors.Clear();
                        p.Place(id==3?8:24,id==3?7:14);p.Flags=8;p.Direction=2;
                        fx.SetValue(g,p.X-160*512);fy.SetValue(g,p.Y-120*512);
                        clamp.Invoke(g,null);
                        seed.SetValue(g,17u);
                        game.GetMethod("ResetCameraTarget",Private|BindingFlags.Public).Invoke(g,null);
                        if(id==4){g.MovementMode=1;p.VX=-89;p.VY=-90;}
                        if(id==1)
                        {
                            g.Actors.Add(new StageActor{Event=123,x=160000,y=80000});
                            g.FocusActor(123,7);
                        }
                    }
                    if(id==1&&t==21)g.FocusActor(999,2);
                    if(id==1&&t==60)
                    {
                        typeof(OpeningGame).GetProperty("BossParts").SetValue(g,new[]{new StageActor(),new StageActor{x=360000,y=160000}});
                        typeof(OpeningGame).GetProperty("RoomScript").SetValue(g,"#9000\n<FOB0001:0004<END");
                        g.StartEvent(9000);
                    }
                    if(id==1&&t==130)g.FocusPlayer(12);
                    if(id==2&&t==10){g.ShakeTicks=16;strong.SetValue(g,6);}
                    g.TickPlayer((k&1)!=0,(k&2)!=0,(k&16)!=0,(r[4]&16)!=0,(k&4)!=0,(k&8)!=0,control:id!=4||t>=3);
                    follow.Invoke(g,null);
                    actual=new[]{p.X,p.Y,p.VX,p.VY,p.Flags,(int)fx.GetValue(g),(int)fy.GetValue(g),g.ShakeTicks,(int)strong.GetValue(g)};
                }
                else if(r[0]==2)
                {
                    if(t==0)
                    {
                        g.ShakeTicks=0;
                        block=new StageActor{Game=g,Type=id,bits=64,x=100000,y=100000,tgt_y=100000,
                            act_no=id==282?20:k<2?11:21,
                            hit=new StageActor.Bounds{back=8192,front=8192,top=8192,bottom=8192}};
                    }
                    p.X=block.x;p.Y=block.y;p.Flags=t<5||t>=25?0:1<<k;
                    if(k%2==1)p.Y+=k==1?-10240:10240;else p.X+=k==0?-10240:10240;
                    block.flag=t==30?1<<k:0;
                    act.Invoke(block,null);
                    actual=new[]{block.x,block.y,block.xm,block.ym,block.act_no,block.bits,block.damage,block.ani_no,g.ShakeTicks};
                }
                else
                {
                    g.StartNewGame(false);g.Actors.Clear();
                    p.X=p.Y=80000;p.Flags=p.VX=p.VY=0;
                    var actor=new StageActor{IsStageBoss=id==1,bits=192,x=80000,y=80000,damage=1,
                        hit=new StageActor.Bounds{back=4096,front=4096,top=4096,bottom=4096}};
                    if(t%2==1){p.Y+=t==1?7300:-7300;actor.ym=k;p.VY=t==1?-512:512;}
                    else{p.X+=t==0?6000:-6000;actor.xm=k;}
                    g.Actors.Add(actor);
                    g.ResolveActorSolids();
                    actual=new[]{p.X,p.Y,p.VX,p.VY,p.Flags,3-g.Health};
                }
                count++;
                string got=string.Join(",",r.Take(r[0]==0?5:4).Concat(actual));
                output.WriteLine(got);
                if(got==line)continue;
                errors++;
                if(seen.Add(r[0]+"/"+id))Debug.Log("TERRAIN_DIFF "+line+" got "+got);
            }
            Debug.Log($"TERRAIN_RESULT {count} errors={errors}");
            if(count!=3704||errors!=0)throw new Exception("Terrain reference mismatch");
        }
    }
}
