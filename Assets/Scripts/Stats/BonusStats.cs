using System;

namespace Charge.Stats
{
    [Serializable]
    public struct BonusStat
    {
        public StatType statType;
        public float value;
        public bool isPercent;
    }
}