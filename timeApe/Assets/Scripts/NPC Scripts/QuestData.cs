using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.U2D;

public enum QuestState { NotStarted, InProgress, ReadyToTurnIn, Completed }
public enum ObjectiveType { TalkTo, Challenge }

[CreateAssetMenu(fileName = "NewQuest", menuName = "Narrative/Quest")]
public class QuestData : ScriptableObject
{
    public string questID;
    public string questTitle;
    [TextArea(2,4)] public string description;

    public List<QuestData> prereqQuests = new List<QuestData>();
    public List<QuestObjective> objectives = new List<QuestObjective>();
    public QuestReward rewards;

    private void OnValidate()
    {
        if (string.IsNullOrEmpty(questID))
        {
            questID = name.Replace(" ", "_").ToLower();
        }
    }
}

[Serializable]
public class QuestObjective
{
    public string objectiveID;
    public ObjectiveType type;
    public string description;
    public string targetID;
    public int requiredAmount = 1;
}

[Serializable] 
public class QuestProgress
{
    public QuestData questData;
    public QuestState state;
    public List<ObjectiveProgress> objectives = new List<ObjectiveProgress>();
    public int objectiveCounts;

    public QuestProgress(QuestData quest)
    {
        questData = quest;
        state = QuestState.InProgress;
        foreach (var obj in quest.objectives)
        {
            objectives.Add(new ObjectiveProgress(obj));
        }
        objectiveCounts = quest.objectives.Count;
    }

    public bool AllObjectivesComplete()
    {
        foreach (var obj in objectives)
        {
            if (!obj.IsComplete)
            {
                return false;
            }
        }
        return true;
    }
}

[Serializable]
public class ObjectiveProgress
{
    public QuestObjective objectiveData;
    public int currentAmount;
    public bool IsComplete => currentAmount >= objectiveData.requiredAmount;

    public ObjectiveProgress(QuestObjective data)
    {
        objectiveData = data;
        currentAmount = 0;
    }
}

[Serializable]
public class QuestReward
{
    public int amount;
    public List<string> rewardItemIDs = new List<string>();
}