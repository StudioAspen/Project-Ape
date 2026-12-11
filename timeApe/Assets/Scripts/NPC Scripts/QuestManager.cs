using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }
    private readonly Dictionary<string, QuestProgress> questLog = new Dictionary<string, QuestProgress>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public bool CanStartQuest(QuestData quest)
    {
        if (quest == null || questLog.ContainsKey(quest.questID))
        {
            return false;
        }

        foreach (var prereq in quest.prereqQuests)
        {
            if (GetQuestState(prereq) != QuestState.Completed)
            {
                return false;
            }
        }
        return true;
    }

    public bool StartQuest(QuestData quest)
    {
        if (!CanStartQuest(quest))
        {
            return false;
        }

        questLog.Add(quest.questID, new QuestProgress(quest));
        return true;
    }

    public bool AdvanceObjective(ObjectiveType type, string targetID, int amount = 1)
    {
        bool anyQuestUpdated = false;

        foreach (var progress in questLog.Values)
        {
            if (progress.state != QuestState.InProgress)
            {
                continue;
            }

            bool changed = false;
            foreach (var obj in progress.objectives)
            {
                if (!obj.IsComplete && obj.objectiveData.type == type && obj.objectiveData.targetID == targetID)
                {
                    obj.currentAmount = Mathf.Min(obj.currentAmount + amount, obj.objectiveData.requiredAmount);
                    changed = true;
                }
            }

            if (changed)
            {
                if (progress.AllObjectivesComplete())
                {
                    progress.state = QuestState.ReadyToTurnIn;
                }
                anyQuestUpdated = true;
            }
        }
        return anyQuestUpdated;
    }

    public bool CompleteQuest(QuestData quest)
    {
        if (quest == null || !questLog.TryGetValue(quest.questID, out var progress))
        {
            return false;
        }

        if (progress.state == QuestState.ReadyToTurnIn)
        {
            progress.state = QuestState.Completed;
            return true;
        }
        return false;
    }

    public QuestState GetQuestState(QuestData quest)
    {
        if (quest == null)
        {
            return QuestState.NotStarted;
        }

        return questLog.TryGetValue(quest.questID, out var progress) ? progress.state : QuestState.NotStarted;
    }

    public QuestProgress GetQuestProgress(string questID)
    {
        questLog.TryGetValue(questID, out var progress);
        return progress;
    }

    public List<QuestProgress> GetAllTrackedQuests() => new List<QuestProgress>(questLog.Values);
}
