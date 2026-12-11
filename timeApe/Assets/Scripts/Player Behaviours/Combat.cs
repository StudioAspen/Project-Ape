using UnityEngine;
using UnityEngine.InputSystem;

public class Combat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject spear;
    public GameObject spearSpawnPoint;
    private PlayerController timeApe;

    [Header("Combat Cooldown")]
    [SerializeField] private float attackTime = 1.5f;
    [SerializeField] private bool inTimeout = true;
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
        spearSpawnPoint = GameObject.FindGameObjectWithTag("combatSpawn");
    }

    #endregion

    void Update()
    {
        InstantiateWeapon(ref spear, spearSpawnPoint.transform.position, spearSpawnPoint.transform.rotation, m_throw.WasPressedThisFrame());
        HandleCombatTimer(attackTime);
    }

    void InstantiateWeapon(ref GameObject weapon, Vector3 startPoint, Quaternion startRotation, bool attackCondition)
    {
        if (attackCondition && inTimeout)
        {
            Instantiate(weapon, startPoint, startRotation);
            inTimeout = false;
        }
    }

    void HandleCombatTimer(float time)
    {
        if (!inTimeout)
        {
            timer += Time.deltaTime;

            if (timer > time)
            {
                inTimeout = true;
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

            if (distanceToEnemy < shortestDistance)
            {
                shortestDistance = distanceToEnemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null)
        {
            target = nearestEnemy.transform;
        }
        else
        {
            target = null;
        }
    }
}
