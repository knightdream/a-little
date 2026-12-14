using UnityEngine;

namespace NewGame.CaveStory
{
    public enum TitleCharacter { Quote, Curly, Toroko, King, Sue }

    // ModeTitle compares the full 50 Hz record before truncating the displayed tenths.
    public readonly struct TitleRecord
    {
        public const int MaxTicks=100*60*50;
        const int Minute=60*50;
        public readonly int Ticks;
        public readonly TitleCharacter Character;
        public int Minutes=>Ticks/Minute;
        public int Seconds=>Ticks/50%60;
        public int Tenths=>Ticks/5%10;
        public string Sheet=>Character==TitleCharacter.Quote?"Player":"Npcs/Regu";

        public TitleRecord(int ticks)
        {
            Ticks=ticks>0&&ticks<=MaxTicks?ticks:0;
            Character=Ticks==0||Ticks>=6*Minute?TitleCharacter.Quote:
                Ticks<3*Minute?TitleCharacter.Sue:
                Ticks<4*Minute?TitleCharacter.King:
                Ticks<5*Minute?TitleCharacter.Toroko:TitleCharacter.Curly;
        }

        public int Music
        {
            get
            {
                switch(Character)
                {
                    case TitleCharacter.Curly:return 36;
                    case TitleCharacter.Toroko:return 40;
                    case TitleCharacter.King:return 41;
                    case TitleCharacter.Sue:return 2;
                    default:return 24;
                }
            }
        }

        public Rect Cursor(int tick)
        {
            int phase=tick%40/10;
            int step=phase==1?1:phase==3?2:0;
            switch(Character)
            {
                case TitleCharacter.Curly:return new Rect(step*16,112,16,16);
                case TitleCharacter.Toroko:return new Rect(64+step*16,80,16,16);
                case TitleCharacter.King:return new Rect(step==0?224:272+step*16,48,16,16);
                case TitleCharacter.Sue:return new Rect(step==0?0:16+step*16,16,16,16);
                default:return new Rect(step*16,16,16,16);
            }
        }
    }

    public sealed partial class OpeningGame
    {
        const string RecordKey="CaveStoryBestTrialTicks";
        readonly LogicClock titleClock=new LogicClock();
        int titleTick;

        public void RecordTime()
        {
            if((Equipment&256)==0||TrialTicks<=0||TrialTicks>TitleRecord.MaxTicks)return;
            if(BestTrialTicks>0&&TrialTicks>=BestTrialTicks)return;
            BestTrialTicks=TrialTicks;
            if(Application.isBatchMode)return;
            PlayerPrefs.SetInt(RecordKey,BestTrialTicks);
            PlayerPrefs.Save();
        }

        void DrawTitleRecord()
        {
            var record=new TitleRecord(BestTrialTicks);
            MenuSprite(record.Sheet,record.Cursor(titleTick),new Rect(116,127+MenuSelection*20,16,16));
            if(record.Ticks>0)DrawClock(record.Ticks,false);
        }
    }
}
