using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashLightSystem : MonoBehaviour
{
    public float lightDecay = .1f;
    public float angleDecay = .1f;
    [SerializeField] float minimumAngle = 35f;

    public float maxAngle = 60f;
    public float maxIntensity = 3.8f;
    public KeyCode flashLightKey = KeyCode.F;

    public Light myLight;
    FlashLightPowerBar flashLightPower;

    void Start()
    {
        myLight = GetComponent<Light>();
        flashLightPower = FindObjectOfType<FlashLightPowerBar>();
        //vectOffset = transform.position - camera.transform.position;
    }

    void Update()
    {
        TurnFlashLightOnOff();
        DecreaseLightAngle(myLight.enabled);
        DecreaseLightIntensity(myLight.enabled);
    }

    bool TurnFlashLightOnOff()
    {
        if (Input.GetKeyDown(flashLightKey))
        {
            myLight.enabled = !myLight.enabled;
            if (myLight.enabled == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
            return true;
        
    }

    void DecreaseLightAngle(bool active)
    {
        if (!active)
        {
            return;
        }
        else if (active)
        {
            if (myLight.spotAngle <= minimumAngle)
            {
                myLight.spotAngle = minimumAngle;
                return;
            }
            else
                myLight.spotAngle -= angleDecay * Time.deltaTime;
        }
    }

    void DecreaseLightIntensity(bool active)
    {
        if (!active)
        {
            return;
        }
        else if (active)
        {
            myLight.intensity -= lightDecay * Time.deltaTime;
            flashLightPower.SetupBatteryLevel();
        }
    }

    public void RestoreLightAngle(float restoreAngle)
    {
        if (myLight.spotAngle > restoreAngle)
            myLight.spotAngle = myLight.spotAngle;
        else
            myLight.spotAngle = restoreAngle;
        
    }

    public void IncreaseLightIntensity(float intensityAmount)
    {
        if (myLight.intensity + intensityAmount > maxIntensity)
            myLight.intensity = maxIntensity;
        else if (myLight.intensity + intensityAmount < maxIntensity)
            myLight.intensity += intensityAmount;
    }
}
