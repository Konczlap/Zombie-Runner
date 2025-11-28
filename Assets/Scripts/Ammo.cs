using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammo : MonoBehaviour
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

    public int ReloadingSystem(AmmoType ammoType, int maxClipSize, int currentClip)
    {
        AmmoSlot bulletType = GetAmmoSlot(ammoType);

        for(int i = 0; i <= maxClipSize; i++)
        {
            if(bulletType.ammoAmount > 0 && currentClip < maxClipSize)
            {
                bulletType.ammoAmount--;
                currentClip++;
            }
            else
            {
                return currentClip;
            }
        }
        return currentClip;
    }

    public int ReloadWeapon(AmmoType ammoType, int maxClipSize, int currentClip)
    {
        int readyAmmo = ReloadingSystem(ammoType, maxClipSize, currentClip);
        return readyAmmo;
    }
}
