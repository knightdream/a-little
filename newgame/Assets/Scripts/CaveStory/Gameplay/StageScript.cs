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
        public void StartItem(int id){Stop();resourceOverride="CaveStory/ArmsItem";Start(6000+id);Tick();}
        private int pos,wait,choice=-1;private readonly int[] numbers=new int[4];private bool waitGround;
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
        public void Stop(){resourceOverride=null;Active=Waiting=false;wait=0;message="";choice=-1;waitGround=false;}
        public void Start(int ev)
        {
            string source=Decode(Resources.Load<TextAsset>(resourceOverride??("CaveStory/Maps/"+game.Map.MapName+"_tsc")).bytes);
            var m=Regex.Match(source,@"(?m)^#"+ev.ToString("D4")+@"\s*");
            if(!m.Success){source=Decode(Resources.Load<TextAsset>("CaveStory/Head").bytes);m=Regex.Match(source,@"(?m)^#"+ev.ToString("D4")+@"\s*");}
            if(!m.Success){Fail("Missing event #"+ev);return;}
            text=Regex.Replace(source.Substring(m.Index+m.Length),@"\A(?:#\d{4}\s*)+","");pos=0;choice=-1;wait=0;message="";Waiting=false;Active=true;Error=null;
        }
        public void Resume(bool yes)
        {
            if(resourceOverride!=null&&choice<0&&pos>=text.Length){Stop();return;}
            Waiting=false;
            if(choice>=0){int ev=choice;choice=-1;if(!yes)Start(ev);}
        }
        void Fail(string reason){Error=reason;Stop();game.ShowMessage("Event not implemented: "+reason);}
        public void Tick()
        {
            if(!Active||Waiting)return;if(waitGround){if((game.Player.Flags&8)==0)return;waitGround=false;}if(wait>0){wait--;return;}
            for(int guard=0;guard<256&&Active&&!Waiting&&wait==0;guard++)
            {
                if(pos>=text.Length||text[pos]=='#'){Stop();return;}
                if(text[pos]!='<'){message+=text[pos++];continue;}
                if(pos+4>text.Length){Fail("Truncated command");return;}
                string op=text.Substring(pos+1,3);pos+=4;
                var args=Regex.Match(text.Substring(pos),@"^\d{4}(?::\d{4})*");
                string[] parts=args.Success?args.Value.Split(':'):new string[0];pos+=args.Length;
                int A(int i)=>i<parts.Length?int.Parse(parts[i]):0;
                switch(op)
                {
                    case "END":Stop();break;
                    case "EVE":Start(A(0));break;
                    case "FLJ":if(game.Flags.Contains(A(0)))Start(A(1));break;
                    case "ITJ":if(game.Items.Contains(A(0)))Start(A(1));break;
                    case "AMJ":if(game.HasWeapon(A(0)))Start(A(1));break;
                    case "FL+":game.Flags.Add(A(0));break;
                    case "FL-":game.Flags.Remove(A(0));break;
                    case "IT+":game.Items.Add(A(0));break;
                    case "IT-":game.Items.Remove(A(0));break;
                    case "NUM":if(A(0)<numbers.Length)message+=numbers[A(0)].ToString();else Fail("number register "+A(0));break;
                    case "AM+":numbers[0]=A(1);if(!game.GiveWeapon(A(0),A(1)))Fail("weapon "+A(0));break;
                    case "AM-":game.TakeWeapon(A(0));break;
                    case "TRA":
                        if(A(0)>=StageCatalog.Entries.Length){Fail("stage "+A(0));return;}
                        game.Enter(StageCatalog.Entries[A(0)].map,A(2),A(3));Start(A(1));break;
                    case "MYD":game.FaceEvent(A(0));break;
                    case "MOV":game.Player.Place(A(0),A(1));break;
                    case "MYB":game.Player.VY=-512;if(A(0)==0||A(0)==2){game.Player.Direction=A(0);game.Player.VX=A(0)==0?512:-512;}break;
                    case "FOB":game.FocusBoss(A(0));break;
                    case "UNI":game.MovementMode=A(0);break;
                    case "WAS":if((game.Player.Flags&8)==0){waitGround=true;return;}break;
                    case "CSS":case "SSS":case "SPS":case "CPS":break;
                    case "ZAM":game.ResetWeaponLevels();break;
                    case "STC":game.RecordTime();break;
                    case "XX1":game.EndingKind=A(0)==1?2:1;Waiting=true;game.ShowMessage(A(0)==1?"The island stops falling. Ballos's curse has ended.":"The island falls. You must escape with Sue.");break;
                    case "CRE":game.BeginCredits();break;
                    case "SIL":game.CreditIllustration=A(0);break;
                    case "CIL":game.CreditIllustration=0;break;
                    case "ESC":game.ShowTitle();Stop();break;
                    case "FON":game.FocusActor(A(0));break;
                    case "FOM":game.FocusPlayer();break;
                    case "BSL":game.ShowBossBar(A(0));break;
                    case "QUA":game.ShakeTicks=A(0);break;
                    case "BOA":game.SetBossAction(A(0));break;
                    case "MNP":foreach(var a in game.Actors)if(a.Alive&&a.Event==A(0)){a.x=A(1)*8192;a.y=A(2)*8192;a.Animate(a.act_no,A(3));}break;
                    case "NCJ":if(game.Actors.Exists(a=>a.Alive&&a.Type==A(0)))Start(A(1));break;
                    case "SKJ":if(game.SeenScenes.Contains(A(0)))Start(A(1));break;
                    case "SK+":game.SeenScenes.Add(A(0));break;
                    case "SAT":break;
                    case "SMP":game.Map.ChangeTile(A(0),A(1),unchecked((byte)(game.Map.Data.Tile(A(0),A(1))-1)));break;
                    case "ANP":game.AnimateActors(A(0),A(1),A(2));break;
                    case "DNA":game.RemoveActorType(A(0));break;
                    case "MM0":game.Player.VX=0;break;
                    case "PS+":game.Teleports[A(0)]=A(1);break;
                    case "PS-":game.Teleports.Remove(A(0));break;
                    case "MLP":if(game.OpenAreaMap(true))Waiting=true;break;
                    case "SLP":Waiting=true;game.ShowTeleportMenu();break;
                    case "EQ+":game.Equipment|=A(0);break;
                    case "EQ-":game.Equipment&=~A(0);break;
                    case "SVP":OpeningSave.Write(game.SavePath,game.Snapshot());break;
                    case "AE+":game.RefillWeapons();break;
                    case "TAM":if(game.TradeWeapon(A(0),A(1),A(2))){}else Fail("weapon "+A(1));break;
                    case "HMC":game.PlayerHidden=true;break;
                    case "SMC":game.PlayerHidden=false;break;
                    case "DNP":game.RemoveActors(A(0));break;
                    case "CNP":game.ChangeActors(A(0),A(1),A(2));break;
                    case "CMP":game.Map.ChangeTile(A(0),A(1),(byte)A(2));break;
                    case "ML+":game.AddMaxHealth(A(0));break;
                    case "LI+":game.Heal(A(0));break;
                    case "WAI":if(resourceOverride!=null&&A(0)==9999){Waiting=true;game.ShowMessage(message.Trim());}else wait=A(0);break;
                    case "NOD":Waiting=true;game.ShowMessage(message.Trim());break;
                    case "YNJ":choice=A(0);Waiting=true;game.ShowMessage(message.Trim()+"\nYes: Z / No: Esc");break;
                    case "CLR":case "CLO":message="";break;
                    case "MSG":case "MS2":case "MS3":case "TUR":break;
                    case "KEY":WorldFrozen=false;break;
                    case "PRI":WorldFrozen=true;break;
                    case "FRE":WorldFrozen=false;break;
                    // Presentation commands are retained in the source; cinematic staging/audio are a later milestone.
                    case "FAI":case "FAO":case "CMU":case "RMU":case "SOU":case "FMU":case "MNA":case "GIT":case "FAC":case "FLA":break;
                    default:Fail("<"+op+" in "+game.Map.MapName);break;
                }
            }
        }
    }
}
