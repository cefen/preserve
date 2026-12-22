using Charge.Player;
using UnityEngine;

namespace Charge.Stats
{
    public enum StatusStackType
    {
        AddDuration, // 叠加时间
        RefreshDuration, // 刷新时间
        StackEffect // 叠加效果, 同时刷新持续时间
    }


    [CreateAssetMenu(menuName = "preserve/StatusEffect", fileName = "NewStatusEffect")]
    public class StatusEffectData : ScriptableObject
    {
        [Header("基本信息")]
        public string statusName = "未命名状态";
        [TextArea] public string description = "状态描述";
        public Sprite icon;

        [Header("计时与伤害")]
        [Tooltip("状态持续时间（秒）")]
        public float duration = 3f;
        
        [Tooltip("每隔多久触发一次（填0表示不生效）")]
        public float tickInterval = 0.5f;
        
        [Tooltip("每次触发的伤害值")]
        public float damagePerTick = 2f;

        [Header("属性影响")]
        public StatusStackType stackType = StatusStackType.RefreshDuration;
        public StatModifier[] modifiers;

        [Header("视觉表现")]
        public Color popupColor = Color.red; // 飘字颜色
    }
}