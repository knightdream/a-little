using System;
using System.IO;
using NewGame.CaveStory;
using UnityEditor;
using UnityEngine;

namespace NewGame.Editor
{
    public static class MapWorkshop
    {
        [MenuItem("New Game/地图编辑器/打开编辑器")]
        public static void Open()
        {
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Doc/地图编辑器.html"));
            if (File.Exists(path)) EditorUtility.OpenWithDefaultApp(path);
        }

        [MenuItem("New Game/地图编辑器/应用地形副本")]
        public static void Apply() => Import(false);

        [MenuItem("New Game/地图编辑器/应用实体副本")]
        public static void ApplyEntities() => Import(true);

        public static void ValidateEntities(byte[] bytes, MapData map, int types)
        {
            if (bytes.Length < 8 || bytes[0]!='P' || bytes[1]!='X' || bytes[2]!='E' || bytes[3]!=0 ||
                8L + 12L * BitConverter.ToUInt32(bytes,4) != bytes.Length)
                throw new InvalidDataException("PXE 格式或记录数不正确");
            for (int i=8; i<bytes.Length; i+=12)
                if (BitConverter.ToUInt16(bytes,i)>=map.Width || BitConverter.ToUInt16(bytes,i+2)>=map.Height ||
                    BitConverter.ToUInt16(bytes,i+8)>=types)
                    throw new InvalidDataException($"第 {(i-8)/12+1} 条记录的坐标或类型越界");
        }

        public static byte[] CheckPackage(RoomEdits room)
        {
            if (room == null || room.version != 1 || room.edits == null) throw new InvalidDataException("无效实体包");
            var stage = StageCatalog.Find(room.map);
            var bytes = Convert.FromBase64String(room.pxe);
            ValidateEntities(bytes, ReadMap(stage), Resources.Load<TextAsset>("CaveStory/NpcTable").bytes.Length/24);
            var indices = new System.Collections.Generic.HashSet<int>();
            var events = new System.Collections.Generic.HashSet<int>();
            foreach (var e in room.edits)
            {
                if (e.index < 0 || e.index >= (bytes.Length-8)/12 || !indices.Add(e.index) ||
                    e.hp < -1 || e.hp > 65535 || e.damage < -1 || e.damage > 65535)
                    throw new InvalidDataException("实例编号或属性错误");
                if (e.id == 0) continue;
                if (e.id < 8000 || e.id > 9999 || !events.Add(e.id) ||
                    BitConverter.ToUInt16(bytes,14+12*e.index)!=e.id || string.IsNullOrEmpty(e.body) ||
                    e.body.Contains("#") || !e.body.StartsWith("<PRI"))
                    throw new InvalidDataException("事件编号或内容错误");
                var transfer = System.Text.RegularExpressions.Regex.Match(e.body,@"<TRA(\d{4}):\d{4}:(\d{4}):(\d{4})");
                if(transfer.Success)
                {
                    var target = ReadMap(StageCatalog.Entries[int.Parse(transfer.Groups[1].Value)]);
                    if (int.Parse(transfer.Groups[2].Value)>=target.Width || int.Parse(transfer.Groups[3].Value)>=target.Height)
                        throw new InvalidDataException("传送坐标越界");
                }
            }
            return bytes;
        }
        static MapData ReadMap(StageEntry stage) => new MapData(
            Resources.Load<TextAsset>("CaveStory/Maps/"+stage.map).bytes,
            Resources.Load<TextAsset>("CaveStory/Tilesets/"+stage.tileset).bytes);

