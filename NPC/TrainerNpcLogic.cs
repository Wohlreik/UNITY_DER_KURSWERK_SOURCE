using TMPro;

using UnityEngine;
using UnityEngine.InputSystem;

namespace NPC {
    public class TrainerNpcLogic : MonoBehaviour, Interfaces.IInteractable {
        [Header("Parameters")]
        [SerializeField] private Daedalus daedalus;
        [SerializeField] private TMP_Text pauseText;
        [SerializeField] private UI.TrainingPanel trainingPanel;
        [SerializeField] private string trainerName;
        [SerializeField] private InputActionAsset actionAsset;

        private bool _isInteracted;

        private void OnTriggerExit(Collider other) {
            if (other.CompareTag("Player")) {
                trainingPanel.gameObject.SetActive(false);
            }
        }

        public void Interact(Player.PlayerLogic player) {
            if (!_isInteracted) {
                daedalus.SetPause();
                trainingPanel.gameObject.SetActive(true);
                _isInteracted = true;
            }
            else {
                daedalus.ReleasePause();
                trainingPanel.gameObject.SetActive(false);
                _isInteracted = false;
            }
        }

        public string GetDescription() {
            return trainerName;
        }
    }
}