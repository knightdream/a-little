using System;
using System.IO;
using UnityEngine;
namespace NewGame.CaveStory
{
    [Serializable] public sealed class OpeningSnapshot
    {
        public int version=3,x,y,direction,health,maxHealth;
        public string stage;
        public bool hasMusic;public int music;
        public bool polarStar,extendedMovement;
        public int[] flags,items,seenScenes,mappedStages;
        public WeaponState[] weapons;public int selectedWeapon=2;
        public int trialTicks, spentStamina, movementMode, selectedItem, stars;
        public int equipment,weaponLevel=1,weaponExperience;
        public TeleportPermission[] teleports;
    }
    public static class OpeningSave
    {
        public static string PathName=>Path.Combine(Application.persistentDataPath,"cse2-opening-v1.json");
        public static void Validate(OpeningSnapshot data)
        {
            if(data==null||(data.version<1||data.version>3)||string.IsNullOrEmpty(data.stage)||data.maxHealth<1||data.maxHealth>999||data.health<1||data.health>data.maxHealth||(data.direction!=0&&data.direction!=2))throw new InvalidDataException("Unsupported or invalid opening save");
            if(data.mappedStages!=null && Array.Exists(data.mappedStages,id=>id<0||id>=128))
                throw new InvalidDataException("Invalid map permission");
            if(data.hasMusic&&(data.music<0||data.music>=42))throw new InvalidDataException("Invalid saved music");
            if(data.weaponLevel<0||data.weaponLevel>3||data.weaponExperience<0||data.weaponExperience>200)throw new InvalidDataException("Invalid weapon progress");
            if(data.weapons!=null){var ids=new System.Collections.Generic.HashSet<int>();foreach(var savedWeapon in data.weapons)if(savedWeapon==null||!ids.Add(savedWeapon.id)||(savedWeapon.id!=7&&savedWeapon.id!=13&&savedWeapon.id!=12&&savedWeapon.id!=1&&savedWeapon.id!=10&&savedWeapon.id!=2&&savedWeapon.id!=3&&savedWeapon.id!=4&&savedWeapon.id!=5&&savedWeapon.id!=9)||savedWeapon.level<1||savedWeapon.level>3||savedWeapon.experience<0||savedWeapon.experience>200||savedWeapon.ammo<0||savedWeapon.ammo>savedWeapon.capacity||savedWeapon.capacity<0||savedWeapon.capacity>999)throw new InvalidDataException("Invalid saved weapon");}
            if(data.teleports!=null)
            {
                var slots=new System.Collections.Generic.HashSet<int>();
                foreach(var permission in data.teleports)
                {
                    if(permission==null||permission.slot<1||permission.slot>7||permission.ev<0||permission.ev>9999||!slots.Add(permission.slot))
                        throw new InvalidDataException("Invalid saved teleport permission");
                }
            }
            if(data.spentStamina<0||data.spentStamina>OpeningGame.MaxStamina)
                throw new InvalidDataException("Invalid saved stamina");
            if(data.stars<0||data.stars>3||data.trialTicks<0||data.equipment<0||data.equipment>511)throw new InvalidDataException("Invalid timer or equipment");
            if(data.items!=null&&(Array.Exists(data.items,id=>id<1||id>39)||new System.Collections.Generic.HashSet<int>(data.items).Count!=data.items.Length))throw new InvalidDataException("Invalid inventory");
            if(data.version>=3&&(data.movementMode<0||data.movementMode>1||data.selectedItem<0||data.selectedItem>39))throw new InvalidDataException("Invalid saved selection or movement mode");
            if(data.weapons!=null&&data.weapons.Length>0&&!Array.Exists(data.weapons,w=>w.id==data.selectedWeapon)&&!(data.selectedWeapon==2&&data.polarStar))throw new InvalidDataException("Selected weapon not owned");
            StageEntry stage;
            try{stage=StageCatalog.Find(data.stage);}catch(ArgumentException){throw new InvalidDataException("Unknown saved stage");}
            var map=new MapData(Resources.Load<TextAsset>("CaveStory/Maps/"+stage.map).bytes,Resources.Load<TextAsset>("CaveStory/Tilesets/"+stage.tileset).bytes);
            int w=map.Width,h=map.Height;
            if(data.flags!=null&&Array.Exists(data.flags,f=>f<0||f>7999))throw new InvalidDataException("Invalid NPC flags");
            if(data.x<0||data.y<0||data.x>=w*8192||data.y>=h*8192)throw new InvalidDataException("Save position outside map");
        }
        public static void Write(string path,OpeningSnapshot data)
        {
            Validate(data);Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp=path+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(data,true));
            if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
        }
        public static OpeningSnapshot Read(string path){var data=JsonUtility.FromJson<OpeningSnapshot>(File.ReadAllText(path));Validate(data);return data;}
    }
}
