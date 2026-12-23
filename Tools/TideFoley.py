"""Regenerate the original Room 10 sound effects with Python, NumPy and SciPy.

All voices are mathematical models. No recorded material, samples or network
access are used. Each file is 24 kHz mono PCM to match the game's movie mixer.
"""
from pathlib import Path
import wave
import numpy as np
from scipy.signal import butter, sosfilt, fftconvolve

RATE = 24000
OUTPUT = Path(__file__).resolve().parents[1] / "Assets" / "Resources" / "TideAudio"
TAU = 2 * np.pi


def pitch(midi):
    return 440 * 2 ** ((midi - 69) / 12)


def clock(length):
    return np.arange(round(length * RATE)) / RATE


def ramp(t, duration):
    return np.sin(np.minimum(t / duration, 1) * np.pi / 2) ** 2


def band(rng, length, lo, hi):
    noise = rng.normal(size=length)
    filtered = sosfilt(butter(2, [lo, hi], btype="band", fs=RATE, output="sos"), noise)
    return filtered / (filtered.std() + 1e-12)


def wave_at(freq):
    return np.sin(TAU * np.cumsum(freq) / RATE)


class Cue:
    def __init__(self, seconds, seed):
        self.x = np.zeros(round(RATE * seconds))
        self.rng = np.random.default_rng(seed)

    def layer(self, delay, samples):
        i = round(delay * RATE)
        n = min(len(samples), len(self.x) - i)
        if n > 0:
            self.x[i:i+n] += samples[:n]

    def swish(self, start, duration, amount, low, high, shape=1, skew=0):
        t = clock(duration)
        u = t / duration
        env = np.sin(np.pi * u) ** shape * (1 + skew * (2*u - 1))
        self.layer(start, amount * band(self.rng, len(t), low, high) * env)

    def resonance(self, start, frequency, decay, volume, rise=.0025, bend=0):
        t = clock(6 * decay)
        gain = ramp(t, rise) * np.exp(-t / decay) * volume
        phase = TAU * frequency * (t + .012 * bend * (1 - np.exp(-t/.012)))
        self.layer(start, gain * np.sin(phase))

    def bubble(self, start, frequency, volume, duration=.055):
        t = clock(duration)
        u = t/duration
        f = frequency * (.7 + 1.45 * u**1.3)
        self.layer(start, volume * wave_at(f) * ramp(t, .003) * (1-u)**2)

    def bar(self, start, note, level, decay=.22):
        # Cane mallet on a tuned wooden bar with two brief upper modes.
        f = pitch(note)
        self.swish(start, .009, level*.14, 650, 3800, 2, -.6)
        self.resonance(start, f, decay, level, .004, .012)
        self.resonance(start, f*2.006, decay*.39, level*.19)
        self.resonance(start, f*4.012, decay*.12, level*.22)
        self.resonance(start, f*8.96, .012, level*.065)

    def bell(self, start, note, level, decay):
        f = pitch(note)
        self.resonance(start, f, decay, level)
        self.resonance(start, f*1.006, decay*.74, level*.31)
        self.resonance(start, f*2.735, decay*.23, level*.20)
        self.resonance(start, f*3.891, decay*.34, level*.083)

    def finish(self, name, target, peak, wet=.08, fade=.023):
        # Short early reflections and a steeply decaying diffuse space.
        if wet:
            t = clock(.37)
            ir = band(self.rng, len(t), 220, 5200) * np.exp(-t/.077) * ramp(t, .036)
            ir /= np.linalg.norm(ir)
            for offset, gain in ((.021,.57),(.035,.38),(.053,.26),(.083,.17)):
                ir[round(offset*RATE)] += gain
            self.x += wet * fftconvolve(self.x, ir)[:len(self.x)]
        data = sosfilt(butter(2, 60, btype="highpass", fs=RATE, output="sos"), self.x)
        data *= ramp(np.arange(len(data))[::-1]/RATE, fade)
        data *= target / np.sqrt(np.mean(data**2))
        data = peak * np.tanh(data / peak)
        pcm = np.round(32767 * data).astype("<i2")
        assert np.isfinite(data).all() and abs(pcm[-1]) == 0
        with wave.open(str(OUTPUT / (name + ".wav")), "wb") as w:
            w.setparams((1, 2, RATE, len(pcm), "NONE", "none"))
            w.writeframes(pcm.tobytes())
        print(f"{name:12s} {len(data)/RATE:5.3f}s peak {abs(data).max():.3f} rms {np.mean(data**2)**.5:.3f}")


def brush(back):
    a = Cue(.244, 11 + back)
    r = a.rng
    # Two passes with different pressure, change of direction, and tiny grains.
    off = .008 if back else 0
    a.swish(off, .222, .092, 320, 1450, 1.2, -.45 if back else .48)
    a.swish(.031-off, .177, .078, 2280, 7710, 1.35, .39 if back else -.4)
    a.swish(.011, .201, .042, 138, 370, 1.1)
    for i in range(85):
        at = r.uniform(.011, .201)
        pressure = np.sin(at/.224*np.pi) ** .8
        low = r.uniform(600, 5500)
        a.swish(at, r.uniform(.002, .016), r.uniform(.04, .13)*pressure, low, low+1960)
    for at in (.042,.155,.194):
        a.resonance(at+r.uniform(0,.007),r.uniform(670,1320),.007,.05,.0006,-.17)
    a.finish("brushBack" if back else "brush", .054, .235, wet=.045, fade=.014)


