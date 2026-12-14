using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        const string Preferences = "Opening.v1.";
        static readonly Vector2Int[] sizes = { new(640,480), new(960,720), new(1100,700), new(1280,960) };
        static readonly string[] actions = { "Left", "Right", "Up / aim", "Down / interact", "Jump / confirm",
            "Fire / cancel", "Previous weapon", "Next weapon", "Inventory", "Area map", "Sprint (extended)", "Pause" };
        static readonly System.Func<KeyCode,bool> ReadKey = Input.GetKey;
        readonly GameControls controls = new();
        bool resetFocus, settingsOpen, capturing, fullscreen;
        public bool SettingsOpen => settingsOpen;
        int sizeIndex, settingsPage, settingsRow;
        int RowCount => settingsPage == 0 ? 7 : controls.Count + 2;

        void LoadSettings()
        {
            controls.Load(Preferences);
            sizeIndex = Mathf.Clamp(PlayerPrefs.GetInt(Preferences+"size",2),0,sizes.Length-1);
            fullscreen = PlayerPrefs.GetInt(Preferences+"full",Screen.fullScreen ? 1 : 0)==1;
            if (PlayerPrefs.HasKey(Preferences+"size")) ApplyDisplay();
            else
                for (int i=0;i<sizes.Length;i++)
                    if (sizes[i].x==Screen.width && sizes[i].y==Screen.height) sizeIndex=i;
        }
        void ApplyDisplay()
        {
            if (Application.isEditor || Application.isBatchMode) return;
            var size=sizes[sizeIndex];
            Screen.SetResolution(size.x,size.y,fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed);
        }
        void SaveBindings()
        {
            controls.Save(Preferences);
            PlayerPrefs.Save();
            capturing=false;
            resetFocus=true;
        }
        void LeaveSettings()
        {
            if (settingsPage==0) settingsOpen=false;
            else { settingsRow=settingsPage+3; settingsPage=0; }
            ClearMenuInput();
        }
        void ChooseSetting(int row, int delta)
        {
            settingsRow=row;
            if (row==RowCount-1) { LeaveSettings(); return; }
            if (settingsPage!=0)
            {
                if (row==controls.Count) { controls.Reset(settingsPage==2); SaveBindings(); }
                else capturing=true;
                return;
            }
            switch (row)
            {
                case 0: AdjustVolume(delta,0); break;
                case 1: AdjustVolume(0,delta); break;
                case 2:
                case 3:
                    if (row==2) sizeIndex=(sizeIndex+delta+sizes.Length)%sizes.Length;
                    else fullscreen=!fullscreen;
                    PlayerPrefs.SetInt(Preferences+"size",sizeIndex);
                    PlayerPrefs.SetInt(Preferences+"full",fullscreen ? 1 : 0);
                    PlayerPrefs.Save();
                    ApplyDisplay();
                    break;
                default: settingsPage=row-3; settingsRow=0; break;
            }
        }
        void SettingsInput()
        {
            if (capturing)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) { capturing=false; return; }
                if (settingsPage==2)
                {
                    for (int b=0;b<20;b++)
                        if (Input.GetKeyDown(KeyCode.JoystickButton0+b))
                        { controls.BindButton(settingsRow,b); SaveBindings(); return; }
                }
                else
                    for (KeyCode k=KeyCode.Alpha0;k<=KeyCode.LeftAlt;k++)
                        if (GameControls.Allowed(k) && Input.GetKeyDown(k))
                        { controls.Bind(settingsRow,k); SaveBindings(); return; }
                return;
            }
            if (controls.Pressed(Command.Pause)||controls.Pressed(Command.Fire)) { LeaveSettings(); return; }
            if (controls.Pressed(Command.Up)) settingsRow=(settingsRow+RowCount-1)%RowCount;
            if (controls.Pressed(Command.Down)) settingsRow=(settingsRow+1)%RowCount;
            if (controls.Pressed(Command.Jump)||Input.GetKeyDown(KeyCode.Return)) ChooseSetting(settingsRow,1);
            else if (settingsPage==0 && settingsRow<4)
            {
                if (controls.Pressed(Command.Left)) ChooseSetting(settingsRow,-1);
                else if (controls.Pressed(Command.Right)) ChooseSetting(settingsRow,1);
            }
        }
        void DrawSettings(GUIStyle label, GUIStyle button)
        {
            bool main=settingsPage==0;
            GUI.Label(new Rect(0,5,320,20),main ? "Settings" : settingsPage==1 ? "Keyboard" : "Controller",
                new GUIStyle(label){fontSize=13});
            var style=new GUIStyle(button){fontSize=main ? 10 : 9,padding=new RectOffset(2,2,0,0)};
            var size=sizes[sizeIndex];
            string[] values={ $"Music   {Mathf.RoundToInt(Sound.MusicVolume*100)}%",
                $"Effects   {Mathf.RoundToInt(Sound.EffectVolume*100)}%", $"Resolution   {size.x} x {size.y}",
                fullscreen ? "Fullscreen" : "Windowed", "Keyboard", "Controller", "Back" };
            for (int i=0;i<RowCount;i++)
            {
                int y=main ? 34+i*24 : 26+i*13;
                string value=main ? values[i] : i==controls.Count ? "Restore defaults" : i>controls.Count ? "Back" :
                    actions[i]+"    "+(capturing && i==settingsRow ? "..." :
                    settingsPage==1 ? controls.Key(i).ToString() : "Button "+controls.Button(i));
                if (i==settingsRow) GUI.color=new Color(.5f,1f,1f);
                bool adjustable=main && i<4;
                bool minus=adjustable && GUI.Button(new Rect(41,y,25,21),"<",style);
                bool plus=adjustable && GUI.Button(new Rect(254,y,25,21),">",style);
                bool clicked=GUI.Button(new Rect(69,y,182,main ? 21 : 13),(i==settingsRow ? "> " : "")+value,style);
                GUI.color=Color.white;
                if ((minus||plus||clicked) && !capturing) { ChooseSetting(i,minus ? -1 : 1); return; }
            }
            if (capturing)
            {
                if (GUI.Button(new Rect(10,211,300,22),settingsPage==1 ?
                    "Letter / digit / modifier    |    Cancel (Esc)" : "Press a controller button    |    Cancel (Esc)",style)) capturing=false;
            }
            else GUI.Label(new Rect(5,208,310,30),main ?
                "Left / right: adjust     Enter: select     Esc: back\n"+(Application.isEditor ? "Display changes apply in the standalone player." : "Jump: select     Fire: back") :
                "Select to rebind. Occupied bindings swap.\n"+(settingsPage==1 ? "Fixed: arrows, Space, Enter, Esc, right Shift. B N P R Y reserved." : "Left stick also moves. Buttons use Unity numbering."),label);
        }
    }
}
