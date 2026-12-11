using UnityEngine;
using System.Collections.Generic;
using System;

public enum DialogueTriggerAction { None, StartQuest, CompleteQuest, AdvanceObjective }

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Narrative/Dialogue")]
public class DialogueData : ScriptableObject
{
    public List<string> entryNodeIDs = new List<string> { "start" };
    public List<DialogueNode> nodes = new List<DialogueNode>();
    public DialogueNode GetNodeByID(string id) => nodes.Find(n => n.nodeID == id);
}

[Serializable]
public class DialogueNode
{
    public string nodeID;
    public string npcName;
    [TextArea(3,6)] public string dialogueText;
    public bool isEndNode;
    public List<DialogueCondition> startConditions = new List<DialogueCondition>();
    public List<DialogueChoice> choices = new List<DialogueChoice>();
}

[Serializable]
public class DialogueChoice
{
    public string choiceText;
    public string nextNodeID;

    public List<DialogueCondition> conditions = new List<DialogueCondition>();

    public DialogueTriggerAction action;
    public QuestData actionQuest;
    public string actionTargetID;
}

[Serializable]
public class DialogueCondition
{
    public QuestData targetQuest;
    public QuestState requiredState;
}