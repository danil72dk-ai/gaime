using UnityEngine;

namespace TaigaSurvival.Core
{
    public class ProgressionSystem : MonoBehaviour
    {
        [SerializeField] private int level = 1;
        [SerializeField] private int experience;
        [SerializeField] private AnimationCurve xpCurve = AnimationCurve.Linear(1, 100, 20, 5000);

        public int Level => level;

        public void AddExperience(int amount)
        {
            experience += Mathf.Max(0, amount);
            while (experience >= RequiredXp(level + 1))
                level++;
        }

        public void RewardExplore() => AddExperience(25);
        public void RewardBuild() => AddExperience(40);
        public void RewardHunt() => AddExperience(50);
        public void RewardQuest() => AddExperience(100);

        private int RequiredXp(int targetLevel) => Mathf.RoundToInt(xpCurve.Evaluate(targetLevel));
    }
}
