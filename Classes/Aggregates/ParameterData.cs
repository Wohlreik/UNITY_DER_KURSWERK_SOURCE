using System;

using UnityEngine;

namespace Classes.Aggregates {
    [Serializable]
    public class ParameterData {
        [Header("Parameters")]
        [Range(1, 100)] public int defaultValue;
        [Range(1, 100)] public int currentValue;
        public Enums.ParameterType type;
    }
}