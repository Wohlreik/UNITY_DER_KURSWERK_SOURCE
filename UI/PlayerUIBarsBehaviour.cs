using TMPro;

using UnityEngine;
using UnityEngine.UI;

namespace UI {
    public class PlayerUIBarsBehaviour : MonoBehaviour {
        [Header("References")]
        [SerializeField] private Player.PlayerLogic player;

        [SerializeField] private Slider healthBarSlider;
        [SerializeField] private Slider easeHealthBarSlider;
        [SerializeField] private Slider staminaBarSlider;
        [SerializeField] private Slider easeStaminaBarSlider;
        [SerializeField] private Slider manaBarSlider;
        [SerializeField] private Slider easeManaBarSlider;
        [SerializeField] private Slider experienceBarSlider;
        
        [SerializeField] private TMP_Text healthText;
        [SerializeField] private TMP_Text staminaText;
        [SerializeField] private TMP_Text manaText;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private TMP_Text learningPoints;
        [SerializeField] private TMP_Text experienceText;

        private readonly float _lerpSpeed = 0.02F;

        private void Start() {
            (healthBarSlider.maxValue, staminaBarSlider.maxValue, manaBarSlider.maxValue) =
                (player.attributes.MaximumHealth, player.attributes.MaximumStamina, player.attributes.MaximumMana);
            (healthBarSlider.value, staminaBarSlider.value, manaBarSlider.value) =
                (player.attributes.MaximumHealth, player.attributes.MaximumStamina, player.attributes.MaximumMana);
            experienceBarSlider.maxValue = player.ExperienceForNextLevel;
            experienceBarSlider.value = player.CurrentExperience;
            healthText.text = $"{player.attributes.CurrentHealth} / {player.attributes.MaximumHealth}";
            staminaText.text = $"{player.attributes.CurrentStamina} / {player.attributes.MaximumStamina}";
            manaText.text = $"{player.attributes.CurrentMana} / {player.attributes.MaximumMana}";
            levelText.text = $"lvl: {player.CurrentLevel}";
            experienceText.text = $"{player.CurrentExperience} / {player.ExperienceForNextLevel}";
            learningPoints.text = $"lp: {player.LearningPoints}";
        }

        private void LateUpdate() {
            if (!Mathf.Approximately(healthBarSlider.value, easeHealthBarSlider.value)) {
                easeHealthBarSlider.value =
                    Mathf.Lerp(easeHealthBarSlider.value, player.attributes.CurrentHealth, _lerpSpeed);
            }
            if (!Mathf.Approximately(staminaBarSlider.value, easeStaminaBarSlider.value)) {
                easeStaminaBarSlider.value =
                    Mathf.Lerp(easeStaminaBarSlider.value, player.attributes.CurrentStamina, _lerpSpeed);
            }
            if (!Mathf.Approximately(manaBarSlider.value, player.attributes.CurrentMana)) {
                easeManaBarSlider.value =
                    Mathf.Lerp(easeManaBarSlider.value, player.attributes.CurrentMana, _lerpSpeed);
            }
            experienceBarSlider.value = player.CurrentExperience;
            experienceBarSlider.maxValue = player.ExperienceForNextLevel;
        }
        
        public void UpdateHealthBar(float currentHealth, float maxHealth) {
            healthText.text = $"{player.attributes.CurrentHealth:N0} / {player.attributes.MaximumHealth:N0}";
            if (!Mathf.Approximately(healthBarSlider.value, player.attributes.CurrentHealth)) {
                healthBarSlider.value = currentHealth;
                healthBarSlider.maxValue = maxHealth;
            }
        }

        public void UpdateStaminaBar(float currentStamina, float maxStamina) {
            staminaText.text = $"{player.attributes.CurrentStamina:N0} / {player.attributes.MaximumStamina:N0}";
            if (!Mathf.Approximately(staminaBarSlider.value, player.attributes.CurrentStamina)) {
                staminaBarSlider.value = currentStamina;
                staminaBarSlider.maxValue = maxStamina;
            }
        }

        public void UpdateManaBar(float currentMana, float maxMana) {
            manaText.text = $"{player.attributes.CurrentMana:N0} / {player.attributes.MaximumMana:N0}";
            if (!Mathf.Approximately(manaBarSlider.value, player.attributes.CurrentMana)) {
                manaBarSlider.value = currentMana;
                manaBarSlider.maxValue = maxMana;
            }
        }

        public void UpdateExperienceBar(int currentExperience, int maxExperience) {
            levelText.text = $"lvl: {player.CurrentLevel}";
            experienceText.text = $"{player.CurrentExperience} / {player.ExperienceForNextLevel}";
            learningPoints.text = $"lp: {player.LearningPoints}";
            experienceBarSlider.value = currentExperience;
            experienceBarSlider.maxValue = maxExperience;
        }
    }
}