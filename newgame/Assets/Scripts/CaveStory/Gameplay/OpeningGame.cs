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
        public string RoomScript {get;private set;}
        public List<StageDoor> Doors {get;private set;}
        public List<OpeningStation> Stations {get;private set;}
        public int Health {get;private set;}=3;
        public int MaxHealth {get;private set;}=3;
        public bool DialogueOpen => dialogue!=null;
        private string dialogue;
        public OpeningSnapshot Snapshot()=>new OpeningSnapshot{music=Sound.Current,hasMusic=true,extendedMovement=ExtendedMovement,movementMode=MovementMode,stars=StarCount,selectedItem=SelectedItemId,stage=Map.MapName,x=Player.X,y=Player.Y,direction=Player.Direction,health=Health,maxHealth=MaxHealth,polarStar=HasPolarStar,flags=Flags.ToArray(),items=Items.ToArray(),weapons=SaveWeapons(),selectedWeapon=SelectedWeapon,mappedStages=MappedStages.ToArray(),seenScenes=SeenScenes.ToArray(),teleports=Teleports.Select(p=>new TeleportPermission{slot=p.Key,ev=p.Value}).ToArray(),spentStamina=MaxStamina-Stamina,trialTicks=TrialTicks,equipment=Equipment,weaponLevel=WeaponLevel,weaponExperience=WeaponExperience};
        public void Restore(OpeningSnapshot data)
        {
            OpeningSave.Validate(data);
            MappedStages.Clear();
            if(data.mappedStages!=null)MappedStages.UnionWith(data.mappedStages);
            ExtendedMovement=data.version==1||data.extendedMovement;Stamina=MaxStamina-data.spentStamina;TrialTicks=data.trialTicks;InventoryOpen=CreditsActive=false;CreditIllustration=EndingKind=0;Weapons=(data.weapons??new WeaponState[0]).Select(w=>new WeaponState{id=w.id,level=w.level,experience=w.experience,ammo=w.ammo,capacity=w.capacity}).ToList();SelectedWeapon=data.selectedWeapon==0?2:data.selectedWeapon;SeenScenes.Clear();SeenScenes.UnionWith(data.seenScenes??new int[0]);Flags.Clear();Flags.UnionWith(data.flags??new int[0]);Items.Clear();Items.UnionWith(data.items??new int[0]);HasPolarStar=data.polarStar;Equipment=data.equipment;WeaponLevel=data.weaponLevel<=0?1:data.weaponLevel;WeaponExperience=data.weaponExperience;Teleports.Clear();foreach(var t in data.teleports??new TeleportPermission[0])Teleports[t.slot]=t.ev;Enter(data.stage,data.x/8192,data.y/8192);Sound.Music(data.hasMusic?data.music:StageMusic(data.stage));Player.X=data.x;Player.Y=data.y;Player.Direction=data.direction;Health=data.health;MaxHealth=data.maxHealth;Hud.Reset(Health);MovementMode=data.version>=3?data.movementMode:0;StarCount=data.stars;SelectedItemId=data.version>=3?data.selectedItem:0;
            ResetCameraTarget();frameX=Player.X-160*512;frameY=Player.Y-120*512;ClampFrame();Draw();SetFlow(GameFlow.Playing);
        }
        public bool LoadSavedGame()
        {
            try{Restore(OpeningSave.Read(SavePath));notice="已读取存档。";return true;}
            catch(System.Exception e){notice="读档失败："+e.Message;return false;}
        }
        internal void LockScriptInput(bool freezeWorld)
        {
            invincible=0;
            if(!freezeWorld)up=false;
        }
        public void Damage(int amount)
        {
            if(amount<=0||Health==0||invincible>0)return;
            SetBackPose(false);Effects.AddValue(Player,-amount);Sound.Sound(16);LoseExperience(amount);Health=Mathf.Max(0,Health-amount);invincible=128;if(MovementMode!=1)Player.VY=-1024;
            if(Health==0)BeginDeath(false);
        }
        public void AddMaxHealth(int n){MaxHealth+=n;Health=MaxHealth;Hud.Heal(Health);}
        public void Heal(int n){Health=Mathf.Min(MaxHealth,Health+n);Hud.Heal(Health);}
        public void ShowMessage(string text){dialogue=text;dialogueScroll=new Vector2(0,100000);}
        public void RemoveActors(int ev){foreach(var a in Actors)if(a.Event==ev){a.Remove();if(a.FlagId>0)Flags.Add(a.FlagId);}}
        public void ChangeActors(int ev,int type,int direction){foreach(var a in Actors.ToArray())if(a.Alive&&a.Event==ev)a.Change(type,direction,Map.Stage);}
        public void StartEvent(int ev){Script.Stop();Script.Start(ev);Script.Tick();}
        public void Restart(){MappedStages.Clear();StarCount=0;SelectedItemId=0;InventoryOpen=false;SetFlow(GameFlow.Playing);Stamina=MaxStamina;EndingKind=0;CreditsActive=false;CreditIllustration=0;TrialTicks=0;Weapons.Clear();SelectedWeapon=2;SeenScenes.Clear();Flags.Clear();Items.Clear();Teleports.Clear();Equipment=0;WeaponLevel=1;WeaponExperience=0;HasPolarStar=false;Health=MaxHealth=3;Enter("Start",10,8);Sound.Music(8);}
        public void Answer(bool yes)
        {
            if(TeleportMenu){if(yes)ConfirmTeleportSelection();else CancelTeleport();return;}
            if(dialogue==null)return;
            if(Script.ChoicePending)Sound.Sound(18);
            FinishDialogueInput();
            dialogue=null;input.Clear();interact=fire=false;clock.DiscardPending();
            if(Script.Waiting)Script.Resume(yes);
        }
        private LogicClock clock=new LogicClock();private InputBuffer input=new InputBuffer();
        public Camera DisplayCamera {get;private set;}
        private SpriteRenderer hero,weapon;private Vector2 dialogueScroll;private GameObject doorRoot;private RenderTexture screen;
        private int frameX,frameY,lookX;private bool downWas,interact,focused=true;
        private string notice="取得北极星后即可射击。";
        private const float SplashFade = 0.6f;
        private const float SplashDuration = 2 * SplashFade + 1f;
        private Texture2D studioSplash;
        private float splashStart = -1f;

        private void Awake()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Application.targetFrameRate=60;
            Input.multiTouchEnabled=true;
