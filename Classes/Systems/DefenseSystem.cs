using System.Collections.Generic;

using Unity.VisualScripting;

using UnityEngine;
using UnityEngine.Events;

namespace Classes.Systems {
    public class DefenseSystem : MonoBehaviour {
        [Header("Parameters")]
        [SerializeField] private List<Aggregates.ResistanceData> resistances;

        [Header("Events")]
        [SerializeField] private UnityEvent<float> resistanceChanged;

        #region Properties

        public float SlashingResistance {
            get => GetResistanceByType(Enums.DamageType.Slashing).resistanceValue;
            private set => GetResistanceByType(Enums.DamageType.Slashing).resistanceValue = value;
        }

        public float BludgeoningResistance {
            get => GetResistanceByType(Enums.DamageType.Bludgeoning).resistanceValue;
            private set => GetResistanceByType(Enums.DamageType.Bludgeoning).resistanceValue = value;
        }

        public float PiercingResistance {
            get => GetResistanceByType(Enums.DamageType.Piercing).resistanceValue;
            private set => GetResistanceByType(Enums.DamageType.Piercing).resistanceValue = value;
        }

        public float FireResistance {
            get => GetResistanceByType(Enums.DamageType.Fire).resistanceValue;
            private set => GetResistanceByType(Enums.DamageType.Fire).resistanceValue = value;
        }

        public float IceResistance {
            get => GetResistanceByType(Enums.DamageType.Ice).resistanceValue;
            private set => GetResistanceByType(Enums.DamageType.Ice).resistanceValue = value;
        }

        public float LightningResistance {
            get => GetResistanceByType(Enums.DamageType.Lightning).resistanceValue;
            private set =>  GetResistanceByType(Enums.DamageType.Lightning).resistanceValue = value;
        }

        public float PoisonResistance {
            get => GetResistanceByType(Enums.DamageType.Poison).resistanceValue;
            private set => GetResistanceByType(Enums.DamageType.Poison).resistanceValue = value;
        }

        #endregion
        
        private Aggregates.ResistanceData GetResistanceByType(Enums.DamageType damageType) {
            foreach (var resistance in resistances) {
                if (resistance.resistanceType == damageType) {
                    return resistance;
                }
            }
            return null;
        }

        public float AbsorbDamage(Structs.DamageComponent damage) {
            foreach (var resistance in resistances) {
                if (resistance.resistanceType == damage.Type) {
                    if (resistance.resistanceValue >= damage.DamageAmount) {
                        return 0F;
                    }
                    return damage.DamageAmount - resistance.resistanceValue;
                }
            }
            return float.NaN;
        }

        public void ChangeResistances(ScriptableObjects.ArmorData armor) {
            for (int i = 0; i < armor.ArmorResistances.Count; ++i) {
                Aggregates.ResistanceData currentResistance =
                    GetResistanceByType(armor.ArmorResistances[i].resistanceType);
                currentResistance.resistanceValue = armor.ArmorResistances[i]?.resistanceValue ?? 0F;
            }
        }

        public void IncreaseBlockingDefense(float amount) {
            SlashingResistance += amount;
            BludgeoningResistance += amount;
            PiercingResistance += amount;
        }

        public void DecreaseBlockingDefense(float amount) {
            SlashingResistance -= amount;
            BludgeoningResistance -= amount;
            PiercingResistance -= amount;
        }
    }
}