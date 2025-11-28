using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

namespace Classes.Systems {
    public class ParametersSystem : MonoBehaviour {
        private readonly int _maxParameterValue = 100;
        
        [Header("Parameters")]
        [SerializeField] private List<Aggregates.ParameterData> parameters;

        [Header("Events")]
        [SerializeField] private UnityEvent<int> parameterChanged;

        #region Properties

        public int Strength {
            get => GetParameterByType(Enums.ParameterType.Strength).currentValue;
            private set => GetParameterByType(Enums.ParameterType.Strength).currentValue = value;
        }

        public int Dexterity {
            get => GetParameterByType(Enums.ParameterType.Dexterity).currentValue;
            private set => GetParameterByType(Enums.ParameterType.Dexterity).currentValue = value;
        }

        public int Constitution {
            get => GetParameterByType(Enums.ParameterType.Constitution).currentValue;
            private set => GetParameterByType(Enums.ParameterType.Constitution).currentValue = value;
        }

        public int Intelligence {
            get => GetParameterByType(Enums.ParameterType.Intelligence).currentValue;
            private set => GetParameterByType(Enums.ParameterType.Intelligence).currentValue = value;
        }

        public int Wisdom {
            get => GetParameterByType(Enums.ParameterType.Wisdom).currentValue;
            private set => GetParameterByType(Enums.ParameterType.Wisdom).currentValue = value;
        }

        public int Charisma {
            get => GetParameterByType(Enums.ParameterType.Charisma).currentValue;
            private set => GetParameterByType(Enums.ParameterType.Charisma).currentValue = value;
        }
        
        #endregion
        
        private void Start() {
            foreach (var parameter in parameters) {
                parameter.currentValue = parameter.defaultValue;
            }
        }

        private Aggregates.ParameterData GetParameterByType(Enums.ParameterType type) {
            foreach (var parameter in parameters) {
                if (parameter.type == type) {
                    return parameter;
                }
            }
            return null;
        }
        
        public void IncreaseStrength(int amount) {
            if (Strength >= _maxParameterValue) {
                return;
            }
            Strength += amount;
            parameterChanged?.Invoke(Strength);
        }

        public void IncreaseDexterity(int amount) {
            if (Dexterity >= _maxParameterValue) {
                return;
            }
            Dexterity += amount;
            parameterChanged?.Invoke(Dexterity);
        }

        public void IncreaseConstitution(int amount) {
            if (Constitution >= _maxParameterValue) {
                return;
            }
            Constitution += amount;
            parameterChanged?.Invoke(Constitution);
        }

        public void IncreaseIntelligence(int amount) {
            if (Intelligence >= _maxParameterValue) {
                return;
            }
            Intelligence += amount;
            parameterChanged?.Invoke(Intelligence);
        }

        public void IncreaseWisdom(int amount) {
            if (Wisdom >= _maxParameterValue) {
                return;
            }
            Wisdom += amount;
            parameterChanged?.Invoke(Wisdom);
        }

        public void IncreaseCharisma(int amount) {
            if (Charisma >= _maxParameterValue) {
                return;
            }
            Charisma += amount;
            parameterChanged?.Invoke(Charisma);
        }
    }
}