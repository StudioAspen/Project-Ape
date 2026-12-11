using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class InteractController : MonoBehaviour
{
    public bool isInteracting = false;
    private PlayerInput inputActions;

    void Awake()
    {
        inputActions = new PlayerInput();
    }
    void OnEnable()
    {
        inputActions.Enable();

        inputActions.Player.Interact.performed += ctx => isInteracting = !isInteracting;
    }
    void OnDisable()
    {
        inputActions.Disable();
    }

    void Update()
    {
        IInteractable interactable = GetInteractable();
        if (isInteracting)
        {
            if (interactable != null)
            {
                interactable.Interact();
            }
        }
    }

    public IInteractable GetInteractable()
    {
        List<IInteractable> interactableList = new List<IInteractable>();
        float interactRange = 8f;
        Collider[] colliders = Physics.OverlapSphere(transform.position, interactRange);
        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent(out IInteractable interactable))
            {
                interactableList.Add(interactable);
            }
        }

        IInteractable closestInteractable = null;
        foreach (IInteractable interactable in interactableList)
        {
            if (closestInteractable == null)
            {
                closestInteractable = interactable;
                closestInteractable.CanInteract();
            }
            else if (Vector3.Distance(transform.position, interactable.GetTransform().position) < Vector3.Distance(transform.position, closestInteractable.GetTransform().position))
            {
                closestInteractable = interactable;
                closestInteractable.CanInteract();
            }
        }

        return closestInteractable;
    }
}