def wipe(back):
    a = Cue(.244, 21 + back)
    a.swish(.006,.221,.055,135,730,1.4,-.2)
    a.swish(.027,.165,.039,1040,4600,1.7,.35)
    t = clock(.158)
    u = t/.158
    sweep = 720 - 275*u if back else 432 + 261*u
    squeak = sweep + 20*np.sin(174*t) + 11*np.sin(288*t)
    tone = wave_at(squeak) + .18*wave_at(squeak*2.01)
    a.layer(.018 if back else .043, .058*tone*np.sin(np.pi*u)**2*(1+.19*np.sin(362*t)))
    a.bubble(.156 if back else .018, 984 if back else 691, .033, .032)
    a.finish("wipeBack" if back else "wipe", .04, .182, wet=.056)


def clean():
    a = Cue(.57,32)
    a.bubble(0,474,.32,.083)
    a.bubble(.048,806,.185,.06)
    a.bell(.071,83,.128,.112)
    a.bell(.134,88,.083,.087)
    a.swish(.018,.225,.024,3100,8250,1.33,-.4)
    a.finish("clean",.057,.31,wet=.105,fade=.055)


def pull():
    a = Cue(.335,41)
    t = clock(.312)
    u = t/.312
    a.swish(.011,.314,.11,115,730,1.1,.63)
    a.swish(.116,.211,.069,1140,3950,1.0,.71)
    body = wave_at(181+232*u**1.6) + .26*wave_at(360+468*u**1.6)
    a.layer(.006,.097*body*np.sin(u*np.pi)**1.42)
    a.bubble(.237,527,.086,.067)
    a.finish("pull",.044,.212,wet=.035,fade=.025)


def snap():
    a = Cue(.421,52)
    a.swish(0,.016,.34,1100,8200,1.3,-.85)
    a.swish(.015,.022,.174,780,3000,1,-.45)
    a.resonance(.001,145,.037,.62,.0011,1.03)
    a.resonance(.003,409,.023,.235,.001,-.008)
    a.resonance(.012,784,.067,.165,.001,-.007)
    a.resonance(.014,1856,.038,.108,.001)
    a.resonance(.014,3114,.031,.064,.001)
    a.resonance(.023,391,.085,.128,.002)
    a.finish("snap", .092,.565,wet=.123)


def token(i):
    a = Cue(.256,61+i)
    note = [79,83,86][i]
    a.swish(0,.012,.077,2280,8900,1.3)
    a.resonance(.002,pitch(note-12),.018,.166,.001,.21)
    a.bell(.003,note,.237,.043)
    a.bell(.036,note+12,.058,.029)
    a.finish(["coin","coinMid","coinHigh"][i],.045,.247,wet=.074)


def completed():
    a = Cue(1.047,73)
    for i,n in enumerate((67,71,74,79)):
        a.bar(.043+.086*i,n,.36-.03*i,.157)
    a.bell(.307,83,.083,.191)
    a.bubble(.121,350,.077)
    a.bubble(.228,564,.074)
    a.finish("display",.086,.375,wet=.144,fade=.111)


def fanfare():
    a = Cue(2.91,81)
    a.swish(0,1.03,.05,90,365,2,-.85)
    a.swish(.045,.968,.029,910,6900,1.33,-.87)
    for i in range(13):
        a.bubble(.055+i*.039, a.rng.uniform(250,848),.084,.098)
    # A quick pickup into a warm suspended chord, then a final resolving splash.
    for beat,note in enumerate((74,76,79,83,86)):
        a.bar(.089+.088*beat,note,.35-.017*beat,.169)
    for at,n in ((.002,43),(.432,50),(.83,48),(1.025,50),(1.234,43)):
        a.bar(at,n,.342,.247)
    for at,notes in ((.012,(59,62,67)),(.445,(59,62,66)),(.825,(60,64,67)),(1.224,(55,59,62,69))):
        for i,n in enumerate(notes):
            a.resonance(at+i*.016,pitch(n),.308,.098,.046)
            a.resonance(at+i*.016,pitch(n)*1.003,.246,.056,.057)
    for at,n in ((.675,83),(.812,84),(.992,81),(1.181,79),(1.218,71),(1.24,74)):
        a.bar(at,n,.253,.235)
    a.bell(1.263,86,.138,.406)
    a.bell(1.611,91,.053,.337)
    a.swish(1.214,.578,.03,2550,8450,1.3,-1)
    a.finish("room",.11,.425,wet=.219,fade=.299)


if __name__ == "__main__":
    OUTPUT.mkdir(parents=True,exist_ok=True)
    for backwards in (False,True):
        brush(backwards)
        wipe(backwards)
    clean()
    pull()
    snap()
    for index in range(3):
        token(index)
    completed()
    fanfare()
