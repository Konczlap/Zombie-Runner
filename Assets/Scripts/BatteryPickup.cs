using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BatteryPickup : MonoBehaviour
{
    [SerializeField] FlashLightSystem flashLight;
    FlashLightPowerBar flashLightPower;
    public float restoreAngle = 60f;
    public float addIntensity = 1.5f;

    void Start()
    {
        flashLightPower = FindObjectOfType<FlashLightPowerBar>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")

        flashLight.RestoreLightAngle(restoreAngle);
        flashLight.IncreaseLightIntensity(addIntensity);
        flashLightPower.SetupSliderCurrentValue();
        Destroy(gameObject);
    }
}
