using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowDamage : MonoBehaviour
{
    [SerializeField] Canvas BloodSplatter;
    [SerializeField] float Showtime= 0.2f;
    // Start is called before the first frame update
    void Start()
    {
        BloodSplatter.enabled = false;
    }

    // Update is called once per frame
    public void ShowSplatter()
    {
        StartCoroutine(ShowImpact());
    }

    IEnumerator ShowImpact()
    {
        BloodSplatter.enabled = true;
        yield return new WaitForSeconds(Showtime);
        BloodSplatter.enabled = false;
    }
}
