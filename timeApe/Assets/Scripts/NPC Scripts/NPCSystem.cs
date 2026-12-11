using System.Collections;
using TMPro;
using UnityEngine;

public class NPCSystem : MonoBehaviour, IInteractable
{
    public NPCData npcData;
    private DialogueManager dialogueManager;
    private QuestManager questManager;
    private GameObject player;
    public Transform playerTransform;
    public float rotationSpeed = 5f;
    private Coroutine lookAtCoroutine;
    public bool inRange;


    void Start()
    {
        inRange = false;
        player = GameObject.FindGameObjectWithTag("Player");
        dialogueManager = DialogueManager.Instance;
        questManager = QuestManager.Instance;
    }

    void Update()
    {
        if (inRange == true)
        {
            StartCoroutine(LookAtPlayer());
        }
        else StopAllCoroutines();
    }
    


    private IEnumerator LookAtPlayer()
    {
        //calculates target direction
        Vector3 targetDirection = playerTransform.position - transform.position;
        targetDirection.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            yield return null;
        }

        transform.rotation = targetRotation;
    }

    public Transform GetTransform()
    {
        return transform;
    }

    public void Interact()
    {
        Debug.Log("interact");
        if (npcData == null || dialogueManager.IsDialogueActive)
        {
            return;
        }

        if (!string.IsNullOrEmpty(npcData.npcID))
        {
            questManager.AdvanceObjective(ObjectiveType.TalkTo, npcData.npcID, 1);
        }

        foreach (DialogueData dialogue in npcData.dialogues)
        {
            if (dialogue == null)
            {
                continue;
            }
            if (dialogueManager.StartDialogue(dialogue) != null)
            {
                break;
            }
        }
    }

    public bool CanInteract()
    {
        if (playerTransform == null)
        {
            if (player != null) playerTransform = player.transform;
        }
        if (playerTransform != null)
        {
            if (lookAtCoroutine != null) StopCoroutine(lookAtCoroutine);

            lookAtCoroutine = StartCoroutine(LookAtPlayer());
        }
        return inRange;
    }
}
