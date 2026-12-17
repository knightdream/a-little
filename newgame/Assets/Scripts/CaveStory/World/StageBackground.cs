using System.Collections.Generic;
using UnityEngine;
namespace NewGame.CaveStory
{
    // Back.cpp background modes. Water height is supplied by NPC 191 through OpeningGame.
    public sealed class StageBackground:MonoBehaviour
    {
        private StageEntry stage;
        private Texture2D texture;
        private Camera view;
        private readonly List<SpriteRenderer> pool=new List<SpriteRenderer>();
        private int used;
        public int WaterY=3840;
        public int SceneTick {get;private set;}
        public void Advance()=>SceneTick++;
        public void SetStage(StageEntry value)
        {
            SceneTick=0;stage=value;view=GetComponent<Camera>();WaterY=3840;
            Camera.onPreCull-=Draw;Camera.onPreCull+=Draw;
            texture=Resources.Load<Texture2D>("CaveStory/Backgrounds/"+stage.background);
            foreach(var item in pool)item.enabled=false;
        }
        private void Put(float x,float y,int sx,int sy,int w,int h,float left,float top,int order=-600)
        {
            if(used==pool.Count)
            {
                var go=new GameObject("Background tile");go.transform.SetParent(transform);
                var sr=go.AddComponent<SpriteRenderer>();sr.sortingOrder=-600;pool.Add(sr);
            }
            var item=pool[used++];item.enabled=true;item.sortingOrder=order;
            item.sprite=NewGame.CaveArt.Get("Backgrounds/"+stage.background,sx,sy,w,h);
            item.transform.position=new Vector3(left+(x+w*.5f)/16,top-(y+h*.5f)/16,0);
        }
        private void OnDestroy(){Camera.onPreCull-=Draw;}
        private void Draw(Camera camera)
        {
            if(camera!=view||stage==null||texture==null)return;
            used=0;
            float left=view.transform.position.x-view.orthographicSize*view.aspect;
            float top=view.transform.position.y+view.orthographicSize;
            int width=Mathf.CeilToInt(view.orthographicSize*2*view.aspect*16),height=Mathf.CeilToInt(view.orthographicSize*2*16);
            float cameraX=left*16,cameraY=-top*16;
            int tick=SceneTick;
            string mode=stage.backgroundType;
            if(mode=="CLOUDS"||mode=="CLOUDS_WINDY")
            {
                int[] bands={0,88,123,146,176,240};
                for(int b=0;b<5;b++)
                {
                    int offset=b==0?0:b==1?tick/2:b==2?tick:b==3?tick*2:tick*4;
                    for(int x=-(offset%320);x<width;x+=320)
                        Put(x,bands[b],0,bands[b],320,bands[b+1]-bands[b],left,top);
                }
            }
            else if(mode=="WATER")
            {
                int firstX=(int)(cameraX/32)*32;
                for(int row=0;row<32;row++)
                {
                    float y=WaterY+row*32-cameraY;if(y < -32||y>height)continue;
                    for(int x=firstX;x<cameraX+width+32;x+=32)
                    {
                        Put(x-cameraX,y,0,16,32,32,left,top,100);
                        if(row==0)Put(x-cameraX,y,0,0,32,16,left,top,101);
                    }
                }
            }
            else if(mode!="BLACK")
            {
                float ox=mode=="MOVE_DISTANT"?Mathf.Floor(cameraX/2):mode=="MOVE_NEAR"?cameraX:mode=="AUTOSCROLL"?tick*6:0;
                float oy=mode=="MOVE_DISTANT"?Mathf.Floor(cameraY/2):mode=="MOVE_NEAR"?cameraY:0;
                int startX=-((Mathf.FloorToInt(ox)%texture.width+texture.width)%texture.width);
                int startY=-((Mathf.FloorToInt(oy)%texture.height+texture.height)%texture.height);
                for(int y=startY;y<height;y+=texture.height)for(int x=startX;x<width;x+=texture.width)
                    Put(x,y,0,0,texture.width,texture.height,left,top);
            }
            for(int i=used;i<pool.Count;i++)pool[i].enabled=false;
        }
    }
}
