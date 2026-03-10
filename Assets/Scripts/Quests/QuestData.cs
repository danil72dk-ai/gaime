using UnityEngine;

namespace TaigaSurvival.Quests
{
    [CreateAssetMenu(menuName = "Taiga/Quests/Quest")]
    public class QuestData : ScriptableObject
    {
        public string questId;
        public string title;
        [TextArea] public string description;
        public int targetAmount = 1;
        public int rewardExperience = 100;
    }
}
