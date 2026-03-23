using System;
using TaigaSurvival.Data;

namespace TaigaSurvival.Inventory
{
    [Serializable]
    public struct InventorySlot
    {
        public ItemDefinition item;
        public int amount;

        public bool IsEmpty => item == null || amount <= 0;
    }
}
