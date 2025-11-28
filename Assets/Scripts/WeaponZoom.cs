using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class WeaponZoom : MonoBehaviour
{
    [SerializeField] Weapon weapon;
    [SerializeField] Camera fpsCamera;
    [SerializeField] RigidbodyFirstPersonController fpsController;
    [SerializeField] float zoomedOutFov = 60f;
    [SerializeField] float zoomedInFov = 30f;
    [SerializeField] float zoomOutSensitivity = 2f;
    [SerializeField] float zoomInSensitivity = 1f;

    public Animator animator;
    bool zoomedInToogle = false;

    void OnDisable()
    {
        ZoomOut();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if(zoomedInToogle == false)
            {
                ZoomIn();
            }
            else
            {
                ZoomOut();
            }
        }
        if (weapon.isReloading)
        {
            ZoomOut();
            animator.SetBool("Reloading", true);
        }
        else
            animator.SetBool("Reloading", false);
    }

    void ZoomIn()
    {
        zoomedInToogle = true;
        fpsCamera.fieldOfView = zoomedInFov;
        fpsController.mouseLook.XSensitivity = zoomInSensitivity;
        fpsController.mouseLook.YSensitivity = zoomInSensitivity;
        animator.SetBool("Aiming", true);
    }

    void ZoomOut()
    {
        zoomedInToogle = false;
        fpsCamera.fieldOfView = zoomedOutFov;
        fpsController.mouseLook.XSensitivity = zoomOutSensitivity;
        fpsController.mouseLook.YSensitivity = zoomOutSensitivity;
        animator.SetBool("Aiming", false);
    }
}
