using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] int CurrentWeapon = 0;
    void Start()
    {
        SetActiveWeapon();
    }
    void Update()
    {
        int PreviousWeapon = CurrentWeapon;
        ProcessKeyInput();
        ProcessScrollWheel();
        if (PreviousWeapon != CurrentWeapon)
        {
            SetActiveWeapon();
        }
    }

    private void ProcessScrollWheel()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0)
        {
            if(CurrentWeapon >= transform.childCount -1)
            {
                CurrentWeapon = 0;
            }
            else
            {
                CurrentWeapon++;
            }
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0)
        {
            if (CurrentWeapon <= 0)
            {
                CurrentWeapon = transform.childCount - 1;
            }
            else
            {
                CurrentWeapon--;
            }
        }
    }

    private void ProcessKeyInput()
    {
        if (Input.GetKey(KeyCode.Alpha1))
        {
            CurrentWeapon = 0;
        }
        if (Input.GetKey(KeyCode.Alpha2))
        {
            CurrentWeapon = 1;
        }
        if (Input.GetKey(KeyCode.Alpha3))
        {
            CurrentWeapon = 2;
        }
    }

    private void SetActiveWeapon()
    {
        int WeaponIndex = 0;
        foreach (Transform weapon in transform) 
        { 
            if (WeaponIndex == CurrentWeapon)
            {
                weapon.gameObject.SetActive(true);
            }
            else
            {
                weapon.gameObject.SetActive(false);
            }
            WeaponIndex++;
        }
    }
}
