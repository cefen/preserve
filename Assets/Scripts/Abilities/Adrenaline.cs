// 肾上腺素
// 每失去10点生命值，移动速度+5%
using UnityEngine;
using Charge.Items;
using Charge.Player;
using Charge.Stats;

namespace Charge.Abilities
{
    public class Adrenaline : SpecialAbilityBase
    {
        // 配置参数
        private float _hpThreshold = 10f;
        private StatModifier[] _modifiers;

        // 内部状态
        private int _currentStacks = 0;
        private EntityStats _stats; // 修改属性要用
        private PlayerHealth _health;   // 获取血量要用
        private bool _isUpdating = false;

        // 生命周期
        void Awake()
        {
            _stats = GetComponent<EntityStats>();
            _health = GetComponent<PlayerHealth>();

            // Debug.Log("肾上腺素组件生命周期开始");
        }

        public override void Setup(AbilityData cardData)
        {
            if (cardData.requiredCount > 0)
                _hpThreshold = cardData.requiredCount;
            
            if (cardData.modifiers != null)
                _modifiers = cardData.modifiers;

            // 监听血量变化
            if (_health != null)
            {
                _health.OnHealthChanged += HandleHealthChanged;
                // Debug.Log($"<color=cyan>[卡牌激活] {cardData.cardName} 开始生效！</color>");
            }

        }

        // 玩家死亡或重开时调用
        void OnDestroy()
        {
            // 取消监听，移除加成
            if (_health != null)
                _health.OnHealthChanged -= HandleHealthChanged;
            if (_stats != null)
                _stats.RemoveBySource("Adrenaline");

        }

        // 核心计算逻辑
        void HandleHealthChanged(float currentHp, float maxHp)
        {
            // 上锁，防止修改血量导致无限触发OnHealthChanged
            if (_isUpdating) return ;
            _isUpdating = true;

            float lostHp = maxHp - currentHp;
            int newStacks = Mathf.FloorToInt(lostHp / _hpThreshold);

            // 层数不变，不做修改
            if (newStacks == _currentStacks) 
            {
                _isUpdating = false;
                return ;
            }
            
            _currentStacks = newStacks;

            // 移除旧状态
            _stats.RemoveBySource("Adrenaline");

            if (_currentStacks > 0 && _modifiers != null)
            {
                foreach (var m in _modifiers)
                {
                    var mod = m;
                    mod.value = m.value * _currentStacks;
                    // mod.durationType = ModifierDuration.LevelOnly;
                    mod.sourceId = "Adrenaline";

                    _stats.AddModifier(mod);
                }
                // Debug.Log($"<color=orange>[肾上腺素] 损失了 {lostHp} 点血，目前激活 {_currentStacks} 层属性加成！</color>");
            }

            // 记得解锁
            _isUpdating = false;
        }
    }
}