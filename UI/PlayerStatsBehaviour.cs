using TMPro;

using UnityEngine;

namespace UI {
    public class PlayerStatsBehaviour : MonoBehaviour {
        [Header("References")]
        [SerializeField] private Player.PlayerLogic player;
        
        [Header("\tMain")]
        [SerializeField] private TMP_Text currentLevel;
        [SerializeField] private TMP_Text currentExperience;
        [SerializeField] private TMP_Text experienceForNextLevel;
        [SerializeField] private TMP_Text learningPoints;
        
        [Header("\tAttributes")]
        [SerializeField] private TMP_Text playerHealth;
        [SerializeField] private TMP_Text playerStamina;
        [SerializeField] private TMP_Text playerMana;

        [Header("\tParameters")]
        [SerializeField] private TMP_Text playerStrength;
        [SerializeField] private TMP_Text playerDexterity;
        [SerializeField] private TMP_Text playerConstitution;
        [SerializeField] private TMP_Text playerIntelligence;
        [SerializeField] private TMP_Text playerWisdom;
        [SerializeField] private TMP_Text playerCharisma;

        [Header("\tDefense")]
        [SerializeField] private TMP_Text slashingResistance;
        [SerializeField] private TMP_Text bludgeoningResistance;
        [SerializeField] private TMP_Text piercingResistance;
        [SerializeField] private TMP_Text fireResistance;
        [SerializeField] private TMP_Text iceResistance;
        [SerializeField] private TMP_Text lightningResistance;
        [SerializeField] private TMP_Text poisonResistance;

        private void Start() {
            playerHealth.text = $"{player.attributes.CurrentHealth:N0} / {player.attributes.MaximumHealth:N0}";
            playerStamina.text = $"{player.attributes.CurrentStamina:N0} / {player.attributes.MaximumStamina:N0}";
            playerMana.text = $"{player.attributes.CurrentMana:N0} / {player.attributes.MaximumMana:N0}";
            currentLevel.text = $"{player.CurrentLevel}";
            currentExperience.text = $"{player.CurrentExperience}";
            experienceForNextLevel.text = $"{player.ExperienceForNextLevel}";
            learningPoints.text = $"{player.LearningPoints}";
            playerStrength.text = $"{player.parameters.Strength}";
            playerDexterity.text = $"{player.parameters.Dexterity}";
            playerConstitution.text = $"{player.parameters.Constitution}";
            playerIntelligence.text = $"{player.parameters.Intelligence}";
            playerWisdom.text = $"{player.parameters.Wisdom}";
            playerCharisma.text = $"{player.parameters.Charisma}";
            slashingResistance.text = $"{player.defense.SlashingResistance}";
            bludgeoningResistance.text = $"{player.defense.BludgeoningResistance}";
            piercingResistance.text = $"{player.defense.PiercingResistance}";
            fireResistance.text = $"{player.defense.FireResistance}";
            iceResistance.text = $"{player.defense.IceResistance}";
            lightningResistance.text = $"{player.defense.LightningResistance}";
            poisonResistance.text = $"{player.defense.PoisonResistance}";
        }

        public void UpdateCharacterStats() {
            currentLevel.text = $"{player.CurrentLevel}";
            currentExperience.text = $"{player.CurrentExperience}";
            experienceForNextLevel.text = $"{player.ExperienceForNextLevel}";
            learningPoints.text = $"{player.LearningPoints}";
        }
        
        public void UpdateAttributesStats() {
            playerHealth.text = $"{player.attributes.CurrentHealth:N0} / {player.attributes.MaximumHealth:N0}";
            playerStamina.text = $"{player.attributes.CurrentStamina:N0} / {player.attributes.MaximumStamina:N0}";
            playerMana.text = $"{player.attributes.CurrentMana:N0} / {player.attributes.MaximumMana:N0}";
        }

        public void UpdateParametersStats() {
            playerStrength.text = $"{player.parameters.Strength}";
            playerDexterity.text = $"{player.parameters.Dexterity}";
            playerConstitution.text = $"{player.parameters.Constitution}";
            playerIntelligence.text = $"{player.parameters.Intelligence}";
            playerWisdom.text = $"{player.parameters.Wisdom}";
            playerCharisma.text = $"{player.parameters.Charisma}";
        }

        public void UpdateResistancesStats() {
            slashingResistance.text = $"{player.defense.SlashingResistance}";
            bludgeoningResistance.text = $"{player.defense.BludgeoningResistance}";
            piercingResistance.text = $"{player.defense.PiercingResistance}";
            fireResistance.text = $"{player.defense.FireResistance}";
            iceResistance.text = $"{player.defense.IceResistance}";
            lightningResistance.text = $"{player.defense.LightningResistance}";
            poisonResistance.text = $"{player.defense.PoisonResistance}";
        }
    }
}