using UnityEngine;
using UnityEngine.InputSystem;

namespace UI {
    public class ItemContextMenu : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] private int slotIndex;

        [Header("References")]
        [SerializeField] private InputActionAsset actionAsset;
        [SerializeField] private Player.PlayerLogic player;

        private void Start() {
            actionAsset.FindAction("Block").performed += OnBlockPerformed;
        }
        
        private void OnBlockPerformed(InputAction.CallbackContext ctx) {
            HideMenu();
        }
        
        private void HideMenu() {
            gameObject.SetActive(false);
        }
        
        public void Use() {
            player.Use(slotIndex);
            HideMenu();
        }

        public void Drop() {
            player.Drop(slotIndex);
            HideMenu();
        }

        public void Destroy() {
            player.Destroy(slotIndex);
            HideMenu();
        }

        public void Show(Transform parent, int index) {
            slotIndex = index;
            transform.SetParent(parent, false);
            gameObject.SetActive(true);
        }
    }
}