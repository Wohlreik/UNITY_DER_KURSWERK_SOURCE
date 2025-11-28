using TMPro;

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Player {
    [RequireComponent(typeof(Classes.Systems.AttributesSystem))]
    [RequireComponent(typeof(Classes.Systems.ParametersSystem))]
    [RequireComponent(typeof(Classes.Systems.DefenseSystem))]
    [RequireComponent(typeof(Classes.Inventory.Inventory))]
    public class PlayerLogic : MonoBehaviour {
        [Header("Parameters")]
        [SerializeField] public Classes.Systems.AttributesSystem attributes;
        [SerializeField] public Classes.Systems.ParametersSystem parameters;
        [SerializeField] public Classes.Systems.DefenseSystem defense;
        [SerializeField] public Classes.Inventory.Inventory inventory;
        [SerializeField] [Range(0, 100)] private int xpBase = 50;
        [SerializeField] [Range(0, 10)] private int xpRatio = 2;
        [SerializeField] [Range(0, 100)] private int currentLevel;
        [SerializeField] [Range(0F, 10F)] private float interactionRange = 2F;
        [SerializeField] [Range(0F, 30F)] private float defenseAddition = 10F;
        [SerializeField] [Range(1, 30)] private int healthPointsPerConstitution = 15;
        [SerializeField] [Range(1, 15)] private int staminaPointsPerConstitution = 8;
        [SerializeField] [Range(1, 15)] private int manaPointsPerIntelligence = 8;
        [SerializeField] [Range(1F, 5F)] public float staminaRecoverSpeed = 2F;
        [SerializeField] [Range(1F, 5F)] public float manaRecoverSpeed = 2F;
        [SerializeField] [Range(0.1F, 2F)] private float staminaRegenRate = 0.3F;
        [SerializeField] [Range(0.1F, 2F)] private float manaRegenRate = 0.3F;
        [SerializeField] private LayerMask itemsLayerMask;
        [SerializeField] private LayerMask enemiesLayerMask;
        [SerializeField] public Transform weaponHolder;
        [SerializeField] public Classes.Items.ItemInstance equippedWeapon;

        [Header("Events")]
        [SerializeField] private UnityEvent<int, int> experienceChanged;

        [Header("References")]
        [SerializeField] public PlayerAnimating animating;
        [SerializeField] private TMP_Text itemDescriptionText;
        [SerializeField] private InputActionAsset actionAsset;

        private Structs.DamageComponent _playerDamage;
        private InputAction _interactAction;
        
        private float _meleeDamageMultiplier, _rangedDamageMultiplier, _magicDamageMultiplier;
        private float _baseHealth, _baseStamina, _baseMana;
        private float _baseStaminaRegeneration, _baseManaRegeneration;
        private int _currentExperience;
        private int _experienceForNextLevel;
        private int _learningPoints;
        private bool _isDead;

        public Structs.DamageComponent PlayerDamage {
            get => _playerDamage;
            set => _playerDamage = value;
        }

        public Enums.WeaponType CurrentWeaponType { get; set; }

        public int CurrentLevel => currentLevel;

        public int CurrentExperience => _currentExperience;

        public int ExperienceForNextLevel => _experienceForNextLevel;

        public int LearningPoints {
            get => _learningPoints;
            set => _learningPoints = value;
        }

        public bool IsDead => _isDead;

        private void Start() {
            _playerDamage = new Structs.DamageComponent {
                Type = Enums.DamageType.Bludgeoning,
                DamageAmount = 20F
            };
            _experienceForNextLevel = 50;
            _interactAction = actionAsset.FindAction("Interact");
            equippedWeapon = null;
            _baseHealth = attributes.MaximumHealth;
            _baseStamina = attributes.MaximumStamina;
            _baseMana = attributes.MaximumMana;
            _baseStaminaRegeneration = staminaRecoverSpeed;
            _baseManaRegeneration = manaRecoverSpeed;
            IncreaseMeleeWeaponDamage();
            IncreaseRangedWeaponDamage();
            IncreaseMagicWeaponDamage();
            IncreaseMaximumHealth();
            IncreaseMaximumStamina();
        }

        private void Update() {
            if (_currentExperience >= _experienceForNextLevel) {
                LevelUp();
            }
        }

        private void LateUpdate() {
            Ray ray = new(transform.position, transform.forward);
            if (Physics.Raycast(ray, out var hit, interactionRange, itemsLayerMask)) {
                Classes.Items.ItemContainer currentItemContainer =
                    hit.transform.GetComponent<Classes.Items.ItemContainer>();
                if (currentItemContainer.transform.parent != weaponHolder) {
                    itemDescriptionText.text = currentItemContainer.instance.instance.itemName;
                }
                if (_interactAction.IsPressed()) {
                    Classes.Items.ItemInstance item = currentItemContainer.instance;
                    int amount = currentItemContainer.amount;
                    int remaining = GetComponent<Classes.Inventory.Inventory>().AddItems(item, amount);
                    currentItemContainer.PickUp(remaining);
                }
            }
            else {
                itemDescriptionText.text = string.Empty;
            }
        }

        private void LevelUp() {
            ++currentLevel;
            _currentExperience -= _experienceForNextLevel;
            _learningPoints += 10;
            _experienceForNextLevel = GetExperienceForNextLevel(currentLevel + 1);
            experienceChanged?.Invoke(_currentExperience, _experienceForNextLevel);
        }

        private int GetExperienceForNextLevel(in int level) {
            return (int)((Mathf.Pow(xpRatio, level) - 1) / (xpRatio - 1) * xpBase);
        }

        #region Inventory Logic

        public void Use(int ithSlot) {
            Classes.Items.ItemInstance item = inventory.GetItem(ithSlot);
            if (item == null) {
                return;
            }
            if (item.Use(this)) {
                inventory.RemoveItem(ithSlot);
            }
            else {
                switch (CurrentWeaponType) {
                    case Enums.WeaponType.Unarmed or Enums.WeaponType.MeleeOneHanded or Enums.WeaponType.MeleeTwoHanded:
                        _playerDamage.DamageAmount *= _meleeDamageMultiplier;
                        break;
                    case Enums.WeaponType.Ranged:
                        _playerDamage.DamageAmount *= _rangedDamageMultiplier;
                        break;
                    case Enums.WeaponType.Magic:
                        _playerDamage.DamageAmount *= _magicDamageMultiplier;
                        break;
                }
            }
        }

        public void Drop(int ithSlot) {
            Classes.Items.ItemInstance item = inventory.GetItem(ithSlot);
            if (item == null) {
                return;
            }
            if (equippedWeapon == item) {
                Destroy(weaponHolder.transform.GetChild(0).gameObject);
                equippedWeapon = null;
                animating.SetUnarmedAnimationState();
                CurrentWeaponType = Enums.WeaponType.Unarmed;
            }
            inventory.DropItem(ithSlot);
        }

        public void Destroy(int ithSlot) {
            Classes.Items.ItemInstance item = inventory.GetItem(ithSlot);
            if (item == null) {
                return;
            }
            if (equippedWeapon == item) {
                Destroy(weaponHolder.transform.GetChild(0).gameObject);
                equippedWeapon = null;
                animating.SetUnarmedAnimationState();
                CurrentWeaponType = Enums.WeaponType.Unarmed;
            }
            inventory.DestroyItem(ithSlot);
        }

        #endregion

        private void Strike(Transform strikePoint, Structs.DamageComponent damage) {
            Collider[] colliders = new Collider[8];
            int amount = Physics.OverlapSphereNonAlloc(strikePoint.position, 2.0F, colliders, enemiesLayerMask);
            if (amount > 0) {
                foreach (var currCollider in colliders) {
                    Classes.Systems.DefenseSystem enemyDefense =
                        currCollider?.GetComponent<Classes.Systems.DefenseSystem>();
                    if (enemyDefense != null) {
                        float damageWithDiff = enemyDefense.AbsorbDamage(damage);
                        if (damageWithDiff == 0F) {
                            return;
                        }
                        Classes.Systems.EnemyHealthSystem enemyHealth =
                            currCollider.GetComponent<Classes.Systems.EnemyHealthSystem>();
                        if (enemyHealth != null) {
                            enemyHealth.DecreaseHealth(damageWithDiff);
                        }
                    }
                }
            }
        }

        public void DealDamage() {
            Strike(weaponHolder, _playerDamage);
        }

        public void GainExperience(int experience) {
            _currentExperience += experience;
            experienceChanged?.Invoke(_currentExperience, _experienceForNextLevel);
        }

        public void IncreaseMeleeWeaponDamage() {
            _meleeDamageMultiplier = 1 + (parameters.Strength / 10F - 1) / 10;
        }

        public void IncreaseRangedWeaponDamage() {
            _rangedDamageMultiplier = 1 + (parameters.Dexterity / 10F - 1) / 10;
        }

        public void IncreaseMagicWeaponDamage() {
            _magicDamageMultiplier = 1 + (parameters.Intelligence / 10F - 1) / 10;
        }

        public void IncreaseMaximumHealth() {
            attributes.MaximumHealth = _baseHealth + (parameters.Constitution - 10) * healthPointsPerConstitution;
            attributes.healthChanged?.Invoke(attributes.CurrentHealth, attributes.MaximumHealth);
        }

        public void IncreaseMaximumStamina() {
            attributes.MaximumStamina = _baseStamina + (parameters.Constitution - 10) * staminaPointsPerConstitution;
            attributes.staminaChanged?.Invoke(attributes.CurrentStamina, attributes.MaximumStamina);
        }

        public void IncreaseMaximumMana() {
            attributes.MaximumMana = _baseMana + (parameters.Intelligence - 10) * manaPointsPerIntelligence;
            attributes.manaChanged?.Invoke(attributes.CurrentMana, attributes.MaximumMana);
        }

        public void IncreaseStaminaRegenRate() {
            staminaRecoverSpeed = _baseStaminaRegeneration + (parameters.Dexterity - 10) * staminaRegenRate;
        }

        public void IncreaseManaRegenRate() {
            manaRecoverSpeed = _baseManaRegeneration + (parameters.Wisdom - 10) * manaRegenRate;
        }
        
        public void SetBlock(bool state) {
            if (state) {
                defense.IncreaseBlockingDefense(defenseAddition);
            }
            else {
                defense.DecreaseBlockingDefense(defenseAddition);
            }
        }

        public void RecoverStamina() {
            attributes.ChangeStamina(staminaRecoverSpeed * Time.fixedDeltaTime);
        }

        public void RecoverMana() {
            attributes.ChangeMana(manaRecoverSpeed * Time.fixedDeltaTime);
        }
        
        public void Die() {
            _isDead = true;
            animating.SetDeathCondition();
        }
    }
}