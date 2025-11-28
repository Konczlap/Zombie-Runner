using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class MoveAudioController : MonoBehaviour
{
    RigidbodyFirstPersonController rigidbodyFPS;
    [SerializeField] AudioManager audioManager;

    void Start()
    {
        rigidbodyFPS = GetComponent<RigidbodyFirstPersonController>();

        audioManager.UnMute("Forest walking");
        audioManager.UnMute("Forest running");
        audioManager.UnMute("Forest jump");
        audioManager.Mute("Forest end jump");
    }

    void Update()
    {
        if (!rigidbodyFPS.IsMoving)
        {
            audioManager.Stop("Forest walking");
        }
        else if (rigidbodyFPS.IsMoving)
        {
            audioManager.Stop("Forest running");
            audioManager.Play("Forest walking");
        }

        if (!rigidbodyFPS.Running)
        {
            audioManager.Stop("Forest running");
        }
        else if (rigidbodyFPS.Running)
        {
            audioManager.Stop("Forest walking");
            audioManager.Play("Forest running");
        }

        if (!rigidbodyFPS.Jumping)
        {
            audioManager.UnMute("Forest walking");
            audioManager.UnMute("Forest running");
            audioManager.Stop("Forest jump");
        }
        else if (rigidbodyFPS.Jumping)
        {
            audioManager.Mute("Forest walking");
            audioManager.Mute("Forest running");
            audioManager.Play("Forest jump");
        }
    }
}
