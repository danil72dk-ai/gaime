namespace TaigaSurvival.Inventory
{
    [System.Serializable]
    public class InventorySlot
    {
        public ItemData item;
        public int amount;
        public int durability;

        public bool IsEmpty => item == null || amount <= 0;

        public void Clear()
        {
            item = null;
            amount = 0;
            durability = 0;
        }
    }
}
