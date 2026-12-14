"""Generate the projectile movement/animation used by weapons through the final areas, including Nemesis and carried Curly shots."""
from pathlib import Path
import re
root=Path(__file__).resolve().parents[2];src=(root/'CSE2/src/Bullet.cpp').read_text();fields=[];methods=[]
names=['Bubblin1','Bubblin2','Bubblin3','Spine','Spur','SpurTail','Star','Nemesis','Frontia1','Frontia2','SuperMissile','SuperBom','PoleStar','FireBall','MachineGun','Missile','Bom','Sword1','Sword2','Sword3','Edge']
for name in names:
 m=re.search(r'void ActBullet_'+name+r'\(BULLET \*bul(, int level)?\)\s*\{',src);s=src[m.end():src.index('\n}',m.end())]
 s=re.sub(r'// Fallthrough\s*(case ([^:]+):)',r'goto case \2;\n\1',s);s=re.sub(r'//[^\n]*','',s)
 def arr(m):
  nm=name+'_'+m[1];fields.append('static readonly StageActor.Frame[] '+nm+'={'+','.join('new StageActor.Frame('+v.strip()+')' for v in re.findall(r'\{([^{}]+)\}',m[2]))+'};');return '/*'+m[1]+':'+nm+'*/'
 s=re.sub(r'RECT (\w+)\[\d+\]\s*=\s*\{(.*?)\};',arr,s,flags=re.S)
 for old,new in re.findall(r'/\*(\w+):(\w+)\*/',s):s=s.replace('/*'+old+':'+new+'*/','');s=re.sub(r'\b'+old+r'\[',new+'[',s)
 s=s.replace('bul->','this.').replace('BOOL','bool').replace('FALSE','false').replace('TRUE','true').replace('NULL','null').replace('static unsigned int inc;','').replace('int move;','int move=0;')
 for field,prop in [('x','X'),('y','Y'),('xm','VX'),('ym','VY'),('direct','Direction')]:s=re.sub(r'gMC\.'+field+r'\b','owner.game.Player.'+prop,s)
 s=s.replace('!(gKey & gKeyShot)','!owner.TriggerHeld').replace('gMC.up','owner.Aim==1').replace('gMC.down','owner.Aim==3').replace('this.damage &&','this.damage!=0 &&').replace('CARET_PROJECTILE_DISSIPATION_TINY','CARET_PROJECTILE_DISSIPATION')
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
out='// Generated from CSE2/src/Bullet.cpp. See CSE2/LICENCE.txt.\nnamespace NewGame.CaveStory { public sealed partial class OpeningCombat { public sealed partial class Shot {\n'+'\n'.join(fields+methods)+'\npublic void StepSource(){if(Code==45){ActStar();return;}if(Code==22){ActSpine();return;}switch(Weapon){case 7:if(Level==1)ActBubblin1();else if(Level==2)ActBubblin2();else ActBubblin3();break;case 13:ActSpur(Level);break;case 14:ActSpurTail(Level);break;case 12:ActNemesis(Level);break;case 15:ActNemesis(1);break;case 1:if(Level==1)ActFrontia1();else ActFrontia2(Level);break;case 2:ActPoleStar(Level);break;case 10:ActSuperMissile(Level);break;case 11:ActSuperBom(Level);break;case 3:ActFireBall(Level);break;case 4:ActMachineGun(Level);break;case 5:ActMissile(Level);break;case 6:ActBom(Level);break;case 8:ActEdge();break;case 9:if(Level==1)ActSword1();else if(Level==2)ActSword2();else ActSword3();break;}}\n}}}\n'
(root/'newgame/Assets/Scripts/CaveStory/Gameplay/OriginalProgressionBullets.cs').write_text('\n'.join(line.rstrip() for line in out.splitlines())+'\n')

# Terrain collision uses bullet bounds and flags, independent of NPC solidity.
hit=(root/'CSE2/src/BulHit.cpp').read_text()
block=hit[hit.index('int JudgeHitBulletBlock2'):hit.index('void HitBulletMap')]
block=block.replace('unsigned char *atrb, BULLET *bul','int mask').replace(', BULLET *bul','').replace('bul->','this.').replace('Vanish(bul);','this.cond=0;')
block=block[:block.index('BOOL block')] + """bool block(int i)=>(mask&(1<<i))!=0;
 int workX,workY,hit=0;
 """+block[block.index('workX ='):]
block=re.sub(r'block\[(\d)\]',r'block(\1)',block)
block=re.sub(r'if \(((?:this.bbits|hit) & [0-9xA-F]+)\)',r'if ((\1)!=0)',block)
terrain="""// Generated from CSE2/src/BulHit.cpp. See CSE2/LICENCE.txt.
namespace NewGame.CaveStory { public sealed partial class OpeningCombat { public sealed partial class Shot {
 public void HitTerrain(){
  int bx=X/8192,by=Y/8192,mask=0;
  var map=owner.game.Map.Data;
  flag=0;
  for(int i=0;i<4;i++){
   int tx=bx+i%2,ty=by+i/2;
   if(tx<0||ty<0||tx>=map.Width||ty>=map.Height)continue;
   int a=map.Attribute(tx,ty);
   if(a==65||a==97||a==67&&(bbits&64)==0)mask|=1<<i;
   if(a==65||a==67||a==68||a==97||a==100){
    if(System.Math.Abs(X-tx*8192)<4096+blockXL&&System.Math.Abs(Y-ty*8192)<4096+blockYL){
     flag|=512;
     if(a==67&&(bbits&96)!=0){
      owner.game.Map.ChangeTile(tx,ty,(byte)(map.Tile(tx,ty)-1));
      if((bbits&64)==0){cond=0;return;}
     }
    }
   }
   if(a>=112&&a<=119)a-=32;
   switch(a){
"""+''.join('    case %d:flag|=JudgeHitBulletTriangle%s(tx,ty);break;\n'%(80+i,c) for i,c in enumerate('ABCDEFGH'))+"""
   }
  }
  flag|=JudgeHitBulletBlock2(bx,by,mask);
 }
"""+block.rstrip()+"\n}}}\n"
(root/'newgame/Assets/Scripts/CaveStory/Gameplay/ProjectileTerrain.cs').write_text(terrain)
