using System;
namespace NewGame.CaveStory
{
    public static class Coordinates
    {
        public const int UnitsPerPixel=512, PixelsPerTile=16;
        public static int Pixels(int pixels)=>checked(pixels*UnitsPerPixel);
        public static float World(int units)=>(float)units/(UnitsPerPixel*PixelsPerTile);
    }
    [Flags] public enum Buttons { None=0, Left=1, Right=2, Jump=4 }
    public readonly struct StepInput
    {
        public readonly Buttons Held, Pressed, Released;
        public StepInput(Buttons held,Buttons pressed,Buttons released){Held=held;Pressed=pressed;Released=released;}
    }
    public sealed class InputBuffer
    {
        private Buttons held,pressed,released;
        public void Sample(Buttons next)
        { pressed|=next&~held;released|=held&~next;held=next; }
        public StepInput Consume()
        {var result=new StepInput(held,pressed,released);pressed=released=Buttons.None;return result;}
        public void Clear(){held=pressed=released=Buttons.None;}
    }
    public sealed class LogicClock
    {
        public const double StepSeconds=.02; // CSE2 Draw.cpp: 20 ms.
        public const int MaxCatchUp=8;
        public double PendingSeconds {get;private set;}
        public long Steps {get;private set;}
        public int Advance(double seconds,Action step)
        {
            if(double.IsNaN(seconds)||double.IsInfinity(seconds)||seconds<0)throw new ArgumentOutOfRangeException(nameof(seconds));
            PendingSeconds+=seconds;int count=0;
            while(PendingSeconds+1e-10>=StepSeconds&&count<MaxCatchUp)
            {step();PendingSeconds=Math.Max(0,PendingSeconds-StepSeconds);Steps++;count++;}
            return count;
        }
        public void DiscardPending(){PendingSeconds=0;}
    }
    // Deliberately simple probe. This is not the Cave Story player movement model.
    public sealed class Probe
    {
        public int X,Y,VelocityX,JumpPresses;
        public void Tick(StepInput input)
        {
            VelocityX=((input.Held&Buttons.Right)!=0?512:0)-((input.Held&Buttons.Left)!=0?512:0);
            X=checked(X+VelocityX);
            if((input.Pressed&Buttons.Jump)!=0)JumpPresses++;
        }
        public string Snapshot()=>$"{X},{Y},{VelocityX},{JumpPresses}";
    }
}
