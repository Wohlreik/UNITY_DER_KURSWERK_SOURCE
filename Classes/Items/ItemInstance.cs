using System;

using UnityEngine;

namespace Classes.Items {
    [Serializable]
    public class ItemInstance {
        [Header("Settings")]
        [SerializeReference] public Item instance;
        [SerializeField] public string description;

        public bool Use(Player.PlayerLogic player) {
            return instance.UseItem(player, this);
        }
    }
}