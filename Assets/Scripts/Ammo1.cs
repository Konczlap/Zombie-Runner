using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammo1 : MonoBehaviour
{
    [SerializeField] AmmoSlot[] ammoSlots;

    [System.Serializable]
    private class AmmoSlot
    {
        public AmmoType ammoType;
        public int ammoAmount;
    }

    public int GetCurrentAmmo(AmmoType ammoType)
    {
        return GetAmmoSlot(ammoType).ammoAmount;
    }

    public void ReduceCurrentAmmo(AmmoType ammoType)
    {
        GetAmmoSlot(ammoType).ammoAmount--;
    }

    public void IncreaseCurrentAmmo(AmmoType ammoType, int increasingAmmoAmount)
    {
        GetAmmoSlot(ammoType).ammoAmount += increasingAmmoAmount;
    }

    AmmoSlot GetAmmoSlot(AmmoType ammoType)
    {
        foreach(AmmoSlot slot in ammoSlots)
        {
            if(slot.ammoType == ammoType)
            {
                return slot;
            }
        }
        return null;
    }

// delete This if this dont work

    // public int GetCurrentMagazineSize(AmmoType ammoType, int maxClipSize, int currentClip)
    // {
    //     AmmoSlot bulletType = GetAmmoSlot(ammoType);

    //     for(int i = 0; i <= maxClipSize; i++)
    //     {
    //         if(bulletType.ammoAmount > 0 && currentClip < maxClipSize)
    //         {
    //             bulletType.ammoAmount--;
    //             currentClip++;
    //         }
    //         else
    //         {
    //             return currentClip;
    //         }
    //     }
    //     return currentClip;
    // }


    // IEnumerator Shoot()
    // {
    //     canShoot = false;
    //     if(ammoSlot.GetCurrentAmmo(ammoType) > 0)
    //     {
    //         PlayMuzzleFlash();
    //         ProcessRaycast();
    //         ammoSlot.ReduceCurrentAmmo(ammoType);
    //     }
    //     yield return new WaitForSeconds(timeBetweenShots);
    //     canShoot = true;
    // }
}