#endif
            BestTrialTicks=Application.isBatchMode?0:new TitleRecord(PlayerPrefs.GetInt(RecordKey,0)).Ticks;
            Script=new StageScript(this);
            Map=new GameObject("Stage renderer").AddComponent<MapPreview>();Map.enabled=false;
            screen=new RenderTexture(320,240,24);screen.filterMode=FilterMode.Point;Map.View.targetTexture=screen;Map.View.aspect=4f/3;Map.View.orthographicSize=7.5f;
            // The world camera renders offscreen. Keep an actual display camera active
            // so Game View has a screen output; OnGUI presents the pixel buffer on top.
            DisplayCamera=new GameObject("Display Camera").AddComponent<Camera>();
            InitSound();
            LoadSettings();
            DisplayCamera.clearFlags=CameraClearFlags.SolidColor;
            DisplayCamera.backgroundColor=Color.black;
            DisplayCamera.cullingMask=0;
            DisplayCamera.depth=Map.View.depth+1;
            DisplayCamera.targetDisplay=0;
            DisplayCamera.targetTexture=null;
            hero=new GameObject("Quote").AddComponent<SpriteRenderer>();hero.sortingOrder=4;
            weapon=new GameObject("北极星").AddComponent<SpriteRenderer>();weapon.transform.SetParent(hero.transform);weapon.sortingOrder=3;
#if UNITY_ANDROID && !UNITY_EDITOR
            studioSplash = Resources.Load<Texture2D>("NogeSplash");
