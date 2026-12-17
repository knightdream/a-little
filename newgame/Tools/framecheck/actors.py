"""Build deterministic isolated NPC and boss traces from the local CSE2 checkout."""
from pathlib import Path
import tempfile, subprocess, re, json
here=Path(__file__).resolve().parent
src=here.parents[2]/'CSE2/src'
def read(n):
    return (src/n).read_text()
h=read('NpChar.h')
code='''
#include <cstdio>
#include <cmath>
#include <cstdint>
using SurfaceID=int;
using BOOL=bool;
struct RECT {int left,top,right,bottom;};
struct OTHER_RECT {int front,top,back,bottom;};
enum {TRUE=1,FALSE=0,DIR_LEFT=0,DIR_RIGHT=2,DIR_AUTO=4,COLL_LEFT_WALL=1,COLL_RIGHT_WALL=4,COLL_GROUND=8,
SOUND_MODE_PLAY=1,SOUND_MODE_STOP=0,FLASH_MODE_EXPLOSION=1,SND_BEHEMOTH_LARGE_HURT=52,
SND_ENEMY_SHOOT_PROJECTILE=39,SND_EXPLOSION=72,SND_LARGE_OBJECT_HIT_GROUND=26,SND_SILLY_EXPLOSION=25,CARET_ZZZ=5};
'''+h[h.index('enum NPCCond'):h.index('struct EVENT')]+'''
NPCHAR gMC{},gBoss[20]{};
struct {int width;} gMap;
int gCurlyShoot_x,gCurlyShoot_y,gCurlyShoot_wait,gSuperYpos;
uint32_t seed;
int Random(int l,int h){seed=seed*1664525+1013904223;return l+int(seed%(h-l+1));}
int CountArmsBullet(int){return 0;}
void SetNpChar(...){} void SetCaret(...){} void SetQuake(...){} void SetQuake2(...){}
void SetFlash(...){} void SetDestroyNpChar(...){} void PlaySoundObject(...){}
void DeleteNpCharCode(...){} void DamageMyChar(...){} void SetNoise(...){} void CutNoise(...){}
bool ChangeMapParts(...){return true;}
'''
for name in ['Triangle','BossOhm','BossFrog','BossX','BossAlmo1','BossIronH','BossTwinD','BossAlmo2','BossPress','BossBallos']:
    code+=re.sub(r'^#include.*','',read(name+'.cpp'),flags=re.M)+'\n'
for n in [59,64,65]:
    s=read('NpcAct%03d.cpp'%(n//20*20))
    i=s.index('void ActNpc%03d('%n)
    code+=s[i:s.index('\n}',i)+2]+'\n'
assets=here.parents[1]/'Assets/Resources/CaveStory'
names='Sand Frog MazeW Almond Stream EggR2 Ring3 Hell3 Ballo1'.split()
widths=[int.from_bytes((assets/'Maps'/(name+'.bytes')).read_bytes()[4:6],'little') for name in names]
code+='int widths[]={0,'+','.join(map(str,widths))+'};\n'+r"""
int main(){
 InitTriangleTable();
 void (*boss[])()={nullptr,ActBossChar_Omega,ActBossChar_Frog,ActBossChar_MonstX,ActBossChar_Core,ActBossChar_Ironhead,ActBossChar_Twin,ActBossChar_Undead,ActBossChar_Press,ActBossChar_Ballos};
 int actions[]={0,20,10,1,210,100,20,1,100,100};
 for(int id=1;id<=12;id++){
  for(auto &p:gBoss)p={};
  seed=173;gMC={};gMC.x=10*8192;gMC.y=10*8192;
  gBoss[0].cond=128;
  if(id<=9)gMap.width=widths[id];
  else {gBoss[0].x=gMC.x+24*512;gBoss[0].y=gMC.y;}
  for(int t=0;t<160;t++){
   int action=t==1 && id<=9?actions[id]:id==7&&t==3?20:-1;
   if(action>=0)gBoss[0].act_no=action;
   if(t==80)gMC.x+=100*512;
   if(id<=9)boss[id]();
   else (id==10?ActNpc059:id==11?ActNpc064:ActNpc065)(&gBoss[0]);
   uint32_t hash=0;
   for(auto &p:gBoss){
    auto add=[&](int v){hash=hash*31+v;};
    add(p.cond&128);
    if(!(p.cond&128))continue;
    add(p.act_no);add(p.act_wait);add(p.ani_no);add(p.ani_wait);add(p.x);add(p.y);add(p.xm);add(p.ym);add(p.direct);
    add(p.rect.left);add(p.rect.top);add(p.rect.right);add(p.rect.bottom);
    if(id<=9){add(p.bits);add(p.life);add(p.damage);add(p.hit.front);add(p.hit.back);add(p.hit.top);add(p.hit.bottom);}
   }
   printf("%d,%d,%d,%d\n",id,t,action,int(hash));
  }
 }
}
"""
with tempfile.TemporaryDirectory() as d:
    path=Path(d)/'probe.cpp'
    path.write_text(code)
    subprocess.run(['c++','-std=c++17',str(path),'-o',d+'/probe'],check=True)
    result=subprocess.check_output([d+'/probe'])
    assert len(result.splitlines())==1920
    (here/'actors.csv').write_bytes(result)
