using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using NewGame.CaveStory;
namespace NewGame.Editor
{
    public static class OpeningCheck
    {
        static void Check(bool value,string reason){if(!value)throw new Exception(reason);}
        public static void Batch()
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);new GameObject("Opening game").AddComponent<OpeningGame>();
            EditorSceneManager.SaveScene(scene,"Assets/Scenes/CaveStoryOpening.unity");
            var attr=Resources.Load<TextAsset>("CaveStory/Maps/CaveAttributes").bytes;
            var map=new MapData(Resources.Load<TextAsset>("CaveStory/Maps/Start").bytes,attr);
            var player=new CavePlayer();player.Place(10,8);
            for(int i=0;i<150;i++)player.Tick(map,false,false,false,false);
            Check((player.Flags&8)!=0,"Spawn does not settle on floor");int floor=player.Y;
            player.Tick(map,false,false,true,true);Check(player.VY<0&&player.Y<floor,"Jump failed");
            for(int i=0;i<150;i++)player.Tick(map,false,false,false,false);Check((player.Flags&8)!=0,"Landing failed");
            var doors=StageDoors.Read(Resources.Load<TextAsset>("CaveStory/Maps/Start_pxe").bytes,Resources.Load<TextAsset>("CaveStory/Maps/Start_tsc").bytes);
            Check(doors.Count==1&&doors[0].X==10&&doors[0].Y==3&&doors[0].Stage==12&&doors[0].TargetX==37&&doors[0].TargetY==11,"Start door mismatch");
            var back=StageDoors.Read(Resources.Load<TextAsset>("CaveStory/Maps/Cave_pxe").bytes,Resources.Load<TextAsset>("CaveStory/Maps/Cave_tsc").bytes);
            Check(back.Count==1&&back[0].Stage==13&&back[0].TargetX==10&&back[0].TargetY==3,"Return door mismatch");
            string output=Path.GetFullPath("../Doc/验证报告");Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output,"起点流程验收.txt"),"PASS spawn settles; jump rises; landing; PXE door locations and TSC TRA destinations in both directions.\nNot yet verified: full human traversal, exact frame-by-frame CSE2 equivalence, intro sequence, NPCs, sound, save/load.\n");
            AssetDatabase.SaveAssets();Debug.Log("OPENING_CHECK_OK");
        }
    }
}
