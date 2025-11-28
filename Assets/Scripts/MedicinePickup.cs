using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MedicinePickup : MonoBehaviour
{
    [SerializeField] float restoreHP = 40f;

    PlayerHealth playerHealth;
    HealthBar slider;

    void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        slider = FindObjectOfType<HealthBar>();
    }

    void OnTriggerEnter(Collider other)
    {
        float maxValue = slider.GetSliderMaxValue();
        float currentValue = slider.GetSliderCurrentValue();

        if (other.gameObject.tag == "Player" && currentValue < maxValue)
        {
            playerHealth.RestoreHP(restoreHP);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("You have full HP!");
            return;
        }
    }
}
