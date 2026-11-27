using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hp = 100f;
    bool isDead = false;
    public bool IsDead()
    {
        return isDead;
    }
    public void takedamage(float damage)
    {
        BroadcastMessage("OnDamageTaken");
        hp = hp - damage;
        if (hp <= 0)
        {
            if (isDead) { return; }
            isDead = true;
            GetComponent<Animator>().SetTrigger("Death");
        }
    }
}
