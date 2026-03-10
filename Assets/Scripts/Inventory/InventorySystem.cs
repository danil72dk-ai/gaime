using System;
using System.Collections.Generic;
using UnityEngine;

namespace TaigaSurvival.Inventory
{
    public class InventorySystem : MonoBehaviour
    {
        [SerializeField] private int capacity = 36;
        [SerializeField] private List<InventorySlot> slots = new();

        public IReadOnlyList<InventorySlot> Slots => slots;
        public event Action OnInventoryChanged;

        private void Awake()
        {
            for (int i = slots.Count; i < capacity; i++)
            {
                slots.Add(new InventorySlot());
            }
        }

        public bool HasItems(ItemData item, int amount)
        {
            int total = 0;
            foreach (var slot in slots)
            {
                if (slot.item == item)
                {
                    total += slot.amount;
                    if (total >= amount)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool TryAdd(ItemData item, int amount = 1)
        {
            if (item == null || amount <= 0)
            {
                return false;
            }

            int left = amount;

            if (item.stackable)
            {
                foreach (var slot in slots)
                {
                    if (slot.item == item && slot.amount < item.maxStack)
                    {
                        int canAdd = Mathf.Min(left, item.maxStack - slot.amount);
                        slot.amount += canAdd;
                        left -= canAdd;
                        if (left <= 0)
                        {
                            NotifyChanged();
                            return true;
                        }
                    }
                }
            }

            foreach (var slot in slots)
            {
                if (slot.IsEmpty)
                {
                    slot.item = item;
                    slot.amount = item.stackable ? Mathf.Min(left, item.maxStack) : 1;
                    slot.durability = item.durabilityMax;
                    left -= slot.amount;

                    if (left <= 0)
                    {
                        NotifyChanged();
                        return true;
                    }
                }
            }

            NotifyChanged();
            return left <= 0;
        }

        public bool Remove(ItemData item, int amount)
        {
            if (!HasItems(item, amount))
            {
                return false;
            }

            int left = amount;
            foreach (var slot in slots)
            {
                if (slot.item != item)
                {
                    continue;
                }

                int take = Mathf.Min(left, slot.amount);
                slot.amount -= take;
                left -= take;

                if (slot.amount <= 0)
                {
                    slot.Clear();
                }

                if (left <= 0)
                {
                    break;
                }
            }

            NotifyChanged();
            return true;
        }

        private void NotifyChanged() => OnInventoryChanged?.Invoke();
    }
}
