using System;
using System.IO;
using NewGame.CaveStory;

// Compile alongside CaveMixer.cs with mcs. No device or Unity dependencies.
class AudioProbe
{
    static void Require(bool ok,string msg){if(!ok)throw new Exception(msg);}
    static double Peak(float[] data)
    {
        double peak=0;
        foreach(float x in data)peak=Math.Max(peak,Math.Abs(x));
        return peak;
    }
    static void Main(string[] args)
    {
        var m=new CaveMixer(File.ReadAllBytes(args[0]),22050);
        var b=new float[4410];
        Console.WriteLine("ID\tTickMs\tLoopStart\tEnd\tPeak\tLoops");
        for(int id=0;id<m.SongCount;id++)
        {
            m.Music(id);
            double peak=0;
            for(int i=0;i<=m.End*m.TickMs/100+2;i++){m.Render(b,2);peak=Math.Max(peak,Peak(b));}
            Console.WriteLine($"{id}\t{m.TickMs}\t{m.LoopStart}\t{m.End}\t{peak:F5}\t{m.Loops}");
            Require(id==0?peak==0:peak>0&&m.Loops==1,"loop "+id);
        }
        m.Music(8);m.Render(b,2);int tick=m.Tick;
        m.Music(10);m.Render(b,2);m.Recall();
        Require(m.Current==8&&m.Tick==tick,"recall");
        m.Fade();for(int i=0;i<90;i++)m.Render(b,2);
        Require(Peak(b)==0,"fade");
        m.Noise(1,1000);for(int i=0;i<20;i++)m.Render(b,2);
        Require(m.Playing(40)&&m.Playing(41)&&Peak(b)>0,"stream");
        m.Noise(2);m.Render(b,2);Require(!m.Playing(40)&&m.Playing(58)&&Peak(b)>0,"propeller");
        m.Noise(0);m.Render(b,2);Require(Peak(b)==0,"noise stop");
        foreach(int id in new[]{1,2,5,14,15,16,17,18,20,22,23,32,42,49,72,113})
        {
            m.StopEffects();m.Sound(id);m.Render(b,2);Require(Peak(b)>0,"silent effect "+id);
        }
        m.EffectVolume=0;m.Sound(32);m.Render(b,2);Require(Peak(b)==0,"mute");
        Console.Error.WriteLine("PASS: "+m.SongCount+" music IDs, "+m.EffectCount+" unique PCM slots, 16 effect probes, loop, recall, fade, noise switching and mute.");
    }
}
