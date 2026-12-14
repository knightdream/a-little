"""Run the project's CSE2 credit reader and scroll logic without a graphics backend."""
from pathlib import Path
import subprocess
import tempfile

root = Path(__file__).resolve().parents[2]
src = (root / 'CSE2/src/Ending.cpp').read_text()
raw = (root / 'CSE2/game_english/data/Credit.tsc').read_bytes()
mid = len(raw)//2
data = bytes((b-(raw[mid] or 7)) % 256 if i != mid else b for i,b in enumerate(raw))
cpp = r'''
#include <cstdio>
#include <cstring>
#define WINDOW_HEIGHT 240
#define MAX_STRIP 16
using MusicID=int; struct RECT {};
bool rescued;
int tick;
bool GetNPCFlag(int flag){return flag==2000 && rescued;}
bool IsShiftJIS(char){return false;} // English Credit.tsc
void ChangeMusic(int n){printf("%d,M,%d\n",tick,n);}
void SetOrganyaFadeout(){printf("%d,F,0\n",tick);}
'''
cpp += src[src.index('enum CREDIT_MODE'):src.index('// Draw casts')]
cpp += src[src.index('void SetStripper'):src.index('// Draw text',src.index('void SetStripper'))]
cpp += r'''
printf("%d,S,%d,%d,[%s]\n",tick,cast,x/512,text);
}
'''
cpp += src[src.index('static int GetScriptNumber'):src.index('// Change illustration')]
cpp += r'''
int main(int argc,char**argv){
    char buffer[65536];
    Credit.size=fread(buffer,1,sizeof buffer,stdin);
    Credit.pData=buffer;
    Credit.mode=CREDIT_MODE_SCROLL_READ;
    rescued=argc>1;
    for(tick=1; tick<20000; ++tick){
        ActionCredit();
        ActionStripper();
        if(Credit.mode==CREDIT_MODE_STOP){
            printf("%d,E,0\n",tick);
            return 0;
        }
    }
    return 1;
}
'''
out = root/'Doc/验证报告/第十阶段第四批/SYS-16'
out.mkdir(parents=True,exist_ok=True)
with tempfile.TemporaryDirectory() as temp:
    exe=Path(temp)/'credit'
    subprocess.run(['c++','-std=c++17','-x','c++','-','-o',str(exe)],input=cpp.encode(),check=True)
    for route in ['normal','true']:
        args=[exe] if route=='normal' else [exe,'1']
        log=subprocess.check_output(args,input=data)
        (out/f'{route}.txt').write_bytes(log)
        print(route,len(log.splitlines()),log.splitlines()[-1])
