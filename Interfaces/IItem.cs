using UnityEngine;

namespace Interfaces {
    public interface IItem {
        public int Id { get; set; }
        public string Name { get; set; }
        public Enums.ItemType Type { get; set; }
        public int MaxStackSize { get; set; }
        public Sprite Icon { get; set; }
        public GameObject Prefab { get; set; }
        public string AnimationAction { get; set; }

        public bool UseItem(Player.PlayerLogic player, Classes.Items.ItemInstance item);
    }
}