#endif
            if (!studioSplash) BeginIntro();
        }
        public void Enter(string name,int x,int y,bool transfer=false)
        {
            if(!transfer)ResetCinema();
            SetFlow(GameFlow.Playing);ResetPlayerInterfaces();ResetLabyrinthState();Captured=TeleportMenu=false;PlayerHidden=transfer&&PlayerHidden;BossEvent=ShakeTicks=StrongShakeTicks=0;pendingEvent=-1;FocusPlayer(transfer?focusSpeed:16);
            inactiveEvents.Clear();MapNameTicks=0;
            Hud.Reset(Health);Effects.Reset(transfer);Sound.StopEffects();Map.Load(name);Map.View.orthographicSize=7.5f;
            Script.Stop();dialogue=null;Player.Place(x,y);ResetPose();WindPush=false;if(!transfer)pendingExperience=0;drowned=false;bubbleTick=0;invincible=0;interact=fire=false;input.Clear();
            var roomBytes=Resources.Load<TextAsset>("CaveStory/Maps/"+name+"_pxe").bytes;
            var edits=RoomEdits.Load(name,roomBytes);
            RoomScript=Chinese.Script("Maps/"+name+"_tsc");
            if(edits!=null)RoomScript=edits.Extend(RoomScript);
            Doors=edits!=null ? StageDoors.ReadText(roomBytes,RoomScript)
                : StageDoors.Read(roomBytes,Resources.Load<TextAsset>("CaveStory/Maps/"+name+"_tsc").bytes);
            if(doorRoot!=null){doorRoot.SetActive(false);Destroy(doorRoot);}doorRoot=new GameObject("Interactive doors");
            Actors=StageActor.Load(Map.Stage,Flags,doorRoot.transform,this);
            Stations=OpeningStation.Load(name,doorRoot.transform,Flags);
            IndexActors();Combat=new OpeningCombat(this,doorRoot.transform);LoadStageBoss();
            var pending=Actors.Where(a=>!a.Supported).Select(a=>a.Type).Distinct().ToArray();
            notice=pending.Length==0?null:"部分角色和事件暂未开放。";
            ResetCameraTarget();frameX=Player.X-160*512;frameY=Player.Y-120*512;ClampFrame();Draw();
        }
        public bool Interact() => TryInteract(true);
        private bool TryInteract(bool turnBack)
        {
            if(!turnBack||Health<=0||MovementMode==1||(Player.Flags&0x38)==0)return false;
            SetBackPose(true);
            foreach(var station in Stations)if(System.Math.Abs(Player.X-station.X*8192)<7*512&&Player.Y>station.Y*8192-8*512&&Player.Y<station.Y*8192+10*512)
            {
                Player.VX=0;
                StartEvent(station.Event);
                return true;
            }
            foreach(var a in Actors)if(a.Alive&&((a.bits&8192)!=0||a.Type==126)&&(a.Touches(Player.X,Player.Y,1024,1024)||solidInteraction==a))
            {Player.VX=0;StartEvent(a.Event);return true;}
            Effects.Emit(9,Player.X,Player.Y);return false;
        }
        private void Update()
        {
            if(!focused)return;
            if (studioSplash)
            {
                if (splashStart < 0 || Time.realtimeSinceStartup - splashStart < SplashDuration) return;
                Resources.UnloadAsset(studioSplash);
                studioSplash = null;
                resetFocus = true;
                BeginIntro();
                return;
            }
            int touchMask=0;
#if UNITY_ANDROID && !UNITY_EDITOR
            touchMask=ReadTouches();
#endif
            controls.Sample(Input.GetAxisRaw("PadX"), Input.GetAxisRaw("PadY"), ReadKey, touchMask);
            if (resetFocus) { controls.SuppressHeld(); resetFocus=false; return; }
            if (settingsOpen) { SettingsInput(); return; }
            if(Flow==GameFlow.Title)
                titleClock.Advance(Time.unscaledDeltaTime,()=>titleTick=(titleTick+1)%40);
            if(HandleVolume())return;
            if(IntroActive)
            {
                if(controls.Held(Command.Jump)||Input.GetKey(KeyCode.Return))SkipIntro();
                clock.Advance(Time.unscaledDeltaTime,StepIntro);
                return;
            }
            if(HandleMenuInput())return;
            if(Script.EndingHold)
            {
                if(CreditsActive&&!Roll.Stopped)clock.Advance(Time.unscaledDeltaTime,StepScriptFrame);
                if(controls.Pressed(Command.Pause)||controls.Pressed(Command.Jump)||Input.GetKeyDown(KeyCode.Return))
                {
                    Script.Stop();CreditsActive=false;CreditIllustration=0;ShowTitle();
                }
                return;
            }
            if(Health==0&&Script.Active){HandleDialogue();return;}
            if(HandlePlayerInterfaceInput())return;
            if((Script.Active&&!Script.FreeControl)||dialogue!=null)
            {
                HandleDialogue();
                return;
            }
            if(controls.Pressed(Command.Pause)&&dialogue==null){if(InventoryOpen){InventoryOpen=false;ClearMenuInput();}else PauseGame();return;}
            if(Input.GetKeyDown(KeyCode.R)){MenuExtended=ExtendedMovement;RequestMenuAction(MenuAction.NewGame);return;}
            if(Input.GetKeyDown(KeyCode.F9)){MenuExtended=ExtendedMovement;RequestMenuAction(MenuAction.Continue);return;}
            if(Health==0)return;

            if(Input.GetKeyDown(KeyCode.B)){InspectOwnedItem(Items.Contains(23)?23:18);return;}
            if(Input.GetKeyDown(KeyCode.P)){InspectOwnedItem(15);return;}
            if(controls.Pressed(Command.Previous))CycleWeapon(-1);if(controls.Pressed(Command.Next))CycleWeapon(1);
            Buttons held=Buttons.None;
            if(controls.Held(Command.Left))held|=Buttons.Left;
            if(controls.Held(Command.Right))held|=Buttons.Right;
            if(controls.Held(Command.Jump))held|=Buttons.Jump;
            bool sprint=controls.Held(Command.Sprint);
            bool down=controls.Held(Command.Down);if(down&&!downWas)interact=true;downWas=down;
            if(controls.Pressed(Command.Fire))fire=true;
            bool heldUp=controls.Held(Command.Up);
            input.Sample(held);
            clock.Advance(Time.unscaledDeltaTime,()=>{
                if(Script.Active&&!Script.FreeControl){StepScriptFrame();interact=fire=false;input.Clear();return;}
                if(Flow!=GameFlow.Playing||dialogue!=null||Health==0||Script.EndingHold)return;
                ShotPressed=fire;
                StepWorld();if(Flow!=GameFlow.Playing||Health==0)return;
                var command=input.Consume();bool press=interact;interact=false;
                up=heldUp;aimDown=!up&&down&&(Player.Flags&8)==0;
                if(!Captured)TickPlayer((command.Held&Buttons.Left)!=0,(command.Held&Buttons.Right)!=0,(command.Held&Buttons.Jump)!=0,(command.Pressed&Buttons.Jump)!=0,up,down,sprint);
                TickAir();if(Flow!=GameFlow.Playing||Health==0||Script.Active&&!Script.FreeControl)return;
                ResolveActorSolids();
                if(Health==0)return;
                bool moving=(command.Held&(Buttons.Left|Buttons.Right))!=0;
                bool cancelPose=moving||up||((command.Held|command.Pressed)&Buttons.Jump)!=0||fire||controls.Held(Command.Fire);
                StepPose(moving,cancelPose);
                Combat.StepStars();
                Combat.PrepareHits();
                if(!Captured)StepTrigger(controls.Held(Command.Fire),fire,up?1:aimDown?3:Player.Direction);
                fire=false;
                Combat.Tick();if(Flow!=GameFlow.Playing)return;
                if(Script.FreeControl)Script.Tick();
                else if(press&&!Captured&&!Script.Active)TryInteract(!cancelPose);
                ResolvePendingEvent();
                FollowCamera();
            });
            Draw();

        }
        public void StepWorld()
        {
            if(Flow!=GameFlow.Playing||PlayerInterfaceOpen||Health==0)return;
            AdvanceMapName();
            if((Equipment&256)!=0&&TrialTicks<TitleRecord.MaxTicks)TrialTicks++;
            StepPlayerTimers();
            foreach(var station in Stations)station.Step();
            StepActors(true);
            if(Health==0)return;
            Hud.StepBoss(Boss);
            Hud.StepPlayer(Health,HudBlink);
            Effects.Step(frameX,frameY);
            if((Player.Flags&0x400)!=0)Damage(10);
            if(Player.Y>(Map.Data.Height+2)*8192){invincible=0;Damage(Health);}
        }
        private int lookY;
        private int targetX,targetY;
        private uint quakeSeed=17;
        public int StrongShakeTicks;
        internal void ResetCameraTarget()
        {
            lookX=lookY=0;
            targetX=Player.X;
            targetY=Player.Y;
        }
        // ActMyChar_Normal samples the target before displacement and map collision.
        private void TrackPlayer(int x,int y,bool upKey,bool downKey)
        {
            lookX=Mathf.Clamp(lookX+(Player.Direction==0?-512:512),-32768,32768);
            if(upKey||downKey)lookY=Mathf.Clamp(lookY+(upKey?-512:512),-32768,32768);
            else if(Mathf.Abs(lookY)>512)lookY-=System.Math.Sign(lookY)*512;
            targetX=x+lookX;
            targetY=y+lookY;
        }
        private int ShakeOffset(int radius)
        {
            quakeSeed=unchecked(quakeSeed*1664525u+1013904223u);
            return ((int)(quakeSeed%(uint)(2*radius+1))-radius)*512;
        }
        private void FollowCamera()
        {
            int tx=cameraTarget?.x??targetX,ty=cameraTarget?.y??targetY;
            frameX+=(tx-160*512-frameX)/focusSpeed;
            frameY+=(ty-120*512-frameY)/focusSpeed;
            ClampFrame();
            if(StrongShakeTicks>0)
            {
                frameX+=ShakeOffset(5);frameY+=ShakeOffset(3);
                StrongShakeTicks--;
            }
            else if(ShakeTicks>0)
            {
                frameX+=ShakeOffset(1);frameY+=ShakeOffset(1);
                ShakeTicks--;
            }
        }
        private void ClampFrame()
        {
            // Frame.cpp checks the lower edge in whole pixels, then caps the far edge.
            if(frameX/512<0)frameX=0;
            if(frameY/512<0)frameY=0;
            frameX=Mathf.Min(frameX,((Map.Data.Width-1)*16-320)*512);
            frameY=Mathf.Min(frameY,((Map.Data.Height-1)*16-240)*512);
        }
        private void Draw()
        {
            DrawPlayer();
            Map.View.GetComponent<StageBackground>().WaterY=WaterY==int.MaxValue?3840:WaterY/512;
            Map.View.transform.position=new Vector3((frameX/512+160)/16f,-(frameY/512+120)/16f,-10);
        }
        private void OnApplicationFocus(bool value){focused=value;resetFocus=true;ClearMenuInput();}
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
            if (studioSplash)
            {
                if (Event.current.type == EventType.Repaint)
                {
                    if (splashStart < 0) splashStart = Time.realtimeSinceStartup;
                    var area = new Rect(0, 0, Screen.width, Screen.height);
                    GUI.DrawTexture(area, Texture2D.blackTexture);
                    float elapsed = Time.realtimeSinceStartup - splashStart;
                    float edge = Mathf.Min(elapsed, SplashDuration - elapsed);
                    float opacity = Mathf.SmoothStep(0f, 1f, edge / SplashFade);
                    var previousColor = GUI.color;
                    GUI.color = new Color(1f, 1f, 1f, opacity);
                    GUI.DrawTexture(area, studioSplash, ScaleMode.ScaleToFit);
                    GUI.color = previousColor;
                }
                return;
            }
            if(screen==null)return;
            var previousFont=GUI.skin.font;
            GUI.skin.font=Chinese.Font;
            try { DrawLocalized(); }
            finally { GUI.skin.font=previousFont; }
        }
        private void DrawLocalized()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            DrawGame(MobileViewport());
            DrawTouches();
