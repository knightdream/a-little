using System.Collections.Generic;
using System.Linq;
using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame:MonoBehaviour
    {
        public HashSet<int> Flags {get;}=new HashSet<int>();
        public HashSet<int> Items {get;}=new HashSet<int>();
        public bool HasPolarStar;
        public List<StageActor> Actors {get;private set;}=new List<StageActor>();
        public StageScript Script {get;private set;}
        public OpeningCombat Combat {get;private set;}
        private int invincible;private bool fire,up,aimDown;
        public CavePlayer Player {get;private set;}=new CavePlayer();
        public MapPreview Map {get;private set;}
        public List<StageDoor> Doors {get;private set;}
        public List<OpeningStation> Stations {get;private set;}
        public int Health {get;private set;}=3;
        public int MaxHealth {get;private set;}=3;
        public bool DialogueOpen => dialogue!=null;
        private string dialogue;
        public OpeningSnapshot Snapshot()=>new OpeningSnapshot{music=Sound.Current,hasMusic=true,extendedMovement=ExtendedMovement,movementMode=MovementMode,stars=StarCount,selectedItem=SelectedItemId,stage=Map.MapName,x=Player.X,y=Player.Y,direction=Player.Direction,health=Health,maxHealth=MaxHealth,polarStar=HasPolarStar,flags=Flags.ToArray(),items=Items.ToArray(),weapons=SaveWeapons(),selectedWeapon=SelectedWeapon,seenScenes=SeenScenes.ToArray(),teleports=Teleports.Select(p=>new TeleportPermission{slot=p.Key,ev=p.Value}).ToArray(),spentStamina=MaxStamina-Stamina,trialTicks=TrialTicks,equipment=Equipment,weaponLevel=WeaponLevel,weaponExperience=WeaponExperience};
        public void Restore(OpeningSnapshot data)
        {
            OpeningSave.Validate(data);ExtendedMovement=data.version==1||data.extendedMovement;Stamina=MaxStamina-data.spentStamina;TrialTicks=data.trialTicks;InventoryOpen=CreditsActive=false;CreditIllustration=EndingKind=0;Weapons=(data.weapons??new WeaponState[0]).Select(w=>new WeaponState{id=w.id,level=w.level,experience=w.experience,ammo=w.ammo,capacity=w.capacity}).ToList();SelectedWeapon=data.selectedWeapon==0?2:data.selectedWeapon;SeenScenes.Clear();SeenScenes.UnionWith(data.seenScenes??new int[0]);Flags.Clear();Flags.UnionWith(data.flags??new int[0]);Items.Clear();Items.UnionWith(data.items??new int[0]);HasPolarStar=data.polarStar;Equipment=data.equipment;WeaponLevel=data.weaponLevel<=0?1:data.weaponLevel;WeaponExperience=data.weaponExperience;Teleports.Clear();foreach(var t in data.teleports??new TeleportPermission[0])Teleports[t.slot]=t.ev;Enter(data.stage,data.x/8192,data.y/8192);Sound.Music(data.hasMusic?data.music:StageMusic(data.stage));Player.X=data.x;Player.Y=data.y;Player.Direction=data.direction;Health=data.health;MaxHealth=data.maxHealth;MovementMode=data.version>=3?data.movementMode:0;StarCount=data.stars;SelectedItemId=data.version>=3?data.selectedItem:0;
            frameX=Player.X-160*512;frameY=Player.Y-120*512;ClampFrame();Draw();SetFlow(GameFlow.Playing);
        }
        public bool LoadSavedGame()
        {
            try{Restore(OpeningSave.Read(SavePath));notice="Save loaded.";return true;}
            catch(System.Exception e){notice="Cannot load save: "+e.Message;return false;}
        }
        public void Damage(int amount)
        {
            if(amount<=0||Health==0||invincible>0)return;
            Effects.AddValue(Player,-amount);Sound.Sound(16);LoseExperience(amount);Health=Mathf.Max(0,Health-amount);invincible=128;if(MovementMode!=1)Player.VY=-1024;
            if(Health==0){Sound.Sound(17);ShowDeathMenu();}
        }
        public void AddMaxHealth(int n){MaxHealth+=n;Health=MaxHealth;}
        public void Heal(int n){Health=Mathf.Min(MaxHealth,Health+n);}
        public void ShowMessage(string text){dialogue=text;dialogueScroll=new Vector2(0,100000);}
        public void RemoveActors(int ev){foreach(var a in Actors)if(a.Event==ev){a.Remove();if(a.FlagId>0)Flags.Add(a.FlagId);}}
        public void ChangeActors(int ev,int type,int direction){foreach(var a in Actors.ToArray())if(a.Alive&&a.Event==ev)a.Change(type,direction,Map.Stage);}
        public void StartEvent(int ev){Script.Stop();Script.Start(ev);Script.Tick();}
        public void Restart(){StarCount=0;SelectedItemId=0;InventoryOpen=false;SetFlow(GameFlow.Playing);Stamina=MaxStamina;EndingKind=0;CreditsActive=false;CreditIllustration=0;TrialTicks=0;Weapons.Clear();SelectedWeapon=2;SeenScenes.Clear();Flags.Clear();Items.Clear();Teleports.Clear();Equipment=0;WeaponLevel=1;WeaponExperience=0;HasPolarStar=false;Health=MaxHealth=3;Enter("Start",10,8);Sound.Music(8);}
        public void Answer(bool yes)
        {
            if(TeleportMenu){if(yes)ConfirmTeleportSelection();else CancelTeleport();return;}
            if(dialogue==null)return;
            if(Script.ChoicePending)Sound.Sound(18);
            dialogue=null;input.Clear();interact=fire=false;clock.DiscardPending();
            if(Script.Waiting)Script.Resume(yes);
        }
        private LogicClock clock=new LogicClock();private InputBuffer input=new InputBuffer();
        public Camera DisplayCamera {get;private set;}
        private SpriteRenderer hero,weapon;private Vector2 dialogueScroll;private GameObject doorRoot;private RenderTexture screen;
        private int frameX,frameY,lookX;private bool downWas,interact,focused=true;
        private string notice="Original stage events; X to fire after acquiring Polar Star.";
        private void Awake()
        {
            BestTrialTicks=Application.isBatchMode?0:new TitleRecord(PlayerPrefs.GetInt(RecordKey,0)).Ticks;
            Script=new StageScript(this);
            Map=new GameObject("Stage renderer").AddComponent<MapPreview>();Map.enabled=false;
            screen=new RenderTexture(320,240,24);screen.filterMode=FilterMode.Point;Map.View.targetTexture=screen;Map.View.aspect=4f/3;Map.View.orthographicSize=7.5f;
            // The world camera renders offscreen. Keep an actual display camera active
            // so Game View has a screen output; OnGUI presents the pixel buffer on top.
            DisplayCamera=new GameObject("Display Camera").AddComponent<Camera>();
            InitSound();
            DisplayCamera.clearFlags=CameraClearFlags.SolidColor;
            DisplayCamera.backgroundColor=Color.black;
            DisplayCamera.cullingMask=0;
            DisplayCamera.depth=Map.View.depth+1;
            DisplayCamera.targetDisplay=0;
            DisplayCamera.targetTexture=null;
            hero=new GameObject("Quote").AddComponent<SpriteRenderer>();hero.sortingOrder=4;
            weapon=new GameObject("Polar Star").AddComponent<SpriteRenderer>();weapon.transform.SetParent(hero.transform);weapon.sortingOrder=3;
            BeginIntro();
        }
        public void Enter(string name,int x,int y,bool transfer=false)
        {
            if(!transfer)ResetCinema();
            SetFlow(GameFlow.Playing);ResetPlayerInterfaces();ResetLabyrinthState();Captured=TeleportMenu=false;PlayerHidden=transfer&&PlayerHidden;BossEvent=ShakeTicks=0;pendingEvent=-1;FocusPlayer();
            Effects.Reset(transfer);Sound.StopEffects();Map.Load(name);Map.View.orthographicSize=7.5f;
            Script.Stop();dialogue=null;Player.Place(x,y);lookDown=false;lookY=lookX=0;invincible=0;interact=fire=false;input.Clear();
            Doors=StageDoors.Read(Resources.Load<TextAsset>("CaveStory/Maps/"+name+"_pxe").bytes,Resources.Load<TextAsset>("CaveStory/Maps/"+name+"_tsc").bytes);
            if(doorRoot!=null){doorRoot.SetActive(false);Destroy(doorRoot);}doorRoot=new GameObject("Interactive doors");
            Actors=StageActor.Load(Map.Stage,Flags,doorRoot.transform,this);
            Combat=new OpeningCombat(this,doorRoot.transform);LoadStageBoss();
            var pending=Actors.Where(a=>!a.Supported).Select(a=>a.Type).Distinct().ToArray();
            notice=pending.Length==0?null:"Area in progress: some characters and events are not available yet.";
            Stations=OpeningStation.Load(name,doorRoot.transform,Flags);
            frameX=Player.X-160*512;frameY=Player.Y-120*512;ClampFrame();Draw();
        }
        public bool Interact()
        {
            if((Player.Flags&8)==0)return false;
            foreach(var station in Stations)if(System.Math.Abs(Player.X-station.X*8192)<8*512&&System.Math.Abs(Player.Y-station.Y*8192)<12*512)
            {
                Player.VX=0;
                StartEvent(station.Event);
                return true;
            }
            foreach(var a in Actors)if(a.Alive&&((a.bits&8192)!=0||a.Type==126)&&System.Math.Abs(Player.X-a.x)<8*512&&System.Math.Abs(Player.Y-a.y)<12*512)
            {Player.VX=0;StartEvent(a.Event);return true;}
            notice="No interactive object nearby.";return false;
        }
        private void Update()
        {
            if(!focused)return;
            if(Flow==GameFlow.Title)
                titleClock.Advance(Time.unscaledDeltaTime,()=>titleTick=(titleTick+1)%40);
            if(HandleVolume())return;
            if(IntroActive)
            {
                if(Input.GetKey(KeyCode.Z)||Input.GetKey(KeyCode.Return)||Input.GetKey(KeyCode.Space))SkipIntro();
                clock.Advance(Time.unscaledDeltaTime,StepIntro);
                return;
            }
            if(HandleMenuInput())return;
            if(Script.EndingHold)
            {
                if(CreditsActive&&!Roll.Stopped)clock.Advance(Time.unscaledDeltaTime,StepScriptFrame);
                if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.Return))
                {
                    Script.Stop();CreditsActive=false;CreditIllustration=0;ShowTitle();
                }
                return;
            }
            if(HandlePlayerInterfaceInput())return;
            if((Script.Active&&!Script.FreeControl)||dialogue!=null)
            {
                HandleDialogue();
                return;
            }
            if(blockDialogueKeys)blockDialogueKeys=DialogueKeyHeld();
            if(Input.GetKeyDown(KeyCode.Escape)&&dialogue==null){if(InventoryOpen){InventoryOpen=false;ClearMenuInput();}else PauseGame();return;}
            if(Input.GetKeyDown(KeyCode.R)){MenuExtended=ExtendedMovement;RequestMenuAction(MenuAction.NewGame);return;}
            if(Input.GetKeyDown(KeyCode.F9)){MenuExtended=ExtendedMovement;RequestMenuAction(MenuAction.Continue);return;}
            if(Health==0)return;

            if(Input.GetKeyDown(KeyCode.B)){InspectOwnedItem(Items.Contains(23)?23:18);return;}
            if(Input.GetKeyDown(KeyCode.P)){InspectOwnedItem(15);return;}
            if(Input.GetKeyDown(KeyCode.Q))CycleWeapon(-1);if(Input.GetKeyDown(KeyCode.E))CycleWeapon(1);
            Buttons held=Buttons.None;
            if(Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A))held|=Buttons.Left;
            if(Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D))held|=Buttons.Right;
            if(!blockDialogueKeys&&(Input.GetKey(KeyCode.Z)||Input.GetKey(KeyCode.Space)))held|=Buttons.Jump;
            bool sprint=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
            bool down=Input.GetKey(KeyCode.DownArrow)||Input.GetKey(KeyCode.S);if(down&&!downWas)interact=true;downWas=down;
            if(!blockDialogueKeys&&Input.GetKeyDown(KeyCode.X))fire=true;
            up=Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.W);lookDown=down;aimDown=down&&(Player.Flags&8)==0;
            input.Sample(held);
            clock.Advance(Time.unscaledDeltaTime,()=>{
                if(Script.Active&&!Script.FreeControl){StepScriptFrame();interact=fire=false;input.Clear();return;}
                if(Flow!=GameFlow.Playing||dialogue!=null||Health==0||Script.EndingHold)return;
                ShotPressed=fire;
                StepWorld();if(Flow!=GameFlow.Playing)return;
                var command=input.Consume();bool press=interact;interact=false;
                if(!Captured)TickPlayer((command.Held&Buttons.Left)!=0,(command.Held&Buttons.Right)!=0,(command.Held&Buttons.Jump)!=0,(command.Pressed&Buttons.Jump)!=0,up,down,sprint);
                TickAir();if(Flow!=GameFlow.Playing)return;
                ResolveActorSolids();
                if(!Captured)StepTrigger(!blockDialogueKeys&&Input.GetKey(KeyCode.X),fire,up?1:aimDown?3:Player.Direction);
                fire=false;
                Combat.StepStars();
                Combat.Tick();if(Flow!=GameFlow.Playing)return;
                if(Script.FreeControl)Script.Tick();
                else if(press&&!Captured&&!Script.Active)Interact();
                ResolvePendingEvent();
                FollowCamera();
            });
            Draw();

        }
        public void StepWorld()
        {
            if(Flow!=GameFlow.Playing||PlayerInterfaceOpen)return;
            if((Equipment&256)!=0&&TrialTicks<TitleRecord.MaxTicks)TrialTicks++;
            if(invincible>0)invincible--;
            foreach(var station in Stations)station.Step();
            StepActors(true);
            Effects.Step(frameX,frameY);
            if((Player.Flags&0x400)!=0)Damage(10);
            if(Player.Y>(Map.Data.Height+2)*8192){invincible=0;Damage(Health);}
        }
        private int lookY;
        private bool lookDown;
        private void FollowCamera()
        {
            lookX=Mathf.Clamp(lookX+(Player.Direction==0?-512:512),-32768,32768);
            lookY=Mathf.Clamp(lookY+(up?-512:lookDown?512:Mathf.Abs(lookY)>512?-System.Math.Sign(lookY)*512:0),-32768,32768);
            int tx=cameraTarget!=null&&cameraTarget.Alive?cameraTarget.x:Player.X+lookX,ty=cameraTarget!=null&&cameraTarget.Alive?cameraTarget.y:Player.Y+lookY;
            frameX+=(tx-160*512-frameX)/focusSpeed;frameY+=(ty-120*512-frameY)/focusSpeed;ClampFrame();
        }
        private void ClampFrame(){frameX=Mathf.Clamp(frameX,0,Mathf.Max(0,((Map.Data.Width-1)*16-320)*512));frameY=Mathf.Clamp(frameY,0,Mathf.Max(0,((Map.Data.Height-1)*16-240)*512));}
        private void Draw()
        {
            int n=(Player.Flags&8)==0?(Player.VY<0?1:2):Mathf.Abs(Player.VX)>51?new[]{0,1,0,2}[(int)(clock.Steps/5)%4]:0;
            hero.enabled=!IntroActive&&!CreditsActive&&Health>0&&!Captured&&!PlayerHidden&&(invincible==0||(invincible/2)%2==0);
            hero.sprite=NewGame.CaveArt.Get("Player",n*16,(Player.Direction==2?16:0)+((Equipment&64)!=0?32:0),16,16);
            hero.transform.position=new Vector3(Player.X/512/16f,-Player.Y/512/16f,0);
            weapon.enabled=HasSelectedWeapon&&hero.enabled;
            if(HasSelectedWeapon){weapon.sprite=NewGame.CaveArt.Get("Arms",SelectedWeapon%13*24,SelectedWeapon/13*96+(Player.Direction==2?16:0)+(up?32:aimDown?64:0),24,16);weapon.transform.localPosition=new Vector3(Player.Direction==0?-.25f:.25f,up?.25f:aimDown?-.25f:0,0);}
            Map.View.GetComponent<StageBackground>().WaterY=WaterY==int.MaxValue?3840:WaterY/512;
            Map.View.transform.position=new Vector3((frameX/512+160+(ShakeTicks>0?(clock.Steps%2==0?1:-1):0))/16f,-(frameY/512+120)/16f,-10);
        }
        private void OnApplicationFocus(bool value){focused=value;input.Clear();clock.DiscardPending();interact=downWas=fire=false;}
        public bool LowHealth => Health>0 && Health<=Mathf.Max(1,MaxHealth/4);
        public string WeaponStatus()
        {
            if(!HasSelectedWeapon)return "Unarmed";
            var weapon=Weapons.Find(entry=>entry.id==SelectedWeapon);
            string ammo=weapon==null||weapon.capacity==0?"Unlimited ammo":"Ammo "+weapon.ammo+" / "+weapon.capacity;
            return WeaponName(SelectedWeapon)+"  Lv "+WeaponLevel+"  |  "+ammo;
        }

        public string WeaponExperienceStatus()
        {
            if(!HasSelectedWeapon)return "";
            if(WeaponLevel>=3)return "Max level";
            int remaining=ExperienceThreshold(WeaponLevel)-WeaponExperience;
            return Mathf.Max(0,remaining)+" XP to level "+(WeaponLevel+1);
        }

        private void OnGUI()
        {
            if(screen==null)return;
            float scale=Mathf.Min(Screen.width/320f,Screen.height/240f);var rect=new Rect((Screen.width-320*scale)/2,(Screen.height-240*scale)/2,320*scale,240*scale);
            if(Flow!=GameFlow.Playing){DrawOpeningMenu(rect);return;}
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.blackTexture);GUI.DrawTexture(rect,screen);
            Effects.Draw(rect,(int)(Map.View.transform.position.x*16)-160,frameY/512,false);
            if(IntroActive||IslandActive||CreditsActive||Script.EndingHold||
                (Script.Active&&!Script.FreeControl&&!TeleportMenu&&!AreaMapOpen&&!InventoryOpen))
            {
                Effects.Draw(rect,0,0,true);
                DrawCinema(rect);
                if(Script.Visible)DrawDialogue(rect);
                if(dialogue==null||Script.Visible)return;
            }
            if(Time.unscaledTime<volumeUntil)
                GUI.Box(new Rect(Screen.width/2-120,12,240,26),$"Music {Sound.MusicVolume:P0}    SFX {Sound.EffectVolume:P0}");
            var originalMatrix=GUI.matrix;
            GUI.matrix=originalMatrix*Matrix4x4.TRS(new Vector3(rect.x,rect.y,0),Quaternion.identity,new Vector3(rect.width/640f,rect.height/480f,1));
            try
            {
                DrawMeter(10,10,LowHealth?"LOW HP":"HP",Health,MaxHealth,LowHealth?new Color(1f,.35f,.14f):new Color(.78f,.24f,.28f));
                float row=34;
                if(ExtendedMovement&&Stamina<MaxStamina){DrawMeter(10,row,"STA",Stamina,MaxStamina,new Color(.20f,.65f,.42f));row+=24;}
                if(Air<1000){DrawMeter(10,row,"AIR",(Air+9)/10,100,new Color(.16f,.53f,.76f));row+=24;}
                if((Equipment&33)!=0)DrawMeter(10,row,"FUEL",Player.BoostFuel,50,new Color(.70f,.49f,.19f));
                if(HasSelectedWeapon&&dialogue==null&&!Script.Visible)
                {
                    DrawPanel(new Rect(10,412,290,58));
                    GUI.Label(new Rect(20,416,275,22),WeaponStatus());
                    GUI.Label(new Rect(20,439,275,22),WeaponExperienceStatus());
                }
                if(dialogue==null&&!string.IsNullOrEmpty(notice))
                    GUI.Label(new Rect(310,432,320,42),notice);
            }
            finally{GUI.matrix=originalMatrix;}
            if(InventoryOpen||AreaMapOpen||TeleportMenu){DrawPlayerInterfaces(rect);return;}
            DrawVillageUI();Effects.Draw(rect,0,0,true);DrawTimer();
            GUI.Label(new Rect(Screen.width-230,8,225,24),ExtendedMovement?"Extended mode (sprint)":"Original mode (no sprint)");
            if(Script.Visible){DrawDialogue(rect);return;}
            if(dialogue!=null)
            {
                var box=new Rect(rect.x+rect.width*.05f,rect.y+rect.height*(TeleportMenu?.25f:.77f),rect.width*.9f,rect.height*.21f);
                GUI.matrix=originalMatrix*Matrix4x4.TRS(new Vector3(box.x,box.y,0),Quaternion.identity,new Vector3(rect.width/640f,rect.height/480f,1));
                try
                {
                    DrawPanel(new Rect(0,0,576,101));
                    GUILayout.BeginArea(new Rect(12,5,552,90));
                    dialogueScroll=GUILayout.BeginScrollView(dialogueScroll,GUILayout.Height(59));
                    GUILayout.Label(dialogue,new GUIStyle(GUI.skin.label){wordWrap=true});GUILayout.EndScrollView();
                    GUILayout.BeginHorizontal();GUILayout.FlexibleSpace();
                    if(GUILayout.Button("Continue (Z / Enter)"))Answer(true);
                    GUILayout.EndHorizontal();GUILayout.EndArea();
                }
                finally{GUI.matrix=originalMatrix;}
            }
        }

        private static void DrawPanel(Rect bounds)
        {
            var previous=GUI.color;
            GUI.color=new Color(.09f,.13f,.18f,.98f);
            GUI.DrawTexture(bounds,Texture2D.whiteTexture);
            GUI.color=new Color(.4f,.75f,.78f);
            GUI.DrawTexture(new Rect(bounds.x,bounds.y,3,bounds.height),Texture2D.whiteTexture);
            GUI.color=previous;
        }
        private static void DrawMeter(float x,float y,string label,int value,int maximum,Color fill)
        {
            var previous=GUI.color;
            GUI.color=new Color(.09f,.1f,.13f,.95f);
            GUI.DrawTexture(new Rect(x,y,140,21),Texture2D.whiteTexture);
            GUI.color=fill;
            GUI.DrawTexture(new Rect(x,y+17,140*Mathf.Clamp01((float)value/maximum),4),Texture2D.whiteTexture);
            GUI.color=previous;
            GUI.Label(new Rect(x+5,y-2,135,22),label+"  "+value+" / "+maximum);
        }
        private void OnDestroy(){if(mixClip!=null)Destroy(mixClip);if(areaMapTexture!=null)Destroy(areaMapTexture);if(DisplayCamera!=null)Destroy(DisplayCamera.gameObject);if(screen!=null){screen.Release();Destroy(screen);}if(Map!=null)Destroy(Map.gameObject);if(hero!=null)Destroy(hero.gameObject);if(doorRoot!=null)Destroy(doorRoot);}
    }
}
