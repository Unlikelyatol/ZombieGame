using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float Playerhealth = 100f;
    // Start is called before the first frame update
    public void Playertakedamage(float damage)
    {
        Playerhealth -= damage;
        if (Playerhealth <= 0)
        {
            GetComponent<Death>().Enabledeathscreen();
        }
    }
}
