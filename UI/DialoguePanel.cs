using TMPro;

using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class DialoguePanel : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private Button dialogueButton;
        
        public void SetMessage(string message) {
            dialogueText.text = message;
        }

        public Button GetButton() {
            return dialogueButton;
        }
    }
}