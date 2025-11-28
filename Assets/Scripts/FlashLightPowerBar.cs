using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlashLightPowerBar : MonoBehaviour
{
    [SerializeField] Slider slider;

    FlashLightSystem flashLightSystem;

    void Start()
    {
        flashLightSystem = FindObjectOfType<FlashLightSystem>();

        SetupSliderMaxValue();
        SetupSliderCurrentValue();
    }

    public void SetupBatteryLevel()
    {
        float currentBatteryPower = flashLightSystem.myLight.spotAngle * flashLightSystem.myLight.intensity; 
        float powerDecay = flashLightSystem.angleDecay * flashLightSystem.lightDecay;

        currentBatteryPower -= powerDecay * Time.deltaTime;
        slider.value = currentBatteryPower;
    }

    public void SetupSliderCurrentValue()
    {
        float spotAngle = flashLightSystem.myLight.spotAngle;
        float intensity = flashLightSystem.myLight.intensity;

        float startBatteryPower = spotAngle * intensity;
        slider.value = startBatteryPower;
    }

    void SetupSliderMaxValue()
    {
        float spotAngle = flashLightSystem.maxAngle;
        float intensity = flashLightSystem.maxIntensity;

        float maxBatteryPower = spotAngle * intensity;
        slider.maxValue = maxBatteryPower;
    }
}
