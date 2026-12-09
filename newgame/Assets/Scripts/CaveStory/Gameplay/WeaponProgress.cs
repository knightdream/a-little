using UnityEngine;
namespace NewGame.CaveStory
{
    public sealed partial class OpeningGame
    {
        public int WeaponLevel=1,WeaponExperience;
        private uint dropRandom=31;
        public void GainExperience(int amount)
        {
            if(!HasSelectedWeapon)return;
            WeaponExperience+=amount;
            while(WeaponLevel<3&&WeaponExperience>=ExperienceThreshold(WeaponLevel)){WeaponExperience-=ExperienceThreshold(WeaponLevel);WeaponLevel++;}
            if(WeaponLevel==3)WeaponExperience=Mathf.Min(ExperienceThreshold(3),WeaponExperience);
        }
        private void LoseExperience(int amount)
        {
            WeaponExperience-=((Equipment&4)!=0?amount:amount*2);
            while(WeaponExperience<0&&WeaponLevel>1){WeaponLevel--;WeaponExperience+=ExperienceThreshold(WeaponLevel);}
            WeaponExperience=Mathf.Max(0,WeaponExperience);
        }
        public void DropReward(StageActor enemy)
        {
            if(enemy.exp<=0)return;
            dropRandom=dropRandom*1664525+1013904223;
            if(dropRandom%5==0){var heart=SpawnActor(87,enemy.x,enemy.y,0,0,0);if(heart!=null)heart.exp=enemy.exp>6?6:2;return;}
            // Until another weapon is equipped, the missile-ammo roll falls back to energy, as in LoseNpChar.
            int amount=enemy.exp;
            while(amount>0){int value=amount>=20?20:amount>=5?5:1;amount-=value;var orb=SpawnActor(1,enemy.x,enemy.y,0,0,0);if(orb!=null)orb.exp=value;}
        }
    }
}
