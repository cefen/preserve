// 冲刺斩
// 在关卡内每获得5% MoveSpeed，StartIntensity += 4;

using Charge.Items;
using Charge.Stats;
using UnityEngine;

namespace Charge.Abilities
{
    public class SprintAttack : SpecialAbilityBase
    {
        // 配置参数 (外部传入)
        private StatModifier[] _modifiers;

        // 内部参数
        private bool _isUpdating = false;
        private EntityStats _stats;
        private int _currentStacks = 0;
        private float _speedThreshold = 0.05f;

        void Awake()
        {
            _stats = GetComponent<EntityStats>();
        }

        public override void Setup(AbilityData cardData)
        {
            if (cardData.modifiers != null)
                _modifiers = cardData.modifiers;
            
            _stats.OnStatsChanged += HandleStatsChanged;
        }

        void OnDestroy()
        {
            if (_stats != null)
            {    
                _stats.OnStatsChanged -= HandleStatsChanged;
                _stats.RemoveBySource("SprintAttack");
            }
        }

        void HandleStatsChanged()
        {
            if (_isUpdating) return ;
            _isUpdating = true;

            float baseMoveSpeed = _stats.baseStats.baseMoveSpeed;
            float gainedSpeed = _stats.Get(StatType.MoveSpeed) - baseMoveSpeed;
            int newStacks = Mathf.FloorToInt((gainedSpeed / baseMoveSpeed) / _speedThreshold);

            if (newStacks == _currentStacks) 
            {
                _isUpdating = false;
                return ;
            }

            _currentStacks = newStacks;

            _stats.RemoveBySource("SprintAttack");

            if (_currentStacks > 0 && _modifiers != null)
            {
                foreach(var m in _modifiers)
                {
                    var mod = m;
                    mod.value = m.value * _currentStacks;
                    mod.durationType = ModifierDuration.LevelOnly;
                    mod.sourceId = "SprintAttack";

                    _stats.AddModifier(mod);
                }
            }

            _isUpdating = false;
        }
    }
}