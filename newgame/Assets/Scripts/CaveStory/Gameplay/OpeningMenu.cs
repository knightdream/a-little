using System;
using System.IO;
using UnityEngine;

namespace NewGame.CaveStory
{
    public enum GameFlow { Title, Playing, Paused, Dead, Confirm }
    public enum MenuAction { Resume, NewGame, Continue, Title, Quit }

    public sealed partial class OpeningGame
    {
        public GameFlow Flow { get; private set; } = GameFlow.Title;
        public bool MenuExtended { get; private set; }
        public string MenuStatus { get; private set; }
        public bool MenuSaveAvailable { get; private set; }
        public int MenuSelection { get; private set; }
        private GameFlow confirmReturn;
        private MenuAction pendingMenuAction;
        private int returnSelection;

#if UNITY_EDITOR
        // Acceptance tests use a unique directory, never the player's actual save files.
        public string TestSaveDirectory { get; set; }
#endif
        private string ModeSavePath(bool extended)
        {
            string directory = Application.persistentDataPath;
#if UNITY_EDITOR
            if (!string.IsNullOrEmpty(TestSaveDirectory)) directory = TestSaveDirectory;
#endif
            return Path.Combine(directory, extended ? "cse2-opening-v1.json" : "cse2-original-v2.json");
        }
        private void ClearMenuInput()
        {
            input.Clear(); clock.DiscardPending();
            interact = fire = downWas = up = aimDown = ShotPressed = false;
            controls.SuppressHeld();
        }
        private void SetFlow(GameFlow flow)
        {
            settingsOpen = false; Flow = flow; ClearMenuInput();
            if (Map != null && Map.View != null) Map.View.enabled = flow != GameFlow.Title;
        }
        public void RefreshMenuSave()
        {
            MenuSaveAvailable = false;
            string path = ModeSavePath(MenuExtended);
            if (!File.Exists(path)) { MenuStatus = "No save in this mode. Choose NEW to begin."; return; }
            try
            {
                var save = OpeningSave.Read(path);
                if ((save.version == 1 || save.extendedMovement) != MenuExtended)
                    throw new InvalidDataException("Save belongs to the other mode.");
                MenuSaveAvailable = true;
                MenuStatus = "Saved: " + save.stage + "  HP " + save.health + "/" + save.maxHealth;
            }
            catch (Exception) { MenuStatus = "Save cannot be read. It has not been changed."; }
        }
        public void SelectMenuMode(bool extended)
        {
            if (Flow != GameFlow.Title) return;
            MenuExtended = extended; RefreshMenuSave();
        }
        public void ShowTitle()
        {
            titleTick=0;titleClock.DiscardPending();
            ResetCinema();ResetPlayerInterfaces();Script.Stop(); dialogue = null;
            InventoryOpen = TeleportMenu = CreditsActive = false;
            CreditIllustration = 0; MenuExtended = ExtendedMovement;
            Effects.Reset();Sound.StopEffects();Sound.Music(TitleMusic(BestTrialTicks));
            SetFlow(GameFlow.Title); RefreshMenuSave(); MenuSelection = MenuSaveAvailable ? 1 : 0;
        }
        public void PauseGame()
        {
            if (Flow != GameFlow.Playing) return;
            SetFlow(GameFlow.Paused); MenuExtended = ExtendedMovement;
            MenuSelection = 0; MenuStatus = "Progress since your last save is not stored automatically.";
        }
        private void ShowDeathMenu()
        {
            ResetPlayerInterfaces();Script.Stop(); dialogue = null;
            InventoryOpen = TeleportMenu = false; MenuExtended = ExtendedMovement;
            Sound.Music(3);SetFlow(GameFlow.Dead); MenuSelection = 0; RefreshMenuSave();
        }
        public void RequestMenuAction(MenuAction action)
        {
            if (Flow == GameFlow.Confirm) return;
            if (action == MenuAction.Resume)
            {
                if (Flow == GameFlow.Paused) SetFlow(GameFlow.Playing);
                return;
            }
            if (Flow == GameFlow.Title && action == MenuAction.NewGame) { BeginStory(MenuExtended); return; }
            if ((Flow == GameFlow.Title || Flow == GameFlow.Dead) && action == MenuAction.Continue) { ContinueMenuSave(); return; }
            if (Flow != GameFlow.Title && Flow != GameFlow.Paused && Flow != GameFlow.Dead && Flow != GameFlow.Playing) return;
            confirmReturn = Flow; returnSelection = MenuSelection; pendingMenuAction = action;
            SetFlow(GameFlow.Confirm); MenuSelection = 1; // Default to cancel.
        }
        public void ConfirmMenuAction(bool yes)
        {
            if (Flow != GameFlow.Confirm) return;
            SetFlow(confirmReturn); MenuSelection = returnSelection;
            if (!yes) return;
            switch (pendingMenuAction)
            {
                case MenuAction.NewGame: BeginStory(ExtendedMovement); break;
                case MenuAction.Continue: ContinueMenuSave(); break;
                case MenuAction.Title: ShowTitle(); break;
                case MenuAction.Quit:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                    break;
            }
        }
        private void ContinueMenuSave()
        {
            RefreshMenuSave();
            if (!MenuSaveAvailable) { notice = MenuStatus; return; }
            try
            {
                var data = OpeningSave.Read(ModeSavePath(MenuExtended));
                if ((data.version == 1 || data.extendedMovement) != MenuExtended) throw new InvalidDataException("Mode mismatch");
                Restore(data);
            }
            catch (Exception) { MenuStatus = "Could not load save. Current progress and file are unchanged."; notice = MenuStatus; }
        }
        public void MoveMenuSelection(int delta)
        {
            Sound.Sound(1);
            int count = Flow == GameFlow.Title ? 3 : Flow == GameFlow.Confirm ? 2 : Flow == GameFlow.Paused ? 5 : 4;
            MenuSelection = (MenuSelection + delta + count) % count;
        }
        public void ActivateMenuSelection()
        {
            Sound.Sound(18);
            if ((Flow == GameFlow.Title && MenuSelection == 2) || (Flow == GameFlow.Paused && MenuSelection == 4))
            {
                settingsOpen = true; settingsRow = settingsPage = 0;
                capturing = false; ClearMenuInput(); return;
            }
            if (Flow == GameFlow.Confirm) { ConfirmMenuAction(MenuSelection == 0); return; }
            if (Flow == GameFlow.Title) { RequestMenuAction(MenuSelection == 0 ? MenuAction.NewGame : MenuAction.Continue); return; }
            if (Flow == GameFlow.Paused || Flow == GameFlow.Dead)
                RequestMenuAction(MenuSelection == 0 ? (Flow == GameFlow.Paused ? MenuAction.Resume : MenuAction.Continue) : MenuSelection == 1 ? MenuAction.NewGame : MenuSelection == 2 ? MenuAction.Title : MenuAction.Quit);
        }
        private bool HandleMenuInput()
        {
            if (Flow == GameFlow.Playing) return false;
            if (controls.Pressed(Command.Up)) MoveMenuSelection(-1);
            if (controls.Pressed(Command.Down)) MoveMenuSelection(1);
            if (Flow == GameFlow.Title && (controls.Pressed(Command.Left) || controls.Pressed(Command.Right))) SelectMenuMode(!MenuExtended);
            if (controls.Pressed(Command.Pause) || controls.Pressed(Command.Fire))
            {
                if (Flow == GameFlow.Confirm) ConfirmMenuAction(false);
                else if (Flow == GameFlow.Paused) RequestMenuAction(MenuAction.Resume);
                else RequestMenuAction(Flow == GameFlow.Title ? MenuAction.Quit : MenuAction.Title);
            }
            else if (controls.Pressed(Command.Jump) || Input.GetKeyDown(KeyCode.Return)) ActivateMenuSelection();
            return true;
        }
        private static void MenuSprite(string name, Rect source, Rect target)
        {
            var texture = Resources.Load<Texture2D>("CaveStory/" + name);
            if (texture == null) return;
            GUI.DrawTextureWithTexCoords(target, texture, new Rect(source.x / texture.width, 1 - (source.y + source.height) / texture.height, source.width / texture.width, source.height / texture.height));
        }
        private void DrawOpeningMenu(Rect viewport)
        {
            var matrix = GUI.matrix; var color = GUI.color;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.blackTexture);
            GUI.matrix = matrix * Matrix4x4.TRS(new Vector3(viewport.x, viewport.y, 0), Quaternion.identity, new Vector3(viewport.width / 320, viewport.height / 240, 1));
            try
            {
                GUI.color = new Color(.125f, .125f, .125f); GUI.DrawTexture(new Rect(0, 0, 320, 240), Texture2D.whiteTexture); GUI.color = Color.white;
                var small = new GUIStyle(GUI.skin.label) { fontSize = 8, alignment = TextAnchor.MiddleCenter, wordWrap = true };
                var button = new GUIStyle(GUI.skin.button) { fontSize = 10 };
                if (settingsOpen) { DrawSettings(small, button); return; }
                DrawVolume(small);
                if (Flow == GameFlow.Title)
                {
                    MenuSprite("Title", new Rect(0, 0, 144, 40), new Rect(88, 40, 144, 40));
                    for (int i = 0; i < 2; i++)
                    {
                        var r = new Rect(136, 128 + i * 20, 48, 16);
                        GUI.color = i == 1 && !MenuSaveAvailable ? new Color(.5f,.5f,.5f) : Color.white;
                        MenuSprite("Title", new Rect(144, i * 16, 48, 16), r); GUI.color = Color.white;
                        if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { MenuSelection = i; ActivateMenuSelection(); }
                    }
                    if (GUI.Button(new Rect(132, 167, 56, 16), "Settings", button)) { MenuSelection = 2; ActivateMenuSelection(); }
                    DrawTitleRecord();
                    if (GUI.Button(new Rect(74, 94, 172, 18), MenuExtended ? "< EXTENDED: sprint >" : "< ORIGINAL >", button)) SelectMenuMode(!MenuExtended);
                    MenuSprite("Pixel", new Rect(0, 0, 160, 16), new Rect(80, 198, 160, 16));
                    GUI.Label(new Rect(12, 183, 296, 15), MenuStatus, small);
                    GUI.Label(new Rect(12, 214, 296, 12), "F6/F7 music    F8/F10 sound    ( - / + )", small);
                    GUI.Label(new Rect(12, 225, 296, 12), "Jump / Enter: confirm    Esc: quit", small);
                }
                else
                {
                    string title = Flow == GameFlow.Confirm ? "Confirm" : Flow == GameFlow.Dead ? "You died" : "Paused";
                    GUI.Label(new Rect(40, 30, 240, 28), title, new GUIStyle(small) { fontSize = 18 });
                    if (Flow == GameFlow.Confirm)
                    {
                        string message = pendingMenuAction == MenuAction.Quit ? "Quit the game?" : pendingMenuAction == MenuAction.Title ? "Return to title?" : pendingMenuAction == MenuAction.Continue ? "Load the last save?" : "Start a new game?";
                        GUI.Label(new Rect(25, 66, 270, 35), message + "\nUnsaved progress will be lost. Saved files stay intact.", small);
                        for (int i = 0; i < 2; i++) if (GUI.Button(new Rect(72, 114 + i * 27, 176, 23), (MenuSelection == i ? "> " : "") + (i == 0 ? "Yes" : "Cancel"), button)) ConfirmMenuAction(i == 0);
                    }
                    else
                    {
                        string[] labels = { Flow == GameFlow.Dead ? "Continue from save" : "Resume", "New game", "Return to title", "Quit", "Settings" };
                        for (int i = 0; i < (Flow == GameFlow.Paused ? 5 : 4); i++) if (GUI.Button(new Rect(72, 60 + i * 24, 176, 23), (MenuSelection == i ? "> " : "") + labels[i], button)) { MenuSelection = i; ActivateMenuSelection(); }
                        GUI.Label(new Rect(20, 181, 280, 33), MenuStatus, small);
                    }
                    GUI.Label(new Rect(20, 220, 280, 15), "Arrows: select   Jump / Enter: confirm   Esc: back", small);
                }
            }
            finally { GUI.matrix = matrix; GUI.color = color; }
        }
    }
}
