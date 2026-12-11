using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraBehaviour : MonoBehaviour
{
    [Header("Camera References")]
    private PlayerController timeApe;
    private CinemachineCamera cinemachineCamera;
    private CinemachineRotationComposer composer;
    [SerializeField] private Combat combat;

    [Header("Sensitivity")]
    [SerializeField] private float xSens;
    [SerializeField] private float YSens;
    private CinemachineInputAxisController inputAxisController;

    [Header("Rotation Properties")]
    [SerializeField] private float zTargetOffset = -1f;
    [SerializeField] private float lockOnRange = 20f;
    public bool isAiming { get; private set; } = false;

    [Header("Camera Target")]
    public Transform targetReference;

    [Header("Input Collection")]
    private InputAction m_aim;

    void Awake()
    {
        timeApe = FindAnyObjectByType<PlayerController>();
        m_aim = InputSystem.actions.FindAction("Aim");
        cinemachineCamera = FindAnyObjectByType<CinemachineCamera>();
        composer = FindAnyObjectByType<CinemachineRotationComposer>();
        combat = GetComponent<Combat>();
        inputAxisController = FindAnyObjectByType<CinemachineInputAxisController>();
    }

    void Update()
    {
        targetReference = combat.target;
        HandleCameraLockOn(ref cinemachineCamera, ref composer, lockOnRange, zTargetOffset, m_aim.WasPressedThisFrame(), timeApe.transform, ref targetReference);
    }

    void HandleCameraLockOn(ref CinemachineCamera camera, ref CinemachineRotationComposer cameraRotation, float lockDistance, float zOffset, bool conditionMet, Transform playerPos, ref Transform targetPos)
    {
        float distance = Vector3.Distance(playerPos.position, targetPos.position);

        if (targetPos != null)
        {
            if (conditionMet && !isAiming && distance < lockDistance)
            {
                camera.LookAt = targetPos;
                camera.Follow = playerPos;
                cameraRotation.TargetOffset.z = zOffset;
                isAiming = true;
                return;
            }

            else if (conditionMet && isAiming || distance > lockDistance)
            {
                camera.LookAt = playerPos;
                camera.Follow = playerPos;
                cameraRotation.TargetOffset.z = 0f;
                isAiming = false;
                return;
            }
        }
        else
        {
            Debug.Log("No target to lock on");
            return;
        }
    }
}
