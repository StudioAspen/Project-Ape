using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewNPC", menuName = "Narrative/NPCData")]
public class NPCData : ScriptableObject
{
    public string npcName;
    public string npcID;
    public List<DialogueData> dialogues = new List<DialogueData>();
    public List<QuestData> quests = new List<QuestData>();
}
