using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        public int WeaponLevel=1,WeaponExperience;
        private uint dropRandom=31;
        private int pendingExperience;

        // CSE2 flushes pickups at the next ActMyChar, after shock has expired.
        private void StepPlayerTimers()
        {
            Hud.TickExperience();
            if(invincible>0)invincible--;
            else if(pendingExperience!=0)
            {
                Effects.AddValue(Player,pendingExperience);
                pendingExperience=0;
            }
        }
        public void GainExperience(int amount)
        {
            if(!HasSelectedWeapon||amount<=0)return;
            if(amount>0&&WeaponLevel==3&&WeaponExperience+amount>=ExperienceThreshold(3)&&(Equipment&128)!=0)StarCount=Mathf.Min(3,StarCount+1);
            Hud.Experience(SelectedWeapon);
            if(SelectedWeapon!=13)pendingExperience+=amount;
            int before=WeaponLevel;
            WeaponExperience+=amount;
            if(WeaponLevel<3&&WeaponExperience>=ExperienceThreshold(WeaponLevel)){WeaponExperience=0;WeaponLevel++;}
            if(WeaponLevel>before&&SelectedWeapon!=13){Sound.Sound(27);Effects.Emit(10,Player.X,Player.Y);}
            if(WeaponLevel==3)WeaponExperience=Mathf.Min(ExperienceThreshold(3),WeaponExperience);
        }
        private void LoseExperience(int amount)
        {
            if((Equipment&128)!=0&&StarCount>0)StarCount--;
            WeaponExperience-=((Equipment&4)!=0?amount:amount*2);
            while(WeaponExperience<0&&WeaponLevel>1){WeaponLevel--;WeaponExperience+=ExperienceThreshold(WeaponLevel);if(Health>amount&&SelectedWeapon!=13)Effects.Emit(10,Player.X,Player.Y,2);}
            WeaponExperience=Mathf.Max(0,WeaponExperience);
        }
        public void DropReward(StageActor enemy)
        {
            if(enemy.exp<=0)return;
            dropRandom=dropRandom*1664525+1013904223;
            if(dropRandom%5==0){var heart=SpawnActor(87,enemy.x,enemy.y,0,0,0);if(heart!=null)heart.exp=enemy.exp>6?6:2;return;}
            if(dropRandom%5==1&&(HasWeapon(5)||HasWeapon(10))){
                var ammo=SpawnActor(86,enemy.x,enemy.y,0,0,0);
                if(ammo!=null){ammo.exp=enemy.exp>6?3:1;ammo.Event=HasWeapon(10)?1:0;return;}
            }
            int amount=enemy.exp;
            while(amount>0){int value=amount>=20?20:amount>=5?5:1;amount-=value;var orb=SpawnActor(1,enemy.x,enemy.y,0,0,0);if(orb!=null)orb.exp=value;}
        }
    }
}
