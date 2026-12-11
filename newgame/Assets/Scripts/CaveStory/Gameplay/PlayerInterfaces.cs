using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace NewGame.CaveStory
{
    // Display-only metadata. Conditional item actions still execute the original TSC.
    public static class PlayerUiText
    {
        static readonly Dictionary<string,string> cache = new Dictionary<string,string>();
        public static string Text(string resource,int ev)
        {
            string key=resource+":"+ev;if(cache.TryGetValue(key,out string value))return value;
            string source=StageScript.Decode(Resources.Load<TextAsset>("CaveStory/"+resource).bytes);
            var block=Regex.Match(source,@"(?ms)^#"+ev.ToString("D4")+@"\s*(.*?)(?=^#|\z)");
            var message=Regex.Match(block.Groups[1].Value,@"<MSG(?:<TUR)?([^<]*)");
            return cache[key]=message.Groups[1].Value.Trim().Replace("\r","");
        }
        public static string ItemName(int id)=>Text("ArmsItem",5000+id);
        public static string ItemDescription(int id)=>id==2?"Displays this area's terrain and your position.":Text("ArmsItem",6000+id);
        public static string Destination(int slot)=>Text("StageSelect",1000+slot);
    }
    public sealed partial class OpeningGame
    {
        public bool AreaMapOpen {get;private set;}
        public bool ItemInspection {get;private set;}
        public bool InventoryWeapons {get;private set;}
        public int InventorySelection {get;private set;}
        public int SelectedItemId {get;private set;}
        public int TeleportSelection {get;private set;}
        private Texture2D areaMapTexture;
        private bool mapFromScript;
        private int weaponCursor;
        public bool PlayerInterfaceOpen=>InventoryOpen||AreaMapOpen||ItemInspection||TeleportMenu;
        public bool CanOpenAreaMap=>Items.Contains(2)&&(Equipment&2)!=0;
        public Vector2Int AreaMapPlayerCell=>new Vector2Int(Mathf.Clamp((Player.X/512+8)/16,0,Map.Data.Width-1),Mathf.Clamp((Player.Y/512+8)/16,0,Map.Data.Height-1));
        private int[] UiItems()=>Items.OrderBy(id=>id).ToArray();
        private int[] UiWeapons()=>Weapons.Select(w=>w.id).Concat(HasPolarStar?new[]{2}:new int[0]).Distinct().ToArray();
        public int[] AvailableTeleportSlots()=>Teleports.Keys.OrderBy(x=>x).ToArray();
        private void ResetPlayerInterfaces()
        {
            InventoryOpen=AreaMapOpen=ItemInspection=false;mapFromScript=false;
            if(areaMapTexture!=null){Destroy(areaMapTexture);areaMapTexture=null;}
            ClearMenuInput();
        }
        public bool OpenInventory()
        {
            if(Flow!=GameFlow.Playing||Script.Active||DialogueOpen||AreaMapOpen||TeleportMenu)return false;
            InventoryOpen=true;InventoryWeapons=false;
            InventorySelection=Mathf.Max(0,Array.IndexOf(UiItems(),SelectedItemId));
            weaponCursor=Mathf.Max(0,Array.IndexOf(UiWeapons(),SelectedWeapon));ClearMenuInput();return true;
        }
        public void CloseInventory(){InventoryOpen=false;ClearMenuInput();}
        public void SwitchInventorySection()
        {
            if(!InventoryOpen)return;InventoryWeapons=!InventoryWeapons;
            InventorySelection=InventoryWeapons?weaponCursor:Mathf.Max(0,Array.IndexOf(UiItems(),SelectedItemId));ClampInventory();
        }
        private void ClampInventory()
        {
            var ids=InventoryWeapons?UiWeapons():UiItems();InventorySelection=Mathf.Clamp(InventorySelection,0,Mathf.Max(0,ids.Length-1));
            if(InventoryWeapons)weaponCursor=InventorySelection;else SelectedItemId=ids.Length==0?0:ids[InventorySelection];
        }
        public void MoveInventory(int dx,int dy)
        {
            if(!InventoryOpen)return;
            var ids=InventoryWeapons?UiWeapons():UiItems();if(ids.Length==0)return;
            InventorySelection=Mathf.Clamp(InventorySelection+dx+dy*6,0,ids.Length-1);ClampInventory();
        }
        public bool ActivateInventory()
        {
            if(!InventoryOpen)return false;ClampInventory();var ids=InventoryWeapons?UiWeapons():UiItems();if(ids.Length==0)return false;
            if(InventoryWeapons){bool ok=SelectWeapon(ids[InventorySelection]);if(ok)CloseInventory();return ok;}
            return UseItem(ids[InventorySelection]);
        }
        public bool InspectOwnedItem(int id)
        {
            if(!Items.Contains(id)||!OpenInventory())return false;
            InventorySelection=Array.IndexOf(UiItems(),id);ClampInventory();return ActivateInventory();
        }
        private void CompleteItemInspection()
        {
            if(!ItemInspection||Script.Active||DialogueOpen||AreaMapOpen)return;
            ItemInspection=false;OpenInventory();
        }
        public void MoveTeleport(int delta)
        {
            var slots=AvailableTeleportSlots();if(!TeleportMenu||slots.Length==0)return;
            TeleportSelection=(TeleportSelection+delta+slots.Length)%slots.Length;
        }
        public bool ConfirmTeleportSelection()
        {
            var slots=AvailableTeleportSlots();if(!TeleportMenu||slots.Length==0)return false;
            TeleportSelection=Mathf.Clamp(TeleportSelection,0,slots.Length-1);return SelectTeleport(slots[TeleportSelection]);
        }
        public static int MiniMapPalette(byte a)
        {
            if(a==0)return 0;
            switch(a){case 68:case 1:case 64:case 128:case 129:case 130:case 131:case 81:case 82:case 85:case 86:case 2:case 96:case 113:case 114:case 117:case 118:case 160:case 161:case 162:case 163:return 1;}
            switch(a){case 67:case 99:case 80:case 83:case 84:case 87:case 112:case 115:case 116:case 119:return 2;}
            return 3;
        }
        public bool OpenAreaMap(bool fromScript=false)
        {
            if(Flow!=GameFlow.Playing||!CanOpenAreaMap||Map.Data==null){notice="Map System is not available.";return false;}
            if(!fromScript&&(Script.Active||DialogueOpen||InventoryOpen||TeleportMenu))return false;
            if(areaMapTexture!=null)Destroy(areaMapTexture);
            var data=Map.Data;areaMapTexture=new Texture2D(data.Width,data.Height,TextureFormat.RGB24,false){filterMode=FilterMode.Point};
            var palette=new[]{new Color32(0,25,0,255),new Color32(0,78,0,255),new Color32(0,152,0,255),new Color32(0,255,0,255)};
            var pixels=new Color32[data.Width*data.Height];
            for(int y=0;y<data.Height;y++)for(int x=0;x<data.Width;x++)pixels[(data.Height-y-1)*data.Width+x]=palette[MiniMapPalette(data.Attribute(x,y))];
            areaMapTexture.SetPixels32(pixels);areaMapTexture.Apply();AreaMapOpen=true;mapFromScript=fromScript;ClearMenuInput();return true;
        }
        public void CloseAreaMap()
        {
            AreaMapOpen=false;ClearMenuInput();if(mapFromScript){mapFromScript=false;Script.Resume(true);}
        }
        // Runs before gameplay shortcuts, so arrows/X/Z cannot also move, fire or jump.
        private bool HandlePlayerInterfaceInput()
        {
            if(AreaMapOpen)
            {
                if(Input.GetKeyDown(KeyCode.M)||Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.X)||Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))CloseAreaMap();return true;
            }
            if(TeleportMenu)
            {
                if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.W))MoveTeleport(-1);
                if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.S))MoveTeleport(1);
                if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.X))CancelTeleport();
                else if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))ConfirmTeleportSelection();return true;
            }
            if(ItemInspection)
            {
                if(DialogueOpen){if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.X)||Input.GetKeyDown(KeyCode.N))Answer(false);else if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Y))Answer(true);}
                clock.Advance(Time.unscaledDeltaTime,StepScriptFrame);CompleteItemInspection();return true;
            }
            if(InventoryOpen)
            {
                if(Input.GetKeyDown(KeyCode.I)||Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.X)){CloseInventory();return true;}
                if(Input.GetKeyDown(KeyCode.Tab)||Input.GetKeyDown(KeyCode.Q)||Input.GetKeyDown(KeyCode.E))SwitchInventorySection();
                if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))MoveInventory(-1,0);
                if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))MoveInventory(1,0);
                if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))MoveInventory(0,-1);
                if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))MoveInventory(0,1);
                if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))ActivateInventory();return true;
            }
            if(Input.GetKeyDown(KeyCode.I)){OpenInventory();return true;}
            if(Input.GetKeyDown(KeyCode.M)){OpenAreaMap();return true;}
            return false;
        }
        private static void UiHighlight(Rect r)
        {
            var c=GUI.color;GUI.color=new Color(.25f,.65f,.7f,.65f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=c;
        }
        private void DrawPlayerInterfaces(Rect viewport)
        {
            var matrix=GUI.matrix;
            GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(viewport.x,viewport.y,0),Quaternion.identity,new Vector3(viewport.width/320,viewport.height/240,1));
            try
            {
                var label=new GUIStyle(GUI.skin.label){fontSize=9,wordWrap=true};
                var button=new GUIStyle(GUI.skin.button){fontSize=9};
                DrawPanel(new Rect(8,8,304,224));
                if(AreaMapOpen)
                {
                    GUI.Label(new Rect(18,13,284,22),Map.Stage.title+" - Map System",label);
                    float fit=Mathf.Min(280f/Map.Data.Width,166f/Map.Data.Height);float scale=fit>=1?Mathf.Floor(fit):fit;
                    var r=new Rect(160-Map.Data.Width*scale/2,116-Map.Data.Height*scale/2,Map.Data.Width*scale,Map.Data.Height*scale);
                    GUI.DrawTexture(r,areaMapTexture,ScaleMode.StretchToFill);
                    if((int)(Time.unscaledTime*6)%2==0){var cell=AreaMapPlayerCell;GUI.DrawTexture(new Rect(r.x+cell.x*scale,r.y+cell.y*scale,Mathf.Max(1,scale),Mathf.Max(1,scale)),Texture2D.whiteTexture);}
                    if(GUI.Button(new Rect(90,207,140,18),"Close: M / Z / X / Esc",button))CloseAreaMap();return;
                }
                if(TeleportMenu)
                {
                    GUI.Label(new Rect(18,15,284,20),"Teleport - choose destination",label);
                    var slots=AvailableTeleportSlots();TeleportSelection=Mathf.Clamp(TeleportSelection,0,Mathf.Max(0,slots.Length-1));
                    for(int i=0;i<slots.Length;i++)
                    {
                        var r=new Rect(24+i%3*92,48+i/3*44,84,38);if(i==TeleportSelection)UiHighlight(r);
                        int slot=slots[i];MenuSprite("StageImage",new Rect(slot%8*32,slot/8*16,32,16),new Rect(r.x+26,r.y+2,32,16));
                        GUI.Label(new Rect(r.x,r.y+18,r.width,20),PlayerUiText.Destination(slot),label);
                        if(GUI.Button(r,GUIContent.none,GUIStyle.none)){TeleportSelection=i;ConfirmTeleportSelection();}
                    }
                    GUI.Label(new Rect(20,155,280,30),slots.Length==0?"No permission to teleport.":PlayerUiText.Destination(slots[TeleportSelection]),label);
                    GUI.Label(new Rect(20,186,280,18),"Arrows: select   Z / Enter: teleport",label);
                    if(GUI.Button(new Rect(90,207,140,18),"Cancel: X / Esc",button))CancelTeleport();return;
                }
                ClampInventory();
                if(GUI.Button(new Rect(18,15,136,20),(InventoryWeapons?"> ":"")+"Weapons (Tab)",button)&&!InventoryWeapons)SwitchInventorySection();
                if(GUI.Button(new Rect(166,15,136,20),(!InventoryWeapons?"> ":"")+"Items (Tab)",button)&&InventoryWeapons)SwitchInventorySection();
                GUI.Label(new Rect(18,36,284,12),"Arrows / W A S D: move    Tab / Q / E: switch",new GUIStyle(label){fontSize=7,padding=new RectOffset(0,0,0,0)});
                var ids=InventoryWeapons?UiWeapons():UiItems();int firstRow=Mathf.Max(0,InventorySelection/6-3);
                for(int i=firstRow*6;i<Mathf.Min(ids.Length,(firstRow+4)*6);i++)
                {
                    var r=new Rect(20+i%6*47,49+(i/6-firstRow)*23,43,21);if(i==InventorySelection)UiHighlight(r);
                    int id=ids[i];MenuSprite(InventoryWeapons?"ArmsImage":"ItemImage",InventoryWeapons?new Rect(id%16*16,id/16*16,16,16):new Rect(id%8*32,id/8*16,32,16),new Rect(r.x+(InventoryWeapons?13:5),r.y+2,InventoryWeapons?16:32,16));
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none)){InventorySelection=i;ClampInventory();}
                }
                string name=ids.Length==0?(InventoryWeapons?"No weapon":"No item"):InventoryWeapons?WeaponName(ids[InventorySelection]):PlayerUiText.ItemName(ids[InventorySelection]);
                string description=ids.Length==0?"":InventoryWeapons?PlayerUiText.Text("ArmsItem",1000+ids[InventorySelection]):PlayerUiText.ItemDescription(ids[InventorySelection]);
                if(InventoryWeapons&&ids.Length>0){var w=Weapons.Find(entry=>entry.id==ids[InventorySelection]);if(w!=null)name+="  Lv "+(w.id==SelectedWeapon?WeaponLevel:w.level)+"  "+(w.capacity==0?"Unlimited":w.ammo+"/"+w.capacity);}
                GUI.Label(new Rect(18,139,284,16),name,label);GUI.Label(new Rect(18,157,284,47),description,label);
                if(GUI.Button(new Rect(18,208,136,18),"Z / Enter: select/use",button))ActivateInventory();
                if(GUI.Button(new Rect(166,208,136,18),"Close: I / X / Esc",button))CloseInventory();
            }
            finally{GUI.matrix=matrix;}
        }
    }
}
