using Player;

using UnityEngine;

namespace Classes.ScriptableObjects {
    [CreateAssetMenu(menuName = "ScriptableObjects/Items/Weapons")]
    public class WeaponData : Items.Item {
        [Header("Parameters")]
        public Enums.WeaponType weaponType;
        public Enums.DamageType damageType;
        public float damageAmount;
        
        private Structs.DamageComponent _damageComponent;
        
        public override bool UseItem(PlayerLogic player, Items.ItemInstance item) {
            _damageComponent.Type = damageType;
            _damageComponent.DamageAmount = damageAmount;
            player.equippedWeapon = item;
            player.PlayerDamage = _damageComponent;
            if (player.weaponHolder.transform.childCount > 0) {
                Destroy(player.weaponHolder.transform.GetChild(0).gameObject);
            }
            Instantiate(player.equippedWeapon.instance.prefab, player.weaponHolder.transform);
            switch (weaponType) {
                case Enums.WeaponType.MeleeOneHanded:
                    player.CurrentWeaponType = Enums.WeaponType.MeleeOneHanded;
                    player.animating.SetOneHandedAnimationState();
                    break;
                case Enums.WeaponType.MeleeTwoHanded:
                    player.CurrentWeaponType = Enums.WeaponType.MeleeTwoHanded;
                    player.animating.SetTwoHandedAnimationState();
                    break;
            }
            return false;
        }
    }
}