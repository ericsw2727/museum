using System;
using System.Collections.Generic;
using UnityEngine;

// The gallery owns playback, while clips remain shared Unity resources.
public sealed class TideAudio : IDisposable
{
    readonly Dictionary<string, AudioClip> clips = new();
    readonly AudioSource voice;
    bool brushBack, wipeBack;
    int coin;
    float previousCoin = -10f, previousClean = -10f;

    public Action<AudioClip, float> OnRecord;

    public TideAudio(Transform camera)
    {
        voice = camera.gameObject.AddComponent<AudioSource>();
        voice.playOnAwake = false;
        voice.spatialBlend = 0f;
        voice.dopplerLevel = 0f;
        voice.volume = .68f;
        foreach(var clip in Resources.LoadAll<AudioClip>("TideAudio")) {
            clips[clip.name] = clip;
            if(clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        }
    }

    public void Play(string key)
    {
        if(!voice) return;
        float now = Time.unscaledTime;
        switch(key){
            case "brush":
                if(brushBack) key = "brushBack";
                brushBack = !brushBack;
                break;
            case "wipe":
                if(wipeBack) key = "wipeBack";
                wipeBack = !wipeBack;
                break;
            case "clean":
                // Multiple spots can be cleared by a single stroke.
                if(now - previousClean < .075f) return;
                previousClean = now;
                break;
            case "coin":
                if(now - previousCoin > .37f) coin = 0;
                previousCoin = now;
                key = coin == 0 ? "coin" : coin == 1 ? "coinMid" : "coinHigh";
                coin = (coin + 1) % 3;
                break;
        }
        if(!clips.TryGetValue(key, out var clip) || !clip) return;
        voice.PlayOneShot(clip);
        OnRecord?.Invoke(clip, voice.volume);
    }

    public void Dispose()
    {
        OnRecord = null;
        if(voice) {
            voice.Stop();
            UnityEngine.Object.Destroy(voice);
        }
        clips.Clear();
    }
}
