"""Embed the latest Unity assets into an offline map editor."""
import base64, json
from pathlib import Path

repo = Path(__file__).resolve().parents[2]
root = repo/'newgame/Assets/Resources/CaveStory'
def encode(path):
    return base64.b64encode((root/path).read_bytes()).decode()

maps = json.loads((root/'StageCatalog.json').read_text())['stages']
names = {e['key']:e['value'] for e in json.loads((root/'Chinese.json').read_text())['stages']}
images = {'items':encode('Items.png')}
for s in maps:
    name, t, b = s['map'], s['tileset'], s['background']
    s.update(label=names.get(name), raw=encode(f'Maps/{name}.bytes'), attr=encode(f'Tilesets/{t}.bytes'))
    images['t'+t]=encode(f'Tilesets/{t}.png')
    images['b'+b]=encode(f'Backgrounds/{b}.png')
import re, struct
labels = {}
for path in (repo/'CSE2/src').rglob('NpcAct*.cpp'):
    for label,num in re.findall(r'// *([^\n]+)\nvoid ActNpc(\d+)\(',path.read_text(errors='replace')):
        labels[int(num)] = label.strip()
labels.update({0:'空实体',15:'宝箱',16:'存档点',17:'恢复装置',18:'门',27:'死亡陷阱',56:'砂区甲虫',2:'巨兽',21:'宝箱（已开）'})
frames={}
source=(root.parent.parent/'Scripts/CaveStory/Gameplay/OriginalActorBehaviors.cs').read_text()
for num,side,body in re.findall(r'Frame\[\] Frames(\d+)_(\w+)=\{([^}]+)',source):
    rects=[list(map(int,r)) for r in re.findall(r'Frame\((\d+),\s*(\d+),\s*(\d+),\s*(\d+)\)',body)]
    if rects:
        frames.setdefault(int(num),{}).setdefault('R' if 'right' in side.lower() else 'L',rects[:8])
scripts={e['key']:e['value'] for e in json.loads((root/'Chinese.json').read_text())['scripts']}
labels[46]='横纵触发器'
for s in maps:
    s['script']=scripts['Maps/'+s['map']+'_tsc']
    ext=root/'Maps'/(s['map']+'_edits.json')
    if ext.exists(): s['package']=json.loads(ext.read_text())
    s['pxe']=encode('Maps/'+s['map']+'_pxe.bytes')
for p in (root/'Npcs').glob('*.png'):
    images['npc'+p.stem]=encode(p)
images['player']=encode('Player.png')
table=(root/'NpcTable.bytes').read_bytes()
n=len(table)//24
def value(col,i,fmt='H'):
    return struct.unpack_from('<'+fmt,table,col*n+struct.calcsize(fmt)*i)[0]
actors=[dict(name=labels.get(i,'NPC'),bits=value(0,i),hp=value(2,i),damage=value(12,i,'i'),
             sheet=value(4,i,'B'),frames=frames.get(i,{})) for i in range(n)]
import sys
sys.dont_write_bytecode=True
from actor_frames import bind_art
bind_art(root, source, actors, images, encode)
template=Path(__file__).with_name('workshop.html').read_text()
script=Path(__file__).with_name('entities.js').read_text()+'\n'+Path(__file__).with_name('special.js').read_text()
(repo/'Doc/地图编辑器.html').write_text(template.replace('/*ENTITIES*/',script).replace('/*PROJECT_DATA*/',json.dumps([maps,images,actors,scripts['Head']]).replace('</','<\\/')))
