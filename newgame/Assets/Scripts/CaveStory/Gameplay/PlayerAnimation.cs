using UnityEngine;

namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        // MyChar.cpp uses logical frames; the planted poses share texture columns.
        private static readonly int[] PoseColumns = {0,1,0,2,0,3,4,3,5,3,6,7};
        public int PlayerAnimation { get; private set; }
        private int strideTicks;
        private bool walking, facingBack;

        private void ResetPose()
        {
            PlayerAnimation = strideTicks = 0;
            walking = facingBack = up = aimDown = false;solidInteraction=null;
        }

        internal void SetBackPose(bool active)
        {
            facingBack = active;
            if (active)
            {
                up = aimDown = false;
                PlayerAnimation = 11;
            }
            else if (PlayerAnimation == 11) PlayerAnimation = 0;
        }

        // Advance once after ground and moving-platform collisions, never in Draw.
        private void StepPose(bool moving, bool cancelInteraction)
        {
            if (Captured || PlayerHidden) return;
            if ((invincible/2)%2==0) bubbleTick++;
            if (cancelInteraction) facingBack = false;
            if ((Player.Flags & 8) == 0)
            {
                PlayerAnimation = up ? 6 : aimDown ? 10 : Player.VY > 0 ? 1 : 3;
                return;
            }
            aimDown = false;
            if (facingBack) { PlayerAnimation = 11; return; }
            if (!moving)
            {
                if (walking) Sound.Sound(24);
                walking = false;
                PlayerAnimation = up ? 5 : 0;
                return;
            }
            walking = true;
            int first = up ? 6 : 1;
            if (++strideTicks >= 5)
            {
                strideTicks = 0;
                PlayerAnimation++;
                if (PlayerAnimation == first+1 || PlayerAnimation == first+3) Sound.Sound(24);
            }
            if (PlayerAnimation < first || PlayerAnimation > first+3) PlayerAnimation = first;
        }

        private void DrawPlayer()
        {
            bool visible = !IntroActive && !CreditsActive && Health > 0 && !Captured && !PlayerHidden;
            bool right = Player.Direction == 2;
            int row = right ? 16 : 0;
            hero.enabled = visible && (invincible/2)%2 == 0;
            hero.sprite = CaveArt.Get("Player", PoseColumns[PlayerAnimation]*16, row + ((Equipment&64)!=0 ? 32 : 0), 16, 16);
            hero.transform.position = new Vector3(Player.X/512/16f, -Player.Y/512/16f, 0);

            DrawWaterEffects(right);
            // The weapon is drawn before the player's damage blink in PutMyChar.
            weapon.enabled = visible && HasSelectedWeapon;
            if (!weapon.enabled) return;
            int bob = PlayerAnimation == 1 || PlayerAnimation == 3 || PlayerAnimation == 6 || PlayerAnimation == 8 ? 1 : 0;
            int top = SelectedWeapon/13*96 + row + (up ? 32 : aimDown ? 64 : 0);
            weapon.sprite = CaveArt.Get("Arms", SelectedWeapon%13*24, top+bob, 24, 16-bob);
            // Cropping only the top edge raises the centered sprite by half a pixel.
            weapon.transform.localPosition = new Vector3(right ? .25f : -.25f,
                (up ? .25f : aimDown ? -.25f : 0) + bob/32f, 0);
        }
    }
}
