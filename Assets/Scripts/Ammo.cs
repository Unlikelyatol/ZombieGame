using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammo : MonoBehaviour
{
    [SerializeField] AmmoSlot[] slots;
    [System.Serializable]
    private class AmmoSlot
    {
        public AmmoType ammotype;
        public int AmmoCount;
    }
    public int ReturnAmmoCount(AmmoType ammotype)
    {
        return GetAmmoSlot(ammotype).AmmoCount;


    }
    public void ReduceCurrentAmmo(AmmoType ammotype)
    {
        GetAmmoSlot(ammotype).AmmoCount -= 1;
    }
    public void IncreaseCurrentAmmo(AmmoType ammotype, int ammoAmmount)
    {
        GetAmmoSlot(ammotype).AmmoCount += ammoAmmount;
    }
    private AmmoSlot GetAmmoSlot(AmmoType ammotype)
    {
        foreach (AmmoSlot slot in slots)
        {
            if (slot.ammotype == ammotype)
            {
                return slot;
            }
        }
        return null;
    }
}
