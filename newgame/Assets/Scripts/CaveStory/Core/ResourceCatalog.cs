using System;
using UnityEngine;
namespace NewGame.CaveStory
{
    public static class ResourceCatalog
    {
        public static Texture2D Texture(string name,int width,int height)
        {
            var texture=Resources.Load<Texture2D>("CaveStory/"+name);
            if(texture==null)throw new InvalidOperationException("Missing texture: CaveStory/"+name);
            if(texture.width!=width||texture.height!=height)
                throw new InvalidOperationException($"Texture {name}: expected {width}x{height}, got {texture.width}x{texture.height}");
            return texture;
        }
    }
}
