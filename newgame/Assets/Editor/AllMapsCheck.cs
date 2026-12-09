using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class AllMapsCheck
    {
        public static void Batch()
        {
            string dir=Path.GetFullPath("../Doc/验证报告/全部地图");Directory.CreateDirectory(dir);
            var report=new StringBuilder("id,map,width,height,tiles,overlays,status\n");
            var go=new GameObject("All maps check");var preview=go.AddComponent<MapPreview>();preview.Initialize();
            var rt=new RenderTexture(640,480,24);preview.View.targetTexture=rt;preview.View.aspect=4f/3;
            int passed=0;
            try
            {
                foreach(var stage in StageCatalog.Entries)
                {
                    preview.Load(stage.map);var data=preview.Data;
                    var atlas=Resources.Load<Texture2D>("CaveStory/Tilesets/"+stage.tileset);
                    int tiles=0,overlays=0;
                    for(int y=0;y<data.Height;y++)for(int x=0;x<data.Width;x++)
                    {
                        int tile=data.Tile(x,y),attr=data.Attribute(x,y);
                        if(MapData.Layer((byte)attr)<0)continue;
                        if(tile%16*16+16>atlas.width||tile/16*16+16>atlas.height)throw new Exception(stage.map+" atlas bounds: "+tile);
                        tiles++;if(attr==0x43)overlays++;
                    }
                    if(tiles!=preview.TileCount||overlays!=preview.OverlayCount)throw new Exception(stage.map+" counts");
                    preview.View.Render();RenderTexture.active=rt;
                    var image=new Texture2D(640,480,TextureFormat.RGB24,false);
                    image.ReadPixels(new Rect(0,0,640,480),0,0);image.Apply();
                    File.WriteAllBytes(Path.Combine(dir,$"{stage.id:D2}-{stage.map}.png"),image.EncodeToPNG());UnityEngine.Object.DestroyImmediate(image);
                    report.AppendLine($"{stage.id},{stage.map},{data.Width},{data.Height},{tiles},{overlays},PASS");passed++;
                }
            }
            finally
            {
                File.WriteAllText(Path.Combine(dir,"地图验收.csv"),report.ToString());
                preview.View.targetTexture=null;RenderTexture.active=null;rt.Release();UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(go);
            }
            if(passed!=95)throw new Exception("Expected 95 stages");
            Debug.Log("ALL_MAPS_OK: 95 stages parsed, atlas bounds checked and camera-rendered. Gameplay events not tested.");
        }
    }
}
