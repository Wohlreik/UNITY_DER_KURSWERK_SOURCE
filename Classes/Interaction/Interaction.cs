using TMPro;

using UnityEngine;
using UnityEngine.InputSystem;

using Object = UnityEngine.Object;

namespace Classes.Interaction {
    public class Interaction : MonoBehaviour {
        [Header("Parameters")]
        [SerializeField] private Player.PlayerLogic player;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private InputActionAsset actionAsset;

        private Interfaces.IInteractable _interactable;

        private InputAction _interactAction;
        private bool _isInteractButtonPressed;

        private void Start() {
            _interactAction = actionAsset.FindAction("Interact");
            _interactAction.performed += OnInteractPerformed;
            _interactAction.canceled += OnInteractCanceled;
        }

        private void OnDisable() {
            _interactAction.performed -= OnInteractPerformed;
            _interactAction.canceled -= OnInteractCanceled;
        }

        private void OnInteractPerformed(InputAction.CallbackContext context) {
            if (_interactable != null) {
                if (!(_interactable as Object)) {
                    _interactable = null;
                }
                else {
                    _interactable.Interact(player);
                }
            }
        }
        
        private void OnInteractCanceled(InputAction.CallbackContext context) {
            
        }
        
        private void OnTriggerEnter(Collider other) {
            if (other.CompareTag("Interactable")) {
                _interactable = other.GetComponent<Interfaces.IInteractable>();
                if (_interactable != null) {
                    messageText.text = _interactable.GetDescription();
                }
            }
        }

        private void OnTriggerExit(Collider other) {
            if (other.CompareTag("Interactable")) {
                _interactable = null;
                messageText.text = string.Empty;
            }
        }
    }
}