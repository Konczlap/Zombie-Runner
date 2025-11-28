using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] Ammo ammo;
    [SerializeField] AmmoType ammoType;
    [SerializeField] int increasingAmmoAmount = 5;

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            ammo.IncreaseCurrentAmmo(ammoType, increasingAmmoAmount);
            Debug.Log("You picked ammo up!");
            Destroy(gameObject);
        }
    }
}
