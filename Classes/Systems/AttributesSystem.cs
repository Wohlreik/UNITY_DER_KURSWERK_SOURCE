using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

namespace Classes.Systems {
    public class AttributesSystem : MonoBehaviour {
        [Header("Parameters")]
        [SerializeField] private List<Aggregates.AttributeData> attributes = new();

        [Header("Events")]
        [Header("\tAttributes Changed")]
        [SerializeField] public UnityEvent<float, float> healthChanged;
        [SerializeField] public UnityEvent<float, float> staminaChanged;
        [SerializeField] public UnityEvent<float, float> manaChanged;

        [Header("\tOn Hit")]
        [SerializeField] private UnityEvent hitTaken;
        
        [Header("\tAttributes Exhausted")]
        [SerializeField] private UnityEvent healthExhausted;
        [SerializeField] private UnityEvent staminaExhausted;
        [SerializeField] private UnityEvent manaExhausted;


        #region Properties

        public float MaximumHealth {
            get => GetAttributeByType(Enums.AttributeType.Health).maximumValue;
            set => GetAttributeByType(Enums.AttributeType.Health).maximumValue = value;
        }

        public float CurrentHealth {
            get => GetAttributeByType(Enums.AttributeType.Health).currentValue;
            private set => GetAttributeByType(Enums.AttributeType.Health).currentValue = value;
        }

        public float MaximumStamina {
            get => GetAttributeByType(Enums.AttributeType.Stamina).maximumValue;
            set => GetAttributeByType(Enums.AttributeType.Stamina).maximumValue = value;
        }

        public float CurrentStamina {
            get => GetAttributeByType(Enums.AttributeType.Stamina).currentValue;
            private set => GetAttributeByType(Enums.AttributeType.Stamina).currentValue = value;
        }

        public float MaximumMana {
            get => GetAttributeByType(Enums.AttributeType.Mana).maximumValue;
            set => GetAttributeByType(Enums.AttributeType.Mana).maximumValue = value;
        }

        public float CurrentMana {
            get => GetAttributeByType(Enums.AttributeType.Mana).currentValue;
            private set => GetAttributeByType(Enums.AttributeType.Mana).currentValue = value;
        }
        
        #endregion
        
        private void Start() {
            foreach (var attribute in attributes) {
                attribute.currentValue = attribute.maximumValue;
            }
        }

        private Aggregates.AttributeData GetAttributeByType(Enums.AttributeType type) {
            foreach (var attribute in attributes) {
                if (attribute.type == type) {
                    return attribute;
                }
            }
            return null;
        }

        public bool ChangeHealth(float amount) {
            if (Mathf.Approximately(CurrentHealth, MaximumHealth)) {
                return false;
            }
            CurrentHealth += amount;
            if (CurrentHealth >= MaximumHealth) {
                CurrentHealth = MaximumHealth;
            }
            if (CurrentHealth <= 0F) {
                CurrentHealth = 0F;
            }
            healthChanged?.Invoke(CurrentHealth, MaximumHealth);
            return true;
        }

        public void DecreaseHealth(float amount) {
            if (CurrentHealth <= 0F) {
                return;
            }
            hitTaken?.Invoke();
            CurrentHealth -= amount;
            if (CurrentHealth <= 0F) {
                CurrentHealth = 0F;
            }
            healthChanged?.Invoke(CurrentHealth, MaximumHealth);
            if (CurrentHealth <= 0F) {
                healthExhausted?.Invoke();
            }
        }
        
        public bool ChangeStamina(float amount) {
            if (Mathf.Approximately(CurrentStamina, MaximumStamina)) {
                return false;
            }
            CurrentStamina += amount;
            if (CurrentStamina >= MaximumStamina) {
                CurrentStamina = MaximumStamina;
            }
            if (CurrentStamina <= 0F) {
                CurrentStamina = 0F;
            }
            staminaChanged?.Invoke(CurrentStamina, MaximumStamina);
            return true;
        }

        public void DecreaseStamina(float amount) {
            if (CurrentStamina <= 0F) {
                return;
            }
            CurrentStamina -= amount;
            if (CurrentStamina <= 0F) {
                CurrentStamina = 0F;
            }
            staminaChanged?.Invoke(CurrentStamina, MaximumStamina);
            if (CurrentStamina <= 0F) {
                staminaExhausted?.Invoke();
            }
        }
        
        public bool ChangeMana(float amount) {
            if (Mathf.Approximately(CurrentMana, MaximumMana)) {
                return false;
            }
            CurrentMana += amount;
            if (CurrentMana >= MaximumMana) {
                CurrentMana = MaximumMana;
            }
            if (CurrentMana<= 0F) {
                CurrentMana = 0F;
            }
            manaChanged?.Invoke(CurrentMana, MaximumMana);
            return true;
        }

        public void DecreaseMana(float amount) {
            if (CurrentMana <= 0F) {
                return;
            }
            CurrentMana -= amount;
            if (CurrentMana <= 0F) {
                CurrentMana = 0F;
            }
            manaChanged?.Invoke(CurrentMana, MaximumMana);
            if (CurrentMana <= 0F) {
                manaExhausted?.Invoke();
            }
        }
    }
}
