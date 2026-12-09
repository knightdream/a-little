using System.Collections.Generic;
using UnityEngine;

namespace NewGame
{
    public static class CaveArt
    {
        private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        // Source rectangles use Cave Story's top-left origin. One tile is 16 pixels.
        public static Sprite Get(string sheet, int x, int y, int w, int h)
        {
            string key = $"{sheet}:{x}:{y}:{w}:{h}";
            if (sprites.TryGetValue(key, out var sprite) && sprite != null) return sprite;
            var texture = Resources.Load<Texture2D>("CaveStory/" + sheet);
            if (texture == null) throw new System.Exception("Missing Cave Story texture: " + sheet);
            texture.filterMode = FilterMode.Point;
            sprite = Sprite.Create(texture, new Rect(x, texture.height-y-h, w, h), new Vector2(.5f,.5f), 16);
            sprites[key] = sprite;
            return sprite;
        }
        public static SpriteRenderer Attach(GameObject owner, Sprite sprite, Vector2 worldSize, int order=1)
        {
            owner.GetComponent<SpriteRenderer>().enabled = false;
            var child = new GameObject("Artwork");
            child.transform.SetParent(owner.transform, false);
            var scale = owner.transform.lossyScale;
            child.transform.localScale = new Vector3(worldSize.x / sprite.bounds.size.x / scale.x,
                worldSize.y / sprite.bounds.size.y / scale.y, 1);
            var renderer = child.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;
            return renderer;
        }
    }
    public sealed class CavePlayerVisual : MonoBehaviour
    {
        private SpriteRenderer art, weapon;
        private Rigidbody2D body;
        private bool right=true;
        private void Awake()
        {
            body=GetComponent<Rigidbody2D>();
            art=CaveArt.Attach(gameObject,CaveArt.Get("Player",0,16,16,16),new Vector2(1.2f,1.2f),3);
            var gun=new GameObject("Weapon");gun.transform.SetParent(art.transform,false);
            weapon=gun.AddComponent<SpriteRenderer>();weapon.sprite=CaveArt.Get("Arms",24,0,24,16);weapon.sortingOrder=4;
        }
        private void LateUpdate()
        {
            float vx=body.linearVelocity.x,vy=body.linearVelocity.y;
            if(Mathf.Abs(vx)>.1f)right=vx>0;
            int frame=Mathf.Abs(vx)>.1f?new[]{0,1,0,2}[(int)(Time.time*10)%4]:0;
            if(vy>.2f)frame=1;else if(vy<-.2f)frame=2;
            art.sprite=CaveArt.Get("Player",frame*16,right?16:0,16,16);
            weapon.flipX=right;
            weapon.transform.localPosition=new Vector3(right?.23f:-.23f,-.14f,0);
            weapon.transform.localScale=Vector3.one*(Input.GetKey(KeyCode.J)?1.05f:1f);
        }
    }
}
