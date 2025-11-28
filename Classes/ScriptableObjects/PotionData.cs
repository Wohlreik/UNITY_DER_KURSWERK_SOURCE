using Player;

using UnityEngine;

namespace Classes.ScriptableObjects {
    [CreateAssetMenu(menuName = "ScriptableObjects/Items/Potions")]
    public class PotionData : Items.Item {
        [Header("Parameters")]
        public Enums.PotionType potionType;
        public float affectingPower;
        
        public override bool UseItem(PlayerLogic player, Items.ItemInstance item) {
            switch (potionType) {
                case Enums.PotionType.RestoringHealth: {
                    player.attributes.ChangeHealth(affectingPower);
                    break;
                }
                case Enums.PotionType.RestoringStamina: {
                    player.attributes.ChangeStamina(affectingPower);
                    break;
                }
                case Enums.PotionType.RestoringMana: {
                    player.attributes.ChangeMana(affectingPower);
                    break;
                }
            }
            return true;
        }
    }
}