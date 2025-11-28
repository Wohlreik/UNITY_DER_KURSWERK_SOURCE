using System;

using UnityEngine;

namespace Classes.Aggregates {
    [Serializable]
    public class AttributeData {
        [Header("Parameters")]
        [Range(1F, 1000F)] public float maximumValue;
        [Range(0F, 1000F)] public float currentValue;
        public Enums.AttributeType type;
    }
}