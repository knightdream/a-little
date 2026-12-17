using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class MapPreviewCheck
    {
        [MenuItem("New Game/Maps/Create Preview Scene")]
        public static void CreateScene()
        {
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("Original maps").AddComponent<MapPreview>();
            EditorSceneManager.SaveScene(scene,"Assets/Scenes/CaveStoryMaps.unity");AssetDatabase.SaveAssets();
        }
        private static void Check(bool value,string message){if(!value)throw new Exception(message);}
        public static void Batch()
        {
            CreateScene();var report=new List<string>();
            var go=new GameObject("Map verification");var preview=go.AddComponent<MapPreview>();
            // Awake is a Play Mode callback; explicitly initialize for this editor-render check.
            preview.Initialize();
            string output=Path.GetFullPath("../Doc/验证报告");Directory.CreateDirectory(output);
            try
            {
                foreach(var name in new[]{"Start","Cave"})
                {
                    preview.Load(name);var data=preview.Data;var bytes=Resources.Load<TextAsset>("CaveStory/Maps/"+name).bytes;
                    var attrs=Resources.Load<TextAsset>("CaveStory/Maps/CaveAttributes").bytes;
                    Check(data.Width==(name=="Start"?21:60)&&data.Height==(name=="Start"?16:45),"Dimensions");
                    int tiles=0,overlays=0;
                    for(int y=0;y<data.Height;y++)for(int x=0;x<data.Width;x++)
                    {
                        byte id=bytes[8+y*data.Width+x],a=attrs[id];
                        Check(data.Tile(x,y)==id&&data.Attribute(x,y)==a,"Cell decoding");
                        int expected=a<32?0:a>=64&&a<128?2:-1;
                        Check(MapData.Layer(a)==expected,"Layer mapping");if(expected<0)continue;
                        Check(id<80,"Tile outside Cave atlas");tiles++;if(a==67)overlays++;
                        var tile=go.transform.Find("Map "+name+"/Tile "+x+","+y);
                        Check(tile!=null&&tile.localPosition==new Vector3(x,-y,0),"Tile position");
                        var renderer=tile.GetComponent<SpriteRenderer>();
                        Check(renderer.sortingOrder==(expected==0?-540:7),"Sorting layer");
                        Check(renderer.sprite.rect==new Rect(id%16*16,80-id/16*16-16,16,16),"Sprite crop");
                    }
                    Check(preview.TileCount==tiles&&preview.OverlayCount==overlays,"Render counts");
                    var camera=preview.View;var target=new RenderTexture(960,720,24);camera.targetTexture=target;camera.aspect=960f/720;preview.Fit();camera.Render();
                    RenderTexture.active=target;var image=new Texture2D(960,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,960,720),0,0);image.Apply();
                    File.WriteAllBytes(Path.Combine(output,"第二阶段-"+name+".png"),image.EncodeToPNG());
                    camera.targetTexture=null;RenderTexture.active=null;target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(image);
                    report.Add($"PASS {name}: {data.Width}x{data.Height}, {tiles} rendered tiles, {overlays} breakable overlays; all cell values, positions, layers and crop rectangles checked.");
                    // Release immediately in editor to avoid stale map roots on repeated switches.
                    UnityEngine.Object.DestroyImmediate(go.transform.Find("Map "+name).gameObject);
                }
                var valid=Resources.Load<TextAsset>("CaveStory/Maps/Start").bytes;var pxa=Resources.Load<TextAsset>("CaveStory/Maps/CaveAttributes").bytes;
                int rejected=0;foreach(var broken in new[]{new byte[0],new byte[8],new byte[]{80,88,77,16,1,0,1,0}})
                    try{new MapData(broken,pxa);}catch(ArgumentException){rejected++;}
                Check(rejected==3,"Malformed maps accepted");
                try{new MapData(valid,new byte[2]);throw new Exception("Bad PXA accepted");}catch(ArgumentException){}
                Check(MapData.Layer(0x20)==-1&&MapData.Layer(0x80)==-1&&MapData.Layer(0x40)==2&&MapData.Layer(0x1f)==0,"Layer boundaries");
                report.Add("PASS malformed input rejection and draw-layer boundaries. MAP_PREVIEW_OK");
                report.Add("Scope: static maps and camera rendering. No NPC/PXE/TSC, collision or gameplay. Keyboard/GUI interactions not manually verified.");
            }
            finally
            {
                File.WriteAllLines(Path.Combine(output,"第二阶段地图验收.txt"),report);
                UnityEngine.Object.DestroyImmediate(go);
            }
            Debug.Log("MAP_PREVIEW_OK");
        }
    }
}
