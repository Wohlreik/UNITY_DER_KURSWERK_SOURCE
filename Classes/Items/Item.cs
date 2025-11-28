using UnityEngine;

namespace Classes.Items {
    public abstract class Item : ScriptableObject {
        public int id;
        public string itemName;
        public Enums.ItemType type;
        public int maxStackSize;
        public Sprite icon;
        public GameObject prefab;
        public string animationAction;

        public abstract bool UseItem(Player.PlayerLogic player, ItemInstance item);
    }
}