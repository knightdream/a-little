"""Build a local CSE2 logic probe. Run before PlayerFrameCheck.Run."""
from pathlib import Path
from tempfile import TemporaryDirectory
import subprocess

here = Path(__file__).resolve().parent
src = here.parents[2]/'CSE2/src'
parts = []
for file, start, end in [
    ('MyChar','MYCHAR gMC;', 'void ShowMyChar'),
    ('MyChar','void ActMyChar_Normal','void AirProcess'),
    ('MyChar','void ActMyChar(BOOL','void GetMyCharPosition'),
    ('MycHit','static void PutlittleStar','void HitMyCharNpChar'),
    ('MycHit','void HitMyCharNpChar',None),
    ('Frame','FRAME gFrame;',None),
    ('NpcAct020','void ActNpc025','void ActNpc026'),
    ('NpcAct180','void ActNpc186','void ActNpc187'),
    ('Shoot','void ShootBullet_Machinegun1','void ShootBullet_Missile'),
    ('NpcAct100','void ActNpc111','void ActNpc113'),
    ('NpcAct140','void ActNpc149','void ActNpc150'),
    ('NpcAct140','void ActNpc157','void ActNpc158'),
    ('NpcAct280','void ActNpc282','void ActNpc283'),
    ('NpcAct140','void ActNpc150','void ActNpc151'),
    ('NpcAct340','void ActNpc352','void ActNpc353'),
    ('NpcAct340','void ActNpc355','void ActNpc356'),
    ('NpChar','void SetNpCharActionNo','void BackStepMyChar'),
    ('MycParam','ARMS_LEVEL gArmsLevelTable','void ZeroExpMyChar'),
    ('MycParam','void PutArmsEnergy','void PutActiveArmsList'),
    ('ValueView','VALUEVIEW gVV','void PutValueView'),
]:
    s = (src/(file+'.cpp')).read_text()
    i = s.index(start)
    parts.append(s[i:s.index(end,i) if end else None])
with TemporaryDirectory() as tmp:
    test = Path(tmp)/'probe.cpp'
    test.write_text((here/'probe.cpp.in').read_text().replace('// FUNCTIONS', '\n'.join(parts)))
    exe = Path(tmp)/'probe'
    subprocess.run(['c++','-std=c++17','-I',src,test,'-o',exe],check=True)
    for name,args in [('reference', []), ('terrain', ['terrain'])]:
        data = subprocess.check_output([exe, *args])
        (here/(name+'.csv')).write_bytes(data)
