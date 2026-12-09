"""Import the CSE2 stage table and original assets. Requires Pillow."""
import json, re, shutil
from pathlib import Path
from PIL import Image
root = Path(__file__).resolve().parents[2]
src = root / 'CSE2/game_english/data'
out = root / 'newgame/Assets/Resources/CaveStory'
rows = re.findall(r'STAGE_ENTRY\("([^"]*)",\s*"([^"]*)",\s*BACKGROUND_TYPE_(\w+),\s*"([^"]*)",\s*"([^"]*)",\s*"([^"]*)",\s*(\d+),\s*"([^"]*)"', (root/'CSE2/src/Stage.cpp').read_text())
assert len(rows) == 95
for folder in ('Maps', 'Tilesets', 'Backgrounds'):
    (out/folder).mkdir(parents=True, exist_ok=True)
def png(source, dest, transparent):
    im = Image.open(source).convert('RGBA')
    if transparent:
        im.putdata([(r,g,b,0 if (r,g,b)==(0,0,0) else 255) for r,g,b,a in im.getdata()])
    im.save(dest)
stages=[]
for i,(tileset,name,kind,background,npc1,npc2,boss,title) in enumerate(rows):
    stages.append(dict(id=i, map=name, tileset=tileset, background=background, backgroundType=kind, npc1=npc1,npc2=npc2,boss=int(boss),title=title))
    for suffix, target in [('pxm',name),('pxe',name+'_pxe'),('tsc',name+'_tsc')]:
        shutil.copyfile(src/'Stage'/f'{name}.{suffix}',out/'Maps'/f'{target}.bytes')
    shutil.copyfile(src/'Stage'/f'{tileset}.pxa',out/'Tilesets'/f'{tileset}.bytes')
    png(src/'Stage'/f'Prt{tileset}.pbm',out/'Tilesets'/f'{tileset}.png',True)
    png(src/f'{background}.pbm',out/'Backgrounds'/f'{background}.png',background=='bkWater')
png(src/'Caret.pbm',out/'Caret.png',True)
(out/'StageCatalog.json').write_text(json.dumps(dict(stages=stages),ensure_ascii=False,indent=2)+'\n')
print(f'Imported {len(stages)} stages, {len(set(s[0] for s in rows))} tilesets, {len(set(s[3] for s in rows))} backgrounds')

(out/"Npcs").mkdir(exist_ok=True)
shutil.copyfile(src/"npc.tbl",out/"NpcTable.bytes")
for file in (src/"Npc").glob("Npc*.pbm"):
    png(file,out/"Npcs"/(file.stem[3:]+".png"),True)

for name in ("Head", "StageSelect"):
    shutil.copyfile(src/(name+".tsc"),out/(name+".bytes"))
