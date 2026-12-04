using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    private Rigidbody rb;
    public float speed;
    public NavMeshAgent agent;

    public Transform player;
    public LayerMask whatIsGround, whatIsPlayer;

    public float timeBetweenAttacks;
    bool alreadyAttacked;

    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player Variant").transform;
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        // Check for sight and attack range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
        if (!playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInAttackRange && playerInSightRange) Attack();
    }



    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }

    private void Attack()
    {
        // Make sure enemy doesn't move
        agent.SetDestination(transform.position);
        transform.LookAt(player);
        if (!alreadyAttacked)
        {
            /// Attack code here
            Debug.Log("Enemy attacks!");
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
            //ApplyKnockback((player.position - transform.position).normalized, knockbackForce);

        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    //public void ApplyKnockback(Vector3 direction, float force)
    //{
    //    StartCoroutine(KnockbackRoutine(direction, force));
    //}

    //private IEnumerator KnockbackRoutine(Vector3 direction, float force)
    //{
    //    isKnockedBack = true;

    //    // 1. Turn off NavMeshAgent and enable physics
    //    //agent.enabled = false;
    //    rb.isKinematic = false;

    //    // 2. Apply the knockback force (flattened on Y so it doesn't launch into the sky)
    //    direction.y = 0;
    //    rb.AddForce(direction.normalized * force, ForceMode.Impulse);

    //    // 3. Wait for knockback to finish
    //    yield return new WaitForSeconds(knockbackDuration);

    //    // 4. Reset velocity, disable physics, and turn NavMeshAgent back on
    //    rb.linearVelocity = Vector3.zero; // Use rb.velocity if on Unity 2022 or older
    //    rb.isKinematic = true;
    //    agent.enabled = true;
    //}
}