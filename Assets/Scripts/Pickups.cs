using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Pickups : MonoBehaviour
{
    [SerializeField] int ShellsAmmoAmount = 5;
    [SerializeField] int RifleAmmoAmount = 5;
    [SerializeField] int SniperAmmoAmount = 5;
    // Update is called once per frame
    void OnTriggerEnter(UnityEngine.Collider other)
    {
        switch (other.gameObject.tag)
        {
            case "Shells":
                GetComponent<Ammo>().IncreaseCurrentAmmo(AmmoType.Shells, ShellsAmmoAmount);
                break;
            case "Rifle Bullets":
                GetComponent<Ammo>().IncreaseCurrentAmmo(AmmoType.Rifle_Bullets, RifleAmmoAmount);
                break;
            case "Sniper Bullets":
                GetComponent<Ammo>().IncreaseCurrentAmmo(AmmoType.Sniper_Bullets, SniperAmmoAmount);
                break;
            case "Flashlight":
                GetComponentInChildren<FlashLightSystem>().IncreaseLight(56.8f, 2f);
                break;

        }
        Destroy(other.gameObject);
        
    }
}
