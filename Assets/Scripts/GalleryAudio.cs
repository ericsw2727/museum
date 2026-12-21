using System;
using System.Collections.Generic;
using UnityEngine;

// Short mono foley samples synthesized once. PlayOneShot allows a chime to
// keep ringing when the player immediately starts sweeping the next area.
public sealed class GalleryAudio
{
    private const int Rate = 24000;
    private static readonly Dictionary<string, AudioClip> Clips = new();
    private readonly AudioSource source;
    private int stroke;

    public GalleryAudio(Transform playerCamera)
    {
        var camera = playerCamera.gameObject;
        if (!camera.TryGetComponent<AudioListener>(out _))
            camera.AddComponent<AudioListener>();
        source = camera.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        source.dopplerLevel = 0;
        source.volume = .68f;
        if (!Clips.TryGetValue("open", out var last) || !last) {
            foreach(var clip in Resources.LoadAll<AudioClip>("Foley")) Clips[clip.name]=clip;
            if(Clips.Count<13) SynthesizeBank();
        }
    }

    public Action<AudioClip,float> OnRecord;
    public void Play(string cue)
    {
        if ((cue == "sweep" || cue == "wipe") && (++stroke & 1) != 0)
            cue += "Back";
        if (Clips.TryGetValue(cue, out var clip) && clip)
        {
            source.PlayOneShot(clip);
            OnRecord?.Invoke(clip,source.volume);
        }
    }

#if UNITY_EDITOR
    public static IReadOnlyDictionary<string,AudioClip> ForBaking(){
        SynthesizeBank();
        return Clips;
    }
#endif

    private static void SynthesizeBank()
    {
        new Sample(.24).Rustle(0, .225, .50, .27, 27).Save("sweep");
        new Sample(.23).Rustle(0, .213, .51, .22, 34).Save("sweepBack");
        new Sample(.24).Rustle(0, .217, .44, .085, 8)
            .Tone(.018, 560, 720, .14, .045, .025).Save("wipe");
        new Sample(.24).Rustle(0, .225, .42, .089, 9)
            .Tone(.024, 720, 590, .15, .041, .03).Save("wipeBack");
        new Sample(.46).Tone(0, 420, 910, .064, .24)
            .Bell(.042, 1174.66, .37, .23).Save("clean");
        new Sample(.18).Rustle(0, .087, .33, .40, 17)
            .Tone(.006, 155, 360, .14, .31).Save("grab");
        new Sample(.38).Rustle(0, .027, .56, .76, 0)
            .Tone(.003, 355, 173, .084, .41)
            .Bell(.021, 987.77, .29, .18).Save("snap");
        new Sample(.32).Rustle(0, .30, .67, .075, 2)
            .Tone(0, 355, 91, .29, .15, .057).Save("throw");
        new Sample(.86).Tone(0, 192, 102, .16, .39)
            .Bell(.015, 587.33, .63, .29).Bell(.10, 880, .68, .19).Save("place");
        new Sample(.70).Bell(0, 659.25, .35, .24).Bell(.066, 880, .39, .22)
            .Bell(.14, 1318.51, .53, .18).Save("upgrade");
        new Sample(.38).Tone(0, 333, 243, .12, .26)
            .Tone(.127, 237, 124, .22, .28).Save("miss");
        new Sample(.43).Rustle(0, .052, .54, .45, 19)
            .Tone(0, 465, 131, .26, .42).Tone(.04, 187, 289, .35, .23).Save("bonk");
        new Sample(1.68).Bell(0, 392, .88, .28).Bell(.092, 493.88, .9, .23)
            .Bell(.184, 587.33, 1, .22).Bell(.282, 783.99, 1.1, .2)
            .Bell(.408, 1174.66, 1.25, .18).Save("open");
    }

    private sealed class Sample
    {
        private readonly float[] data;

        public Sample(double seconds) => data = new float[(int)(Rate * seconds)];

        // Integrate the frequency ramp analytically for a continuous pitch bend.
        public Sample Tone(double delay, double from, double to, double duration,
            double gain, double attack = .003)
        {
            int start = (int)(delay * Rate);
            int count = Math.Min(data.Length - start, (int)(Rate * duration));
            for (int i = 0; i < count; ++i)
            {
                double t = (double)i / Rate;
                double u = (double)i / count;
                double envelope = Math.Min(1, t / attack) * (1 - u) * (1 - u) * (1 - u);
                double cycles = t * (from + .5 * (to - from) * u);
                data[start + i] += (float)(gain * envelope * Math.Sin(2 * Math.PI * cycles));
            }
            return this;
        }

        public Sample Bell(double delay, double pitch, double duration, double gain) =>
            Tone(delay, pitch, pitch, duration, gain)
                .Tone(delay, pitch * 2.013, pitch * 2.013, duration * .58, gain * .24)
                .Tone(delay, pitch * 3.91, pitch * 3.91, duration * .21, gain * .082);

        // Band-limited noise with a pulsing envelope for coarse broom fibres.
        public Sample Rustle(double delay, double duration, double gain, double cutoff, int pulse)
        {
            var noise = new System.Random(831 + pulse);
            int start = (int)(delay * Rate);
            int count = Math.Min(data.Length - start, (int)(Rate * duration));
            double low = 0, bass = 0;
            for (int i = 0; i < count; ++i)
            {
                double u = (double)i / count;
                low += (2 * noise.NextDouble() - 1 - low) * cutoff * (1.25 - u * .75);
                bass += (low - bass) * cutoff * .23;
                double envelope = Math.Sin(Math.PI * u);
                double grain = .8 + .2 * Math.Cos(2 * Math.PI * i * pulse / Rate);
                data[start + i] += (float)(gain * envelope * grain * (low - bass));
            }
            return this;
        }

        public void Save(string name)
        {
            var clip = AudioClip.Create("Museum " + name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            Clips[name] = clip;
        }
    }
}
