"""Synthesises every original sound of the game with numpy. Run: python Tools/generate_audio.py"""
import os, wave
import numpy as np
R = 44100
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "Audio")
rng = np.random.default_rng(3)

def t(d): return np.arange(int(R * d)) / R
def note(n): return 440 * 2 ** ((n - 69) / 12)          # MIDI number to Hz
def tone(f, d, kind="sin", decay=5., attack=.005):
    x = t(d); ph = 2 * np.pi * np.cumsum(np.broadcast_to(f, x.shape)) / R
    w = {"sin": np.sin(ph), "tri": 2 / np.pi * np.arcsin(np.sin(ph)), "sq": np.tanh(4 * np.sin(ph)) * .6}[kind]
    return w * np.minimum(1, x / attack) * np.exp(-decay * x) * np.minimum(1, (d - x) / .01)
def lowpass(x, n): return np.convolve(x, np.ones(n) / n, "same")
def put(dst, src, at, wrap=False):
    i = int(at * R)
    if wrap: np.add.at(dst, (np.arange(len(src)) + i) % len(dst), src)
    else: n = min(len(src), len(dst) - i); dst[i:i + n] += src[:n]
def save(name, x, peak=.8):
    x = x / np.abs(x).max() * peak
    with wave.open(os.path.join(OUT, name + ".wav"), "wb") as f:
        f.setnchannels(1); f.setsampwidth(2); f.setframerate(R); f.writeframes((x * 32767).astype("<i2").tobytes())
    print(name)
def melody(notes, step, d, kind="tri", decay=4, total=None):
    x = np.zeros(int(R * (total or step * len(notes) + d)))
    for i, n in enumerate(notes): put(x, tone(note(n), d, kind, decay) + .3 * tone(note(n) * 2, d, "sin", decay * 1.5), i * step)
    return x

save("Coin", melody([83, 88], .07, .35, "sq", 9))
save("Fuel", melody([60, 64, 67, 72], .07, .3, "tri", 7) + np.pad(tone(np.linspace(180, 520, int(R * .4)), .4, "sin", 4), (0, int(R * .58) - int(R * .4)))[:int(R * .07 * 4 + R * .3)][:len(melody([60, 64, 67, 72], .07, .3))])
save("Click", tone(np.linspace(900, 500, int(R * .07)), .07, "tri", 40))
x = t(.35); save("Bump", np.sin(2 * np.pi * np.cumsum(130 * np.exp(-9 * x) + 45) / R) * np.exp(-11 * x) + .5 * lowpass(rng.standard_normal(len(x)), 9) * np.exp(-24 * x))
x = t(1.1); crash = lowpass(rng.standard_normal(len(x)), 5) * np.exp(-5 * x) * 1.4 + np.sin(2 * np.pi * np.cumsum(90 * np.exp(-5 * x) + 40) / R) * np.exp(-5 * x)
for f in (523, 811, 1370): crash += .16 * np.sin(2 * np.pi * f * x) * np.exp(-9 * x)
save("Crash", crash, .9)
win = melody([60, 64, 67, 72, 67, 72, 76], .13, .5, "sq", 4, 2.2)
for n in (60, 64, 67, 72, 76): put(win, tone(note(n), 1.1, "tri", 2.2) * .7, .13 * 7)
save("Win", win)
save("Lose", melody([64, 62, 59, 55, 48], .2, .6, "tri", 3.5))
# Engine loop: exactly 1 second with whole-number frequencies so it repeats without a click.
x = t(1); eng = sum(a * np.sin(2 * np.pi * f * x + p) for f, a, p in ((44, .9, 0), (88, .8, .5), (132, .5, 1), (176, .35, .2), (220, .2, .8), (264, .12, 0)))
save("Engine", np.tanh(eng * 1.6 * (1 + .25 * np.sin(2 * np.pi * 22 * x))), .6)
# Cheerful 16 second music loop.
beat = .5; L = 32 * beat; m = np.zeros(int(R * L)); chords = [(48, 52, 55), (43, 47, 50), (45, 48, 52), (41, 45, 48)] * 2
lead = [76, 79, 84, 79, 76, 72, 74, 0, 74, 79, 83, 79, 74, 71, 72, 0, 72, 76, 81, 76, 72, 69, 71, 0, 72, 77, 81, 77, 79, 77, 76, 74,
        76, 0, 79, 76, 84, 83, 79, 0, 79, 0, 83, 79, 86, 83, 79, 0, 81, 0, 84, 81, 88, 84, 81, 0, 77, 79, 81, 84, 83, 79, 74, 0]
for b, ch in enumerate(chords):
    s = b * 4 * beat
    for q in range(4):
        put(m, tone(note(ch[0] - (0 if q % 2 == 0 else 5)), .4, "tri", 4) * .8, s + q * beat, True)
        for n in ch: put(m, tone(note(n + 12), .2, "tri", 12) * .28, s + (q + .5) * beat, True)
        h = lowpass(rng.standard_normal(int(R * .06)), 2); put(m, (h - lowpass(h, 6)) * np.exp(-60 * t(.06)) * .22, s + (q + .5) * beat, True)
        x = t(.18); put(m, np.sin(2 * np.pi * np.cumsum(110 * np.exp(-28 * x) + 42) / R) * np.exp(-16 * x) * .7, s + q * beat, True)
for i, n in enumerate(lead):
    if n: put(m, tone(note(n), .32, "tri", 6) * .5 + tone(note(n) * 2, .32, "sin", 12) * .1, i * beat / 2, True)
save("Music", m, .6)
