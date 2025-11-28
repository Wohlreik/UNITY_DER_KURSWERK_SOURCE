using UnityEngine;

namespace Classes.Items {
    public class HealingPotionFactory : PotionFactory {
        [SerializeField] private GameObject healingPotionPrefab;

        public override ItemContainer GetPotion() {
            GameObject potion = Instantiate(healingPotionPrefab);
            return potion.GetComponent<ItemContainer>();
        }
    }
}