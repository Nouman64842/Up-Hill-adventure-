"""Draws every original sprite of Hill Climb Mini Adventure with Pillow.
Run:  python Tools/generate_art.py   (writes into Assets/Sprites and Assets/UI)"""
import math, os, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets")
S = 4  # super-sampling factor, gives smooth edges
INK = (34, 48, 79, 255)
ORANGE, YELLOW, GREEN = (255, 138, 31), (255, 201, 51), (69, 198, 90)
RED, BLUE, CREAM = (242, 84, 91), (61, 153, 245), (255, 246, 224)

def mix(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
def dark(c, t=.25): return mix(c, (20, 24, 60), t)
def light(c, t=.3): return mix(c, (255, 255, 255), t)

class Art:
    """Small wrapper so shapes are written in final pixels."""
    def __init__(s, w, h, bg=(0, 0, 0, 0)):
        s.w, s.h = w, h
        s.im = Image.new("RGBA", (w * S, h * S), bg); s.d = ImageDraw.Draw(s.im)
    def k(s, p): return [tuple(v * S for v in q) for q in p]
    def poly(s, p, c, o=None, w=0):
        s.d.polygon(s.k(p), fill=c)
        if o: s.line(p + [p[0]], o, w)
    def line(s, p, c, w):
        s.d.line(s.k(p), fill=c, width=int(w * S), joint="curve")
        for x, y in p: s.circ(x, y, w / 2, c)
    def circ(s, x, y, r, c, o=None, w=0):
        if o: s.d.ellipse([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], fill=o); r -= w
        s.d.ellipse([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], fill=c)
    def ell(s, x0, y0, x1, y1, c): s.d.ellipse([x0 * S, y0 * S, x1 * S, y1 * S], fill=c)
    def rr(s, x0, y0, x1, y1, r, c, o=None, w=0):
        if o:
            s.d.rounded_rectangle([x0 * S, y0 * S, x1 * S, y1 * S], r * S, fill=o)
            x0 += w; y0 += w; x1 -= w; y1 -= w; r = max(r - w, 1)
        s.d.rounded_rectangle([x0 * S, y0 * S, x1 * S, y1 * S], r * S, fill=c)
    def out(s): return s.im.resize((s.w, s.h), Image.LANCZOS)
    def save(s, path): save(s.out(), path)

def save(im, path):
    p = os.path.join(ROOT, path); os.makedirs(os.path.dirname(p), exist_ok=True); im.save(p); print(path)

def curve(pts, n=14):
    """Closed Catmull-Rom curve for soft cartoon outlines."""
    r, N = [], len(pts)
    for i in range(N):
        a, b, c, d = pts[i - 1], pts[i], pts[(i + 1) % N], pts[(i + 2) % N]
        for j in range(n):
            t = j / n
            r.append(tuple(.5 * (2 * b[k] + (c[k] - a[k]) * t + (2 * a[k] - 5 * b[k] + 4 * c[k] - d[k]) * t * t
                     + (3 * b[k] - a[k] - 3 * c[k] + d[k]) * t ** 3) for k in (0, 1)))
    return r

# ------------------------------------------------------------------ vehicle
def jeep_body():
    a = Art(660, 330); O = 9
    # spare wheel and roll bar
    a.rr(8, 130, 62, 232, 22, (58, 66, 92), INK, O)
    a.line([(128, 150), (150, 28), (250, 28)], INK, 26); a.line([(128, 150), (150, 28), (250, 28)], (120, 134, 170), 10)
    a.line([(250, 28), (262, 140)], INK, 22); a.line([(250, 28), (262, 140)], (120, 134, 170), 8)
    # windscreen
    a.poly([(392, 150), (436, 150), (398, 48), (366, 52)], (172, 228, 250), INK, O)
    a.line([(392, 66), (414, 130)], (240, 252, 255), 6)
    # main tub
    body = [(48, 138), (120, 130), (268, 132), (290, 176), (372, 176), (392, 138), (574, 148), (622, 168), (636, 232),
            (616, 268), (70, 268), (44, 240)]
    a.poly(body, RED, INK, O)
    a.poly([(52, 212), (630, 212), (632, 234), (614, 262), (72, 262), (50, 238)], dark(RED, .28))
    a.poly([(400, 146), (572, 155), (606, 168), (402, 164)], light(RED, .4))
    a.poly([(58, 144), (122, 137), (262, 138), (268, 150), (58, 156)], light(RED, .4))
    a.rr(54, 190, 630, 205, 6, YELLOW)
    # door, vents, lamps, bumper
    a.line([(282, 180), (282, 256), (380, 256), (388, 180)], dark(RED, .55), 5)
    a.rr(338, 216, 370, 225, 4, CREAM)
    for x in (448, 474, 500): a.line([(x, 176), (x - 4, 184)], dark(RED, .5), 6)
    a.rr(594, 172, 634, 208, 14, (255, 238, 150), INK, 6)
    a.rr(40, 172, 60, 206, 8, (255, 120, 90), INK, 5)
    a.rr(596, 240, 656, 272, 13, (150, 162, 190), INK, 7)
    a.rr(14, 242, 74, 272, 13, (150, 162, 190), INK, 7)
    # wheel arches (wheels sit in front of these)
    for cx in (142, 512):
        a.circ(cx, 284, 82, INK); a.circ(cx, 284, 72, (44, 50, 74))
    im = a.out(); px = np.array(im); px[290:, :, 3] = 0   # trim arches below the chassis
    save(Image.fromarray(px), "Sprites/Vehicle/JeepBody.png")

def wheel():
    a = Art(200, 200); c = 100
    for i in range(16):
        t = i * math.tau / 16
        a.circ(c + 86 * math.cos(t), c + 86 * math.sin(t), 13, INK)
    a.circ(c, c, 90, (50, 56, 80), INK, 5); a.circ(c, c, 72, (70, 78, 106)); a.circ(c, c, 58, (226, 232, 244), INK, 6)
    for i in range(5):
        t = i * math.tau / 5 - math.pi / 2
        a.circ(c + 31 * math.cos(t), c + 31 * math.sin(t), 11, (120, 134, 170), INK, 3)
    a.circ(c, c, 15, YELLOW, INK, 5)
    a.line([(c - 62, c - 30), (c - 46, c - 50)], (110, 120, 150), 6)
    a.save("Sprites/Vehicle/Wheel.png")

def driver():
    a = Art(200, 260); O = 8
    a.poly(curve([(48, 250), (44, 190), (80, 160), (128, 164), (148, 200), (146, 250)]), BLUE, INK, O)
    a.line([(112, 196), (150, 222), (182, 212)], INK, 32); a.line([(112, 196), (150, 222), (182, 212)], light(BLUE, .15), 17)
    a.circ(184, 210, 14, (255, 211, 170), INK, 6)
    a.circ(100, 92, 68, (255, 211, 170), INK, O)
    a.d.pieslice([26 * S, 14 * S, 174 * S, 166 * S], 170, 345, fill=INK)
    a.d.pieslice([34 * S, 22 * S, 166 * S, 158 * S], 170, 345, fill=YELLOW)
    a.poly([(94, 16), (116, 18), (120, 84), (92, 84)], ORANGE)
    a.line([(40, 84), (170, 74)], INK, 9)
    a.rr(104, 74, 172, 108, 15, (150, 226, 250), INK, 7); a.line([(122, 84), (134, 84)], (255, 255, 255), 6)
    a.line([(118, 126), (136, 131), (152, 122)], INK, 6); a.circ(96, 122, 9, (255, 170, 150))
    a.save("Sprites/Vehicle/Driver.png")

# ------------------------------------------------------------------ items
def coin():
    a = Art(160, 160); a.circ(80, 80, 74, (240, 160, 20), INK, 8); a.circ(80, 78, 58, YELLOW); a.circ(80, 80, 46, (248, 180, 30))
    star = [(80 + (33 if i % 2 == 0 else 14) * math.sin(i * math.pi / 5), 82 - (33 if i % 2 == 0 else 14) * math.cos(i * math.pi / 5)) for i in range(10)]
    a.poly(star, (255, 240, 160)); a.line([(38, 56), (50, 40)], (255, 252, 220), 9); a.save("Sprites/Items/Coin.png")

def fuel_can(path="Sprites/Items/FuelCan.png"):
    a = Art(180, 200); O = 8
    a.line([(52, 52), (58, 22), (112, 22), (118, 52)], INK, 26); a.line([(52, 52), (58, 22), (112, 22), (118, 52)], dark(RED, .25), 10)
    a.poly([(116, 56), (140, 26), (164, 42), (146, 70)], YELLOW, INK, O)
    a.rr(16, 46, 156, 190, 24, RED, INK, O); a.rr(26, 150, 146, 182, 14, dark(RED, .25)); a.rr(30, 60, 46, 138, 8, light(RED, .45))
    drop = curve([(90, 74), (116, 118), (110, 148), (90, 156), (70, 148), (64, 118)]); a.poly(drop, CREAM, INK, 6)
    a.save(path)

def rock():
    a = Art(240, 170); p = [(14, 160), (24, 92), (66, 40), (124, 18), (178, 46), (218, 104), (228, 160)]
    a.poly(p, (142, 152, 178), INK, 9); a.poly([(30, 152), (34, 96), (72, 50), (122, 28), (104, 78), (64, 104)], (184, 194, 214))
    a.poly([(150, 154), (170, 96), (206, 108), (218, 152)], (108, 118, 148)); a.line([(120, 92), (134, 114), (126, 134)], INK, 5)
    a.save("Sprites/Items/Rock.png")

def crate():
    a = Art(160, 160); W = (222, 158, 84); a.rr(6, 6, 154, 154, 12, W, INK, 8)
    for y in (46, 80, 114): a.line([(18, y), (142, y)], dark(W, .3), 4)
    a.line([(26, 26), (134, 134)], INK, 28); a.line([(26, 26), (134, 134)], light(W, .2), 15)
    for q in ([14, 14, 146, 34], [14, 126, 146, 146], [14, 14, 34, 146], [126, 14, 146, 146]): a.rr(*q, 5, light(W, .12), dark(W, .5), 3)
    for x in (24, 136):
        for y in (24, 136): a.circ(x, y, 4, INK)
    a.save("Sprites/Items/Crate.png")

def finish():
    a = Art(60, 520); a.rr(18, 10, 42, 518, 10, CREAM, INK, 6)
    for y in range(40, 510, 80): a.rr(24, y, 36, y + 38, 2, RED)
    a.circ(30, 18, 16, YELLOW, INK, 6); a.save("Sprites/Items/FinishPole.png")
    a = Art(340, 210); top, bot = [], []
    for i in range(33):
        x = 6 + i * 10.2; y = 14 * math.sin(i / 32 * math.tau); top.append((x, 24 + y)); bot.append((x, 184 + y))
    a.poly(top + bot[::-1], (255, 255, 255))
    for cx in range(8):
        for cy in range(4):
            if (cx + cy) % 2 == 0:
                i0, i1 = cx * 4, cx * 4 + 4
                a.poly([(p[0], p[1] + cy * 40) for p in top[i0:i1 + 1]] + [(p[0], p[1] + cy * 40 + 40) for p in top[i0:i1 + 1]][::-1], INK)
    a.line(top + bot[::-1] + [top[0]], INK, 8); a.save("Sprites/Items/FinishFlag.png")

def scenery():
    def tree(name, leaf, snow=False):
        a = Art(260, 360); a.poly([(112, 356), (118, 220), (144, 220), (152, 356)], (150, 98, 62), INK, 8)
        a.poly(curve([(130, 14), (200, 44), (240, 120), (224, 200), (150, 244), (70, 238), (20, 180), (26, 100), (70, 40)]), leaf, INK, 8)
        a.poly(curve([(110, 34), (160, 44), (150, 90), (90, 120), (52, 150), (46, 100)]), light(leaf, .28))
        for x, y in ((170, 150), (130, 190), (196, 110)): a.circ(x, y, 9, dark(leaf, .18))
        a.save(f"Sprites/Scenery/{name}.png")
    tree("TreeRound", (84, 190, 84))
    a = Art(240, 400); a.rr(102, 320, 138, 398, 8, (140, 92, 62), INK, 8); G = (44, 134, 116)
    for y, w in ((350, 108), (262, 88), (176, 66)):
        a.poly([(120, y - 150), (120 + w, y), (120 - w, y)], G, INK, 8)
        a.poly([(120, y - 138), (120 + w * .42, y - 78), (126, y - 92), (104, y - 72), (120 - w * .42, y - 78)], (248, 252, 255))
    a.save("Sprites/Scenery/PineSnow.png")
    a = Art(220, 320); C = (96, 178, 102)
    for p, w in (([(110, 306), (110, 50)], 64), ([(112, 210), (44, 200), (44, 130)], 42), ([(110, 170), (176, 164), (176, 92)], 42)):
        a.line(p, INK, w)
    for p, w in (([(110, 300), (110, 50)], 46), ([(112, 210), (44, 200), (44, 130)], 25), ([(110, 170), (176, 164), (176, 92)], 25)):
        a.line(p, C, w)
    for x, ys in ((100, range(50, 290, 34)), (120, range(66, 290, 34))):
        for y in ys: a.line([(x, y), (x, y + 10)], light(C, .5), 4)
    a.circ(110, 22, 13, (255, 120, 150), INK, 5); a.save("Sprites/Scenery/Cactus.png")
    a = Art(240, 120); a.poly(curve([(12, 116), (20, 62), (66, 52), (104, 14), (158, 30), (184, 60), (226, 78), (230, 116)]), (106, 206, 92), INK, 7)
    a.poly(curve([(60, 70), (100, 30), (140, 40), (110, 64)]), (164, 230, 130))
    for x, y in ((60, 92), (126, 80), (184, 94)): a.circ(x, y, 9, (255, 130, 160), INK, 3); a.circ(x, y, 3, YELLOW)
    a.save("Sprites/Scenery/Bush.png")
    a = Art(220, 240); a.rr(98, 90, 122, 238, 5, (176, 120, 74), INK, 7); a.poly([(14, 26), (160, 26), (206, 66), (160, 106), (14, 106)], (236, 176, 100), INK, 8)
    a.line([(50, 66), (140, 66)], INK, 11); a.line([(116, 44), (142, 66), (116, 88)], INK, 11); a.save("Sprites/Scenery/ArrowSign.png")
    a = Art(340, 150)
    for x, y, r in ((80, 92, 46), (140, 64, 56), (210, 74, 50), (268, 98, 38)): a.circ(x, y, r, (255, 255, 255, 255))
    a.rr(40, 90, 300, 138, 24, (255, 255, 255, 255)); a.rr(60, 122, 284, 138, 8, (222, 238, 250)); a.save("Sprites/Backgrounds/Cloud.png")
    a = Art(64, 64); a.circ(32, 32, 24, (255, 255, 255, 255)); im = a.out().filter(ImageFilter.GaussianBlur(4)); save(im, "Sprites/Items/Dust.png")

# ------------------------------------------------------------------ backgrounds
THEMES = {
    "Meadow":   dict(sky=((86, 190, 246), (206, 240, 252)), sun=(255, 236, 140), far=(128, 200, 206), near=(122, 208, 124), grass=(104, 204, 78), soil=(178, 118, 74)),
    "Desert":   dict(sky=((255, 150, 92), (255, 226, 160)), sun=(255, 246, 200), far=(226, 128, 106), near=(236, 168, 96), grass=(246, 196, 92), soil=(202, 116, 70)),
    "Mountain": dict(sky=((96, 128, 220), (214, 226, 252)), sun=(255, 252, 232), far=(146, 164, 218), near=(116, 148, 196), grass=(240, 248, 255), soil=(104, 110, 146)),
}
def ridge(w, base, waves, seed):
    """Height line that repeats seamlessly after w pixels."""
    rnd = random.Random(seed); ph = [rnd.random() * math.tau for _ in waves]
    return [base + sum(amp * math.sin(math.tau * n * x / w + ph[i]) for i, (n, amp) in enumerate(waves)) for x in range(0, w + 8, 8)]

def sky(t, w=1024, h=1024):
    a, b = np.array(t["sky"][0], float), np.array(t["sky"][1], float)
    y = np.linspace(0, 1, h)[:, None] ** .9; px = np.repeat((a + (b - a) * y)[:, None, :], w, 1)
    return Image.fromarray(px.astype("uint8")).convert("RGBA")

def peaks(a, w, h, col, seed, snow):
    rnd = random.Random(seed); n = 6
    for i in range(n):
        cx = (i + .5) * w / n + rnd.uniform(-50, 50); top = rnd.uniform(40, 170); half = rnd.uniform(170, 240)
        for off in (-w, 0, w):
            x = cx + off; c = mix(col, (255, 255, 255), rnd.uniform(0, .01) + (i % 2) * .12)
            a.poly([(x - half, h), (x, top), (x + half, h)], c); a.poly([(x, top), (x + half, h), (x + half * .25, h)], dark(c, .12))
            if snow:
                q = .3; a.poly([(x, top), (x + half * q, top + (h - top) * q), (x + half * .1, top + (h - top) * .22), (x - half * .06, top + (h - top) * .32),
                        (x - half * q, top + (h - top) * q)], (250, 252, 255))

def mesas(a, w, h, col, seed):
    rnd = random.Random(seed)
    for i in range(5):
        cx = (i + .5) * w / 5 + rnd.uniform(-30, 30); top = rnd.uniform(90, 240); half = rnd.uniform(90, 150)
        for x in (cx - w, cx, cx + w):
            c = light(col, (i % 2) * .14); a.poly([(x - half * 1.4, h), (x - half, top + 14), (x - half + 14, top), (x + half - 14, top), (x + half, top + 14), (x + half * 1.4, h)], c)
            a.poly([(x - half * 1.06, top + 50), (x + half * 1.06, top + 50), (x + half * 1.1, top + 78), (x - half * 1.1, top + 78)], light(c, .22))
            a.poly([(x + half * .5, top), (x + half - 14, top), (x + half, top + 14), (x + half * 1.4, h), (x + half * .7, h)], dark(c, .1))

def backgrounds():
    W, H = 2048, 512
    for name, t in THEMES.items():
        sky(t, 64, 512).save(os.path.join(ROOT, "Sprites/Backgrounds", f"{name}_Sky.png"))
        far = Art(W, H)
        if name == "Desert": mesas(far, W, H, t["far"], 4)
        else: peaks(far, W, H, t["far"], 7 if name == "Meadow" else 12, True)
        far.save(f"Sprites/Backgrounds/{name}_Far.png")
        near = Art(W, H); r = ridge(W, 250, [(2, 46), (5, 26), (9, 8)], 3)
        near.poly([(i * 8, y) for i, y in enumerate(r)] + [(W, H), (0, H)], light(t["near"], .18))
        r = ridge(W, 340, [(3, 38), (7, 16)], 9); near.poly([(i * 8, y) for i, y in enumerate(r)] + [(W, H), (0, H)], t["near"])
        rnd = random.Random(5)
        for i in range(26):
            x = 40 + i * 76 + rnd.uniform(-20, 20); y = r[int(x / 8) % len(r)] + 10; s = rnd.uniform(.7, 1.25); c = dark(t["near"], .16)
            if name == "Meadow": near.rr(x - 4, y - 30 * s, x + 4, y + 8, 2, dark(c, .2)); near.circ(x, y - 44 * s, 24 * s, c); near.circ(x - 7 * s, y - 50 * s, 11 * s, light(c, .18))
            elif name == "Desert": near.line([(x, y + 6), (x, y - 44 * s)], c, 11 * s); near.line([(x, y - 14), (x + 17 * s, y - 16), (x + 17 * s, y - 32 * s)], c, 7 * s)
            else:
                for k in range(3): near.poly([(x, y - (84 - k * 20) * s), (x + (13 + k * 6) * s, y - (48 - k * 24) * s), (x - (13 + k * 6) * s, y - (48 - k * 24) * s)], c)
        near.save(f"Sprites/Backgrounds/{name}_Near.png")
        terrain_textures(name, t)
    a = Art(300, 300); a.circ(150, 150, 140, (255, 255, 255, 50)); im = Image.new("RGBA", (300, 300))
    for r, al in ((145, 40), (115, 70)):
        b = Art(300, 300); b.circ(150, 150, r, (255, 244, 190, al)); im.alpha_composite(b.out())
    b = Art(300, 300); b.circ(150, 150, 84, (255, 240, 160)); im.alpha_composite(b.out()); save(im, "Sprites/Backgrounds/Sun.png")

def terrain_textures(name, t):
    a = Art(256, 256, t["soil"] + (255,)); rnd = random.Random(2)
    for i in range(16):
        x, y, r = rnd.uniform(0, 256), rnd.uniform(0, 256), rnd.uniform(5, 14); c = dark(t["soil"], .14) if i % 2 else light(t["soil"], .12)
        for ox in (-256, 0, 256):
            for oy in (-256, 0, 256): a.ell(x + ox - r * 1.4, y + oy - r, x + ox + r * 1.4, y + oy + r, c)
    a.save(f"Sprites/Terrain/{name}_Soil.png")
    g = t["grass"]; a = Art(256, 96)   # top of image = surface
    edge = [62 + 10 * math.sin(math.tau * 4 * x / 256) + 6 * math.sin(math.tau * 7 * x / 256 + 1) for x in range(0, 260, 4)]
    a.poly([(0, 0), (256, 0)] + [(i * 4, e + 9) for i, e in enumerate(edge)][::-1], dark(t["soil"], .38))
    a.poly([(0, 0), (256, 0)] + [(i * 4, e) for i, e in enumerate(edge)][::-1], dark(g, .16) if name != "Mountain" else (186, 208, 240))
    a.poly([(0, 0), (256, 0)] + [(i * 4, e - 22) for i, e in enumerate(edge)][::-1], g)
    a.d.rectangle([0, 0, 256 * S, 7 * S], fill=INK); a.d.rectangle([0, 7 * S, 256 * S, 15 * S], fill=light(g, .45) + (255,))
    a.save(f"Sprites/Terrain/{name}_Grass.png")

# ------------------------------------------------------------------ UI
def button(name, col, w=240, h=120, r=34):
    a = Art(w, h); a.rr(2, 8, w - 2, h - 1, r, (20, 28, 60, 70)); a.rr(2, 2, w - 2, h - 8, r, INK)
    a.rr(9, 9, w - 9, h - 14, r - 7, dark(col, .3)); a.rr(9, 9, w - 9, h - 26, r - 7, col); a.rr(17, 14, w - 17, 14 + (h - 40) * .36, 14, light(col, .28))
    a.save(f"UI/Button{name}.png")

def ui():
    for n, c in (("Orange", ORANGE), ("Green", GREEN), ("Blue", BLUE), ("Red", RED)): button(n, c)
    a = Art(200, 200); a.rr(2, 10, 198, 199, 42, (20, 28, 60, 80)); a.rr(2, 2, 198, 192, 42, INK); a.rr(10, 10, 190, 184, 35, (255, 255, 255)); a.rr(18, 18, 182, 176, 28, CREAM); a.save("UI/Panel.png")
    a = Art(120, 120); a.rr(0, 0, 120, 120, 36, (255, 255, 255, 255)); a.save("UI/RoundedWhite.png")
    a = Art(120, 120); a.rr(0, 0, 120, 120, 40, (28, 40, 72, 205)); a.save("UI/HudPill.png")
    a = Art(400, 120); R = ORANGE  # ribbon for titles
    a.poly([(4, 34), (70, 34), (70, 116), (4, 116), (30, 75)], dark(R, .3), INK, 7); a.poly([(396, 34), (330, 34), (330, 116), (396, 116), (370, 75)], dark(R, .3), INK, 7)
    a.rr(44, 4, 356, 98, 16, R, INK, 7); a.rr(54, 14, 346, 34, 8, light(R, .3)); a.save("UI/Ribbon.png")
    def star(name, c, hi):
        a = Art(200, 200); pts = [(100 + (88 if i % 2 == 0 else 44) * math.sin(i * math.pi / 5), 108 - (88 if i % 2 == 0 else 44) * math.cos(i * math.pi / 5)) for i in range(10)]
        a.poly(pts, c, INK, 13); a.poly([(100 + (p[0] - 100) * .62, 100 + (p[1] - 108) * .62) for p in pts], hi); a.save(f"UI/{name}.png")
    star("StarFull", YELLOW, (255, 226, 120)); star("StarEmpty", (120, 134, 170), (142, 156, 190))
    W = (255, 255, 255, 255)
    def icon(name, f): a = Art(128, 128); f(a); a.save(f"UI/Icon{name}.png")
    icon("Pause", lambda a: (a.rr(28, 22, 54, 106, 9, W), a.rr(74, 22, 100, 106, 9, W)))
    icon("Play", lambda a: (a.poly([(40, 26), (102, 64), (40, 102)], W), a.line([(40, 26), (102, 64), (40, 102), (40, 26)], W, 12)))
    icon("Home", lambda a: (a.line([(18, 62), (64, 22), (110, 62)], W, 14), a.poly([(32, 60), (64, 34), (96, 60), (96, 106), (32, 106)], W), a.rr(53, 74, 75, 107, 5, (0, 0, 0, 0))))
    def retry(a):
        a.d.arc([24 * S, 24 * S, 104 * S, 104 * S], 300, 220, fill=W, width=14 * S); a.poly([(76, 8), (112, 34), (74, 54)], W)
    icon("Retry", retry)
    def lock(a):
        a.d.arc([36 * S, 14 * S, 92 * S, 78 * S], 180, 360, fill=W, width=12 * S); a.rr(36, 44, 48, 64, 1, W); a.rr(80, 44, 92, 64, 1, W); a.rr(24, 58, 104, 112, 12, W); a.circ(64, 80, 8, INK); a.rr(60, 82, 68, 98, 3, INK)
    def flag(a): a.rr(28, 14, 40, 116, 5, W); a.poly([(42, 20), (106, 40), (42, 66)], W)
    icon("Flag", flag)
    def pedal(name, col, left):
        a = Art(340, 300); a.rr(4, 14, 336, 298, 62, (20, 28, 60, 90)); a.rr(4, 4, 336, 288, 62, INK); a.rr(16, 16, 324, 276, 52, dark(col, .3)); a.rr(16, 16, 324, 256, 52, col); a.rr(36, 26, 304, 86, 28, light(col, .25))
        m = (lambda p: [(340 - x, y) for x, y in p]) if left else (lambda p: p)
        arrow = m([(82, 108), (176, 108), (176, 62), (272, 136), (176, 210), (176, 164), (82, 164)]); a.poly(arrow, W, INK, 11); a.save(f"UI/{name}.png")
    pedal("PedalGas", GREEN, False); pedal("PedalBrake", RED, True)

# ------------------------------------------------------------------ composed pictures
def load(p): return Image.open(os.path.join(ROOT, p)).convert("RGBA")
def paste(dst, src, x, y, scale=1, rot=0):
    s = src.resize((max(1, int(src.width * scale)), max(1, int(src.height * scale))), Image.LANCZOS)
    if rot: s = s.rotate(rot, expand=True, resample=Image.BICUBIC)
    dst.alpha_composite(s, (max(0, int(x - s.width / 2)), max(0, int(y - s.height / 2))))

def jeep_picture():
    im = Image.new("RGBA", (720, 480)); paste(im, load("Sprites/Vehicle/Driver.png"), 350, 160, .92)
    paste(im, load("Sprites/Vehicle/JeepBody.png"), 360, 270)
    for x in (172, 542): paste(im, load("Sprites/Vehicle/Wheel.png"), x, 392, .86)
    return im

def scene(name, w, h, jeep_x, hill, props, jeep_scale, rot):
    t = THEMES[name]; im = sky(t, w, h); k = h / 1080
    paste(im, load("Sprites/Backgrounds/Sun.png"), w * .8, h * .2, 1.1 * k)
    for x, y, s in ((.14, .15, 1), (.46, .1, .7), (.92, .33, .85)): paste(im, load("Sprites/Backgrounds/Cloud.png"), w * x, h * y, s * k)
    for layer, y, s in (("Far", .34, 1.15), ("Near", .46, 1.15)):
        L = load(f"Sprites/Backgrounds/{name}_{layer}.png"); L = L.resize((int(L.width * s * k), int(L.height * s * k)), Image.LANCZOS)
        for x in range(0, w, L.width): im.alpha_composite(L.crop((0, 0, min(L.width, w - x), L.height)), (x, int(h * y)))
    f = lambda x: h * hill(x / w); g = Image.new("RGBA", (w, h)); soil = load(f"Sprites/Terrain/{name}_Soil.png"); tw = max(8, int(256 * k * 1.3)); soil = soil.resize((tw, tw), Image.LANCZOS)
    for x in range(0, w, tw):
        for y in range(0, h, tw): g.paste(soil, (x, y))
    yy = np.arange(h)[:, None]; line = np.array([f(x) for x in range(w)])[None, :]
    px = np.array(g); px[..., 3] = np.clip((yy - line) * 255, 0, 255).astype("uint8"); im.alpha_composite(Image.fromarray(px))
    gt = np.array(load(f"Sprites/Terrain/{name}_Grass.png")); th = 96 * k * 1.15; px = np.zeros((h, w, 4), "uint8")
    v = (yy - line) / th; inside = (v >= 0) & (v < 1); u = (np.arange(w)[None, :] / (k * 1.15)).astype(int) % 256
    px[inside] = gt[(v[inside] * 95).astype(int), np.broadcast_to(u, (h, w))[inside]]; im.alpha_composite(Image.fromarray(px))
    for p, x, s in props:
        o = load(p); paste(im, o, w * x, f(w * x) - o.height * s * k / 2 + 8 * k, s * k)
    if jeep_scale:
        x = w * jeep_x; j = jeep_picture(); paste(im, j, x, f(x) - 205 * jeep_scale * k, jeep_scale * k, rot)
    return im

def pictures():
    T, B, C, P = ("Sprites/Scenery/%s.png" % n for n in ("TreeRound", "Bush", "Cactus", "PineSnow"))
    save(scene("Meadow", 1920, 1080, .74, lambda x: .80 - .07 * math.sin(x * 5.2 - 2.1), [(T, .05, 1.1), (T, .53, .8), (B, .14, 1), (B, .95, 1.1), (T, .985, 1.2)], .95, 1).convert("RGB"), "Sprites/Backgrounds/MenuBackground.png")
    card = lambda n, hill, props, r: save(scene(n, 560, 320, .5, hill, props, 1.35, r).convert("RGB"), f"UI/Card{n}.png")
    card("Meadow", lambda x: .80 - .03 * math.sin(x * 6), [(T, .1, 1.2), (B, .9, 1.4)], 2)
    card("Desert", lambda x: .80 - .07 * math.sin(x * 5 - 1), [(C, .1, 1.3), (C, .92, 1)], 9)
    card("Mountain", lambda x: .95 - .30 * x, [(P, .1, 1.2), (P, .92, 1)], 17)
    icon = Image.new("RGBA", (512, 512)); a = Art(512, 512); a.rr(6, 6, 506, 506, 110, (90, 190, 246), INK, 14); icon.alpha_composite(a.out())
    m = Art(512, 512); m.rr(20, 20, 492, 492, 96, (255, 255, 255, 255)); mask = np.array(m.out())[..., 3:] / 255.
    b = Art(512, 512); b.circ(400, 110, 50, YELLOW); b.poly([(0, 420), (512, 330), (512, 512), (0, 512)], THEMES["Meadow"]["grass"]); px = np.array(b.out()).astype(float); px[..., 3:] *= mask
    icon.alpha_composite(Image.fromarray(px.astype("uint8"))); paste(icon, jeep_picture(), 256, 270, .66, 10); save(icon, "UI/AppIcon.png")

if __name__ == "__main__":
    jeep_body(); wheel(); driver(); coin(); fuel_can(); rock(); crate(); finish(); scenery(); backgrounds(); ui(); pictures()
