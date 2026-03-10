using System;
using UnityEngine;

namespace TaigaSurvival.Progression
{
    public class ProgressionSystem : MonoBehaviour
    {
        [SerializeField] private int currentLevel = 1;
        [SerializeField] private int currentExp;
        [SerializeField] private int expForNextLevel = 100;

        public int CurrentLevel => currentLevel;
        public int CurrentExp => currentExp;

        public event Action<int> OnLevelUp;

        public void AddExperience(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            currentExp += amount;
            while (currentExp >= expForNextLevel)
            {
                currentExp -= expForNextLevel;
                currentLevel++;
                expForNextLevel = Mathf.RoundToInt(expForNextLevel * 1.35f);
                OnLevelUp?.Invoke(currentLevel);
            }
        }
    }
}
