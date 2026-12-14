"""Pack local Organya scores, wave table and CSE2 PixTone samples for Unity."""
from pathlib import Path
import re, struct, subprocess, tempfile

root = Path(__file__).resolve().parents[2]
src = root/'CSE2/src'
data = root/'CSE2/assets/resources'
def source(name):
    return (src/name).read_text()
generic = source('GenericLoad.cpp')
names = re.findall('"([A-Z0-9]+)"',source('Stage.cpp').split('gMusicTable[] = {')[1].split('};')[0])
org = {f.stem.upper():f for f in (data/'ORG').glob('*.org')}
org.update(LASTBT3=org['LASTBTL3'], BDOWN=org['BREAKDOWN'])
assert len(names)==42
# Use the same synthesis and saturation code as the reference, replacing its output device.
cpp = '''
#include <cstdio>
#include <cstdlib>
#include <cmath>
#include <cstring>
#define BOOL int
#define TRUE 1
#define ATTRIBUTE_HOT
#define audio_backend_initialised true
''' + source('PixTone.h').split('#include "WindowsWrapper.h"')[1]
cpp += source('Random.cpp').split('#include "Random.h"')[1]
cpp += source('PixTone.cpp').split('#include "Random.h"')[1]
cpp += generic[generic.index('const PIXTONEPARAMETER'):generic.index('BOOL LoadGenericData')]
sound = source('Sound.cpp')
cpp += sound[sound.index('int MakePixToneObject'):sound.index('lpSECONDARYBUFFER[no] = AudioBackend_CreateSound',sound.index('int MakePixToneObject'))]
cpp += '''
    fwrite(&no,4,1,stdout);
    fwrite(&sample_count,4,1,stdout);
    fwrite(mixed_pcm_buffer,1,sample_count,stdout);
    free(pcm_buffer);
    free(mixed_pcm_buffer);
    return sample_count;
}
int main(){
'''
calls = re.findall(r'MakePixToneObject\(&gPtpTable.*?;',generic)
cpp += '\n'.join(calls)+'\n}'
with tempfile.TemporaryDirectory() as temp:
    tool = Path(temp)/'pix'
    subprocess.run(['c++','-std=c++17','-x','c++','-','-o',str(tool)],input=cpp.encode(),check=True)
    effects = subprocess.check_output([tool])
pack = bytearray((data/'WAVE/Wave.dat').read_bytes())
pack += struct.pack('<i',len(calls))+effects+struct.pack('<i',len(names))
for name in names:
    raw = org[name].read_bytes()
    pack += struct.pack('<i',len(raw))+raw
(root/'newgame/Assets/Resources/CaveStory/AudioBank.bytes').write_bytes(pack)
print(len(names),len(calls),len(pack))
