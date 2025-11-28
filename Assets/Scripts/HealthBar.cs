using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        slider.maxValue = playerHealth.maxHP;
        slider.value = slider.maxValue;
    }

    public void DecreaseUIHP(float hP)
    {
        slider.value -= hP;
    }

    public void IcreaseUIHP(float hP)
    {
        if (slider.value + hP > slider.maxValue)
            slider.value = slider.maxValue;
        else if (slider.value + hP <= slider.maxValue)
            slider.value += hP;
    }

    public float GetSliderMaxValue()
    {
        return slider.maxValue;
    }

    public float GetSliderCurrentValue()
    {
        return slider.value;
    }
}
