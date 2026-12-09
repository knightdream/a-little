"""Translate selected CSE2 actor state machines into C#. Runtime adapters are hand maintained.
Re-run after reviewing changes to the referenced CSE2 functions; output is compiled/tested in Unity.
"""
from pathlib import Path
import re
root=Path(__file__).resolve().parents[2]
ids=[1,2,5,6,7,8,11,12,13,20,22,23,41,42,46,58,60,61,63,66,67,68,69,70,74,75,80,81,83,84,85,87,88,89]
ids=sorted(set(ids+[15,16,17,79,147,148,149,150,151,192,193,4,9,14,21,24,26,27,28,29,31,33,34,35,36,38,40,44,45,47,48,49,50,51,53,54,55,56,57,78,82,86,90,91,92,93,94,95,96,97,98,99,100,101,102,103,104,105,106,107,108,109,110,111,112,113,114,115,116,117,118,120,121,122,123,124,125,126,127,128,129,130,131,132,133,134,135,136,137,138,139,140,141,142,143,144,145,146]))
ids=sorted(set(ids+list(range(152,220))+[18,25,32,39,43,52,73,259,271,272,334,335,336,347,349,359]))
fields=[];methods=[]
src=(root/'CSE2/src/NpcAct140.cpp').read_text()
for nm,body in re.findall(r'const RECT (grcKit[LR])\[21\] = \{(.*?)\};',src,re.S):
 fields.append('private static readonly Frame[] '+nm+'={'+','.join('new Frame('+v.strip()+')' for v in re.findall(r'\{([^{}]+)\}',body))+'};')
