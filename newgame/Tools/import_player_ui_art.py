"""Import original inventory/teleporter art with its black transparency key (Pillow)."""
from pathlib import Path
from PIL import Image
root = Path(__file__).resolve().parents[2]
for name in ['ArmsImage', 'ItemImage', 'StageImage', 'Face', 'TextBox', 'Fade']:
    im = Image.open(root / 'CSE2/game_english/data' / (name + '.pbm')).convert('RGBA')
    im.putdata([(r, g, b, 0 if (r, g, b) == (0, 0, 0) else 255) for r, g, b, a in im.getdata()])
    im.save(root / 'newgame/Assets/Resources/CaveStory' / (name + '.png'))
