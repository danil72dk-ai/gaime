using System.Collections.Generic;
using UnityEngine;
using TaigaSurvival.Data;

namespace TaigaSurvival.Inventory
{
    public class PlayerInventory : MonoBehaviour
    {
        [SerializeField] private int capacity = 36;
        [SerializeField] private List<InventorySlot> slots = new();

        public IReadOnlyList<InventorySlot> Slots => slots;

        private void Awake()
        {
            while (slots.Count < capacity)
                slots.Add(new InventorySlot());
        }

        public bool AddItem(ItemDefinition item, int amount = 1)
        {
            if (item == null || amount <= 0) return false;

            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].item == item && slots[i].amount < item.maxStack)
                {
                    int canAdd = Mathf.Min(amount, item.maxStack - slots[i].amount);
                    slots[i] = new InventorySlot { item = item, amount = slots[i].amount + canAdd };
                    amount -= canAdd;
                    if (amount == 0) return true;
                }
            }

            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].IsEmpty)
                {
                    int placed = Mathf.Min(amount, item.maxStack);
                    slots[i] = new InventorySlot { item = item, amount = placed };
                    amount -= placed;
                    if (amount == 0) return true;
                }
            }

            return false;
        }

        public bool Consume(ItemDefinition item, int amount = 1)
        {
            if (item == null || amount <= 0) return false;
            int total = Count(item);
            if (total < amount) return false;

            for (int i = 0; i < slots.Count && amount > 0; i++)
            {
                if (slots[i].item != item) continue;
                int take = Mathf.Min(amount, slots[i].amount);
                int left = slots[i].amount - take;
                slots[i] = left <= 0 ? new InventorySlot() : new InventorySlot { item = item, amount = left };
                amount -= take;
            }
            return true;
        }

        public int Count(ItemDefinition item)
        {
            int total = 0;
            foreach (var slot in slots)
                if (slot.item == item) total += slot.amount;
            return total;
        }
    }
}