for n in ids:
 source=root/f'CSE2/src/NpcAct{n//20*20:03}.cpp';s=source.read_text();m=re.search(r'void ActNpc%03d\(NPCHAR \*npc\)\s*\{'%n,s);s=s[m.end():s.index('\n}\n',m.end())]
 s=re.sub(r'// Fallthrough\s*(case\s+([^:]+):)',lambda m:'goto case '+m[2]+';\n'+m[1],s)
 s=re.sub(r'//[^\n]*','',s)
 def array(m):
  name=f'Frames{n}_{m[1]}'; values=re.findall(r'\{([^{}]+)\}',m[2]);fields.append('private static readonly Frame[] '+name+'={'+','.join('new Frame('+v.strip()+')' for v in values)+'};');return '/*ARRAY '+m[1]+' '+name+'*/'
 s=re.sub(r'RECT (\w+)\[\d+\]\s*=\s*\{(.*?)\};',array,s,flags=re.S)
 for old,new in re.findall(r'/\*ARRAY (\w+) (\w+)\*/',s):
  s=s.replace(f'/*ARRAY {old} {new}*/','');s=re.sub(r'(?<!->)\b'+old+r'\[',new+'[',s)
 s=re.sub(r'RECT (\w+) = \{([^}]+)\};',r'Frame \1 = new Frame(\2);',s)
 # Replace C++ intentional fall-through using source case boundaries after stripping comments.
 # Original source marks every fall-through explicitly.
 original=source.read_text();part=original[m.end():original.index('\n}\n',m.end())]
 s=s.replace('npc->','this.').replace('gMC.cond |= 2;','Game.Captured=true;').replace('gMC.cond &= ~2;','Game.Captured=false;')
 s=re.sub(r'gMC\.(x|y|xm|ym|direct)\b',lambda m:'Game.Player.'+dict(x='X',y='Y',xm='VX',ym='VY',direct='Direction')[m[1]],s)
 s=s.replace('this.cond = 0;','Remove();').replace('NULL','null').replace('(unsigned char)','').replace('unsigned char','int').replace('this.surf = SURFACE_ID_NPC_SYM;','sheet="Items";')
 s=re.sub(r'\bnpc\b','this',s)
 # Numeric truthiness in condition expressions.
 def cond(m):
  expr=m[1]
  expr=re.sub(r'(this\.\w+\s*&\s*(?:0x[\da-fA-F]+|\d+))',r'(\1) != 0',expr)
  expr=re.sub(r'^(this\.(?:shock|count2|ani_wait)|--this\.act_wait|\+\+this\.count1 / 2 % 2)$',r'\1 != 0',expr.strip())
  expr=re.sub(r'^this\.tgt_x &&','this.tgt_x != 0 &&',expr).replace(' % 2 &&',' % 2 != 0 &&')
  if expr.endswith(' % 2'):expr+=' != 0'
  return 'if ('+expr+')'
 # Conditions with nested arithmetic remain untouched unless only bit-test substitutions are needed.
 s=re.sub(r'if \(([^\n]*)\)',cond,s)
 if n==42:
  a=s.index('for (n = 0;');b=s.index('case 14:',a)
  s=s[:a]+'''this.pNpc=Game.Actors.Find(a=>a.Alive&&a.Event==501);
            if(this.pNpc==null){this.act_no=0;break;}
            goto case 14;
            '''+s[b:]
  s=s.replace('this.pNpc->','this.pNpc.')
 if n==66:
  a=s.index('int a;');b=s.index('int deg;',a)
  s=s[:a]+'''this.pNpc=Game.Actors.Find(a=>a.Alive&&a.Event==1000);
            if(this.pNpc==null){Remove();return;}
            this.tgt_x=this.pNpc.x;this.tgt_y=this.pNpc.y;
            '''+s[b:]
  s=s.replace('gNPC[this.count1].cond = 0;','this.pNpc.Remove();')
 s=s.replace('this.pNpc->','this.pNpc.').replace('gMC.flag','Game.Player.Flags').replace('gMC.equip','Game.Equipment')
 s=s.replace('this.surf = SURFACE_ID_MY_CHAR;', 'sheet="Player";')
 s=s.replace('this.surf = SURFACE_ID_NPC_REGU;', 'sheet="Npcs/Regu";')
 s=s.replace('this.surf = SURFACE_ID_NPC1;', 'sheet="Npcs/"+Game.Map.Stage.npc1;')
 s=s.replace('this.surf = SURFACE_ID_NPC2;', 'sheet="Npcs/"+Game.Map.Stage.npc2;')
 s=s.replace('BOOL ', 'bool ').replace('if (CountArmsBullet(6))','if (CountArmsBullet(6)>0)').replace('&& CountArmsBullet(6))','&& CountArmsBullet(6)>0)').replace('CountArmsBullet(6) ||','CountArmsBullet(6)>0 ||')
 s=s.replace('gMC.cond |= 0x20;', 'Game.WindPush=true;').replace('!(gMC.cond & 2)','!Game.Captured').replace('gMC.ani_no','Game.PlayerAnimation').replace('gKeyTrg & gKeyDown','Game.InteractPressed')
 s=s.replace('this.shock ||','this.shock != 0 ||').replace('if (Random(0, 1))','if (Random(0, 1)!=0)').replace('if (Game.Equipment & EQUIP_MIMIGA_MASK)','if ((Game.Equipment & EQUIP_MIMIGA_MASK)!=0)').replace('if (0)','if (false)').replace('if (this.act_wait)','if (this.act_wait!=0)')
 s=s.replace('int deg;', 'int deg=0;')
 s=re.sub(r'if \(Game.Player.Flags & (\d+)\)',r'if ((Game.Player.Flags & \1)!=0)',s)
 s=s.replace('NPC_MAX'  ,'512').replace('#ifdef ', '#if ').replace('#if FIX_MAJOR_BUGS','#if true').replace('FALSE','false').replace('TRUE','true').replace('gBack.type','Game.Map.Stage.backgroundType')
 s=s.replace('Game.Player.Flags & 8)', '(Game.Player.Flags & 8)!=0)').replace('this.act_wait &&','this.act_wait!=0 &&')
 s=s.replace('this.flag && 8','this.flag!=0 && true').replace('this.flag && 5','this.flag!=0 && true') # Preserve original C++ truthiness (not a bitmask).
 s=s.replace('this.pNpc.flag & 0x100)', '(this.pNpc.flag & 0x100)!=0)').replace('this.pNpc.cond & 0x80)', '(this.pNpc.cond & 0x80)!=0)')
 s=s.replace('if (this.count1)','if (this.count1!=0)').replace('&& Random(0, 2))','&& Random(0, 2)!=0)')
 s=s.replace('((Game.Player.Flags & 8)!=0)!=0','(Game.Player.Flags & 8)!=0').replace('gMap.length','Game.Map.Data.Height')
 s=s.replace('gMap.width','Game.Map.Data.Width').replace('if (gMC.shock)','if (Game.PlayerInvincible)').replace(', 0, 0, 0, 0, 0);', ', 0, 0, 0, null, 0);')
 methods.append('private void Act'+str(n)+'()\n{'+s+'\n}')
header='''// State machines translated from CSE2/src/NpcAct*.cpp. Original code: Daisuke Amaya.
// See CSE2/LICENCE.txt. Regenerate with Tools/port_village_actors.py; validate in Play Mode.
namespace NewGame.CaveStory { public sealed partial class StageActor {
'''
dispatch='public static bool HasPort(int type){switch(type){'+''.join('case '+str(n)+':' for n in ids)+'return true;default:return false;}}\n'
dispatch+='private void RunPort(){switch(Type){'+''.join(f'case {n}:Act{n}();break;' for n in ids)+'}}\n'
(root/'newgame/Assets/Scripts/CaveStory/Gameplay/OriginalActorBehaviors.cs').write_text(header+'\n'.join(fields)+dispatch+'\n'.join(methods)+'}}\n')
print('Generated',len(ids),'actor state machines')
