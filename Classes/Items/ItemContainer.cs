using UnityEngine;

namespace Classes.Items {
    public class ItemContainer : MonoBehaviour {
        [SerializeField] public ItemInstance instance;
        [SerializeField] public int amount = 1;

        public void PickUp(int remaining) {
            if (remaining > 0) {
                amount = remaining;
            }
            else {
                Destroy(gameObject);
            }
        }

        public void SetPosition(Vector3 position) {
            transform.position = position;
        }
    }
}