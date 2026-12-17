"""Compile the local CSE2 shot loop and isolate static counters per scenario."""
from pathlib import Path
import subprocess
import tempfile

here = Path(__file__).resolve().parent
src = here.parents[2]/'CSE2/src'
def extract(file, first, end=None):
    s = (src/(file+'.cpp')).read_text()
    i = s.index(first)
    return s[i:s.index(end,i) if end else None]

parts = [
    extract('ArmsItem','BOOL UseArmsEnergy','void FullArmsEnergy'),
    extract('MycParam','ARMS_LEVEL gArmsLevelTable','void AddLifeMyChar'),
    extract('Bullet','BULLET gBul[','void PutBullet'),
    extract('Bullet','BULLET_TABLE gBulTbl','BOOL IsActiveSomeBullet'),
    extract('BulHit','static void Vanish'),
    extract('NpcHit','void HitNpCharBullet'),
    extract('Shoot','static int empty;'),
]
with tempfile.TemporaryDirectory() as tmp:
    test = Path(tmp)/'weapons.cpp'
    test.write_text((here/'weapons.cpp.in').read_text().replace('// FUNCTIONS','\n'.join(parts)))
    exe = Path(tmp)/'weapons'
    subprocess.run(['c++','-std=c++17','-I',src,test,'-o',exe],check=True)
    data = b''.join(subprocess.check_output([exe,str(weapon),str(level)])
                    for weapon in (1,2,3,4,5,7,9,10,12,13) for level in (1,2,3))
    (here/'weapons.csv').write_bytes(data)
