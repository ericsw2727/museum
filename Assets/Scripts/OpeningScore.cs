using System;
using UnityEngine;

// A single cue, so that the staggered crashes stay in sync with the picture
// even when the game skips a frame. All times are seconds from the opening cut.
public sealed class OpeningScore : IDisposable
{
    const int Rate = 24000;
    const float Volume = .64f;
    readonly AudioSource voice;
    readonly AudioClip score;
    int run;
    bool disposed;

    public OpeningScore(Transform camera,bool spill=false)
    {
        var samples = new Track(spill).Render();
        score = AudioClip.Create(spill?"첫 근무 · 빗자루 사고":"개관 직전 · 박물관의 아침", samples.Length, 1, Rate, false);
        score.SetData(samples, 0);
        voice = camera.gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.spatialBlend = 0f;
        voice.dopplerLevel = 0f;
        voice.loop = false;
        voice.clip = score;
    }

    public void MixInto(Action<AudioClip,float> mix)=>mix(score,Volume);
    public void Play()
    {
        if (disposed || !voice) return;
        run++;
        voice.Stop();
        voice.volume = Volume;
        voice.Play();
    }

    public void Stop()
    {
        if (!disposed && voice && voice.isPlaying) Fade(++run);
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        Fade(++run);
    }

    // Unscaled time keeps a skip quiet even when the game clock is paused.
    // A new Play invalidates the previous fade before it can stop the new cue.
    async void Fade(int id)
    {
        if (voice && voice.isPlaying && Application.isPlaying) {
            double start = Time.realtimeSinceStartupAsDouble;
            float initial = voice.volume;
            while (id == run && voice && voice.isPlaying) {
                float left = 1f - (float)((Time.realtimeSinceStartupAsDouble - start) / .085);
                if (left <= 0) break;
                voice.volume = initial * left * left;
                await System.Threading.Tasks.Task.Yield();
            }
        }
        if (id != run) return;
        if (voice) voice.Stop();
        if (!disposed) return;
        if (voice) UnityEngine.Object.Destroy(voice);
        if (score) UnityEngine.Object.Destroy(score);
    }

    sealed class Track
    {
        const int Size = 2048;
        readonly float[] sine = new float[Size + 1];
        readonly float[] data;
        readonly bool spill;
        public Track(bool spill){
            this.spill=spill;
            data=new float[spill?Rate*54/10:Rate*31/2];
        }
        uint rng = 19137;

        float Rand()
        {
            rng = unchecked(rng * 1664525u + 1013904223u);
            return (rng >> 8) * (1f / 16777216f);
        }

        // Phase-continuous pitch sweeps. Interpolate a small sine table and
        // compute an exponential decay coefficient once per voice.
        void Tone(double start, double length, double hz, double endHz, double gain,
                  double decay = 5, double attack = .003)
        {
            int k = (int)(start * Rate);
            int count = Math.Min(data.Length - k, (int)(length * Rate));
            if (count < 2 || Math.Max(hz, endHz) > 10800) return;
            float step = (float)(hz * Size / Rate);
            float slope = (float)((endHz - hz) * Size / Rate / count);
            float phase = 0, level = (float)gain;
            float fade = (float)Math.Exp(-decay / count);
            float rise = 1f / Math.Max(1, (int)(attack * Rate));
            for (int i = 0; i < count; i++) {
                int j = (int)phase;
                float wave = sine[j] + (sine[j + 1] - sine[j]) * (phase - j);
                float edge = Math.Min(1f, Math.Min(i * rise, (count - i) / 192f));
                data[k + i] += wave * level * edge;
                level *= fade;
                phase += step;
                if (phase >= Size) phase -= Size;
                step += slope;
            }
        }

