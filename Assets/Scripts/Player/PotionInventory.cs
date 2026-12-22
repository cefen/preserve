// PotionInventory.cs
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Charge.Items;
using Charge.Stats;

namespace Charge.Player
{
    public class PotionInventory : MonoBehaviour
    {
        [Header("配置")]
        public int maxSlots = 3;
        [Tooltip("使用药水时的延迟（用于播放动画）")]
        public float useDelay = 0.5f;

        // 当前拥有的药水数据
        private List<ItemData> _potions = new List<ItemData>();
        // 记录槽位是否正在“使用中”（防止连按）
        private bool[] _isUsingSlot;

        // 事件：药水栏发生变化（拾取/使用/过期），通知 UI 刷新
        public event Action OnPotionListChanged;

        private EntityStats _stats;
        private PlayerHealth _health;

        void Awake()
        {
            _stats = GetComponent<EntityStats>();
            _health = GetComponent<PlayerHealth>();
            _isUsingSlot = new bool[maxSlots];

            // 初始化空格子
            for (int i = 0; i < maxSlots; i++)
            {
                _potions.Add(null);
            }
        }

        void Update()
        {
            // 按键检测：1、2、3
            if (Input.GetKeyDown(KeyCode.Alpha1)) TryUsePotion(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) TryUsePotion(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) TryUsePotion(2);
        }

        /// <summary>尝试把药水加入背包，返回是否成功（背包满了就失败）</summary>
        public bool TryAddPotion(ItemData potionData)
        {
            for (int i = 0; i < maxSlots; i++)
            {
                if (_potions[i] == null)
                {
                    _potions[i] = potionData;
                    OnPotionListChanged?.Invoke(); // 刷新 UI
                    return true;
                }
            }
            Debug.Log("药水栏已满！");
            return false;
        }

        /// <summary>尝试使用某个槽位的药水</summary>
        public void TryUsePotion(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= maxSlots) return;
            if (_potions[slotIndex] == null) return; // 空槽位
            if (_isUsingSlot[slotIndex]) return;     // 正在喝药中，防连按

            StartCoroutine(UsePotionCoroutine(slotIndex));
        }

        private IEnumerator UsePotionCoroutine(int slotIndex)
        {
            _isUsingSlot[slotIndex] = true;
            ItemData potion = _potions[slotIndex];

            Debug.Log($"[药水] 开始使用 {potion.itemName}...");
            
            // 预留的动画时间（期间可以播放喝药动画、音效）
            yield return new WaitForSeconds(potion.potionUseDelay > 0 ? potion.potionUseDelay : useDelay);

            // 应用效果（复用道具的生效逻辑）
            ApplyPotionEffect(potion);

            // 清空槽位
            _potions[slotIndex] = null;
            _isUsingSlot[slotIndex] = false;

            Charge.Core.GameEvents.RaisePotionUsed();

            // 刷新 UI
            OnPotionListChanged?.Invoke();
        }

        private void ApplyPotionEffect(ItemData potion)
        {
            // 如果是回血药
            if (potion.healAmount > 0 && _health != null)
            {
                _health.Heal(potion.healAmount);
            }

            // 如果是属性药（比如限时加速）
            if (potion.modifiers != null)
            {
                foreach (var m in potion.modifiers)
                {
                    var mod = m;
                    mod.sourceId = potion.itemName;
                    _stats.AddModifier(mod);
                }
            }
        }

        public List<ItemData> GetPotions() => _potions;

        // 其他的(如能力卡)消耗药水的方法
        public bool UseFirstPotion()
        {
            for (int i = 0; i < maxSlots; i++)
            {
                if (_potions[i] != null)
                {
                    // 是否直接应用药水效果?这里可修改
                    ApplyPotionEffect(_potions[i]);
                    _potions[i] = null;
                    OnPotionListChanged?.Invoke();
                    return true; // 成功消耗一瓶
                }
            }
            return false; // 没有药水
        }
        
        public bool HasPotion()
        {
            foreach (var p in _potions) if (p != null) return true;
            return false;
        }

    }
}