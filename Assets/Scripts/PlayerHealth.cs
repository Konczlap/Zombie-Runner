using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    HealthBar slider;
    public float maxHP = 180f;

    [HideInInspector]
    public float maxValue; 

    void Start()
    {
        slider = FindObjectOfType<HealthBar>();
        maxValue = slider.GetSliderMaxValue();
    }

    public void TakeDamage(float damage)
    {
        maxHP -= damage;
        slider.DecreaseUIHP(damage);
        if(maxHP <= 0)
        {
            GetComponent<DeathHandler>().HandleDeath();
        }

    }

    public void RestoreHP(float restoreHP)
    {
        if (maxHP + restoreHP > maxValue)
        {
            maxHP = maxValue;
            slider.IcreaseUIHP(restoreHP);
        }
        else if (maxHP + restoreHP <= maxValue)
        {
            maxHP += restoreHP;
            slider.IcreaseUIHP(restoreHP);
        }
    }
}
