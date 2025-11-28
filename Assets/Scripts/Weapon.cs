using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] Camera FPCamera;
    [SerializeField] float range = 100f;
    [SerializeField] float damage = 10f;
    [SerializeField] float timeBetweenShots = 0.5f;
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] GameObject hitEffect;
    [SerializeField] Ammo ammoSlot;
    [SerializeField] AmmoType ammoType;
    [SerializeField] TextMeshProUGUI magazineAmmoText;
    [SerializeField] TextMeshProUGUI magazineClipText;
    [SerializeField] TextMeshProUGUI ammoText;
    [SerializeField] WeaponSwitcher weaponSwitcher;

    public int maxClipSize = 12;
    public int currentClip = 0;
    public float reloadTime = 1f;

    public bool canShoot = true;
    public bool isReloading = false;
    bool isShooting = false;
    bool doShot = false;

    public bool IsReloading
    {
        get { return isReloading; }
    }

    public bool CanShoot
    {
        get { return canShoot; }
    }

    public bool IsShooting
    {
        get { return isShooting; }
    }

    public bool DoShot
    {
        get { return doShot; }
    }

    void OnEnable()
    {
        isReloading = false;
        canShoot = true;
        isShooting = false;
        doShot = false;
    }

    void Update()
    {
        DisplayAmmo();

        if(Input.GetMouseButtonDown(0) && canShoot == true)
        {
            StartCoroutine(Shoot());
        }
        else if (currentClip < maxClipSize && Input.GetKeyDown(KeyCode.R) && ammoSlot.GetCurrentAmmo(ammoType) > 0 && canShoot)
        {
            isReloading = true;
            weaponSwitcher.enabled = false;
            canShoot = false;
            StartCoroutine(Reload());
        }
    }

    void DisplayAmmo()
    {
        int currentAmmo = currentClip;
        int maxAmmoSize = maxClipSize;
        int ammoStock = ammoSlot.GetCurrentAmmo(ammoType);

        magazineAmmoText.text = currentAmmo.ToString();
        magazineClipText.text = maxAmmoSize.ToString();
        ammoText.text = ammoStock.ToString();
    }

    IEnumerator Reload()
    {
        Debug.Log("Reloading...");
        yield return new WaitForSeconds(reloadTime);
        currentClip = ammoSlot.ReloadWeapon(ammoType, maxClipSize, currentClip);
        DisplayAmmo();
        isReloading = false;
        yield return new WaitForSeconds(0.15f);
        weaponSwitcher.enabled = true;
        canShoot = true;
        Debug.Log("You can Shot");
    }

    IEnumerator Shoot()
    {
        doShot = true;
        canShoot = false;
        weaponSwitcher.enabled = false;
        if(currentClip > 0)
        {
            isShooting = true;
            PlayMuzzleFlash();
            ProcessRaycast();
            currentClip--;
        }
        yield return new WaitForSeconds(timeBetweenShots);
        doShot = false;
        isShooting = false;
        canShoot = true;
        weaponSwitcher.enabled = true;
    }

    void PlayMuzzleFlash()
    {
        muzzleFlash.Play();
    }

    void ProcessRaycast()
    {
        RaycastHit hit;
        if(Physics.Raycast(FPCamera.transform.position, FPCamera.transform.forward, out hit, range))
        {
            CreateHitImpact(hit);
            EnemyHealth target = hit.transform.GetComponent<EnemyHealth>();
            if (target == null) return;
            target.TakeDamage(damage);
        }
        else
        {
            return;
        }
    }

    void CreateHitImpact(RaycastHit hit)
    {
        GameObject impact = Instantiate(hitEffect, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(impact, .1f);
    }
}
