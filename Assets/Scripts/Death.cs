using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using StarterAssets;

public class Death: MonoBehaviour
{
    [SerializeField] Canvas DeathScreen;
    FirstPersonController fpscontroller;
    Weapons Weapon;
    StarterAssetsInputs Getcursor;

    private void Start()
    {
        fpscontroller = GetComponent<FirstPersonController>();
        Getcursor = GetComponent<StarterAssetsInputs>();
        Weapon = GetComponentInChildren<Weapons>();
        DeathScreen.enabled = false;
    }
    public void Enabledeathscreen()
    {
        Time.timeScale = 0;
        FindObjectOfType<WeaponSwitcher>().enabled = false;
        Getcursor.cursorLocked = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        fpscontroller.enabled = false; 
        Weapon.enabled = false;
        DeathScreen.enabled = true;
    }
}
