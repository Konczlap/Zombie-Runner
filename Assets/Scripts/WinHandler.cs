using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WinHandler : MonoBehaviour
{
    [SerializeField] Canvas winLevelCanvas;

    void Start()
    {
        winLevelCanvas.enabled = false;
    }
    
    public void HandleWin()
    {
        winLevelCanvas.enabled = true;
        Time.timeScale = 0;
        FindObjectOfType<WeaponSwitcher>().enabled = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GetComponent<AudioManager>().enabled = true;
    }
}
