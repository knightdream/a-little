using System;
using UnityEngine;
namespace NewGame.CaveStory
{
    [Serializable] public sealed class StageEntry
    {
        public int id,boss;
        public string map,tileset,background,backgroundType,npc1,npc2,title;
    }
    public static class StageCatalog
    {
        [Serializable] private sealed class Table { public StageEntry[] stages; }
        private static StageEntry[] entries;
        public static StageEntry[] Entries => entries ?? (entries=JsonUtility.FromJson<Table>(Resources.Load<TextAsset>("CaveStory/StageCatalog").text).stages);
        public static StageEntry Find(string name)
        {
            foreach(var entry in Entries)if(entry.map==name)return entry;
            throw new ArgumentException("Unknown original stage: "+name);
        }
    }
}
