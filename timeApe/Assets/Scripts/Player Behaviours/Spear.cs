using NUnit.Framework.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEngine;

public class Spear : MonoBehaviour
{
    [Header("Capture Object Collection")]
    [SerializeField] private List<GameObject> placeHolderParents;
    [SerializeField] private GameObject combatPlaceholder;

    private bool canPull = false;
    private Rigidbody rb;
    private bool isGrounded;
    private PlayerController timeApe;
    private Camera cam;

    [Header("Spear Properties")]
    [SerializeField] private float throwForce = 3f;
    [SerializeField] private float pullSpeed = 6f;
    [SerializeField] private float throwOffset = 0.5f;
    [SerializeField] private float destroyDistance = 1f;
    [SerializeField] private float pullTargetOffsetY = 1.5f;
    [SerializeField] private float pullTargetOffsetZ = 1.5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        timeApe = FindAnyObjectByType<PlayerController>();
        cam = FindAnyObjectByType<Camera>();
        isGrounded = timeApe.isGrounded;
    }

    void Update()
    {
        PullObject(timeApe.transform, pullSpeed, pullTargetOffsetY, pullTargetOffsetZ, ref placeHolderParents);
        HandleGravity(isGrounded, ref rb);
        HandleParentInstance(ref placeHolderParents);

    }

    void FixedUpdate()
    {
        ShootSpear(!rb.isKinematic, this.transform.forward, throwForce, throwOffset);
    }

    void OnCollisionEnter(Collision collision)
    {
        FetchInitialCollision(ref collision, ref rb, ref combatPlaceholder);
        CacheParentObject("c_placeholder", ref placeHolderParents);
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
        else if (!isTouchingEnemy && !canPull)
        {
            StartCoroutine(HandleDestroy(3f));
            return;
        }
    }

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

    void PullObject(Transform pull_target, float pull_speed, float yTargetOffset, float zTargetOffset, ref List<GameObject> parentObjects)
    {
        Vector3 offSet = pull_target.position + (Vector3.up * yTargetOffset) + (pull_target.forward * zTargetOffset);

        if (canPull)
        {
            for (int i = 0; i < parentObjects.Count; i++)
            {
                parentObjects[i].transform.position = Vector3.Lerp(parentObjects[i].transform.position, offSet, pull_speed * Time.deltaTime);
            }
        }
    }

    bool CheckObjectPosition(Transform pull_target, float distance, float yTargetOffset, float zTargetOffset, ref List<GameObject> parentObjects)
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

    void HandleParentInstance(ref List<GameObject> parentObjects)
    {
        bool close = CheckObjectPosition(timeApe.transform, destroyDistance, pullTargetOffsetY, pullTargetOffsetZ, ref placeHolderParents);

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

    IEnumerator HandleDestroy(float time)
    {
        yield return new WaitForSeconds(time);

        Destroy(this.gameObject);
    }

    void CacheParentObject(string identifier, ref List<GameObject> parentObjects)
    {
        GameObject.FindGameObjectsWithTag(identifier, parentObjects);
    }
}

