using UnityEngine.Audio;
using UnityEngine;
using Cinemachine.PostFX;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.EventSystems;

[System.Serializable]
public class Sound
{
    public AudioClip clip;
    public string name;

    [Range(0f, 1f)]
    public float volume;
    [Range(0.1f, 3f)]
    public float pitch;
    [Range(0f, 256f)]
    public int priority;
    [Range(-1f, 1f)]
    public float stereoPan;
    [Range(0f, 1f)]
    public float spatialBlend;
    [Range(0f, 1.1f)]
    public float reverbZoneMix;

    public bool loop;
    public bool playOnAwake;
    public bool mute;

    [HideInInspector]
    public AudioSource source;
}
