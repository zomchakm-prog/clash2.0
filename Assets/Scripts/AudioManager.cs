using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour {
    public static AudioManager I { get; private set; }

    public AudioClip musicClip;
    [Range(0f, 1f)] public float musicVolume = 0.35f;
    [Range(0f, 1f)] public float sfxVolume = 0.35f;
    public float minSameClipInterval = 0.06f;
    public float lastMinutePitch = 1.1f;

    AudioSource sfx, music;
    readonly Dictionary<AudioClip, float> lastPlayTime = new Dictionary<AudioClip, float>();

    void Awake() {
        I = this;
        sfx = gameObject.AddComponent<AudioSource>();
        sfx.playOnAwake = false;
        sfx.volume = 1f;

        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.playOnAwake = false;
        music.volume = musicVolume;
    }

    void Start() {
        if (musicClip) { music.clip = musicClip; music.Play(); }
    }

    void Update() {
        if (music != null) music.volume = musicVolume;
        if (GameManager.I != null && GameManager.I.IsLastMinute && GameManager.I.IsPlaying)
            music.pitch = lastMinutePitch;
    }

    public static void Play(AudioClip clip, float volume = 1f) {
        if (I == null || clip == null) return;

        float now = Time.unscaledTime;
        if (I.lastPlayTime.TryGetValue(clip, out float prevTime) && now - prevTime < I.minSameClipInterval)
            return;
        I.lastPlayTime[clip] = now;

        float finalVol = Mathf.Clamp01(volume) * I.sfxVolume;
        I.sfx.PlayOneShot(clip, finalVol);
    }
}