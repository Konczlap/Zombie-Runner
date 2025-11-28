using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponAudioController : MonoBehaviour
{
    Weapon weapon;
    [SerializeField] AudioManager audioManager;

    void Start()
    {
        weapon = GetComponent<Weapon>();
    }

    void Update()
    {
        if (weapon.IsShooting && weapon.DoShot)
        {
            audioManager.Play("Shot");
            audioManager.Stop("Empty");
            audioManager.Stop("Reload");
        }
        else if (weapon.IsShooting == false && weapon.DoShot)
        {
            audioManager.Play("Empty");
            audioManager.Stop("Shot");
            audioManager.Stop("Reload");
        }
        else if (weapon.IsReloading)
        {
            audioManager.Play("Reload");
            audioManager.Stop("Empty");
            audioManager.Stop("Shot");
        }
        else
        {
            audioManager.Stop("Reload");
            audioManager.Stop("Empty");
            audioManager.Stop("Shot");
        }
    }
}
