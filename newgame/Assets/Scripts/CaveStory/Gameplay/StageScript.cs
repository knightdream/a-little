using System;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
namespace NewGame.CaveStory
{
    // Incremental TSC interpreter: branches are executed in order, never regex-skipped to a TRA.
    public sealed class StageScript
    {
        private readonly OpeningGame game;
        private string text="",message="",resourceOverride;
        public void StartItem(int id){Stop();resourceOverride="ArmsItem";Start(6000+id);Tick();}
        private int pos,wait,choice=-1;private readonly int[] numbers=new int[4];private bool waitGround;
        public string Message => message;
        public int Face {get;private set;}
        public int Gift {get;private set;}
        public bool Visible {get;private set;}
        public bool Top {get;private set;}
        public bool Framed {get;private set;}
        public bool SelectNo {get;set;}
        public bool Accelerate {get;set;}
        private bool turbo,autoTurbo;
        private int delay;
        public int WaitTicks => wait;
        public bool EndingHold {get;private set;}
        public int FaceOffset {get;private set;}
        public int GiftOffset {get;private set;}
        public int ChoiceDelay {get;private set;}
        public int Scroll {get;private set;}
        public bool FreeControl {get;private set;}
        public bool WorldFrozen {get;private set;}
        public bool Active {get;private set;}
        public bool Waiting {get;private set;}
        public bool ChoicePending=>Waiting&&choice>=0;
        public string Error {get;private set;}
        public StageScript(OpeningGame game){this.game=game;}
        public static string Decode(byte[] bytes)
        {
            if(bytes==null||bytes.Length==0)throw new ArgumentException("Empty TSC");
            var copy=(byte[])bytes.Clone();int mid=copy.Length/2,key=copy[mid]==0?7:copy[mid];
            for(int i=0;i<copy.Length;i++)if(i!=mid)copy[i]=unchecked((byte)(copy[i]-key));
            return Encoding.ASCII.GetString(copy);
        }
        public void Stop()
        {
            FaceOffset=GiftOffset=ChoiceDelay=Scroll=0;
            FreeControl=EndingHold=Visible=Top=Framed=WorldFrozen=autoTurbo=turbo=Accelerate=SelectNo=false;
            Face=Gift=delay=0;
            resourceOverride=null;Active=Waiting=false;wait=0;message="";choice=-1;waitGround=false;}
        public void Start(int ev)
        {
            string source=resourceOverride==null ? game.RoomScript : Chinese.Script(resourceOverride);
            var m=Regex.Match(source,@"(?m)^#"+ev.ToString("D4")+@"\s*");
            if(!m.Success){source=Chinese.Script("Head");m=Regex.Match(source,@"(?m)^#"+ev.ToString("D4")+@"\s*");}
            if(!m.Success){Fail("Missing event #"+ev);return;}
            text=Regex.Replace(source.Substring(m.Index+m.Length),@"\A(?:#\d{4}\s*)+","");pos=0;choice=-1;wait=0;message="";Waiting=false;Active=true;Error=null;
        }
        public void Resume(bool yes)
        {
            if(resourceOverride!=null&&choice<0&&pos>=text.Length){Stop();return;}
            Waiting=false;
            if(choice>=0){int ev=choice;choice=-1;if(!yes)Start(ev);}
        }
        void Fail(string reason){Error=reason;Stop();game.ShowMessage("暂未实现的事件："+reason);}
        public void Tick()
        {
            if(!Active)return;
            // Fade progression is independent of PRI and also runs in headless event checks.
            if(game.Effects.FadeMode!=0){game.Effects.AdvanceFade();return;}
            if(Visible)
            {
                FaceOffset=Math.Max(0,FaceOffset-8);
                GiftOffset=Math.Max(0,GiftOffset-1);
            }
            if(ChoiceDelay>0)ChoiceDelay--;
            if(Waiting)return;
            if(Scroll>0){Scroll-=4;return;}
            if(delay>0&&!Accelerate){delay--;return;}
            delay=0;
            if(waitGround){if((game.Player.Flags&8)==0)return;waitGround=false;}if(wait==9999)return;
            if(wait>0){wait--;return;}
            for(int guard=0;guard<256&&Active&&!Waiting&&wait==0;guard++)
            {
                if(pos>=text.Length||text[pos]=='#'){Stop();return;}
                if(text[pos]!='<')
                {
                    char ch=text[pos++];
                    if(!Visible||ch=='\r')continue;
                    message+=ch;
                    if(ch=='\n'&&message.Split('\n').Length>3){Scroll=16;return;}
                    if(!turbo&&ch!='\n'){game.Sound.Sound(2);delay=3;return;}
                    continue;
                }
                if(pos+4>text.Length){Fail("Truncated command");return;}
                string op=text.Substring(pos+1,3);pos+=4;
                var args=Regex.Match(text.Substring(pos),@"^\d{4}(?::\d{4})*");
                string[] parts=args.Success?args.Value.Split(':'):new string[0];pos+=args.Length;
                int A(int i)=>i<parts.Length?int.Parse(parts[i]):0;
                switch(op)
                {
                    case "END":game.SetBackPose(false);Stop();break;
                    case "EVE":Start(A(0));break;
                    case "FLJ":if(game.Flags.Contains(A(0)))Start(A(1));break;
                    case "ITJ":if(game.Items.Contains(A(0)))Start(A(1));break;
                    case "AMJ":if(game.HasWeapon(A(0)))Start(A(1));break;
                    case "FL+":game.Flags.Add(A(0));break;
                    case "FL-":game.Flags.Remove(A(0));break;
                    case "IT+":game.Sound.Sound(38);game.Items.Add(A(0));break;
                    case "IT-":game.Items.Remove(A(0));break;
                    case "NUM":if(A(0)<numbers.Length)message+=numbers[A(0)].ToString();else Fail("number register "+A(0));break;
                    case "AM+":game.Sound.Sound(38);numbers[0]=A(1);if(!game.GiveWeapon(A(0),A(1)))Fail("weapon "+A(0));break;
                    case "AM-":game.TakeWeapon(A(0));break;
                    case "TRA":
                        if(A(0)>=StageCatalog.Entries.Length){Fail("stage "+A(0));return;}
                        game.Enter(StageCatalog.Entries[A(0)].map,A(2),A(3),true);Start(A(1));break;
                    case "MYD":game.FaceEvent(A(0));break;
                    case "MOV":game.SetBackPose(false);game.Player.Place(A(0),A(1));game.ResetCameraTarget();break;
                    case "MYB":game.Player.VY=-512;if(A(0)==0||A(0)==2){game.Player.Direction=A(0);game.Player.VX=A(0)==0?512:-512;}break;
                    case "FOB":game.FocusBoss(A(0),A(1));break;
                    case "UNI":game.MovementMode=A(0);break;
                    case "WAS":if((game.Player.Flags&8)==0){waitGround=true;return;}break;
                    case "CSS":case "CPS":game.Sound.Noise(0);break;
                    case "SSS":game.Sound.Noise(1,A(0));break;
                    case "SPS":game.Sound.Noise(2);break;
                    case "ZAM":game.ResetWeaponLevels();break;
                    case "STC":game.RecordTime();break;
                    case "XX1":game.BeginIsland(A(0));return;
                    case "CRE":game.BeginCredits();break;
                    case "SIL":game.ShowIllustration(A(0));break;
                    case "CIL":game.HideIllustration();break;
                    case "INI":Stop();game.RetryStory(false);return;
                    case "LDP":Stop();game.RetryStory(true);return;
                    case "ESC":game.ShowTitle();Stop();break;
                    case "FON":game.FocusActor(A(0),A(1));break;
                    case "FOM":game.FocusPlayer(A(0));break;
                    case "BSL":game.ShowBossBar(A(0));break;
                    case "QUA":game.ShakeTicks=A(0);break;
                    case "BOA":game.SetBossAction(A(0));break;
                    case "MNP":foreach(var a in game.Actors)if(a.Alive&&a.Event==A(0)){a.x=A(1)*8192;a.y=A(2)*8192;a.Animate(a.act_no,A(3));break;}break;
                    case "ECJ":
                        if(game.Actors.Exists(a=>a.Alive&&!a.IsStageBoss&&a.Event==A(0)) ||
                           game.Stations.Exists(s=>s.Event==A(0)))Start(A(1));
                        break;
                    case "UNJ":if(game.MovementMode==A(0))Start(A(1));break;
                    case "MP+":
                        if(A(0)<128)game.MappedStages.Add(A(0));else Fail("mapping "+A(0));
                        break;
                    case "MPJ":if(game.MappedStages.Contains(game.Map.Stage.id))Start(A(0));break;
                    case "SK-":
                        game.SeenScenes.Remove(A(0));
                        if(A(0)==5)game.transmissionSeen=false;
                        break;
                    case "INP":case "SNP":
                        int type=A(op=="INP"?1:0);
                        if(type>=StageActor.TypeCount){Fail("NPC "+type);return;}
                        if(op=="INP")game.RestoreCheckable(A(0),type,A(2));
                        else game.SpawnActor(type,A(1)*8192,A(2)*8192,0,0,A(3));
                        break;
                    case "NCJ":if(game.Actors.Exists(a=>a.Alive&&a.Type==A(0)))Start(A(1));break;
                    case "SKJ":if(game.SeenScenes.Contains(A(0)))Start(A(1));break;
                    case "SK+":game.SeenScenes.Add(A(0));if(A(0)==5)game.transmissionSeen=true;break;
                    case "SAT":case "CAT":autoTurbo=true;break;
                    case "SMP":game.Map.ChangeTile(A(0),A(1),unchecked((byte)(game.Map.Data.Tile(A(0),A(1))-1)));break;
                    case "ANP":game.AnimateActors(A(0),A(1),A(2));break;
                    case "DNA":game.RemoveActorType(A(0));break;
                    case "MM0":game.Player.VX=0;break;
                    case "PS+":game.Teleports[A(0)]=A(1);break;
                    case "PS-":game.Teleports.Remove(A(0));break;
                    case "MLP":if(game.OpenAreaMap(true))Waiting=true;break;
                    case "SLP":Waiting=true;game.ShowTeleportMenu();break;
                    case "EQ+":game.Equipment|=A(0);break;
                    case "EQ-":game.Equipment&=~A(0);if((A(0)&256)!=0)game.TrialTicks=0;break;
                    case "SVP":
                        try{OpeningSave.Write(game.SavePath,game.Snapshot());}
                        catch(Exception e)
                        {
                            Stop();game.ShowMessage("存档失败："+e.Message);
                        }
                        break;
                    case "AE+":game.RefillWeapons();break;
                    case "TAM":if(game.TradeWeapon(A(0),A(1),A(2))){}else Fail("weapon "+A(1));break;
                    case "HMC":game.PlayerHidden=true;break;
                    case "SMC":game.PlayerHidden=false;break;
                    case "DNP":game.RemoveActors(A(0));break;
                    case "CNP":game.ChangeActors(A(0),A(1),A(2));break;
                    case "CMP":game.Map.ChangeTile(A(0),A(1),(byte)A(2));break;
                    case "ML+":game.AddMaxHealth(A(0));break;
                    case "LI+":game.Heal(A(0));break;
                    case "WAI":
                        wait=A(0);
                        if(wait==9999&&resourceOverride!=null)
                        {
                            wait=0;Waiting=true;game.ShowMessage(message.Trim());
                        }
                        else if(wait==9999&&(game.CreditsActive||(game.Map.MapName=="Oside"&&game.Flags.Contains(960))))
                        {
                            // Terminal scripts leave the last page on screen until the player exits.
                            if(!game.CreditsActive)game.EndingKind=3;
                            EndingHold=true;Active=false;
                        }
                        break;
                    case "NOD":Waiting=true;game.ShowMessage(message.Trim());break;
                    case "YNJ":ChoiceDelay=16;game.Sound.Sound(5);choice=A(0);SelectNo=false;Waiting=true;game.ShowMessage(message.Trim());break;
                    case "CLR":message="";break;
                    case "CLO":Visible=turbo=false;message="";break;
                    case "FAC":if(Face!=A(0))FaceOffset=48;Face=A(0);break;
                    case "GIT":GiftOffset=8;Gift=A(0);break;
                    case "MSG":case "MS2":case "MS3":
                        Visible=true;Top=op!="MSG";Framed=op!="MS2";
                        if(!Framed)Face=0;
                        message="";turbo=autoTurbo;break;
                    case "TUR":turbo=true;break;
                    case "KEY":game.LockScriptInput(false);FreeControl=WorldFrozen=false;break;
                    case "PRI":game.LockScriptInput(true);FreeControl=false;WorldFrozen=true;break;
                    case "FRE":FreeControl=true;WorldFrozen=false;break;
                    case "CMU":game.Sound.Music(A(0));break;
                    case "RMU":game.Sound.Recall();break;
                    case "SOU":game.Sound.Sound(A(0));break;
                    case "FMU":game.Sound.Fade();break;
                    case "FAI":case "FAO":game.Effects.Fade(op=="FAI",A(0));return;
                    case "FLA":game.Effects.Flash(0,0,2);break;
                    case "MNA":game.StartMapName();break;
                    default:Fail("<"+op+" in "+game.Map.MapName);break;
                }
            }
        }
    }
}
