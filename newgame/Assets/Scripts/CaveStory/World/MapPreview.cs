using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed class MapPreview:MonoBehaviour
    {
        public MapData Data {get;private set;}
        public string MapName {get;private set;}
        public StageEntry Stage {get;private set;}
        private StageBackground background;
        private string stageInput="13";
        private readonly System.Collections.Generic.List<System.Tuple<SpriteRenderer,byte>> winds=new System.Collections.Generic.List<System.Tuple<SpriteRenderer,byte>>();
        public int TileCount {get;private set;}
        public int OverlayCount {get;private set;}
        public Camera View {get;private set;}
        private GameObject root;
        private bool grid,attributes;
        public bool GridVisible => grid;
        public bool AttributesVisible => attributes;
        public Vector2Int SelectedCell => new Vector2Int(selectionX,selectionY);
        public Rect ControlPanel => new Rect(12,12,Mathf.Min(680,Screen.width-24),135);
        public void ToggleGrid(){grid=!grid;}
        public void ToggleAttributes(){attributes=!attributes;}
        public void Pan(Vector2 direction,float seconds){View.transform.position+=(Vector3)(direction*View.orthographicSize*seconds);}
        public void Zoom(float amount){View.orthographicSize=Mathf.Clamp(View.orthographicSize-amount,2,80);}
        public void SelectScreen(Vector2 screen)
        {
            if(ControlPanel.Contains(new Vector2(screen.x,Screen.height-screen.y)))return;
            var p=View.ScreenToWorldPoint(screen);
            int x=Mathf.FloorToInt(p.x+.5f),y=Mathf.FloorToInt(-p.y+.5f);
            selectionX=x>=0&&x<Data.Width&&y>=0&&y<Data.Height?x:-1;
            selectionY=selectionX>=0?y:-1;
        }
        private int selectionX=-1,selectionY=-1;
        private Material lines;
        private void Awake(){Initialize();}
        public void Initialize()
        {
            if(View!=null)return;
            View=new GameObject("Map Camera").AddComponent<Camera>();View.tag="MainCamera";
            View.orthographic=true;View.clearFlags=CameraClearFlags.SolidColor;
            // Background imagery is drawn behind the terrain.
            View.backgroundColor=Color.black;
            lines=new Material(Shader.Find("Hidden/Internal-Colored"));
            lines.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            lines.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            lines.SetInt("_Cull",0);lines.SetInt("_ZWrite",0);
            Camera.onPostRender+=DrawGrid;
            background=View.gameObject.AddComponent<StageBackground>();
            Load("Start");
        }
        public void Load(string name)
        {
            Stage=StageCatalog.Find(name);stageInput=Stage.id.ToString();
            var map=Resources.Load<TextAsset>("CaveStory/Maps/"+name);
            var attr=Resources.Load<TextAsset>("CaveStory/Tilesets/"+Stage.tileset);
            if(map==null||attr==null)throw new System.InvalidOperationException("Missing map resources");
            Data=new MapData(map.bytes,attr.bytes);MapName=name;TileCount=OverlayCount=0;winds.Clear();
            background.SetStage(Stage);
            if(root!=null){root.SetActive(false);if(Application.isPlaying)Destroy(root);else DestroyImmediate(root);}root=new GameObject("Map "+name);root.transform.SetParent(transform);
            for(int y=0;y<Data.Height;y++)for(int x=0;x<Data.Width;x++)
            {
                byte a=Data.Attribute(x,y),tile=Data.Tile(x,y);int layer=MapData.Layer(a);
                if((a>=0x80&&a<=0x83)||(a>=0xa0&&a<=0xa3))
                    winds.Add(System.Tuple.Create(AddTile("Wind",x,y,NewGame.CaveArt.Get("Caret",224,48,16,16),4),a));
                if(layer<0)continue;
                AddTile("Tile "+x+","+y,x,y,NewGame.CaveArt.Get("Tilesets/"+Stage.tileset,tile%16*16,tile/16*16,16,16),layer);TileCount++;
                if(a==0x43){AddTile("Breakable overlay "+x+","+y,x,y,NewGame.CaveArt.Get("Items",256,48,16,16),3);OverlayCount++;}
            }
            selectionX=selectionY=-1;Fit();
        }
        public void ChangeTile(int x,int y,byte value)
        {
            if(Data.Tile(x,y)==value)return;
            for(int i=winds.Count-1;i>=0;i--)
            {
                var wind=winds[i].Item1;
                if(wind.transform.localPosition!=new Vector3(x,-y,0))continue;
                winds.RemoveAt(i);
                Retire(wind.transform);
            }
            var old=root.transform.Find("Tile "+x+","+y);
            if(old!=null){Retire(old);TileCount--;}
            var overlay=root.transform.Find("Breakable overlay "+x+","+y);
            if(overlay!=null){Retire(overlay);OverlayCount--;}
            Data.SetTile(x,y,value);int layer=MapData.Layer(Data.Attribute(x,y));
            byte a=Data.Attribute(x,y);
            if((a&0xdc)==0x80)winds.Add(System.Tuple.Create(AddTile("Wind",x,y,NewGame.CaveArt.Get("Caret",224,48,16,16),4),a));
            if(layer>=0){AddTile("Tile "+x+","+y,x,y,NewGame.CaveArt.Get("Tilesets/"+Stage.tileset,value%16*16,value/16*16,16,16),layer);TileCount++;}
            if(Data.Attribute(x,y)==0x43){AddTile("Breakable overlay "+x+","+y,x,y,NewGame.CaveArt.Get("Items",256,48,16,16),3);OverlayCount++;}
        }
        private void Retire(Transform tile)
        {
            tile.name="Retired";
            tile.gameObject.SetActive(false);
            if(Application.isPlaying)Destroy(tile.gameObject);else DestroyImmediate(tile.gameObject);
        }
        private SpriteRenderer AddTile(string name,int x,int y,Sprite sprite,int layer)
        {
            var tile=new GameObject(name);tile.transform.SetParent(root.transform,false);tile.transform.localPosition=new Vector3(x,-y,0);
            var renderer=tile.AddComponent<SpriteRenderer>();renderer.sprite=sprite;// Game.cpp draws wind after stars, then solid foreground and its overlay.
            renderer.sortingOrder=layer==0?-540:layer==4?6:layer==2?7:8;return renderer;
        }
        public void Fit()
        {
            View.transform.position=new Vector3((Data.Width-1)*.5f,-(Data.Height-1)*.5f,-10);
            View.orthographicSize=Mathf.Max(Data.Height*.5f,Data.Width/(2*View.aspect))+.75f;
        }
        private void LateUpdate()=>AdvanceScene();
        public void AdvanceScene()
        {
            background.Advance();
            int frame=(background.SceneTick*2)%16;
            foreach(var wind in winds)
            {
                int d=wind.Item2&3;
                wind.Item1.sprite=NewGame.CaveArt.Get("Caret",d==0?224+frame:d==2?240-frame:224,d==1?48+frame:d==3?64-frame:48,16,16);
            }
        }
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.Alpha1))Load("Start");if(Input.GetKeyDown(KeyCode.Alpha2))Load("Cave");
            if(Input.GetKeyDown(KeyCode.G))ToggleGrid();if(Input.GetKeyDown(KeyCode.T))ToggleAttributes();if(Input.GetKeyDown(KeyCode.F))Fit();
            float x=(Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),y=(Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0);
            Pan(new Vector2(x,y),Time.unscaledDeltaTime);
            if(!ControlPanel.Contains(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)))Zoom(Input.mouseScrollDelta.y);
            if(Input.GetMouseButtonDown(0))
            {
                SelectScreen(Input.mousePosition);
            }
        }
        private void OnGUI()
        {
            GUILayout.BeginArea(ControlPanel,GUI.skin.box);
            GUILayout.Label($"[{Stage.id}/94] {Stage.title} - {MapName} / {Data.Width} x {Data.Height} / {TileCount} tiles / {OverlayCount} overlays");
            GUILayout.Label("1: Start | 2: First Cave | WASD: camera | Wheel: zoom | F: fit | G: grid | T: attributes");
            GUILayout.BeginHorizontal();if(GUILayout.Button("<"))Load(StageCatalog.Entries[(Stage.id+94)%95].map);
            stageInput=GUILayout.TextField(stageInput,3,GUILayout.Width(35));if(GUILayout.Button("Go")&&int.TryParse(stageInput,out int id)&&id>=0&&id<StageCatalog.Entries.Length)Load(StageCatalog.Entries[id].map);
            if(GUILayout.Button(">"))Load(StageCatalog.Entries[(Stage.id+1)%95].map);
            if(GUILayout.Button("Start"))Load("Start");if(GUILayout.Button("First Cave"))Load("Cave");if(GUILayout.Button("Fit"))Fit();GUILayout.EndHorizontal();
            if(selectionX>=0&&selectionY>=0&&selectionX<Data.Width&&selectionY<Data.Height)
                GUILayout.Label($"Cell ({selectionX},{selectionY}) Tile {Data.Tile(selectionX,selectionY)} Attribute 0x{Data.Attribute(selectionX,selectionY):X2} Layer {MapData.Layer(Data.Attribute(selectionX,selectionY))}");
            if(attributes && Screen.height/(2*View.orthographicSize)<24)GUILayout.Label("Zoom in to view attribute labels (24 px/cell minimum).");
            GUILayout.EndArea();
            if(attributes && Screen.height/(2*View.orthographicSize)>=24)for(int y=0;y<Data.Height;y++)for(int x=0;x<Data.Width;x++)
            {
                var p=View.WorldToScreenPoint(new Vector3(x,-y));if(p.x<0||p.x>Screen.width||p.y<0||p.y>Screen.height)continue;
                if(ControlPanel.Contains(new Vector2(p.x,Screen.height-p.y)))continue;
                GUI.Label(new Rect(p.x-12,Screen.height-p.y-8,30,20),Data.Attribute(x,y).ToString("X2"));
            }
        }
        private void DrawGrid(Camera camera)
        {
            if(!grid||camera!=View)return;lines.SetPass(0);GL.PushMatrix();GL.LoadProjectionMatrix(View.projectionMatrix);GL.modelview=View.worldToCameraMatrix;
            GL.Begin(GL.LINES);GL.Color(new Color(0,1,1,.35f));
            for(int x=0;x<=Data.Width;x++){GL.Vertex3(x-.5f,.5f,0);GL.Vertex3(x-.5f,-Data.Height+.5f,0);}
            for(int y=0;y<=Data.Height;y++){GL.Vertex3(-.5f,-y+.5f,0);GL.Vertex3(Data.Width-.5f,-y+.5f,0);}GL.End();GL.PopMatrix();
        }
        private void OnDestroy(){Camera.onPostRender-=DrawGrid;if(lines!=null){if(Application.isPlaying)Destroy(lines);else DestroyImmediate(lines);}if(View!=null){if(Application.isPlaying)Destroy(View.gameObject);else DestroyImmediate(View.gameObject);}}
    }
}
