"""Run from any folder with Python and Pillow. Does not modify the Unity project."""
import json
from pathlib import Path
from PIL import Image

root = Path(__file__).resolve().parents[2]
assets = root/'newgame/Assets/Resources/CaveStory'
html = (root/'Doc/地图编辑器.html').read_text()
(maps, images, actors, _), _ = json.JSONDecoder().raw_decode(html.split('const [maps,images,types,headScript]=',1)[1])
catalog = json.loads((assets/'ActorSheets.json').read_text())
assert len(actors) == len(catalog['sheets']) == (assets/'NpcTable.bytes').stat().st_size//24
assert len(maps)==95
count=0
invisible=[]
for i,(a,path) in enumerate(zip(actors,catalog['sheets'])):
    assert a['art'] in images
    if not a['frames']:
        invisible.append(i)
        assert not a['damage'] or i==354, (i,'missing enemy preview')
    for side,frames in a['frames'].items():
        name=catalog['alternate'][0] if i==239 and side=='R' else path
        with Image.open(assets/(name+'.png')) as src:
            for x,y,r,b in frames:
                assert 0<=x<r<=src.width and 0<=y<b<=src.height, (i,name,x,y,r,b)
                assert src.crop((x,y,r,b)).convert('RGBA').getchannel('A').getbbox(), (i,name,'empty')
                count+=1
for part in catalog['standalone']:
    assert part['left'] in actors[part['type']]['frames'].get('L',actors[part['type']]['frames'].get('R'))
print(f'{len(actors)} types, {count} nonempty preview frames, {len(invisible)} without individual preview')
print('Marker IDs',invisible)
