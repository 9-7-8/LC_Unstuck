"""python -I tools/make_icon.py
Draws release/icon.png (256x256) with code alone: a figure half sunk in a wall, and an arrow lifting it onto a floor."""
import os
from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
K = 4  # drawn 4 times bigger, then shrunk, so the edges are smooth
N = 256 * K
s = lambda *v: [x * K for x in v]
im = Image.new("RGB", (N, N), (13, 16, 20))
d = ImageDraw.Draw(im)
for i in range(0, N, 32 * K):  # a faint grid
    d.line([(i, 0), (i, N)], fill=(24, 30, 37), width=K)
    d.line([(0, i), (N, i)], fill=(24, 30, 37), width=K)

METAL, DARK, ORANGE, FADED = (150, 160, 170), (90, 98, 108), (240, 150, 70), (120, 80, 45)
# a wall block on the left, with a faded figure stuck in it
d.rectangle(s(20, 40, 100, 200), fill=DARK)
for y in range(48, 200, 24):
    d.line(s(20, y, 100, y), fill=(70, 76, 85), width=2 * K)
d.ellipse(s(58, 92, 80, 114), fill=FADED)
d.line(s(69, 114, 69, 146), fill=FADED, width=9 * K)
d.line(s(69, 122, 52, 136), fill=FADED, width=6 * K)
d.line(s(69, 122, 86, 136), fill=FADED, width=6 * K)
d.line(s(69, 146, 58, 172), fill=FADED, width=7 * K)
d.line(s(69, 146, 80, 172), fill=FADED, width=7 * K)
# the floor on the right, with the figure standing on it
d.rectangle(s(130, 196, 236, 208), fill=METAL)
d.rectangle(s(130, 208, 236, 216), fill=DARK)
d.ellipse(s(172, 112, 194, 134), fill=ORANGE)
d.line(s(183, 134, 183, 166), fill=ORANGE, width=9 * K)
d.line(s(183, 142, 166, 156), fill=ORANGE, width=6 * K)
d.line(s(183, 142, 200, 156), fill=ORANGE, width=6 * K)
d.line(s(183, 166, 172, 194), fill=ORANGE, width=7 * K)
d.line(s(183, 166, 194, 194), fill=ORANGE, width=7 * K)
# an arcing arrow from the wall to the floor
d.arc(s(70, 40, 190, 150), start=200, end=330, fill=ORANGE, width=8 * K)
d.polygon(s(176, 60, 196, 74, 172, 84), fill=ORANGE)
os.makedirs(os.path.join(ROOT, "release"), exist_ok=True)
out = os.path.join(ROOT, "release", "icon.png")
im.resize((256, 256), Image.LANCZOS).save(out)
print("saved", out, os.path.getsize(out), "bytes")
