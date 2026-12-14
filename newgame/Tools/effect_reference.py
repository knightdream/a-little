"""Execute local CSE2 fade/flash routines with a 320 x 240 headless draw stub."""
from pathlib import Path
import subprocess, tempfile, re

root = Path(__file__).resolve().parents[2]
src = root/'CSE2/src'
cpp = '''
#include <cstdio>
#include <cstring>
#define BOOL int
#define TRUE 1
#define FALSE 0
#define WINDOW_WIDTH 320
#define WINDOW_HEIGHT 240
#define RGB(r,g,b) 0
#define GetCortBoxColor(x) 0
struct RECT { int left,top,right,bottom; };
'''
for name in ('Fade.h','Fade.cpp','Flash.h','Flash.cpp'):
    text = re.sub(r'^#(?:include|pragma).*','',(src/name).read_text(),flags=re.M)
    cpp += re.sub(r'void Put(?:Fade|Flash)\(void\).*?\n\}', '', text, flags=re.S)
cpp += r'''
int main(){
    for(int mode=1;mode<=2;mode++)for(int d=0;d<5;d++){
        if(mode==1)StartFadeIn(d);else StartFadeOut(d);
        for(int i=0;i<38;i++){
            printf("F,%d,%d,%d,%d,%d,",mode,d,i,gFade.mode,gFade.bMask);
            for(auto &row:gFade.ani_no)for(int value:row)printf("%x",value);
            puts("");
            ProcFade();
        }
    }
    for(int mode=1;mode<=2;mode++){
        SetFlash(177*512+32,105*512+160,(FlashMode)mode);
        for(int i=1;i<=120;i++){
            ActFlash(17*512,15*512);
            printf("L,%d,%d,%d,%d,%d,%d,%d\n",mode,i,flash.flag,flash.rect1.left,flash.rect1.right,flash.rect2.top,flash.rect2.bottom);
        }
    }
}
'''
with tempfile.TemporaryDirectory() as temp:
    exe=Path(temp)/'fx'
    subprocess.run(['c++','-std=c++17','-x','c++','-','-o',str(exe)],input=cpp.encode(),check=True)
    output = root/'Doc/验证报告/第十阶段第四批/SYS-15'
    output.mkdir(parents=True,exist_ok=True)
    (output/'CSE2.csv').write_bytes(subprocess.check_output([exe]))
