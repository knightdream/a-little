"""Generate the projectile movement/animation used by weapons through the final areas, including Nemesis and carried Curly shots."""
from pathlib import Path
import re
root=Path(__file__).resolve().parents[2];src=(root/'CSE2/src/Bullet.cpp').read_text();fields=[];methods=[]
names=['Nemesis','Frontia1','Frontia2','SuperMissile','SuperBom','PoleStar','FireBall','MachineGun','Missile','Bom','Sword1','Sword2','Sword3','Edge']
for name in names:
 m=re.search(r'void ActBullet_'+name+r'\(BULLET \*bul(, int level)?\)\s*\{',src);s=src[m.end():src.index('\n}',m.end())]
 s=re.sub(r'// Fallthrough\s*(case ([^:]+):)',r'goto case \2;\n\1',s);s=re.sub(r'//[^\n]*','',s)
 def arr(m):
  nm=name+'_'+m[1];fields.append('static readonly StageActor.Frame[] '+nm+'={'+','.join('new StageActor.Frame('+v.strip()+')' for v in re.findall(r'\{([^{}]+)\}',m[2]))+'};');return '/*'+m[1]+':'+nm+'*/'
 s=re.sub(r'RECT (\w+)\[\d+\]\s*=\s*\{(.*?)\};',arr,s,flags=re.S)
 for old,new in re.findall(r'/\*(\w+):(\w+)\*/',s):s=s.replace('/*'+old+':'+new+'*/','');s=re.sub(r'\b'+old+r'\[',new+'[',s)
 s=s.replace('bul->','this.').replace('BOOL','bool').replace('FALSE','false').replace('TRUE','true').replace('NULL','null').replace('static unsigned int inc;','').replace('int move;','int move=0;')
 for field,prop in [('x','X'),('y','Y'),('xm','VX'),('ym','VY'),('direct','Direction')]:s=re.sub(r'gMC\.'+field+r'\b','owner.game.Player.'+prop,s)
 if name=='Sword3':s=s.replace('if (this.act_wait > 50)\n\t\t\t\tthis.cond = 0;', 'if (this.act_wait > 50)\n\t\t\t\tthis.cond = 0;\n break;')
 s=s.replace('#ifdef FIX_MAJOR_BUGS','#if true')
 def cond(m):
  e=m[1];e=re.sub(r'(this\.flag & (?:0x[\da-fA-F]+|\d+))',r'(\1)!=0',e)
  if e.endswith(' % 2'):e+='!=0'
  return 'if ('+e+')'
 s=re.sub(r'if \(([^\n]*)\)',cond,s)
 methods.append('void Act'+name+'('+('int level' if m[1] else '')+'){'+s+'\n}')
tbl=src[src.index('BULLET_TABLE gBulTbl[]'):src.index('void SetBullet')];rows=[]
for line in tbl.splitlines():
 if line.strip().startswith('{') and re.search(r'\d',line):rows.append('new int[]{'+','.join(re.findall(r'0x[\da-fA-F]+|\d+',line))+'}')
fields.append('public static readonly int[][] BulletTable={'+','.join(rows)+'};')
out='// Generated from CSE2/src/Bullet.cpp. See CSE2/LICENCE.txt.\nnamespace NewGame.CaveStory { public sealed partial class OpeningCombat { public sealed partial class Shot {\n'+'\n'.join(fields+methods)+'\npublic void StepSource(){switch(Weapon){case 12:ActNemesis(Level);break;case 15:ActNemesis(1);break;case 1:if(Level==1)ActFrontia1();else ActFrontia2(Level);break;case 2:ActPoleStar(Level);break;case 10:ActSuperMissile(Level);break;case 11:ActSuperBom(Level);break;case 3:ActFireBall(Level);break;case 4:ActMachineGun(Level);break;case 5:ActMissile(Level);break;case 6:ActBom(Level);break;case 8:ActEdge();break;case 9:if(Level==1)ActSword1();else if(Level==2)ActSword2();else ActSword3();break;}}\n}}}\n'
(root/'newgame/Assets/Scripts/CaveStory/Gameplay/OriginalProgressionBullets.cs').write_text('\n'.join(line.rstrip() for line in out.splitlines())+'\n')
