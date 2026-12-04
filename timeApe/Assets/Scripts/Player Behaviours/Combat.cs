using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Combat : MonoBehaviour
{
    private PlayerController timeApe;

    [Header("References")]
    private CinemachineCamera cinemachineCamera;
    private CinemachineRotationComposer composer;
    private Camera cam;
    public GameObject spearPosition;
    public GameObject spear;

    private float timer = 0f;
    private float attackTime = 1.5f;
    private bool isTimeout = true;

    public Transform target;

    public float lockOnRange = 20f;

    // input actions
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
        HandleCameraLockOn();
        HandleAttack();
        HandleAttackTimer();
        DrawCamera();
    }

    void HandleAttack()
    {
        bool pressedAttack = m_throw.WasPressedThisFrame();
        Vector3 spearSpawnPoint = spearPosition.transform.position;
        Quaternion rotation = cam.transform.rotation;

        if (pressedAttack && isTimeout)
        {
            GameObject spearClone = Instantiate(spear, spearSpawnPoint, rotation);
            isTimeout = false;
        }
    }

    //discrepancy in rotation with spear
    void DrawCamera()
    {
        Debug.DrawLine(cam.transform.position, (cam.transform.position + cam.transform.forward * 10f), Color.blue);
    }

    void HandleAttackTimer()
    {
        if (!isTimeout)
        {
            timer += Time.deltaTime;

            if (timer > attackTime)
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
            Debug.Log("found");
        }
        else
        {
            target = null;
        }
    }

    void HandleCameraLockOn()
    {
        float distance = Vector3.Distance(timeApe.transform.position, target.transform.position);
        bool canAim = m_aim.IsPressed() && distance < 10f;

        if (canAim) 
        {
            Debug.Log("aiming");
            cinemachineCamera.LookAt = target;
            composer.TargetOffset.z = -0.5f;
            cinemachineCamera.Follow = timeApe.transform;
        }
        else
        {
            cinemachineCamera.LookAt = timeApe.transform;
            cinemachineCamera.Follow = timeApe.transform;
            composer.TargetOffset.z = 0f;
        }
    }
}
