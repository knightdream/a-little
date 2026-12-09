using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed class FoundationDemo:MonoBehaviour
    {
        private LogicClock clock=new LogicClock();
        private InputBuffer input=new InputBuffer();
        private Probe probe=new Probe();
        private Transform visual;
        private bool paused,show=true;
        private int previousX,oldFps,oldVsync;
        private void Awake()
        {
            oldFps=Application.targetFrameRate;oldVsync=QualitySettings.vSyncCount;
            QualitySettings.vSyncCount=0;Application.targetFrameRate=60;
            var camera=new GameObject("Foundation Camera").AddComponent<Camera>();
            camera.tag="MainCamera";camera.clearFlags=CameraClearFlags.SolidColor;camera.orthographic=true;camera.orthographicSize=4;
            camera.transform.position=new Vector3(0,0,-10);camera.backgroundColor=new Color(.06f,.09f,.16f);
            var obj=new GameObject("Probe visual");visual=obj.transform;
            var renderer=obj.AddComponent<SpriteRenderer>();
            renderer.sprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),new Vector2(.5f,.5f),1);
            renderer.color=Color.cyan;visual.localScale=Vector3.one*.5f;
            ResourceCatalog.Texture("Player",200,64);
        }
        private void Update()
        {
            if(paused)return;
            Buttons held=Buttons.None;
            if(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))held|=Buttons.Left;
            if(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))held|=Buttons.Right;
            if(Input.GetKey(KeyCode.Space))held|=Buttons.Jump;
            input.Sample(held);
            clock.Advance(Time.unscaledDeltaTime,()=>{previousX=probe.X;probe.Tick(input.Consume());});
            float alpha=(float)System.Math.Min(1,clock.PendingSeconds/LogicClock.StepSeconds);
            visual.position=new Vector3(Mathf.Lerp(Coordinates.World(previousX),Coordinates.World(probe.X),alpha),-Coordinates.World(probe.Y),0);
            Camera.main.transform.position=new Vector3(visual.position.x,0,-10);
        }
        private void OnApplicationFocus(bool focus){paused=!focus;input.Clear();clock.DiscardPending();}
        private void OnApplicationPause(bool value){paused=value;input.Clear();clock.DiscardPending();}
        private void OnDestroy(){Application.targetFrameRate=oldFps;QualitySettings.vSyncCount=oldVsync;}
        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(15,15,700,260),GUI.skin.box);
            GUILayout.Label("CSE2 foundation / 50 logic steps per second");
            GUILayout.Label($"Render: {1f/Mathf.Max(Time.unscaledDeltaTime,.0001f):F0} FPS | Step: {clock.Steps}");
            GUILayout.Label($"X: {probe.X} | VX: {probe.VelocityX} | Jump presses: {probe.JumpPresses}");
            GUILayout.Label("A/D: move | Space: input-edge counter (no jump physics yet)");
            GUILayout.BeginHorizontal();foreach(int fps in new[]{30,60,144})if(GUILayout.Button(fps+" FPS"))Application.targetFrameRate=fps;GUILayout.EndHorizontal();
            if(GUILayout.Button(show?"Hide visual (logic keeps running)":"Show visual")){show=!show;visual.GetComponent<SpriteRenderer>().enabled=show;}
            if(GUILayout.Button("Reset")){probe=new Probe();clock=new LogicClock();input.Clear();previousX=0;}
            GUILayout.EndArea();
        }
    }
}