        // Band-limited noise for wood, dust and the low end of the quake.
        void Grain(double start, double length, double low, double high, double gain,
                   double decay = 5, double attack = .001)
        {
            int k = (int)(start * Rate);
            int count = Math.Min(data.Length - k, (int)(length * Rate));
            if (count < 2) return;
            float lo = (float)(1 - Math.Exp(-2 * Math.PI * low / Rate));
            float hi = (float)(1 - Math.Exp(-2 * Math.PI * high / Rate));
            float a = 0, b = 0, band = 0;
            float level = (float)(gain / Math.Sqrt(hi));
            float fade = (float)Math.Exp(-decay / count);
            float rise = 1f / Math.Max(1, (int)(attack * Rate));
            for (int i = 0; i < count; i++) {
                float w = Rand() * 2 - 1;
                a += hi * (w - a);
                b += lo * (w - b);
                band += hi * (a - b - band);
                float edge = Math.Min(1f, Math.Min(i * rise, (count - i) / 240f));
                data[k + i] += band * level * edge;
                level *= fade;
            }
        }

        static double Pitch(int note) => 440 * Math.Pow(2, (note - 69) / 12.0);

        void Bar(double t, int note, double amp = .167, double span = .42)
        {
            double f = Pitch(note);
            Tone(t, span, f, f, amp, 4.3);
            Tone(t, span * .28, f * 3.99, f * 3.99, amp * .37, 5, .001);
            Tone(t, span * .16, f * 9.88, f * 9.88, amp * .11, 5, .001);
            Grain(t, .042, 650, 4600, amp * .32);
        }

        void Pluck(double t, int note)
        {
            double f = Pitch(note);
            Tone(t, .038, f * 1.21, f, .084);
            Tone(t, .41, f, f, .179, 4);
            Tone(t, .23, f * 2, f * 2, .08);
            Tone(t, .11, f * 3, f * 3, .057);
        }

        void Chime(double t, int note, double amp)
        {
            double f = Pitch(note);
            Tone(t, .98, f, f, amp, 5, .006);
            Tone(t, .65, f * 2.004, f * 2.004, amp * .36);
            Tone(t, .14, f * 2.73, f * 2.73, amp * .19);
        }

        void Chip(double t, double f, double amp)
        {
            Tone(t, .094, f * .47, f * .41, amp * .63, 5, .001);
            Tone(t, .21, f, f * .993, amp, 5, .001);
            Tone(t, .138, f * 1.62, f * 1.61, amp * .47, 5, .001);
            Grain(t, .045, 1050, 7850, amp * .7);
        }

        void Crash(double t, double f, double amp)
        {
            Tone(t, .29, 151, 46, amp * .29, 5);
            Grain(t, .37, 93, 1620, amp * .5);
            Grain(t + .03, .19, 1780, 9400, amp * .31);
            Chip(t + .004, f, amp * .16);
            Chip(t + .033, f * 1.24, amp * .137);
            for (int j = 0; j < 19; j++) {
                double v = j / 19.0;
                double time = t + .058 + v * v * .84 + Rand() * .043;
                double freq = f * (1.23 + 2.8 * Rand());
                double strength = amp * (.071 + Rand() * .039) * (1 - .88 * v);
                Chip(time, freq, strength);
                if (j % 4 == 1) Chip(time + .068, freq, strength * .33);
            }
        }

        void Mishap()
        {
            for(int i=0;i<5;i++){
                double t=.025+i*.32;
                Grain(t,.235,595,4250,.19,2,.048);
                Grain(t+.06,.178,95,875,.12);
                Pluck(t+.02,i%2==0?48:55);
            }
            Grain(1.48,.32,400,4700,.24,1.7,.16);
            Tone(1.51,.29,286,1012,.096,1.5,.052);
            Chip(1.80,1280,.4);
            Chime(1.81,88,.19);
            for(int i=0;i<4;i++)Chip(2.02+i*.097,884+146*i,.136-i*.016);
            Tone(2.39,.54,800,113,.136,1,.048);
            Crash(2.94,801,1.21);
            Chip(3.68,1484,.1);Chip(3.88,1904,.07);Chip(4.05,2107,.073);
            Bar(4.32,66);Bar(4.51,65);Pluck(4.79,44);Bar(4.80,60,.168,.56);
        }

