using System;
using UnityEngine;

namespace NewGame.CaveStory
{
    public enum Command { Left, Right, Up, Down, Jump, Fire, Previous, Next, Inventory, Map, Sprint, Pause }

    public sealed class GameControls
    {
        static readonly KeyCode[] defaults = { KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, KeyCode.Z,
            KeyCode.X, KeyCode.Q, KeyCode.E, KeyCode.I, KeyCode.M, KeyCode.LeftShift, KeyCode.LeftControl };
        static readonly KeyCode[] fallback = { KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow,
            KeyCode.DownArrow, KeyCode.Space, 0, 0, 0, 0, 0, KeyCode.RightShift, KeyCode.Escape };
        static readonly int[] pad = { 12, 13, 14, 15, 0, 1, 4, 5, 3, 2, 8, 7 };
        readonly KeyCode[] keyboard = new KeyCode[defaults.Length];
        readonly int[] buttons = new int[pad.Length];
        int state, pressed, blocked;
        public int Count => defaults.Length;
        public KeyCode Key(int i) => keyboard[i];
        public int Button(int i) => buttons[i];
        public GameControls() { Reset(false); Reset(true); }
        public void Reset(bool controller)
        {
            if (controller) pad.CopyTo(buttons, 0);
            else defaults.CopyTo(keyboard, 0);
        }
        public static bool Allowed(KeyCode k) =>
            (k >= KeyCode.A && k <= KeyCode.Z && k != KeyCode.R && k != KeyCode.B &&
             k != KeyCode.P && k != KeyCode.Y && k != KeyCode.N) ||
            (k >= KeyCode.Alpha0 && k <= KeyCode.Alpha9) || k == KeyCode.LeftShift ||
            k == KeyCode.LeftControl || k == KeyCode.RightControl || k == KeyCode.LeftAlt;
        // Swap existing assignments so every command stays reachable.
        public bool Bind(int i, KeyCode k)
        {
            if (!Allowed(k)) return false;
            int other = Array.IndexOf(keyboard, k);
            if (other >= 0) keyboard[other] = keyboard[i];
            keyboard[i] = k;
            return true;
        }
        public bool BindButton(int i, int b)
        {
            if (b < 0 || b >= 20) return false;
            int other = Array.IndexOf(buttons, b);
            if (other >= 0) buttons[other] = buttons[i];
            buttons[i] = b;
            return true;
        }
        public void Save(string prefix)
        {
            for (int i = 0; i < Count; i++)
            {
                PlayerPrefs.SetInt(prefix+"key"+i, (int)keyboard[i]);
                PlayerPrefs.SetInt(prefix+"pad"+i, buttons[i]);
            }
        }
        public void Load(string prefix)
        {
            Reset(false); Reset(true);
            for (int i = 0; i < Count; i++)
            {
                KeyCode k = (KeyCode)PlayerPrefs.GetInt(prefix+"key"+i, (int)defaults[i]);
                if (Allowed(k)) Bind(i, k);
                BindButton(i, PlayerPrefs.GetInt(prefix+"pad"+i, pad[i]));
            }
        }
        public bool Held(Command action) => (state & (1 << (int)action)) != 0;
        public bool Pressed(Command action) => (pressed & (1 << (int)action)) != 0;
        public void SuppressHeld(Command action)
        {
            int mask = 1 << (int)action;
            blocked |= state & mask;
            state &= ~mask;
            pressed &= ~mask;
        }
        public void SuppressHeld() { blocked |= state; state = pressed = 0; }
        public void Sample(float x, float y, Func<KeyCode,bool> read, int touchMask=0)
        {
            int next = (x < -.5f ? 1 : x > .5f ? 2 : 0) | (y > .5f ? 4 : y < -.5f ? 8 : 0);
            for (int i = 0; i < Count; i++)
                if (read(keyboard[i]) || (fallback[i] != 0 && read(fallback[i])) ||
                    read(KeyCode.JoystickButton0 + buttons[i])) next |= 1 << i;
            next |= touchMask;
            blocked &= next;
            next &= ~blocked;
            pressed = next & ~state;
            state = next;
        }
    }
}
