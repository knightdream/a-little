"""Build representative editor frames from the runtime actor definitions."""
import json
import re
from PIL import Image

def bind_art(root, source, actors, images, encode):
    catalog=json.loads((root/'ActorSheets.json').read_text())
    sheets=catalog['sheets']
    assert len(sheets)==len(actors)
    keys={'Items':'items','Player':'player'}
    for sheet in sorted(set(sheets)):
        key=keys.get(sheet,sheet.replace('Npcs/','npc').replace('Tilesets/','t'))
        keys[sheet]=key
        if key not in images:
            images[key]=encode(sheet+'.png')
    parts=dict((int(i),body) for i,body in re.findall(r'private void Act(\d+)\(\)(.*?)(?=private void Act|\Z)',source,re.S))
    def rects(body):
        return [[int(x,0) for x in rect] for rect in re.findall(r'Frame\((\w+),\s*(\w+),\s*(\w+),\s*(\w+)\)',body) if all(re.fullmatch(r'0x[\da-fA-F]+|\d+',x) for x in rect)]
    shared={k:rects(body) for k,body in re.findall(r'grcKit([LR])=\{([^}]+)',source)}
    manual={30:[48,0,64,16],37:[192,16,208,32],59:[224,16,240,40],62:[272,192,296,208],
            64:[0,0,16,16],65:[32,32,48,48],76:[0,0,16,16],119:[248,184,272,200],271:[0,64,32,96]}
    for i in (64,65):
        x,y,_,_=manual[i]
        actors[i]['frames']={k:[[x+j*16,y+dy,x+j*16+16,y+dy+16] for j in range(3)] for k,dy in [('L',0),('R',16)]}
    textures={name:Image.open(root/(name+'.png')).convert('RGBA') for name in set(sheets)}
    for i,(actor,name) in enumerate(zip(actors,sheets)):
        actor['linked']=i in catalog['dependent'] or i in (283,284)
        actor['art']=keys[name]
        frames=actor['frames']
        if i in (153,154,155):frames=shared
        if not frames:frames={'L':[manual[i]] if i in manual else rects(parts.get(i,''))}
        if i==239:actor['altArt']=keys[catalog['alternate'][0]];frames={'L':frames['L'][:1],'R':frames['L'][1:]}
        actor['frames']={}
        for side,items in frames.items():
            tex=textures[catalog['alternate'][0] if i==239 and side=='R' else name]
            valid=[r for r in items if 0<=r[0]<r[2]<=tex.width and 0<=r[1]<r[3]<=tex.height and tex.crop(r).getchannel('A').getbbox()]
            if valid:actor['frames'][side]=valid
