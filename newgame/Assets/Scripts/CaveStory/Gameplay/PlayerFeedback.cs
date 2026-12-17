using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        private SpriteRenderer waterOverlay;
        private int bubbleTick;
        private bool drowned;

        private void DrawWaterEffects(bool right)
        {
            bool bubble = hero.enabled && (MovementMode==1 || ((Equipment&16)!=0 && (Player.Flags&256)!=0));
            if (!bubble && !drowned)
            {
                if (waterOverlay) waterOverlay.enabled=false;
                return;
            }
            if (!waterOverlay)
            {
                waterOverlay=new GameObject("Water overlay").AddComponent<SpriteRenderer>();
                waterOverlay.transform.SetParent(hero.transform,false);
                waterOverlay.sortingOrder=5;
            }
            waterOverlay.enabled=true;
            waterOverlay.sprite=drowned ? CaveArt.Get("Caret",right?32:16,80,16,16)
                : CaveArt.Get("Caret",56+24*((bubbleTick/2)%2),96,24,24);
        }

        private void ImpactFeedback(int velocity,int contacts)
        {
            bool ceiling=(contacts&2)!=0 && velocity< -512;
            bool floor=(contacts&8)!=0;
            if(ceiling)
            {
                Sound.Sound(3);
                Effects.Emit(13,Player.X,Player.Y-4096);
                Effects.Emit(13,Player.X,Player.Y-4096);
            }
            if(floor && velocity>1024)Sound.Sound(23);
            if(MovementMode==1 && (ceiling || (floor && velocity>512)))
                Effects.Emit(13,Player.X,Player.Y+(ceiling?-4096:4096),5);
        }

        private void BoostFeedback(int x,int y,int vy,int flags,bool pressed)
        {
            if(Player.BoostDirection<0)return;
            if((Equipment&32)!=0)
            {
                if(!pressed && Player.BoostFuel%3!=1)return;
                switch(Player.BoostDirection)
                {
                    case 1: Effects.Emit(7,x,y+3072,3);break;
                    case 3: Effects.Emit(7,x,y-3072,1);break;
                    default:
                        bool left=Player.Direction==0;
                        Effects.Emit(7,x+(left?1024:-1024),y+1024,left?2:0);
                        break;
                }
            }
            else
            {
                if((Equipment&1)==0||vy<=-1024||(flags&0x2000)!=0||Player.BoostFuel%3!=0)return;
                Effects.Emit(7,x,y+2048,3);
            }
            Sound.Sound(113);
        }

        private void BeginDeath(bool underwater)
        {
            Health=0;
            drowned=underwater;
            ResetPlayerInterfaces();
            dialogue=null;
            pendingEvent=-1;
            ClearMenuInput();
            if(!underwater)
            {
                Sound.Sound(17);
                Burst(Player.X,Player.Y,10*512,64);
            }
            StartEvent(underwater?41:40);
            DrawPlayer();
        }

        internal void RetryStory(bool load)
        {
            if(!load){BeginStory(ExtendedMovement);return;}
            MenuExtended=ExtendedMovement;
            RefreshMenuSave();
            if(MenuSaveAvailable && LoadSavedGame())return;
            // Missing or unreadable saves must never trap the player behind a fade.
            Effects.Reset();
            ShowDeathMenu();
        }
    }
}
