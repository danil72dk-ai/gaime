using UnityEngine;

namespace TaigaSurvival.Inventory
{
    public enum ItemCategory
    {
        Resource,
        Tool,
        Weapon,
        Consumable,
        Clothing,
        Building,
        Quest
    }

    [CreateAssetMenu(menuName = "Taiga/Inventory/Item")]
    public class ItemData : ScriptableObject
    {
        public string itemId;
        public string displayName;
        [TextArea] public string description;
        public ItemCategory category;
        public Sprite icon;
        public bool stackable = true;
        public int maxStack = 20;
        public float weight = 0.1f;
        public float warmthBonus;
        public float hungerRestore;
        public float thirstRestore;
        public float energyRestore;
        public int durabilityMax;
    }
}
