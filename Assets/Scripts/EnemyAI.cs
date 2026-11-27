using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float AgressiveRange = 5f;
    [SerializeField] float Turntime = 5f;
    float DistancetoTarget = Mathf.Infinity;
    NavMeshAgent navMeshAgent;
    EnemyHealth health;
    bool isprovoked = false;
    Collider Enemy_collider;
    // Start is called before the first frame update
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();
        Enemy_collider = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if (health.IsDead()) { enabled = false; navMeshAgent.enabled = false; Enemy_collider.enabled = false; }
        
        DistancetoTarget = Vector3.Distance(target.position, transform.position);
        if (isprovoked)
        {
            if (navMeshAgent.isActiveAndEnabled)
            { Engage(); }
        }
        else if (DistancetoTarget <= AgressiveRange)
        {
            isprovoked = true;
        }
    }
    public void OnDamageTaken()
    {
        isprovoked= true;
    }
    private void RotatetoTarget()
    {
        // we only need the direction part of the vector so we normalize the magnitude so it is 1
        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion LookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0 ,direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation,LookRotation,Time.deltaTime*Turntime);
    }
    private void Engage()
    {
        RotatetoTarget();
        if (DistancetoTarget>= navMeshAgent.stoppingDistance)
        {
            Chase();
        }
        if (DistancetoTarget <= navMeshAgent.stoppingDistance)
        {
            Attack();
        }
    }
    private void Chase()
    {
        GetComponent<Animator>().SetBool("Attack", false);
        GetComponent<Animator>().SetTrigger("Move");
        navMeshAgent.SetDestination(target.position);
    }
    private void Attack()
    {
        Debug.Log("i found u");
        GetComponent<Animator>().SetBool("Attack", true);
    }
    void OnDrawGizmosSelected()
    {
        // Display the Aggro Radius when selected 
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AgressiveRange);
    }

}
