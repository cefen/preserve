using System.Collections.Generic;
using UnityEngine;
using Charge.Items;
using Charge.Stats;
using Charge.Core;
using Charge.Abilities;

namespace Charge.Player
{
    public class PlayerAbilityManager : MonoBehaviour
    {
        private PlayerHealth _health;
        private EntityStats _stats;
        private PotionInventory _potionInv;
        
        private List<AbilityData> _activeAbilities = new List<AbilityData>(); // 目前拥有的所有不同种类的能力卡
        private Dictionary<AbilityData, int> _abilityCounters = new Dictionary<AbilityData, int>();//触发计数器，当达到requiredCount时加一; isSingleUsed开启时，应用一次就清零。
        private Dictionary<AbilityData, int> _abilityLevels = new Dictionary<AbilityData, int>();// 能力卡等级，拿到一张升一级，效果翻倍

        public event System.Action OnAbilityListChanged;

        void Awake()
        {
            _health = GetComponent<PlayerHealth>();
            _stats = GetComponent<EntityStats>();
            _potionInv = GetComponent<PotionInventory>();
        }

        void OnEnable()
        {
            _health.OnPlayerDamaged += HandleDamaged;
            GameEvents.OnEnemyKilled += HandleKill;
            GameEvents.OnRoomCleared += HandleRoomClear;
            GameEvents.OnPlayerHitEnemy += HandleHit;
            GameEvents.OnPotionUsed += HandlePotionUsed;
        }

        void OnDisable()
        {
            _health.OnPlayerDamaged -= HandleDamaged;
            GameEvents.OnEnemyKilled -= HandleKill;
            GameEvents.OnRoomCleared -= HandleRoomClear;
            GameEvents.OnPlayerHitEnemy -= HandleHit;
            GameEvents.OnPotionUsed -= HandlePotionUsed;
        }

        public void AddAbility(AbilityData card)
        {
            // 处理获得即生效的属性
            if (card.onPickupModifiers != null)
            {
                foreach (var m in card.onPickupModifiers)
                {
                    var mod = m;
                    mod.sourceId = $"CardPickup_{card.name}";
                    // 这里你可以根据需求设为 Permanent 或 LevelOnly
                    _stats.AddModifier(mod);
                }
            }

            // 记录卡牌和升级
            if (_activeAbilities.Contains(card))
            {
                _abilityLevels[card]++;
                Debug.Log($"[能力卡] {card.cardName} 升级至 Lv.{_abilityLevels[card]}");
            }
            else
            {
                _activeAbilities.Add(card); // 必须是新种类才能添加
                _abilityCounters.Add(card, 0);
                _abilityLevels.Add(card, 1);
                
                // 动态挂载特殊脚本
                if (!string.IsNullOrEmpty(card.specialComponentName))
                {
                    System.Type compType = System.Type.GetType(card.specialComponentName + ", Assembly-CSharp");
                    if (compType != null && typeof(SpecialAbilityBase).IsAssignableFrom(compType))  // 确认找到了这个类且这个类必须继承自SpecialAbilityBase
                    {
                        var newComp = gameObject.GetComponent(compType) as SpecialAbilityBase;
                        if (newComp == null)// 还没有挂载对应的脚本
                        {
                            newComp = gameObject.AddComponent(compType) as SpecialAbilityBase;  // 挂载特殊能力脚本
                            newComp.Setup(card); // 把数据传给特殊脚本
                            Debug.Log($"<color=cyan>[能力卡] 成功挂载特殊组件：{card.specialComponentName}</color>");
                        }
                    }
                }
            }

            OnAbilityListChanged?.Invoke();
        }

        // 提供给UI读取所有生效的能力卡
        public List<AbilityData> GetActiveAbilities()
        {
            return _activeAbilities;
        }

        public int GetAbilityLevel(AbilityData card)
        {
            if (_abilityLevels.TryGetValue(card, out int lvl)) return lvl;
            return 1;
        }

