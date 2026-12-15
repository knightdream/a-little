using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
namespace NewGame.CaveStory
{
    public sealed class StageDoor
    {
        public int X,Y,Event,Stage,DestinationEvent,TargetX,TargetY;
    }
    public static class StageDoors
    {
        static int Word(byte[] b,int i)=>b[i]|b[i+1]<<8;
        public static List<StageDoor> Read(byte[] pxe,byte[] encoded)
        {
            if(pxe.Length<8||pxe[0]!='P'||pxe[1]!='X'||pxe[2]!='E')throw new ArgumentException("Invalid PXE");
            int count=BitConverter.ToInt32(pxe,4);if(count<0||pxe.Length!=8L+count*12)throw new ArgumentException("PXE size");
            var script=(byte[])encoded.Clone();int mid=script.Length/2,key=script[mid]==0?7:script[mid];
            for(int i=0;i<script.Length;i++)if(i!=mid)script[i]=unchecked((byte)(script[i]-key));
            return ReadText(pxe,Encoding.ASCII.GetString(script));
        }
        public static List<StageDoor> ReadText(byte[] pxe,string text)
        {
            int count=BitConverter.ToInt32(pxe,4);
            if(count<0||pxe.Length!=8L+count*12)throw new ArgumentException("PXE size");
            var result=new List<StageDoor>();
            for(int i=0;i<count;i++)
            {
                int o=8+i*12;if(Word(pxe,o+8)!=18||(Word(pxe,o+10)&8192)==0)continue;
                int ev=Word(pxe,o+6);var block=Regex.Match(text,@"#"+ev.ToString("D4")+@"\s*([^#]*)");
                var tra=Regex.Match(block.Groups[1].Value,@"<TRA(\d{4}):(\d{4}):(\d{4}):(\d{4})");
                if(!tra.Success)continue;
                result.Add(new StageDoor{X=Word(pxe,o),Y=Word(pxe,o+2),Event=ev,Stage=int.Parse(tra.Groups[1].Value),DestinationEvent=int.Parse(tra.Groups[2].Value),TargetX=int.Parse(tra.Groups[3].Value),TargetY=int.Parse(tra.Groups[4].Value)});
            }
            return result;
        }
    }
}
