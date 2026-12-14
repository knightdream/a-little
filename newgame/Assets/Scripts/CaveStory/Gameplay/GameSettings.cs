using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        const string Preferences = "Opening.v1.";
        static readonly Vector2Int[] sizes = { new(640,480), new(960,720), new(1100,700), new(1280,960) };
        static readonly string[] actions = { "向左", "向右", "向上／瞄准", "向下／互动", "跳跃／确认",
            "射击／取消", "上一把武器", "下一把武器", "背包", "区域地图", "冲刺（扩展）", "暂停" };
        static readonly System.Func<KeyCode,bool> ReadKey = Input.GetKey;
        readonly GameControls controls = new();
        bool resetFocus, settingsOpen, capturing, fullscreen;
        public bool SettingsOpen => settingsOpen;
        int sizeIndex, settingsPage, settingsRow;
        int RowCount => settingsPage == 0 ? (Application.isMobilePlatform ? 5 : 7) : controls.Count + 2;
        int BindingOffset => Application.isMobilePlatform ? 1 : 3;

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
            if (Application.isEditor || Application.isBatchMode || Application.isMobilePlatform) return;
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
            else { settingsRow=settingsPage+BindingOffset; settingsPage=0; }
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
            if (row>BindingOffset) { settingsPage=row-BindingOffset; settingsRow=0; return; }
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
            else if (settingsPage==0 && settingsRow<=BindingOffset)
            {
                if (controls.Pressed(Command.Left)) ChooseSetting(settingsRow,-1);
                else if (controls.Pressed(Command.Right)) ChooseSetting(settingsRow,1);
            }
        }
        void DrawSettings(GUIStyle label, GUIStyle button)
        {
            bool main=settingsPage==0;
            GUI.Label(new Rect(0,5,320,20),main ? "设置" : settingsPage==1 ? "键盘" : "手柄",
                new GUIStyle(label){fontSize=13});
            var style=new GUIStyle(button){fontSize=main ? 10 : 9,padding=new RectOffset(2,2,0,0)};
            var size=sizes[sizeIndex];
            string[] values={ $"音乐   {Mathf.RoundToInt(Sound.MusicVolume*100)}%",
                $"音效   {Mathf.RoundToInt(Sound.EffectVolume*100)}%", $"分辨率   {size.x} x {size.y}",
                fullscreen ? "全屏" : "窗口", "键盘", "手柄", "返回" };
            for (int i=0;i<RowCount;i++)
            {
                int y=main ? 34+i*24 : 26+i*13;
                string value=main ? values[Application.isMobilePlatform && i>=2 ? i+2 : i] : i==controls.Count ? "恢复默认" : i>controls.Count ? "返回" :
                    actions[i]+"    "+(capturing && i==settingsRow ? "..." :
                    settingsPage==1 ? controls.Key(i).ToString() : "按键 "+controls.Button(i));
                if (i==settingsRow) GUI.color=new Color(.5f,1f,1f);
                bool adjustable=main && i<=BindingOffset;
                bool minus=adjustable && GUI.Button(new Rect(41,y,25,21),"<",style);
                bool plus=adjustable && GUI.Button(new Rect(254,y,25,21),">",style);
                bool clicked=GUI.Button(new Rect(69,y,182,main ? 21 : 13),(i==settingsRow ? "> " : "")+value,style);
                GUI.color=Color.white;
                if ((minus||plus||clicked) && !capturing) { ChooseSetting(i,minus ? -1 : 1); return; }
            }
            if (capturing)
            {
                if (GUI.Button(new Rect(10,211,300,22),settingsPage==1 ?
                    "按字母、数字或修饰键，点此取消" : "按手柄按键，点此取消",style)) capturing=false;
            }
            else if (main && Application.isMobilePlatform)
                GUI.Label(new Rect(5,169,310,50),"Z 跳跃或确认　X 射击　向下互动\n键盘和手柄设置适用于外接设备",label);
            else GUI.Label(new Rect(5,208,310,30),main ?
                "左右调整　回车选择　Esc 返回\n"+(Application.isEditor ? "显示设置在独立运行时生效" : "跳跃键选择　射击键返回") :
                "选择动作后按新键，重复绑定将交换按键。\n"+(settingsPage==1 ? "固定键：方向、空格、回车、Esc、右 Shift。保留 B N P R Y。" : "左摇杆也可移动。按键采用 Unity 编号。"),label);
        }
    }
}
