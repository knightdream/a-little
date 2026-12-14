using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NewGame.CaveStory;
namespace NewGame.Editor
{
 public static class OpeningRuntimeCheck
 {
  static double deadline;static float resumed;static int phase;static bool old;static EnterPlayModeOptions options;
  public static void Run(){phase=-1;EditorSceneManager.OpenScene("Assets/Scenes/CaveStoryOpening.unity");old=EditorSettings.enterPlayModeOptionsEnabled;options=EditorSettings.enterPlayModeOptions;EditorSettings.enterPlayModeOptionsEnabled=true;EditorSettings.enterPlayModeOptions=EnterPlayModeOptions.DisableDomainReload;deadline=EditorApplication.timeSinceStartup+60;EditorApplication.update+=Tick;EditorApplication.isPlaying=true;}
  static void Finish(int code,string message){EditorApplication.update-=Tick;EditorSettings.enterPlayModeOptionsEnabled=old;EditorSettings.enterPlayModeOptions=options;File.AppendAllText(Path.GetFullPath("../Doc/验证报告/起点流程验收.txt"),message+"\n");Debug.Log(message);EditorApplication.Exit(code);}
  static void Tick(){try{
   if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timeout");if(!EditorApplication.isPlaying||Time.time<2)return;
   var game=UnityEngine.Object.FindFirstObjectByType<OpeningGame>();if(game!=null&&(game.IntroActive||game.Flow==GameFlow.Title))game.StartNewGame(false);if(game==null)throw new Exception("Missing game");
   if(phase==-1){game.SendMessage("OnApplicationFocus",true);resumed=Time.time;phase=0;return;}
   if(Time.time-resumed<4)return;
   if(phase==0){
    var display=game.DisplayCamera;
    if(display==null||!display.isActiveAndEnabled||display.targetTexture!=null||display.targetDisplay!=0||display.cullingMask!=0)
        throw new Exception("No valid screen output camera");
    if(game.Map.View.targetTexture==null||game.Map.View.targetTexture.width!=320||game.Map.View.targetTexture.height!=240)
        throw new Exception("Offscreen pixel buffer invalid");
    var camera=game.Map.View;camera.Render();RenderTexture.active=camera.targetTexture;var image=new Texture2D(320,240,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,320,240),0,0);image.Apply();File.WriteAllBytes(Path.GetFullPath("../Doc/验证报告/起点可玩画面.png"),image.EncodeToPNG());RenderTexture.active=null;UnityEngine.Object.Destroy(image);
    if((game.Player.Flags&8)==0)throw new Exception("Player not grounded in Play Mode");
    game.Player.Place(10,3);game.Player.Flags=8;if(!game.Interact()||game.Map.MapName!="Cave"||game.Player.X!=37*8192||game.Player.Y!=11*8192)throw new Exception("Forward transition");phase++;return;
   }
   game.Player.Place(37,11);game.Player.Flags=8;if(!game.Interact()||game.Map.MapName!="Start"||game.Player.X!=10*8192||game.Player.Y!=3*8192)throw new Exception("Return transition");
   Finish(0,"PASS active Display 1 screen camera plus independent 320x240 world render; actual Play Mode spawn; door interaction round-trip from test-positioned grounded door locations. This does not test walking the entire route.");
  }catch(Exception e){Finish(1,"FAIL "+e);}}
 }
}
