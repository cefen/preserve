using UnityEngine;
using Charge.Stats;
using System;

namespace Charge.Items
{
    public enum AbilityTrigger { None, OnDamaged, OnKill, OnRoomStart, OnRoomClear, OnHit, OnPotionUsed }
    public enum CostType { None, Health, Gold, PotionSlot }
    public enum ConditionType { None, HasPotion, HealthLessThan, GoldMoreThan }

    [CreateAssetMenu(menuName = "preserve/AbilityCard", fileName = "NewAbilityCard")]
    public class AbilityData : ScriptableObject
    {
        public string cardName;
        public string description;
        public Sprite icon;

        [Header("特殊机制（填了此项，则不执行下方 Trigger）")]
        [Tooltip("如果这是纯代码实现的特殊卡，请填写组件名")]
        public string specialComponentName = "";
        [Tooltip("这张卡需要特殊状态的话，拖到这里")]
        public StatusEffectData[] statusToApply;

        [Header("无条件生效")]
        public StatModifier[] onPickupModifiers;

        [Header("命中后是否清除效果")]
        public bool isSingleUse = false;    

        [Header("触发时机")]
        public AbilityTrigger trigger = AbilityTrigger.None;
        
        [Tooltip("触发条件（需同时满足）")]
        public ConditionType conditionType = ConditionType.None;
        public float conditionValue = 0f;

        [Header("触发代价")]
        public CostType costType = CostType.None;
        public float costAmount = 0f;

        [Header("计数器")]
        public int requiredCount = 1;
        [Tooltip("是否随着requiered count 的增加而增加数值")]
        public bool scaleWithCount = true;

        [Header("一次性强化（命中后清空）")]
        public BonusStat[] bonusStats;

        [Header("效果")]
        public float shieldAmount = 0f;
        public bool isShieldPercent = false;
        public float shieldDuration = 0f;
        public float healAmount = 0f;
        
        [Tooltip("常驻/叠加属性。注意：不需要乘倍率的属性不要放这里！")]
        public StatModifier[] modifiers;
    }

    [System.Serializable]
    public struct BonusStat
    {
        public StatType statType;
        public float value;
        public bool isPercent;
    }
}