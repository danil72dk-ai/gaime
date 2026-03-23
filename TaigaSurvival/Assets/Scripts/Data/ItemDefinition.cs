using UnityEngine;
using TaigaSurvival.Inventory;

namespace TaigaSurvival.Data
{
    [CreateAssetMenu(menuName = "TaigaSurvival/Item Definition")]
    public class ItemDefinition : ScriptableObject
    {
        public string itemId;
        public string displayName;
        [TextArea] public string description;
        public ItemType type;
        public Sprite icon;
        public int maxStack = 20;
        public float calories;
        public float hydration;
        public float warmth;
        public float durability;
        public GameObject worldPrefab;
    }
}
