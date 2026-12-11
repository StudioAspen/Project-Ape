using UnityEngine;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;
using StarterAssets;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public bool IsDialogueActive => CurrentNode != null;
    public DialogueNode CurrentNode { get; private set; }
    public List<DialogueChoice> CurrentValidChoices { get; private set; }

    private DialogueData currentDialogue;
    private GameObject player;

    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private Button choiceButtonPrefab;

    private readonly List<Button> spawnedButtons = new List<Button>();
    
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        dialoguePanel.SetActive(false);
    }
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public DialogueNode StartDialogue(DialogueData dialogue)
    {
        player.GetComponent<ThirdPersonController>().enabled = false;
        if (dialogue == null)
        {
            return null;
        }

        currentDialogue = dialogue;
        DialogueNode startNode = FindValidEntryNode(dialogue);

        if (startNode != null)
        {
            dialoguePanel.SetActive(true);
            SetCurrentNode(startNode);
            return CurrentNode;
        }

        EndDialogue();
        return null;
    }

    public DialogueNode SelectChoice(DialogueChoice choice)
    {
        if (choice == null || currentDialogue == null)
        {
            return null;
        }

        ExecuteChoiceAction(choice);

        if (string.IsNullOrEmpty(choice.nextNodeID))
        {
            EndDialogue();
            return null;
        }

        DialogueNode nextNode = currentDialogue.GetNodeByID(choice.nextNodeID);
        if (nextNode != null)
        {
            SetCurrentNode(nextNode);
            return CurrentNode;
        }

        EndDialogue();
        return null;
    }

    public void EndDialogue()
    {
        currentDialogue = null;
        CurrentNode = null;
        if (CurrentValidChoices != null) CurrentValidChoices.Clear();
        ClearChoiceButtons();
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
        player.GetComponent<ThirdPersonController>().enabled = true;
    }

    private DialogueNode FindValidEntryNode(DialogueData dialogue)
    {
        foreach (string nodeID in dialogue.entryNodeIDs)
        {
            DialogueNode candidate = dialogue.GetNodeByID(nodeID);
            if (candidate != null && AreConditionsMet(candidate.startConditions))
            {
                return candidate;
            }
        }
        return null;
    }

    private void SetCurrentNode(DialogueNode node)
    {
        CurrentNode = node;
        CurrentValidChoices = node.choices != null ? node.choices.FindAll(c => AreConditionsMet(c.conditions)) : new List<DialogueChoice>();

        UpdateUI(node);
    }

    private bool AreConditionsMet(List<DialogueCondition> conditions)
    {
        foreach (var cond in conditions)
        {
            if (cond.targetQuest == null)
            {
                continue;
            }
            if (QuestManager.Instance.GetQuestState(cond.targetQuest) != cond.requiredState)
            {
                return false;
            }
        }
        return true;
    }

    private void ExecuteChoiceAction(DialogueChoice choice)
    {
        switch (choice.action)
        {
            case DialogueTriggerAction.StartQuest:
                QuestManager.Instance.StartQuest(choice.actionQuest);
                break;
            case DialogueTriggerAction.CompleteQuest:
                QuestManager.Instance.CompleteQuest(choice.actionQuest);
                break;
            case DialogueTriggerAction.AdvanceObjective:
                QuestManager.Instance.AdvanceObjective(ObjectiveType.TalkTo, choice.actionTargetID, 1);
                break;
        }
    }

    private void ClearChoiceButtons()
    {
        foreach (Button btn in spawnedButtons)
        {
            if (btn != null)
            {
                Destroy(btn.gameObject);
            }
        }
        spawnedButtons.Clear();
    }

    private void UpdateUI(DialogueNode node)
    {
        nameText.text = node.npcName;
        dialogueText.text = node.dialogueText;

        ClearChoiceButtons();

        if (CurrentValidChoices.Count == 0)
        {
            Button endBtn = Instantiate(choiceButtonPrefab, choicesContainer);
            endBtn.GetComponentInChildren<TextMeshProUGUI>().text = "Continue";
            endBtn.onClick.AddListener(EndDialogue);
            spawnedButtons.Add(endBtn);
            return;
        }

        foreach (DialogueChoice choice in CurrentValidChoices)
        {
            Button btn = Instantiate(choiceButtonPrefab, choicesContainer);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = choice.choiceText;

            DialogueChoice capturedChoice = choice;
            btn.onClick.AddListener(() => SelectChoice(capturedChoice));
            spawnedButtons.Add(btn);
        }
    }
}
