"""Port all nine original stage bosses, including component hitboxes and damage routing."""
from pathlib import Path
import re
root=Path(__file__).resolve().parents[2]
constants={}
for path in ['CommonDefines.h','NpChar.h','BossFrog.cpp','BossX.cpp','BossAlmo1.cpp','BossIronH.cpp','BossTwinD.cpp','BossAlmo2.cpp','BossPress.cpp','BossBallos.cpp']:
 s=(root/'CSE2/src'/path).read_text();s=re.sub(r'//[^\n]*','',s)
 for enum in re.findall(r'enum\s+\w+\s*\{(.*?)\}',s,re.S):
  value=-1
  for item in enum.split(','):
   item=item.strip()
   if not item:continue
   pair=item.split('=');name=pair[0].strip()
   if len(pair)==2:value=eval(pair[1],{'__builtins__':{}},constants)
   else:value+=1
   constants[name]=value
methods=[];fields=[]
for filename in ['BossOhm.cpp','BossFrog.cpp','BossX.cpp','BossAlmo1.cpp','BossIronH.cpp','BossTwinD.cpp','BossAlmo2.cpp','BossPress.cpp','BossBallos.cpp']:
 source=(root/'CSE2/src'/filename).read_text()
 for m in re.finditer(r'(?:static )?void (\w+)\((void|NPCHAR \*npc)\)(?:\s*//[^\n]*)?\s*\{',source):
  s=source[m.end():source.index('\n}',m.end())];name=m[1]
  falls=re.findall(r'// Fallthrough\s*case\s+([^:]+):',s)
  s=re.sub(r'// Fallthrough\s*(case\s+([^:]+):)',lambda m:'goto case '+m[2]+';\n'+m[1],s)
  s=re.sub(r'//[^\n]*','',s)
  def array(m):
   nm=name+'_'+m[1];fields.append('private static readonly Frame[] '+nm+'={'+','.join('new Frame('+v.strip()+')' for v in re.findall(r'\{([^{}]+)\}',m[2]))+'};');return '/*'+m[1]+':'+nm+'*/'
  s=re.sub(r'RECT (\w+)\[\d+\]\s*=\s*\{(.*?)\};',array,s,flags=re.S)
  for old,new in re.findall(r'/\*(\w+):(\w+)\*/',s):s=s.replace('/*'+old+':'+new+'*/','');s=re.sub(r'\b'+old+r'\[',new+'[',s)
  s=re.sub(r'NPCHAR \*(\w+) = &?gBoss(?:\[(\d+)\])?;',lambda m:'StageActor '+m[1]+'=gBoss['+(m[2] or '0')+'];',s)
  s=s.replace('npc->','npc.').replace('&gBoss[','gBoss[')
  s=s.replace('NPCHAR *boss = gBoss;', 'StageActor boss=Game.BossParts[0];').replace('NPCHAR *boss = &gBoss[2];','StageActor boss=Game.BossParts[2];').replace('NPCHAR *boss;', 'StageActor boss;').replace('&gBoss[1]','gBoss[1]').replace('boss->','boss.').replace('gBoss[','Game.BossParts[')
  s=re.sub(r'Game.BossParts\[(\d+)\] = Game.BossParts\[(\d+)\];',r'Game.BossParts[\1].CopyBoss(Game.BossParts[\2]);',s)
  s=s.replace('gMC.xm','Game.Player.VX').replace('gMC.ym','Game.Player.VY').replace('gMC.cond |= 0x20;','Game.WindPush=true;').replace('gMap.width','Game.Map.Data.Width')
  s=s.replace('gMC.x','Game.Player.X').replace('gMC.y','Game.Player.Y').replace('gMC.flag','Game.Player.Flags').replace('NULL','null').replace('TRUE','true').replace('(unsigned char)','').replace('unsigned char','int')
  for old,val in constants.items():s=re.sub(r'\b'+old+r'\b',str(val),s)
  s=re.sub(r'\bSND_\w+\b','0',s).replace('SOUND_MODE_STOP','0').replace('FLASH_MODE_EXPLOSION','0')
  def cond(m):
   e=m[1]
   e=re.sub(r'((?:(?:boss|npc)\.\w+|Game\.BossParts\[[^\]]+\]\.\w+|Game\.Player\.Flags)\s*&\s*(?:0x[\da-fA-F]+|\d+))',r'(\1)!=0',e)
   e=e.replace('CountArmsBullet(6)','(CountArmsBullet(6)>0)')
   e=re.sub(r'!\(([^()]*) % (\d+)\)',r'(\1 % \2)==0',e)
   if re.fullmatch(r'(?:boss|npc)\.\w+(?:\+\+)? / 2 % 2',e):e+=' != 0'
   e=re.sub(r'^((?:npc|boss)\.\w+|Game\.BossParts\[[^]]+\]\.cond)$',r'\1 != 0',e)
   return 'if ('+e+')'
  s=re.sub(r'if \(([^\n]*)\)',cond,s)
  s=s.replace('static int flash;', '')
  s=re.sub(r'RECT (\w+) = \{([^}]+)\};',r'Frame \1 = new Frame(\2);',s)
  s=s.replace('int direct;', 'int direct=0;').replace('int x, y;', 'int x=0,y=0;')
  s=s.replace('->','.').replace('BOOL','bool').replace('FALSE','false').replace('int x, y, direct;', 'int x=0, y=0, direct=0;')
  s=re.sub(r'(Game\.BossParts\[[^]]+\]\.shock)(?=\))',r'\1!=0',s)
  s=re.sub(r'((?:\+\+flash|flash\+\+|npc\.act_wait) / 2 % 2)(?=\))',r'\1 != 0',s)
  s=s.replace('flash / 2 % 2)', 'flash / 2 % 2 != 0)').replace('npc.act_wait / 3 % 2)', 'npc.act_wait / 3 % 2 != 0)')
  s=s.replace('if (npc.act_wait % 16)', 'if (npc.act_wait % 16 != 0)')
  s=s.replace('#ifndef FIX_BUGS','#if !FIX_BUGS').replace('#ifdef FIX_MAJOR_BUGS','#if true').replace('static int life;', '')
  if name=='ActBossChar_Undead':s=re.sub(r'(?<!\.)\blife\b','undeadPreviousLife',s)
  methods.append('private void '+name+'('+('StageActor npc' if m[2]!='void' else '')+'){'+s+'\n}')
out='// Generated from CSE2 BossOhm/BossFrog/BossX/BossAlmo1/BossIronH/BossTwinD/BossAlmo2/BossPress/BossBallos.cpp. See CSE2/LICENCE.txt.\nnamespace NewGame.CaveStory { public sealed partial class StageActor {\n'+'\n'.join(fields+methods)+'\npublic void StepBossSource(int kind){if(kind==1)ActBossChar_Omega();else if(kind==2)ActBossChar_Frog();else if(kind==3)ActBossChar_MonstX();else if(kind==4)ActBossChar_Core();else if(kind==5)ActBossChar_Ironhead();else if(kind==6)ActBossChar_Twin();else if(kind==7)ActBossChar_Undead();else if(kind==8)ActBossChar_Press();else if(kind==9)ActBossChar_Ballos();}\n}}\n'
(root/'newgame/Assets/Scripts/CaveStory/Gameplay/OriginalStageBosses.cs').write_text('\n'.join(line.rstrip() for line in out.splitlines())+'\n')
