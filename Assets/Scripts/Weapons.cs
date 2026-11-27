using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;

public class Weapons : MonoBehaviour
{
    [SerializeField] Camera fpscamera;
    [SerializeField] float range = 100f;
    [SerializeField] float damage = 30f;
    [SerializeField] ParticleSystem MuzzleFlash;
    [SerializeField] GameObject HitEffect;
    [SerializeField] Ammo ammoSlot;
    [SerializeField] AmmoType ammoType;
    [SerializeField] float timebetweenshots;
    [SerializeField] TextMeshProUGUI ammoText;

    bool Canshoot = true;
    private void OnEnable()
    {
        Canshoot = true;
    }
    void Update()
    {
        DisplayAmmo();  
        if (Input.GetButtonDown("Fire1") && Canshoot == true)
        {
            StartCoroutine(Shoot());
        }
    }

    private void DisplayAmmo()
    {
        int CurrentAmmo = ammoSlot.ReturnAmmoCount(ammoType);
        ammoText.text =CurrentAmmo.ToString();
    }

    IEnumerator Shoot()
    {
        Canshoot = false;
        if (ammoSlot.ReturnAmmoCount(ammoType) > 0)
        {
            ProcessMuzzleFlash();
            ProccessRaycast();
            ammoSlot.ReduceCurrentAmmo(ammoType);
        }
        yield return new WaitForSeconds(timebetweenshots);
        Canshoot = true;
    }

    private void ProcessMuzzleFlash()
    {
        MuzzleFlash.Play();
    }

    private void ProccessRaycast()
    {
        RaycastHit hit;
        if (Physics.Raycast(fpscamera.transform.position, fpscamera.transform.forward, out hit, range))
        {
            Hitimpact(hit);
            // call a method from enemy health to decrease helth
            EnemyHealth target = hit.transform.GetComponent<EnemyHealth>();
            if (target == null) { return; }
            target.takedamage(damage);
        }
        else
        {
            return;
        }
    }

    private void Hitimpact(RaycastHit hit)
    {
        GameObject impact = Instantiate(HitEffect,hit.point,Quaternion.LookRotation(hit.normal));
        Destroy(impact, 1f);
    }
}
