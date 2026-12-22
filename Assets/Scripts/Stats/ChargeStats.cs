// 只存储四项属性基础值

using System;
using UnityEngine;

namespace Charge.Stats
{
    /// <summary>
    /// 四项属性的基础值。挂载在玩家身上时可以在 Inspector 里直接调。
    /// </summary>
    [Serializable]
    public class ChargeStats
    {
        public float startIntensity = 0f;

        public float chargeSpeed = 40f;

        public float peakIntensity = 100f;

        public float decaySpeed = 60f;

        public float baseMoveSpeed = 5f;

        public float baseMaxHealth = 100f;
    }
}