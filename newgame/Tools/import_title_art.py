"""Convert the repository's original title bitmaps, preserving their black color key.
Run from any directory with Python 3 + Pillow. Artwork: Cave Story / Pixel.
"""
from pathlib import Path
from PIL import Image

root = Path(__file__).resolve().parents[2]
out = root / 'newgame/Assets/Resources/CaveStory'
for source, name in [
    ('CSE2/game_english/data/casts.pbm', 'Casts'),
    ('CSE2/game_english/data/Title.pbm', 'Title'),
    ('CSE2/assets/resources/BITMAP/pixel.bmp', 'Pixel'),
]:
    image = Image.open(root / source).convert('RGBA')
    image.putdata([(r, g, b, 0 if (r, g, b) == (0, 0, 0) else 255)
                   for r, g, b, a in image.getdata()])
    image.save(out / (name + '.png'))
