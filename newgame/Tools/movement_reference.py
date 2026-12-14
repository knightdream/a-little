"""Compile the checked-in CSE2 movement and tile collision functions on a synthetic map."""
from pathlib import Path
import subprocess, tempfile
root=Path(__file__).resolve().parents[2]
src=root/'CSE2/src'
player=(src/'MyChar.cpp').read_text()
hit=(src/'MycHit.cpp').read_text()
header="""
#include <cstdio>
#include <cstdlib>
using BOOL=bool;
enum {FALSE=0, TRUE=1, DIR_LEFT=0, DIR_UP=1, DIR_RIGHT=2, DIR_DOWN=3,
 EQUIP_BOOSTER_0_8=1, EQUIP_BOOSTER_2_0=32, CARET_EXHAUST=0, CARET_TINY_PARTICLES=0,
 SOUND_MODE_PLAY=0,gKeyLeft=1,gKeyRight=2,gKeyJump=4,gKeyUp=8,gKeyDown=16,gKeyShot=32};
int gKey,gKeyTrg,g_GameFlags=2,gWaterY=9999999,tile;
struct Character {int cond,flag,x,y,xm,ym,direct,boost_cnt,boost_sw,equip,index_x,index_y,tgt_x,tgt_y;
 bool up,down,ques,sprash;struct {int back=2560,front=2560,top=4096,bottom=4096;} hit;} gMC;
void PlaySoundObject(...){} void SetCaret(...){} void SetNpChar(...){} void DamageMyChar(...){}
int Random(int,int){return 0;}
int GetAttribute(int x,int y){return y==20?65:(y==19&&x==20?tile:0);}
"""
main=r"""
int main(){
 for(int scenario=0;scenario<23;scenario++){
  tile=scenario<6?0:scenario<14?80+scenario-6:scenario<18?128+scenario-14:scenario<22?160+scenario-18:96;
  gMC={};gMC.x=20*8192;gMC.y=19*8192;gMC.flag=8;gMC.equip=scenario==4?1:scenario==5?32:0;
  if(tile>=80&&tile<=87){gMC.y+=(tile<84?5000:-5000);gMC.ym=tile<84?-1200:1200;gMC.flag=0;}
  gKey=0;
  for(int t=0;t<90;t++){
   int k=scenario==0?(t<35?2:0):scenario<6?((t>=3&&t<(scenario==2?7:18)?4:0)|(scenario==3?(t<18?2:1):0)|(scenario>=4&&t>=22&&t<42?(scenario==5?6:4):0)):0;
   gKeyTrg=k&~gKey;gKey=k;ActMyChar_Normal(true);ResetMyCharFlag();HitMyCharMap();
   printf("%d,%d,%d,%d,%d,%d,%d,%d,%d\n",scenario,t,tile,k,gMC.x,gMC.y,gMC.xm,gMC.ym,gMC.flag);
  }
 }
}
"""
out=root/'Doc/验证报告/第九阶段第三批'
out.mkdir(parents=True,exist_ok=True)
with tempfile.TemporaryDirectory() as tmp:
 cpp=Path(tmp)/'trace.cpp'
 cpp.write_text(header+player[player.index('void ActMyChar_Normal('):player.index('void ActMyChar_Stream(')]+hit[hit.index('void ResetMyCharFlag('):hit.index('int JudgeHitMyCharNPC(')]+main)
 subprocess.run(['c++','-std=c++17',str(cpp),'-o',tmp+'/trace'],check=True)
 (out/'CSE2.csv').write_bytes(subprocess.check_output([tmp+'/trace']))
