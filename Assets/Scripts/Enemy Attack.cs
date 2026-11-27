using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    PlayerHealth Target;
    [SerializeField] float Enemydamage = 40f;
    private void Start()
    {
        Target = FindObjectOfType<PlayerHealth>();
    }
    public void Attackhitevent()
    {
        if (Target == null) { return; }
        Target.Playertakedamage(Enemydamage);
        Target.GetComponent<ShowDamage>().ShowSplatter();
    }
}
