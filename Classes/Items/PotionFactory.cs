using UnityEngine;

namespace Classes.Items {
    public abstract class PotionFactory : MonoBehaviour {
        public abstract ItemContainer GetPotion();
    }
}