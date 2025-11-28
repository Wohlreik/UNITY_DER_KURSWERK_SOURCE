using System;

namespace Classes.Inventory {
    [Serializable]
    public class InventorySlot {
        public Items.ItemInstance item;
        public int amount;
        
        public InventorySlot(Items.ItemInstance item, int amount)
            => (this.item, this.amount) = (item, amount);
    }
}