using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Spear : MonoBehaviour
{
    [Header("Capture Object Collection")]
    [SerializeField] private List<GameObject> placeHolderParents;
    [SerializeField] private GameObject captureObject;

    [Header("<SPEAR PROPERTIES>")]

    [Header("Spear Throw")]
    [SerializeField] private float throwForce = 3f;
    [SerializeField] private float pullSpeed = 6f;
    [SerializeField] private float throwOffset = 0.5f;
    [SerializeField] private Vector3 spawnDirection;
    private GameObject spawnPoint;

    [Header("Spear Pull")]
    [SerializeField] private float destroyDistance = 1f;
    [SerializeField] private float pullTargetOffsetY = 1.5f;
    [SerializeField] private float pullTargetOffsetZ = 1.5f;

    [Header("Misc References")]
    private bool canPull = false;
    private Rigidbody rb;
    private bool isGrounded;
    private PlayerController timeApe;
    private Combat combatComponent;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        timeApe = FindAnyObjectByType<PlayerController>();
        combatComponent = timeApe.GetComponent<Combat>();
        spawnDirection = combatComponent.spearSpawnPoint.transform.forward;
        spawnPoint = combatComponent.spearSpawnPoint;
    }

    void Update()
    {
        PullTarget(spawnPoint.transform, pullSpeed, pullTargetOffsetY, pullTargetOffsetZ, ref placeHolderParents);
        HandleGravity(isGrounded, ref rb);
        HandleCaptureObjInstance(ref placeHolderParents);
        isGrounded = timeApe.isGrounded;
    }

    void FixedUpdate()
    {
        ShootSpear(!rb.isKinematic, spawnDirection, throwForce, throwOffset);
    }

    #region Spear Movement

    void ShootSpear(bool isConditionMet, Vector3 direction, float speed, float yShotOffSet) 
    {
        if (isConditionMet)
        {
            Vector3 shotDirection = direction * speed;
            Vector3 shotOffSet = Vector3.up * yShotOffSet;

            Vector3 finalDirection = shotDirection + shotOffSet;

            rb.AddForce(finalDirection, ForceMode.Impulse);
        } 
    }

    

    void HandleGravity(bool isConditionMet, ref Rigidbody rigidbody)
    {
        if (isConditionMet)
        {
            rigidbody.useGravity = false;
        }
        else
        {
            rigidbody.useGravity = true;
        }
    }

    #endregion

    #region Spear Collision Behaviour
    void OnCollisionEnter(Collision collision)
    {
        FetchInitialCollision(ref collision, ref rb, ref captureObject);
        CacheCaptureObj("c_placeholder", ref placeHolderParents);
    }

    void FetchInitialCollision(ref Collision c, ref Rigidbody rigidbody, ref GameObject captureObject)
    {
        GameObject spearParent = null;
        rigidbody.isKinematic = true;
        bool isTouchingEnemy = c.gameObject.transform.CompareTag("Enemy");

        if (isTouchingEnemy)
        {
            spearParent = Instantiate(captureObject, c.transform.position, Quaternion.identity);
            c.transform.SetParent(spearParent.transform);
            c.transform.GetComponent<Rigidbody>().isKinematic = true;
            this.transform.SetParent(spearParent.transform);
            canPull = true;
            return;
        }

        else if (this.transform.parent == null && canPull)
        {
            StartCoroutine(HandleDestroy(3f));
            return;
        }

        else
        {
            StartCoroutine(HandleDestroy(3f));
            return;
        }
    }
    #endregion

    #region Capture Object Handlers

    /*This logic decouples the use of modifying the enemies transform to create movement 
    when pulling the enemy towards you. When the spear ONLY collides with an enemy, the spear and the enemy
    become children to the capture object. The capture object(s) is instantiated at the spears position of collision, 
    and that is the object that is pulled towards the player. All without modifying its childrens transform code. Think 
    of scooping up rocks with a shovel.*/
    void PullTarget(Transform pull_to_target, float pull_speed, float yTargetOffset, float zTargetOffset, ref List<GameObject> parentObjects)
    {
        Vector3 offSet = pull_to_target.position + (Vector3.up * yTargetOffset) + (pull_to_target.forward * zTargetOffset);

        if (canPull)
        {
            for (int i = 0; i < parentObjects.Count; i++)
            {
                parentObjects[i].transform.position = Vector3.Lerp(parentObjects[i].transform.position, offSet, Mathf.Pow(pull_speed, 1.25f) * Time.deltaTime);
            }
        }
    }

    bool CheckCaptureObjPosition(Transform pull_target, float yTargetOffset, float zTargetOffset, float distance, ref List<GameObject> parentObjects)
    {
        Vector3 offSet = pull_target.position + (Vector3.up * yTargetOffset) + (pull_target.forward * zTargetOffset);

        for (int i = 0; i < parentObjects.Count; i++)
        {
            float d = Vector3.Distance(offSet, parentObjects[i].transform.position);

            if (d < distance)
            {
                return true;
            }
        }

        return false;
    }

    void HandleCaptureObjInstance(ref List<GameObject> parentObjects)
    {
        bool close = CheckCaptureObjPosition(spawnPoint.transform, pullTargetOffsetY, pullTargetOffsetZ, destroyDistance, ref placeHolderParents);

        if (close)
        {
            for (int i = 0; i < parentObjects.Count; i++)
            {
                foreach (Transform child in parentObjects[i].transform)
                {
                    if (child.GetComponent<Rigidbody>() != null)
                    {
                        child.GetComponent<Rigidbody>().isKinematic = false;
                    }

                    child.SetParent(null);
                }

                Destroy(parentObjects[i]);
            }
        }
    }

    void CacheCaptureObj(string identifier, ref List<GameObject> parentObjects)
    {
        GameObject.FindGameObjectsWithTag(identifier, parentObjects);
    }

    #endregion

    #region Spear Instance Handlers
    IEnumerator HandleDestroy(float time)
    {
        yield return new WaitForSeconds(time);

        Destroy(this.gameObject);
    }
    #endregion
}

