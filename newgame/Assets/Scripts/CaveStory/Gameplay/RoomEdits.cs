using System;
using System.Text;
using UnityEngine;

namespace NewGame.CaveStory
{
    // A room package is self-contained. Never apply index-based overrides to a different PXE.
    [Serializable]
    public sealed class RoomEdits
    {
        [Serializable]
        public sealed class Edit
        {
            public int index, hp, damage, id;
            public string body, config;
        }
        public string map, pxe;
        public int version;
        public Edit[] edits;
        public static RoomEdits Load(string name, byte[] bytes)
        {
            var asset = Resources.Load<TextAsset>("CaveStory/Maps/" + name + "_edits");
            if (!asset) return null;
            var room = JsonUtility.FromJson<RoomEdits>(asset.text);
            if (room.map == name && room.pxe == Convert.ToBase64String(bytes)) return room;
            Debug.LogWarning("跳过与实体文件不匹配的地图扩展 " + name);
            return null;
        }
        public string Extend(string source)
        {
            var text = new StringBuilder(source);
            foreach (var edit in edits)
                if (edit.id > 0) text.Append("\n#").Append(edit.id.ToString("D4")).Append('\n').Append(edit.body).Append('\n');
            return text.ToString();
        }
    }
}
