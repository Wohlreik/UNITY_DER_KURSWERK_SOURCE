using System.Collections.Generic;

using Player;

using UnityEngine;

namespace Classes.ScriptableObjects {
    [CreateAssetMenu(menuName = "ScriptableObjects/Items/Armors")]
    public class ArmorData : Items.Item {
        [Header("Parameters")]
        public Enums.ArmorType ArmorType { get; set; }
        public List<Aggregates.ResistanceData> ArmorResistances { get; set; }

        public override bool UseItem(PlayerLogic player, Items.ItemInstance item) {
            return true;
        }
    }
}