#else
            float scale=Mathf.Min(Screen.width/320f,Screen.height/240f);var rect=new Rect((Screen.width-320*scale)/2,(Screen.height-240*scale)/2,320*scale,240*scale);
            DrawGame(rect);
#endif
        }
        public int MapNameTicks {get;private set;}
        internal void StartMapName()=>MapNameTicks=161;
        void AdvanceMapName(){if(MapNameTicks>0)MapNameTicks--;}
        void DrawMapName(Rect viewport)
        {
            if(MapNameTicks==0||PlayerInterfaceOpen)return;
            string name=Map.Stage.title=="u"?"Studio Pixel presents":Chinese.Stage(Map.MapName);
            float scale=viewport.height/240f;
            var area=new Rect(viewport.x+74*scale,viewport.y+80*scale,172*scale,16*scale);
            var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.UpperCenter,
                padding=new RectOffset(),fontSize=Mathf.Max(1,Mathf.RoundToInt(12*scale)),wordWrap=false};
            style.normal.textColor=new Color32(17,0,34,255);
            GUI.Label(new Rect(area.x,area.y+scale,area.width,area.height),name,style);
            style.normal.textColor=Color.white;
            GUI.Label(area,name,style);
        }
        private void DrawGame(Rect rect)
        {
            if(Flow!=GameFlow.Playing){DrawOpeningMenu(rect);return;}
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.blackTexture);GUI.DrawTexture(rect,screen);
            Effects.Draw(rect,(int)(Map.View.transform.position.x*16)-160,frameY/512,false);
            DrawMapName(rect);
            DrawHud(rect,true);
            if(IntroActive||IslandActive||CreditsActive||Script.EndingHold||
                (Script.Active&&!Script.FreeControl&&!TeleportMenu&&!AreaMapOpen&&!InventoryOpen))
            {
                Effects.Draw(rect,0,0,true);
                if(!IntroActive&&!IslandActive&&!CreditsActive&&!Script.EndingHold)DrawHud(rect,false);
                DrawCinema(rect);
                if(Script.Visible)DrawDialogue(rect);
                if(dialogue==null||Script.Visible)return;
            }
            if(Time.unscaledTime<volumeUntil)
                GUI.Box(new Rect(Screen.width/2-120,12,240,26),$"音乐 {Sound.MusicVolume:P0}    音效 {Sound.EffectVolume:P0}");
            var originalMatrix=GUI.matrix;
            GUI.matrix=originalMatrix*Matrix4x4.TRS(new Vector3(rect.x,rect.y,0),Quaternion.identity,new Vector3(rect.width/640f,rect.height/480f,1));
            try
            {
                if(ExtendedMovement)
                {
                    if(Stamina<MaxStamina)DrawMeter(484,12,"STA",Stamina,MaxStamina,new Color(.20f,.65f,.42f));
                    if((Equipment&33)!=0)DrawMeter(484,36,"FUEL",Player.BoostFuel,50,new Color(.70f,.49f,.19f));
                }
                if(dialogue==null&&Boss==null&&!string.IsNullOrEmpty(notice))
                    GUI.Label(new Rect(310,432,320,42),notice,new GUIStyle(GUI.skin.label){fontSize=15,wordWrap=true});
            }
            finally{GUI.matrix=originalMatrix;}
            if(InventoryOpen||AreaMapOpen||TeleportMenu){DrawPlayerInterfaces(rect);return;}
            Effects.Draw(rect,0,0,true);
            DrawHud(rect,false);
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
                    if(GUILayout.Button("继续"))Answer(true);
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
