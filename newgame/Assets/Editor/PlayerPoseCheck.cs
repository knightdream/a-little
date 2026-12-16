using System;
using System.Reflection;
using UnityEngine;
using NewGame.CaveStory;

// Run in a disposable Play Mode session after starting a new game.
public static class PlayerPoseCheck
{
    public static void Verify(OpeningGame game)
    {
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var type = typeof(OpeningGame);
        var step = type.GetMethod("StepPose", flags);
        var draw = type.GetMethod("DrawPlayer", flags);
        var hero = (SpriteRenderer)type.GetField("hero", flags).GetValue(game);
        var weapon = (SpriteRenderer)type.GetField("weapon", flags).GetValue(game);
        void Set(string field, object value) => type.GetField(field, flags).SetValue(game, value);
        void Check(bool ok, string message)
        {
            if (!ok) throw new Exception("Player pose: " + message);
        }
        var columns = new[]{0,1,0,2,0,3,4,3,5,3,6,7};
        game.GiveWeapon(2,0);
        foreach (int side in new[]{0,2})
        foreach (int mask in new[]{0,64})
        {
            game.Player.Direction = side;
            game.Equipment = mask;
            int row = side * 8;
            void Expect(int frame, int aim = 0)
            {
                draw.Invoke(game,null);
                Check(game.PlayerAnimation == frame, $"expected {frame}, got {game.PlayerAnimation}");
                Check(hero.sprite == NewGame.CaveArt.Get("Player",columns[frame]*16,row+mask/2,16,16), "body "+frame);
                int bob = frame==1 || frame==3 || frame==6 || frame==8 ? 1 : 0;
                Check(weapon.enabled && weapon.sprite == NewGame.CaveArt.Get("Arms",48,row+aim+bob,24,16-bob),"weapon "+frame);
                Check(weapon.transform.localPosition == new Vector3(side==0?-.25f:.25f,
                    (aim==32?.25f:aim==64?-.25f:0)+bob/32f,0),"offset "+frame);
            }
            void Tick(bool moving=false, bool cancel=false) => step.Invoke(game,new object[]{moving,cancel});
            game.Player.Flags = 8;
            foreach (bool up in new[]{false,true})
            {
                Set("up",up);
                int first = up?6:1, aim = up?32:0;
                Tick(); Expect(first-1,aim);
                for (int i=1;i<=20;i++) { Tick(true,true); Expect(first+i/5%4,aim); }
                Tick(); Expect(first-1,aim);
            }
            game.Player.Flags=0;
            Tick(); Expect(6,32);
            Set("up",false); Set("aimDown",true); Tick(); Expect(10,64);
            Set("aimDown",false);
            game.Player.VY=-1; Tick(); Expect(3);
            game.Player.VY=0; Tick(); Expect(3);
            game.Player.VY=1; Tick(); Expect(1);
            game.Player.Flags=8;
            game.FaceEvent(3); Tick(); Expect(11);
            game.FaceEvent(side); Expect(0);
            game.FaceEvent(3); Tick(false,true); Expect(0);
            Set("invincible",2); Expect(0); Check(!hero.enabled,"blink"); Set("invincible",0);
        }
        game.Enter("Start",10,8);
        game.Player.Flags=8;
        game.Interact();
        Check(game.PlayerAnimation==11,"ground interaction");
        game.Enter("Start",10,8);
        Check(game.PlayerAnimation==0,"map reset");
        Debug.Log("PLAYER POSE PASS");
    }
}
