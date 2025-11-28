using TMPro;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI {
    public class TrainingPanel : MonoBehaviour {
        [Header("Settings")]
        [SerializeField] private TMP_Text strengthValue;
        [SerializeField] private TMP_Text dexterityValue;
        [SerializeField] private TMP_Text constitutionValue;
        [SerializeField] private TMP_Text intelligenceValue;
        [SerializeField] private TMP_Text wisdomValue;
        [SerializeField] private TMP_Text charismaValue;
        [SerializeField] private TMP_Text learningPoints;
        
        [SerializeField] private Button increaseStrength;
        [SerializeField] private Button increaseDexterity;
        [SerializeField] private Button increaseConstitution;
        [SerializeField] private Button increaseIntelligence;
        [SerializeField] private Button increaseWisdom;
        [SerializeField] private Button increaseCharisma;
        
        [Header("References")]
        [SerializeField] private Player.PlayerLogic player;

        private void Start() {
            RefreshContents();
        }
        
        private bool CheckLearnPoints() {
            return player.LearningPoints > 0;
        }
        
        public void IncreaseStrength() {
            if (CheckLearnPoints()) {
                player.parameters.IncreaseStrength(1);
                --player.LearningPoints;
            }
        }

        public void IncreaseDexterity() {
            if (CheckLearnPoints()) {
                player.parameters.IncreaseDexterity(1);
                --player.LearningPoints;
            }
        }

        public void IncreaseConstitution() {
            if (CheckLearnPoints()) {
                player.parameters.IncreaseConstitution(1);
                --player.LearningPoints;
            }
        }

        public void IncreaseIntelligence() {
            if (CheckLearnPoints()) {
                player.parameters.IncreaseIntelligence(1);
                --player.LearningPoints;
            }
        }

        public void IncreaseWisdom() {
            if (CheckLearnPoints()) {
                player.parameters.IncreaseWisdom(1);
                --player.LearningPoints;
            }
        }

        public void IncreaseCharisma() {
            if (CheckLearnPoints()) {
                player.parameters.IncreaseCharisma(1);
                --player.LearningPoints;
            }
        }

        public void RefreshContents() {
            strengthValue.text = $"{player.parameters.Strength}";
            dexterityValue.text = $"{player.parameters.Dexterity}";
            constitutionValue.text = $"{player.parameters.Constitution}";
            intelligenceValue.text = $"{player.parameters.Intelligence}";
            wisdomValue.text = $"{player.parameters.Wisdom}";
            charismaValue.text = $"{player.parameters.Charisma}";
            learningPoints.text = $"{player.LearningPoints}";
        }
    }
}