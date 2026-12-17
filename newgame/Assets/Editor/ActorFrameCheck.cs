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
    public static class ActorFrameCheck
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
        static void CheckLayers(OpeningGame g)
        {
            g.Enter("Stream",10,10);
            var map=g.Map;
            map.ChangeTile(1,1,0);
            map.ChangeTile(2,1,1);
            map.ChangeTile(3,1,66);
            SpriteRenderer Cell(int x)=>map.GetComponentsInChildren<SpriteRenderer>()
                .Single(r=>r.transform.localPosition==new Vector3(x,-1,0));
            var wind=Cell(3);
            var initial=wind.sprite;
            map.AdvanceScene();
            if(wind.sprite==initial)throw new Exception("Wind frame stalled");
            var low=g.SpawnActor(64,0,0,0,0,0,32);
            var high=g.SpawnActor(65,0,0,0,0,0,256);
            var bullet=g.Combat.SpawnBullet(4,0,0,2);
            var hero=(SpriteRenderer)typeof(OpeningGame).GetField("hero",Private).GetValue(g);
            var layers=new[]{Cell(1),g.BossParts[19].Renderer,g.BossParts[0].Renderer,
                low.Renderer,high.Renderer,bullet.Renderer,hero,wind,Cell(2)};
            // Isolate these real renderers on an unused layer and give each a unique solid color.
            var cam=new GameObject("Occlusion check").AddComponent<Camera>();
            cam.orthographic=true;cam.orthographicSize=.5f;cam.transform.position=new Vector3(0,0,-10);
            cam.cullingMask=1<<30;cam.clearFlags=CameraClearFlags.SolidColor;
            var rt=new RenderTexture(16,16,24);cam.targetTexture=rt;
            var pixel=new Texture2D(1,1,TextureFormat.RGBA32,false,true);
            var previous=RenderTexture.active;
            for(int i=0;i<layers.Length;i++)
            {
                var r=layers[i];
                r.gameObject.layer=30;r.enabled=true;
                r.sprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),Vector2.one*.5f,1);
                r.transform.position=Vector3.zero;
                r.color=new Color((i+1)/10f,0,0);
            }
            for(int i=layers.Length-1;i>=0;i--)
            {
                if(i>0&&layers[i-1].sortingOrder>=layers[i].sortingOrder)throw new Exception("Order "+i);
                float Read()
                {
                    cam.Render();RenderTexture.active=rt;
                    pixel.ReadPixels(new Rect(8,8,1,1),0,0);pixel.Apply();
                    return pixel.GetPixel(0,0).r;
                }
                float actual=Read();
                for(int j=0;j<i;j++)layers[j].enabled=false;
                float expected=Read();
                if(expected<.01f||actual!=expected)throw new Exception("Pixel order "+i);
                layers[i].enabled=false;
                for(int j=0;j<i;j++)layers[j].enabled=true;
            }
            RenderTexture.active=previous;cam.targetTexture=null;rt.Release();
            UnityEngine.Object.Destroy(cam.gameObject);
            wind.transform.localPosition=new Vector3(3,-1,0);
            map.ChangeTile(3,1,1);map.AdvanceScene();
            if(wind.gameObject.activeSelf||Cell(3).sortingOrder!=7)throw new Exception("Wind removal");
            Debug.Log("LAYERS_OK 9 layers and dynamic wind");
        }
        static void Verify(OpeningGame g)
        {
            string[] maps={"","Sand","Frog","MazeW","Almond","Stream","EggR2","Ring3","Hell3","Ballo1"};
            var rect=typeof(StageActor).GetField("rect",Private);
            var run=typeof(StageActor).GetMethod("RunPort",Private);
            int count=0,errors=0,last=0;
            StageActor[] parts=null;
            using var output=new StreamWriter("Library/actors.csv");
            foreach(string line in File.ReadLines("Tools/framecheck/actors.csv"))
            {
                var row=Array.ConvertAll(line.Split(','),int.Parse);
                int id=row[0],t=row[1],action=row[2];
                if(t==0)
                {
                    g.Enter(id<=9?maps[id]:"Cave",10,10);
                    if(id<=9)
                    {
                        parts=g.BossParts;
                        for(int i=1;i<20;i++)
                            if(parts[i].Renderer.sortingOrder>=parts[i-1].Renderer.sortingOrder)
                                throw new Exception("Boss order "+id);
                    }
                    else parts=new[]{g.SpawnActor(id==10?59:id==11?64:65,g.Player.X+24*512,g.Player.Y,0,0,0)};
                }
                if(t==80)g.Player.X+=100*512;
                if(action>=0)g.SetBossAction(action);
                if(id>9)run.Invoke(parts[0],null);
                else if(t>0)parts[0].StepBossSource(id);
                int hash=0;
                void Add(int value)=>hash=unchecked(hash*31+value);
                for(int i=0;i<20;i++)
                {
                    var p=i<parts.Length?parts[i]:null;
                    Add(p?.Alive==true?128:0);
                    if(p==null||!p.Alive)continue;
                    Add(p.act_no);Add(p.act_wait);Add(p.ani_no);Add(p.ani_wait);Add(p.x);Add(p.y);Add(p.xm);Add(p.ym);Add(p.direct);
                    var r=(StageActor.Frame)rect.GetValue(p);
                    Add(r.left);Add(r.top);Add(r.right);Add(r.bottom);
                    if(id<=9){Add(p.bits&65535);Add(p.life);Add(p.damage);Add(p.hit.front);Add(p.hit.back);Add(p.hit.top);Add(p.hit.bottom);}
                }
                output.WriteLine($"{id},{t},{action},{hash}");
                count++;
                if(hash!=row[3]){errors++;if(last!=id)Debug.Log($"ACTOR_DIFF {id} tick {t}");last=id;}
            }
            Debug.Log($"ACTOR_RESULT {count} errors={errors}");
            if(errors!=0||count!=1920)throw new Exception("Actor mismatch");
            CheckLayers(g);
        }
    }
}
