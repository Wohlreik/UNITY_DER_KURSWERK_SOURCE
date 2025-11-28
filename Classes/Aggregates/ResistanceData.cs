using System;

using UnityEngine;

namespace Classes.Aggregates {
    [Serializable]
    public class ResistanceData {
        [Header("Parameters")]
        [Range(0F, 500F)] public float resistanceValue;
        public Enums.DamageType resistanceType;
    }
}