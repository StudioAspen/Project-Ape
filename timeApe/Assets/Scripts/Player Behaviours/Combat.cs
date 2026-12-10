using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Combat : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject spearSpawn;
    [SerializeField] private GameObject spear;
    private PlayerController timeApe;
    private CinemachineCamera cinemachineCamera;
    private CinemachineRotationComposer composer;
    private Camera cam;

    [Header("Rotation Properties")]
    [SerializeField] private float zTargetOffset = -1f;
    [SerializeField] private float lockOnRange = 20f;
    public bool isAiming { get; private set; }
    private bool pressedAttack;
    private bool canAim;

    [Header("Combat Cooldown")]
    [SerializeField] private float attackTime = 1.5f;
    [SerializeField] private bool isTimeout = true;
    private float timer = 0f;

    [Header("Enemy Collection")]
    public Transform target;

    [Header("Input Collection")]
    private InputAction m_throw;
    private InputAction m_aim;

    void Awake()
    {
        CacheReferences();
    }

    #region References
    void CacheReferences()
    {
        timeApe = FindAnyObjectByType<PlayerController>();
        m_throw = InputSystem.actions.FindAction("Throw");
        m_aim = InputSystem.actions.FindAction("Aim");
        cinemachineCamera = FindAnyObjectByType<CinemachineCamera>();
        InvokeRepeating(nameof(EnemyCheck), 0f, 2f);
        cam = FindAnyObjectByType<Camera>();
        composer = FindAnyObjectByType<CinemachineRotationComposer>();
    }

    #endregion

    void Update()
    {
        pressedAttack = m_throw.WasPressedThisFrame();
        canAim = m_aim.WasPressedThisFrame();
        HandleCameraLockOn(ref cinemachineCamera, ref composer, zTargetOffset, Keyboard.current.rKey.IsPressed(), timeApe.transform, target); // this is causing errors when i move away from a target
        InstantiateWeapon(ref spear, spearSpawn.transform.position, Quaternion.identity, pressedAttack);
        HandleAttackTimer(attackTime);
    }

    void InstantiateWeapon(ref GameObject weapon, Vector3 startPoint, Quaternion startRotation, bool attackCondition)
    {
        Vector3 weaponSpawnPoint = spearSpawn.transform.position;
        Quaternion rotation = cam.transform.rotation;

        if (attackCondition && isTimeout)
        {
            Instantiate(weapon, weaponSpawnPoint, rotation);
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

        if (nearestEnemy != null && shortestDistance <= lockOnRange)
        {
            target = nearestEnemy.transform;
            Debug.Log(target.position);
        }
        else
        {
            target = null;
        }
    }

    void HandleCameraLockOn(ref CinemachineCamera camera, ref CinemachineRotationComposer cameraRotation, float zOffset, bool conditionMet, Transform playerPos, Transform targetPos)
    {
        if (targetPos != null)
        {
        float distance = Vector3.Distance(playerPos.position, targetPos.position);

        if (conditionMet && distance < 10f) 
        {
            camera.LookAt = targetPos;
            camera.Follow = playerPos;
            cameraRotation.TargetOffset.z = zOffset;
            isAiming = true;

        }
        else
        {
            camera.LookAt = timeApe.transform;
            camera.Follow = timeApe.transform;
            cameraRotation.TargetOffset.z = 0f;
            isAiming = false;
        }
    }
    else
        {
            return;
        }
    }
}
