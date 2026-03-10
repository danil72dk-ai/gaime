using System.Collections.Generic;
using TaigaSurvival.Progression;
using UnityEngine;

namespace TaigaSurvival.Quests
{
    public class QuestSystem : MonoBehaviour
    {
        [System.Serializable]
        public class QuestState
        {
            public QuestData data;
            public int progress;
            public bool completed;
        }

        [SerializeField] private ProgressionSystem progression;
        [SerializeField] private List<QuestState> activeQuests = new();

        public IReadOnlyList<QuestState> ActiveQuests => activeQuests;

        public void StartQuest(QuestData quest)
        {
            if (quest == null)
            {
                return;
            }

            if (activeQuests.Exists(q => q.data == quest))
            {
                return;
            }

            activeQuests.Add(new QuestState { data = quest, progress = 0, completed = false });
        }

        public void AddProgress(string questId, int amount = 1)
        {
            foreach (var quest in activeQuests)
            {
                if (quest.data.questId != questId || quest.completed)
                {
                    continue;
                }

                quest.progress += amount;
                if (quest.progress >= quest.data.targetAmount)
                {
                    quest.completed = true;
                    progression.AddExperience(quest.data.rewardExperience);
                }
            }
        }
    }
}
