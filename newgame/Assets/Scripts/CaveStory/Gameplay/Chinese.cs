using System;
using System.Collections.Generic;
using UnityEngine;

namespace NewGame.CaveStory
{
    internal static class Chinese
    {
        [Serializable] class Entry { public string key="",value=""; }
        [Serializable] class Catalog
        {
            public Entry[] scripts=null,stages=null;
            public string[] credits=null;
        }
        static readonly Dictionary<string,string> scripts=new(), stages=new();
        static Catalog data;
        static Font font;
        public static Font Font => font ? font : font=Resources.Load<Font>("CaveStory/ChineseFont");

        static void Load()
        {
            if(data!=null)return;
            data=JsonUtility.FromJson<Catalog>(Resources.Load<TextAsset>("CaveStory/Chinese").text);
            foreach(var entry in data.scripts)scripts[entry.key]=entry.value;
            foreach(var entry in data.stages)stages[entry.key]=entry.value;
        }
        public static string Script(string key)
        {
            Load();
            return scripts.TryGetValue(key,out string value)?value:
                StageScript.Decode(Resources.Load<TextAsset>("CaveStory/"+key).bytes);
        }
        public static string Stage(string name)
        {
            Load();
            return stages.TryGetValue(name,out string title)?title:name;
        }
        public static string Credit(string source,int offset)
        {
            Load();
            // Use the source offset because the ending can jump over entire sections.
            int index=0;
            for(int i=0;i<offset;i++)if(source[i]=='[')index++;
            return data.credits[index];
        }
    }
}
