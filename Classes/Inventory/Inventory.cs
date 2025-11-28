using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

namespace Classes.Inventory {
    public class Inventory : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] public List<InventorySlot> inventorySlots;
        [SerializeField] public int size;
        [SerializeField] public UnityEvent inventoryChanged;

        private void Start() {
            inventoryChanged?.Invoke();
        }

        public int AddItems(Items.ItemInstance item, int amount) {
            foreach (var slot in inventorySlots) {
                if (slot.item.instance.id == item.instance.id) {
                    if (slot.amount < item.instance.maxStackSize) {
                        if ((slot.amount + amount) > item.instance.maxStackSize) {
                            amount -= item.instance.maxStackSize - slot.amount;
                            slot.amount += item.instance.maxStackSize;
                            inventoryChanged?.Invoke();
                            continue;
                        }
                        slot.amount += amount;
                        inventoryChanged?.Invoke();
                        return 0;
                    }
                }
            }
            if (inventorySlots.Count >= size) {
                return amount;
            }
            while (amount > item.instance.maxStackSize) {
                Items.ItemInstance newInstance = new() {
                    instance = item.instance
                };
                inventorySlots.Add(new InventorySlot(newInstance, newInstance.instance.maxStackSize));
                amount -= newInstance.instance.maxStackSize;
                inventoryChanged?.Invoke();
                if (inventorySlots.Count >= size) {
                    return amount;
                }
            }
            inventorySlots.Add(new InventorySlot(item, amount));
            inventoryChanged?.Invoke();
            return 0;
        }

        public Items.ItemInstance GetItem(int ithSlot) {
            return ithSlot < inventorySlots.Count ? inventorySlots[ithSlot].item : null;
        }

        public int GetAmount(int ithSlot) {
            return ithSlot < inventorySlots.Count ? inventorySlots[ithSlot].amount : 0;
        }

        public int GetSize() {
            return inventorySlots.Count;
        }

        public void RemoveItem(int ithSlot) {
            if (ithSlot < inventorySlots.Count) {
                --inventorySlots[ithSlot].amount;
                if (inventorySlots[ithSlot].amount <= 0) {
                    inventorySlots.RemoveAt(ithSlot);
                }
                inventoryChanged?.Invoke();
            }
        }

        public void DestroyItem(int ithSlot) {
            if (ithSlot < inventorySlots.Count) {
                inventorySlots.RemoveAt(ithSlot);
                inventoryChanged?.Invoke();
            }
        }
        
        public void DropItem(int ithSlot) {
            if (ithSlot < inventorySlots.Count) {
                GameObject prefab = inventorySlots[ithSlot].item.instance.prefab;
                GameObject itemPresence = Instantiate(
                    prefab, transform.position + transform.forward * 3, prefab.transform.rotation
                );
                itemPresence.GetComponent<Items.ItemContainer>().instance = inventorySlots[ithSlot].item;
                itemPresence.GetComponent<Items.ItemContainer>().amount = inventorySlots[ithSlot].amount;
                inventorySlots.RemoveAt(ithSlot);
                inventoryChanged?.Invoke();
            }
        }
    }
}