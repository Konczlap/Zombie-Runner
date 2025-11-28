using UnityEngine.Audio;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    //[SerializeField] KeyCode runKey;
    public Sound[] sounds;

    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Awake()
    {
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;

            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.priority = s.priority;
            s.source.panStereo = s.stereoPan;
            s.source.spatialBlend = s.spatialBlend;
            s.source.reverbZoneMix = s.reverbZoneMix;
            s.source.loop = s.loop;
            s.source.playOnAwake = s.playOnAwake;
            s.source.mute = s.mute;
        }
    }

    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        if (!s.source.isPlaying)
            s.source.PlayOneShot(s.clip);
    }

    public void Stop(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        s.source.Stop();
    }

    public void Mute(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        s.source.mute = true;
    }

    public void UnMute(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        s.source.mute = false;
    }

    public void Loop(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        s.source.loop = true;
    }

    public void UnLoop(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
            return;
        s.source.loop = false;
    }

    // public void Play(string name, bool isRunning = false)
    // {
    //     if (!Input.GetKey(runKey))
    //     {
    //         if (!audioSource.isPlaying)
    //         {
    //             Sound s = Array.Find(sounds, sound => sound.name == name);
    //             if (s == null) 
    //                 return;
    //             Debug.Log($"You walking, {s.name}");
    //             s.source.Play();
    //         }
    //     }
    //     else if (Input.GetKey(runKey))
    //     {
    //         Stop();
    //         if (!audioSource.isPlaying)
    //         {
    //             Sound s = Array.Find(sounds, sound => sound.name == name);
    //             if (s == null) 
    //                 return;
    //             Debug.Log($"You running, {s.name}");
    //             s.source.playOnAwake = true;
    //             s.source.loop = true;
    //         }
    //     }
            
    // }
}
