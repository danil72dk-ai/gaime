using System;
using System.Collections.Generic;
using UnityEngine;

namespace TaigaSurvival.Quests
{
    [Serializable]
    public class QuestObjective
    {
        public string objectiveId;
        public string description;
        public bool completed;
    }

    [Serializable]
    public class QuestData
    {
        public string questId;
        public string title;
        public bool isMainQuest;
        public bool completed;
        public List<QuestObjective> objectives = new();
    }

    public class QuestSystem : MonoBehaviour
    {
        [SerializeField] private List<QuestData> quests = new();

        private void Start()
        {
            if (quests.Count == 0)
                SeedMainQuestline();
        }

        public void CompleteObjective(string questId, string objectiveId)
        {
            QuestData quest = quests.Find(q => q.questId == questId);
            if (quest == null || quest.completed) return;

            QuestObjective objective = quest.objectives.Find(o => o.objectiveId == objectiveId);
            if (objective == null) return;
            objective.completed = true;

            quest.completed = quest.objectives.TrueForAll(o => o.completed);
        }

        private void SeedMainQuestline()
        {
            quests.Add(new QuestData
            {
                questId = "main_rescue",
                title = "Сигнал спасателям",
                isMainQuest = true,
                objectives = new List<QuestObjective>
                {
                    new() { objectiveId = "find_crash", description = "Найти обломки вертолёта" },
                    new() { objectiveId = "find_map", description = "Найти карту региона" },
                    new() { objectiveId = "find_radio", description = "Найти старую радиостанцию" },
                    new() { objectiveId = "repair_generator", description = "Починить генератор" },
                    new() { objectiveId = "send_signal", description = "Подать сигнал спасателям" }
                }
            });
        }
    }
}
