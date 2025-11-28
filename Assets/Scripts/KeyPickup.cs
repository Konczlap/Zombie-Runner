using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class KeyPickup : MonoBehaviour
{
    bool isPicked = false;


    void Start()
    {
        isPicked = false;
    }

    void Update()
    {
        // if (showMessage)
            // StartCoroutine(ShowMessage());
    }

    void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.tag == "Player")
        {
            isPicked = true;
            // Add information about car keys in UI 
            Destroy(gameObject);
        }
    }

        public bool IsPicked
    {
        get { return isPicked; }
    }
}
