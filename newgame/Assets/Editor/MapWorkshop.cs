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
