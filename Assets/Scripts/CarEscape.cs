using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarEscape : MonoBehaviour
{
    KeyPickup keyPickup;

    void Start()
    {
        keyPickup = FindObjectOfType<KeyPickup>();
    }

    void OnCollisionStay(Collision other)
    {
        if (other.gameObject.tag == "Player" && keyPickup.IsPicked == true)
        {
            Debug.Log("You Win!");
            FindObjectOfType<WinHandler>().HandleWin();
        }
        else
        {
            Debug.Log("You bumped car");
        }
    }
}