        [MenuItem("New Game/地图编辑器/应用实体包")]
        public static void ImportRoom()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("请停止播放后导入"); return; }
            var path = EditorUtility.OpenFilePanel("选择实体包", "", "json");
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                var json = File.ReadAllText(path);
                var room = JsonUtility.FromJson<RoomEdits>(json);
                var bytes = CheckPackage(room);
                var root = "Assets/Resources/CaveStory/Maps/"+room.map;
                var pxe=root+"_pxe.bytes";
                var ext=root+"_edits.json";
                if (!EditorUtility.DisplayDialog("应用实体包", $"{room.map} · {(bytes.Length-8)/12} 条记录，{room.edits.Length} 条扩展。将替换本图的实体与扩展。", "备份并应用","取消")) return;
                string dir=Path.Combine(Application.persistentDataPath,"MapBackups");
                Directory.CreateDirectory(dir);
                string backup=Path.Combine(dir,room.map+"."+Guid.NewGuid().ToString("N")+".json");
                byte[] old=File.ReadAllBytes(pxe);
                string prev=File.Exists(ext)?File.ReadAllText(ext):null;
                var fallback=new RoomEdits{version=1,map=room.map,pxe=Convert.ToBase64String(old),edits=Array.Empty<RoomEdits.Edit>()};
                File.WriteAllText(backup,prev!=null && JsonUtility.FromJson<RoomEdits>(prev).pxe==fallback.pxe?prev:JsonUtility.ToJson(fallback));
                try { File.WriteAllBytes(pxe,bytes); File.WriteAllText(ext,json); }
                catch { File.WriteAllBytes(pxe,old); if(prev==null)File.Delete(ext);else File.WriteAllText(ext,prev);throw; }
                AssetDatabase.Refresh();
                EditorUtility.DisplayDialog("已应用 "+room.map,"可用此菜单恢复备份\n"+backup,"确定");
            }
            catch(Exception ex){EditorUtility.DisplayDialog("导入失败",ex.Message,"关闭");}
        }

        static void Import(bool entities)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("地图编辑器", "请先停止运行游戏。", "确定");
                return;
            }
            string file = EditorUtility.OpenFilePanel("选择编辑器导出的地图", "", "bytes");
            if (string.IsNullOrEmpty(file)) return;
            try
            {
                string name = Path.GetFileNameWithoutExtension(file).Split('.')[0];
                var stage = StageCatalog.Find(name);
                const string root = "Assets/Resources/CaveStory/";
                string target = root + "Maps/" + stage.map + ".bytes";
                byte[] attr = File.ReadAllBytes(root + "Tilesets/" + stage.tileset + ".bytes");
                var original = new MapData(File.ReadAllBytes(target), attr);
                if (entities) target = root + "Maps/" + stage.map + "_pxe.bytes";
                if(entities && File.Exists(root+"Maps/"+stage.map+"_edits.json") &&
                    !EditorUtility.DisplayDialog("已存在实体扩展","单独替换 PXE 会使不匹配的扩展失效。建议改用实体包。","继续","取消"))return;
                byte[] before = File.ReadAllBytes(target), after = File.ReadAllBytes(file);
                if (entities)
                    ValidateEntities(after, original, File.ReadAllBytes(root + "NpcTable.bytes").Length/24);
                else
                {
                    var edited = new MapData(after, attr);
                    if (original.Width != edited.Width || original.Height != edited.Height)
                        throw new InvalidDataException("地图尺寸不一致");
                }
                int changes = Math.Abs(before.Length-after.Length);
                for (int i=0; i<Math.Min(before.Length,after.Length); ++i)
                    if (before[i]!=after[i]) ++changes;
                string title = entities ? "应用实体副本" : "应用地形副本";
                if (changes==0)
                {
                    EditorUtility.DisplayDialog(title, "没有变化。", "确定");
                    return;
                }
                string summary = entities ? $"实体记录 {(before.Length-8)/12} → {(after.Length-8)/12}，差异 {changes} 字节" : $"地形修改 {changes} 格";
                if (!EditorUtility.DisplayDialog(title, $"{name}　{summary}。原文件会备份到本机数据目录。", "备份并应用", "取消")) return;
                string dir = Path.Combine(Application.persistentDataPath, "MapBackups");
                Directory.CreateDirectory(dir);
                string backup = Path.Combine(dir, name + (entities ? ".pxe." : ".") + Guid.NewGuid().ToString("N") + ".bytes");
                File.WriteAllBytes(backup, before);
                Debug.Log("地图备份 " + backup);
                var temp = Path.GetFullPath(target) + ".tmp~";
                try
                {
                    File.WriteAllBytes(temp, after);
                    File.Replace(temp, Path.GetFullPath(target), null);
                }
                finally { if (File.Exists(temp)) File.Delete(temp); }
                AssetDatabase.ImportAsset(target, ImportAssetOptions.ForceUpdate);
                EditorUtility.DisplayDialog("已应用 " + name, "备份可用此菜单重新导入。\n" + backup, "确定");
            }
            catch (Exception e) { EditorUtility.DisplayDialog("地图导入失败", e.Message, "关闭"); }
        }
    }
}
