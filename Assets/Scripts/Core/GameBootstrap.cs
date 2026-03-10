using TaigaSurvival.AI;
using TaigaSurvival.Building;
using TaigaSurvival.Crafting;
using TaigaSurvival.Inventory;
using TaigaSurvival.Progression;
using TaigaSurvival.Quests;
using TaigaSurvival.Survival;
using TaigaSurvival.World;
using UnityEngine;

namespace TaigaSurvival.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Core links")]
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private InventorySystem inventory;
        [SerializeField] private CraftingSystem crafting;
        [SerializeField] private BuildingSystem building;
        [SerializeField] private QuestSystem quest;
        [SerializeField] private ProgressionSystem progression;
        [SerializeField] private WorldGenerator world;
        [SerializeField] private ChunkStreamer chunkStreamer;
        [SerializeField] private DayNightWeatherSystem weather;
        [SerializeField] private AnimalSpawner animalSpawner;

        private void Start()
        {
            Debug.Log("Taiga: Survival bootstrap initialized");
            ValidateReferences();
        }

        private void ValidateReferences()
        {
            Object[] refs = { playerStats, inventory, crafting, building, quest, progression, world, chunkStreamer, weather, animalSpawner };
            foreach (Object obj in refs)
            {
                if (obj == null)
                {
                    Debug.LogWarning("Missing bootstrap reference. Check scene configuration.");
                }
            }
        }
    }
}
