using UnityEngine;
using UnityEngine.InputSystem;

public class Combat : MonoBehaviour
{
    [Header("References")]
    public GameObject spearSpawn;
    [SerializeField] private GameObject spear;
    private PlayerController timeApe;

    [Header("Rotation Properties")]
    [SerializeField] private float lockOnRange = 20f;

    [Header("Combat Cooldown")]
    [SerializeField] private float attackTime = 1.5f;
    [SerializeField] private bool isTimeout = true;
    private float timer = 0f;

    [Header("Enemy Collection")]
    public Transform target;

    [Header("Input Collection")]
    private InputAction m_throw;

    void Awake()
    {
        CacheReferences();
    }

    #region References
    void CacheReferences()
    {
        timeApe = FindAnyObjectByType<PlayerController>();
        m_throw = InputSystem.actions.FindAction("Throw");
        InvokeRepeating(nameof(EnemyCheck), 0f, 2f);
    }

    #endregion

    void Update()
    {
        InstantiateWeapon(ref spear, spearSpawn.transform.position, spearSpawn.transform.rotation, m_throw.WasPressedThisFrame());
        HandleAttackTimer(attackTime);
    }

    void InstantiateWeapon(ref GameObject weapon, Vector3 startPoint, Quaternion startRotation, bool attackCondition)
    {
        if (attackCondition && isTimeout)
        {
            Instantiate(weapon, startPoint, startRotation);
            isTimeout = false;
        }
    }

    void HandleAttackTimer(float time)
    {
        if (!isTimeout)
        {
            timer += Time.deltaTime;

            if (timer > time)
            {
                isTimeout = true;
                timer = 0f;
            }
        }
    }

    void EnemyCheck()
    {
        string enemyTag = "Enemy";

        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        float shortestDistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach (GameObject enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distanceToEnemy < shortestDistance) // calculates the closest enemy
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
        {
            target = nearestEnemy.transform;
            Debug.Log(target.position);
        }
        else
        {
            target = null;
        }
    }
}
