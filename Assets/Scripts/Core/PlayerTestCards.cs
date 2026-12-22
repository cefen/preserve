using System.Collections.Generic;
using UnityEngine;
using Charge.Stats;
using Charge.Items;
using Charge.Player;
using TMPro;

namespace Charge.Core
{
    public class PlayerTestCheat : MonoBehaviour
    {
        [Header("一键测试配置")]
        [Tooltip("把你要测试的能力卡拖到这里")]
        public List<AbilityData> abilityCardsToTest = new List<AbilityData>();
        
        [Tooltip("把你要测试的数值卡/道具拖到这里（非药水）")]
        public List<ItemData> itemCardsToTest = new List<ItemData>();

        [Tooltip("把你要测试的药水拖到这里（会自动塞进药水栏）")]
        public List<ItemData> potionsToTest = new List<ItemData>();
        
        [Tooltip("按哪个键触发应用？（默认 G 键）")]
        public KeyCode applyKey = KeyCode.G;

        [Space(15)]
        [Header("玩家实时属性 (只读，游戏运行时自动刷新)")]
        [TextArea(15, 30)]
        public string liveStatsDisplay;

        private EntityStats _stats;
        private PlayerHealth _health;
        private PlayerAbilityManager _abilityManager;
        private PotionInventory _potionInventory;

        [SerializeField]
        private StatModifier[] _modifiers;

        void Awake()
        {
            _stats = GetComponent<EntityStats>();
            _health = GetComponent<PlayerHealth>();
            _abilityManager = GetComponent<PlayerAbilityManager>();
            _potionInventory = GetComponent<PotionInventory>();
        }

        void Update()
        {
            UpdateLiveStats();

            if (Input.GetKeyDown(applyKey))
            {
                ApplyAllCheats();
            }
        }

        [ContextMenu("立即应用所有测试内容")]
        public void ApplyAllCheats()
        {
            if (_stats == null)
            {
                Debug.Log("找不到PlayerStats组件！");
                return ;
            }
            
            if (_abilityManager == null)
            {
                Debug.Log("找不到PlayerAbilityManager组件！");
                return ;
            }

            if (_health == null)
            {
                Debug.Log("找不到PlayerHealth组件！");
                return ;
            }

            if (_potionInventory == null)
            {
                Debug.Log("找不到PotionInventory组件！");
                return ;
            }

            // 1. 加能力卡
            foreach (var card in abilityCardsToTest)
            {
                if (card != null) _abilityManager.AddAbility(card);
            }

            // 加普通数值卡
            foreach (var item in itemCardsToTest)
            {
                if (item != null)
                {
                    if (item.healAmount != 0)
                    {
                        if (item.isHealPercent)
                        {
                            _health.Heal(item.healAmount * _health.MaxHealth);
                            Debug.Log("进入百分比治疗分支");
                        }
                        else 
                        {
                            _health.Heal(item.healAmount);
                            Debug.Log("进入数值治疗分支");
                        }
                    }
                    
                    if (item.modifiers != null)
                    {
                        foreach (var m in item.modifiers)
                        {
                            var mod = m;
                            mod.sourceId = item.itemName;
                            _stats.AddModifier(mod);
                        }
                    }
                }
            }

            // 加药水
            foreach (var potion in potionsToTest)
            {
                if (potion != null && potion.isPotion)
                {
                    _potionInventory.TryAddPotion(potion);
                }
                else if (potion != null)
                {
                    Debug.LogWarning($"[作弊] {potion.itemName} 没有勾选 Is Potion 属性，无法放入药水栏！");
                }
            }
            

            // 加属性
            // 方便反复调试
            _stats.RemoveBySource("Test");
            foreach (var m in _modifiers)
            {
                var mod = m;
                mod.sourceId = "Test";
                _stats.AddModifier(mod);
            }
        }

        void UpdateLiveStats()
        {
            if (_stats == null || _health == null) return;

            float startInt = _stats.Get(StatType.StartIntensity);
            float chargeSpd = _stats.Get(StatType.ChargeSpeed);
            float peakInt = _stats.Get(StatType.PeakIntensity);
            float decaySpd = _stats.Get(StatType.DecaySpeed);
            float moveSpd = _stats.Get(StatType.MoveSpeed);
            float maxHp = _stats.Get(StatType.MaxHealth);

            // 获取药水背包信息
            string potionInfo = "";
            if (_potionInventory != null)
            {
                var potions = _potionInventory.GetPotions();
                for (int i = 0; i < potions.Count; i++)
                {
                    potionInfo += potions[i] != null ? $"[{potions[i].itemName}] " : "[空] ";
                }
            }

            liveStatsDisplay = 
                $"<b>[ 面板属性 ]</b>\n" +
                $"初始强度 (Start): {startInt:F1}\n" +
                $"蓄力速度 (Speed): {chargeSpd:F1}\n" +
                $"顶峰强度 (Peak):  {peakInt:F1}\n" +
                $"衰退速度 (Decay): {decaySpd:F1}\n" +
                $"移动速度 (Move):  {moveSpd:F1}\n" +
                $"最大生命 (MaxHP): {maxHp:F1}\n" +
                $"\n<b>[ 实时状态 ]</b>\n" +
                $"当前生命 (HP): {_health.CurrentHealth:F1} / {maxHp:F1}\n" +
                $"当前护盾 (Shield): {_health.CurrentShield:F1}\n" +
                $"\n<b>[ 药水栏 (按1/2/3使用) ]</b>\n" +
                $"{potionInfo}";
        }
    }
}