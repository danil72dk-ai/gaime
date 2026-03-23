using UnityEngine;
using TaigaSurvival.Inventory;
using TaigaSurvival.Data;

namespace TaigaSurvival.Building
{
    public class BuildingSystem : MonoBehaviour
    {
        [System.Serializable]
        public class BuildableEntry
        {
            public BuildableType type;
            public ItemDefinition requiredItem;
            public int requiredAmount = 1;
            public GameObject prefab;
        }

        [SerializeField] private Camera playerCamera;
        [SerializeField] private LayerMask placementMask;
        [SerializeField] private PlayerInventory inventory;
        [SerializeField] private BuildableEntry[] buildables;

        public bool TryBuild(BuildableType type)
        {
            BuildableEntry entry = FindEntry(type);
            if (entry == null || entry.prefab == null || entry.requiredItem == null)
                return false;
            if (inventory.Count(entry.requiredItem) < entry.requiredAmount)
                return false;

            if (!Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out var hit, 8f, placementMask))
                return false;

            Instantiate(entry.prefab, hit.point, Quaternion.identity);
            inventory.Consume(entry.requiredItem, entry.requiredAmount);
            return true;
        }

        private BuildableEntry FindEntry(BuildableType type)
        {
            foreach (var entry in buildables)
                if (entry.type == type) return entry;
            return null;
        }
    }
}
