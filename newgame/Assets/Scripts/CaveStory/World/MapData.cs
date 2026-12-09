using System;
namespace NewGame.CaveStory
{
    public sealed class MapData
    {
        public readonly int Width, Height;
        private readonly byte[] tiles, attributes;
        public MapData(byte[] pxm,byte[] pxa)
        {
            if(pxm==null||pxm.Length<8||pxm[0]!='P'||pxm[1]!='X'||pxm[2]!='M'||pxm[3]!=0x10)
                throw new ArgumentException("Invalid PXM header/version");
            Width=pxm[4]|pxm[5]<<8;Height=pxm[6]|pxm[7]<<8;
            if(Width==0||Height==0||pxm.Length!=8+(long)Width*Height)throw new ArgumentException("Invalid PXM dimensions/payload");
            if(pxa==null||pxa.Length!=256)throw new ArgumentException("PXA requires 256 attributes");
            tiles=new byte[Width*Height];Array.Copy(pxm,8,tiles,0,tiles.Length);attributes=(byte[])pxa.Clone();
        }
        public byte Tile(int x,int y){if(x<0||y<0||x>=Width||y>=Height)throw new ArgumentOutOfRangeException();return tiles[y*Width+x];}
        public void SetTile(int x,int y,byte tile){Tile(x,y);tiles[y*Width+x]=tile;}
        public byte Attribute(int x,int y)=>attributes[Tile(x,y)];
        // Matches Map.cpp PutStage_Back/PutStage_Front. Other attributes are not ordinary tiles.
        public static int Layer(byte attribute)=>attribute<0x20?0:attribute>=0x40&&attribute<0x80?2:-1;
    }
}
