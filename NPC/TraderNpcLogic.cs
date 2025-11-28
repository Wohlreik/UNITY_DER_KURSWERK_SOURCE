using Player;

using UnityEngine;

namespace NPC {
    public class TraderNpcLogic : MonoBehaviour, Interfaces.IInteractable {
        [Header("Parameters")]
        [SerializeField] private UI.DialoguePanel dialoguePanel;
        [SerializeField] [TextArea] private string aboutNpcDescription;
        [SerializeField] [TextArea] private string npcMessage;
        
        private void OnTriggerExit(Collider other) {
            if (other.CompareTag("Player")) {
                dialoguePanel.gameObject.SetActive(false);
            }
        }
        
        public void Interact(PlayerLogic player) {
            dialoguePanel.SetMessage(npcMessage);
            dialoguePanel.GetButton().onClick.RemoveAllListeners();
            dialoguePanel.GetButton().onClick.AddListener(() => dialoguePanel.gameObject.SetActive(false));
            dialoguePanel.gameObject.SetActive(true);
        }

        public string GetDescription() {
            return aboutNpcDescription;
        }
    }
}