        public void ResetRoomState()
        {
            foreach (var card in _activeAbilities)
            {
                _abilityCounters[card] = 0;
                _stats.RemoveBySource($"CardBuff_{card.name}");
                _stats.RemoveBySource($"Temp_Once_{card.name}");
                // _stats.RemoveBySource($"CardPickup_{card.name}"); // 如果永久代价不想被清，就注释掉
            }
            _health.ClearShield();
        }

        void HandleDamaged() => TriggerAbilities(AbilityTrigger.OnDamaged);
        void HandleKill() => TriggerAbilities(AbilityTrigger.OnKill);
        void HandleRoomClear() => TriggerAbilities(AbilityTrigger.OnRoomClear);
        void HandleHit() => TriggerAbilities(AbilityTrigger.OnHit);
        void HandlePotionUsed() => TriggerAbilities(AbilityTrigger.OnPotionUsed);

        void TriggerAbilities(AbilityTrigger triggerType)
        {
            foreach (var card in _activeAbilities)
            {
                if (card.trigger != triggerType || card.trigger == AbilityTrigger.None) continue;
                if (!CheckCondition(card)) continue;

                _abilityCounters[card]++;
                int currentStack = _abilityCounters[card];

                bool shouldTrigger = card.requiredCount <= 1 || (currentStack % card.requiredCount == 0);
                if (!shouldTrigger) continue;

                if (TryPayCost(card))
                {
                    ApplyEffect(card, currentStack);
                    if (card.isSingleUse) _abilityCounters[card] = 0;
                }
            }
        }

        bool CheckCondition(AbilityData card)
        {
            switch (card.conditionType)
            {
                case ConditionType.HasPotion: return _potionInv != null && _potionInv.HasPotion();
                case ConditionType.HealthLessThan:
                    return (_health.CurrentHealth / _health.MaxHealth) <= (card.conditionValue / 100f);
                default: return true;
            }
        }

        bool TryPayCost(AbilityData card)
        {
            if (card.costType == CostType.None) return true;
            if (card.costType == CostType.Health)
            {
                if (_health.CurrentHealth > card.costAmount) { _health.Heal(-1 * card.costAmount); return true; }
                return false;
            }
            if (card.costType == CostType.PotionSlot && _potionInv != null)
            {
                if (_potionInv.HasPotion()) { _potionInv.UseFirstPotion(); return true; }
                return false;
            }
            return true;
        }

        void ApplyEffect(AbilityData card, int currentStack)
        {
            int multiplier = card.scaleWithCount ? (card.requiredCount > 1 ? currentStack / card.requiredCount : currentStack) : 1;
            int level = _abilityLevels[card];
            int finalMultiplier = multiplier * level;

            string uniqueSourceId = card.isSingleUse ? $"Temp_Once_{card.name}" : $"CardBuff_{card.name}";
            _stats.RemoveBySource(uniqueSourceId);

            if (card.bonusStats != null)
            {
                foreach (var bonus in card.bonusStats)
                {
                    _stats.AddModifier(new StatModifier { statType = bonus.statType, value = bonus.value * finalMultiplier, isPercent = bonus.isPercent, sourceId = uniqueSourceId });
                }
            }

            if (card.shieldAmount > 0f) 
            {
                if (card.isShieldPercent)
                {
                    float realShieldAmount = card.shieldAmount * _health.MaxHealth; 
                    _health.AddShield(realShieldAmount * finalMultiplier, card.shieldDuration);
                }
                else _health.AddShield(card.shieldAmount * finalMultiplier, card.shieldDuration);
            }
            if (card.healAmount > 0f) _health.Heal(card.healAmount * finalMultiplier);

            if (card.modifiers != null)
            {
                foreach (var m in card.modifiers)
                {
                    var mod = m;
                    mod.value = m.value * finalMultiplier;
                    mod.sourceId = uniqueSourceId;
                    _stats.AddModifier(mod);
                }
            }
        }

        public void ClearSingleUseBuffs()
        {
            foreach (var card in _activeAbilities)
            {
                if (card.isSingleUse) _stats.RemoveBySource($"Temp_Once_{card.name}");
            }
        }
    }
}