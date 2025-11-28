using UnityEngine;
using UnityEngine.Events;

namespace Classes.Systems {
    public class EnemyHealthSystem : MonoBehaviour {
        [Header("Parameters")]
        [SerializeField] private Aggregates.AttributeData health;

        [Header("Events")]
        [SerializeField] private UnityEvent<float, float> healthChanged;
        [SerializeField] public UnityEvent<Vector3> deathPositionSpawned;
        [SerializeField] private UnityEvent hitTaken;
        [SerializeField] private UnityEvent healthExhausted;

        public float MaximumHealth {
            get => health.maximumValue;
            set => health.maximumValue = value;
        }

        public float CurrentHealth {
            get => health.currentValue;
            set => health.currentValue = value;
        }

        private void Start() {
            healthChanged?.Invoke(CurrentHealth, MaximumHealth);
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
            if (CurrentHealth<= 0F) {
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
                deathPositionSpawned?.Invoke(transform.position);
            }
        }
    }
}