        void Overture()
        {
            // Latch, paired runners, soft stops.
            Chip(.36,736,.17);
            Tone(.42,.24,181,65,.12);
            Grain(.46,1.54,80,653,.18,1.18,.38);
            Grain(.59,1.32,653,2900,.036,1.02,.21);
            Tone(1.95,.21,156,48,.13);
            Chime(.045, 79, .18);
            Chime(.338, 76, .18);
            int[] tune = { 72, 76, 79, 81, 79, 76, 74, 71, 74, 79, 76, 79, 84 };
            int[] bass = { 48, 43, 45, 40, 41, 43, 48 };
            for (int j = 0; j < tune.Length; j++) {
                double t = .65 + j * .216;
                if (j % 2 == 0) Pluck(t, bass[j / 2]);
                Bar(t, tune[j], j % 2 == 0 ? .178 : .123);
                if (j % 2 != 0) Bar(t, tune[j] - 12, .083, .22);
            }
            Chime(3.25, 84, .093);
        }

        void Rumble()
        {
            Chip(3.67, 1467, .113);
            Chip(3.764, 1488, .092);
            Chip(3.845, 1468, .048);
            Grain(4.026, 1.97, 48, 178, .178, .93, .72);
            for (int i = 0; i < 14; i++) {
                double t = 4.23 + i * .081 + i * i * .00119;
                double f = 194 - i * 7 + 29 * Math.Sin(i * .65);
                Tone(t, .158, f, f * .908, .051, 3, .011);
                Tone(t, .129, 2.88 * f, 2.69 * f, .031);
                Grain(t + .003, .086, 430, 1720, .078);
            }
            for (int j = 0; j < 12; j++) {
                double t = 5.53 + j * .32;
                double amp = j == 0 || j == 11 ? .67 : 1;
                Grain(t, 1.02, 26, 167, .248 * amp, 2.3, .169);
                Grain(t, .6, 85, 430, .12 * amp, 3.48, .11);
                Tone(t + .03, .51, 58 + Rand() * 22, 36, .124 * amp, 3.6, .033);
                Grain(t + .045, .096, 152, 2226, .103 * amp);
            }
            Crash(6.55, 941, .86);
            Crash(7.30, 684, .93);
            Crash(8.10, 1146, .75);
            Crash(9.00, 735, 1.04);
            Grain(9.45, 1.26, 236, 3212, .102, 3.1, .135);
            // Diminishing taps as a wobbling saucer settles on the floor.
            double t0 = 10.40;
            for (int j = 0; j < 11; j++) {
                Chip(t0, 1102 + 8 * Math.Sin(1.68 * j), .112 - j * .008);
                t0 += .138 * Math.Pow(.803, j);
            }
        }

        void Finale()
        {
            Pluck(12.03, 43);
            Bar(12.265, 67, .116);
            int[] notes = { 72, 76, 79, 84, 83, 81, 79, 74, 76, 79 };
            int[] bass = { 48, 43, 41, 43, 48 };
            for (int j = 0; j < notes.Length; j++) {
                double t = 12.69 + j * .178;
                if (j % 2 == 0) Pluck(t, bass[j / 2]);
                Bar(t, notes[j]);
                Bar(t + .01, notes[j] - 12, .08, .3);
            }
            Pluck(14.475, 48);
            Bar(14.48, 72, .14, .78);
            Chime(14.52, 76, .119);
            Chime(14.56, 79, .129);
            Chime(14.60, 84, .182);
        }

        public float[] Render()
        {
            for (int i = 0; i <= Size; i++)
                sine[i] = (float)Math.Sin(2 * Math.PI * i / Size);
            if(spill)Mishap();
            else{Overture();Rumble();Finale();}
            float peak = 1;
            for (int i = 0; i < data.Length; i++) peak = Math.Max(peak, Math.Abs(data[i]));
            float gain = .89f / peak;
            for (int i = 0; i < data.Length; i++) data[i] *= gain;
            return data;
        }
    }
}
