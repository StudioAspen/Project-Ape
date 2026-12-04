using System.Collections;
using UnityEngine;

public class Knockback : MonoBehaviour
{
    private Rigidbody rb;
    public float knockbackForce;
    public float knockbackSpeed;
    private bool isKnockedBack = false;
    public float knockbackDuration = 0.5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void ApplyKnockback(Vector3 direction, float force)
    {
        StartCoroutine(KnockbackRoutine(direction, force));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float force)
    {
        isKnockedBack = true;

        // 1. Turn off NavMeshAgent and enable physics
        //agent.enabled = false;
        rb.isKinematic = false;

        // 2. Apply the knockback force (flattened on Y so it doesn't launch into the sky)
        direction.y = 0;
        rb.AddForce(direction.normalized * force, ForceMode.Impulse);

        // 3. Wait for knockback to finish
        yield return new WaitForSeconds(knockbackDuration);

        // 4. Reset velocity, disable physics, and turn NavMeshAgent back on
        rb.linearVelocity = Vector3.zero; // Use rb.velocity if on Unity 2022 or older
        rb.isKinematic = true;
        //agent.enabled = true;
    }
}
