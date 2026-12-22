// 玩家所有属性读取/修改的统一入口
using System;
using System.Collections.Generic;
using UnityEngine;
using Charge.Core;

namespace Charge.Stats
{
    public class EntityStats : MonoBehaviour 
    {
        /// <summary>
        /// 玩家属性面板，任何系统改属性的入口
        /// </summary>
        [Tooltip("基础属性")]
        public ChargeStats baseStats = new ChargeStats();

        /// <summary>
        /// 属性变化时触发，可提供给UI/特效之类的监听
        /// </summary>
        public event Action OnStatsChanged;

        // 内部类，记录带时间的修改器
        private class ActiveModifier
        {
            public StatModifier mod;
            public float endTime; // 结束时间，用于Timed 类型
        }


         /// <summary>所有生效中的修改记录。</summary>
        readonly List<ActiveModifier> _mods = new();

         /// <summary>
        /// 计算结果的缓存。key = 属性种类，value = 最终值。
        /// 每次有 modifier 变动时，清空这个字典，下次读取时重算。
        /// </summary>
        readonly Dictionary<StatType, float> _cache = new();

        
        void Start()
        {
            if (RunData.PermanentModifiers.Count > 0)
            {
                foreach (var mod in RunData.PermanentModifiers)
                {
                    AddModifier(mod);
                }
                // 继承永久属性箱里的属性
            }
        }

        void Update()
        {
            // 处理过期限时道具
            bool changed = false;
            for (int i = _mods.Count - 1; i >= 0; --i)
            {
                if (_mods[i].mod.durationType == ModifierDuration.Timed
                        && Time.time >= _mods[i].endTime)
                {
                    _mods.RemoveAt(i);
                    changed = true;
                }
            }

            if (changed)
            {
                _cache.Clear(); // 缓存清除，重新计算
                OnStatsChanged?.Invoke();
            }
        }

        public float Get(StatType type)
        {
            // 缓存命中，直接返回避免重复计算
            // out : 输出，即TryGetValue方法本身就会返回多个值，这里就将第二个值返回到cache中
            if (_cache.TryGetValue(type, out float cached))
                return cached;
            
            // 缓存未命中，计算一次并写入缓存
            float value = Calculate(type);
            _cache[type] = value;
            return value;
        }


        /// <summary>
        /// 实际计算属性值逻辑，私有
        /// </summary>
        float Calculate(StatType type)
        {
            float baseValue = type switch
            {
                StatType.StartIntensity => baseStats.startIntensity,
                StatType.ChargeSpeed => baseStats.chargeSpeed,
                StatType.PeakIntensity => baseStats.peakIntensity,
                StatType.DecaySpeed => baseStats.decaySpeed,
                StatType.MoveSpeed => baseStats.baseMoveSpeed,     
                StatType.MaxHealth => baseStats.baseMaxHealth,     
                _ => 0f // 相当于default
            };

            float flat = 0f; // 所有固定加成的和
            float percent = 0f; // 所有百分比加成的和

            foreach (var m in _mods)
            {
                var _mod = m.mod;
                if (_mod.statType != type) continue; // 跳过非查询属性的值
                if (_mod.isPercent) percent += _mod.value;
                else flat += _mod.value;
            }
            float finalValue = (baseValue + flat) * (1f + percent);
            
            return Mathf.Max(finalValue, 0f);   // 防止减到0
        }

        /// <summary>
        /// 添加一条修改记录
        /// </summary>
        public void AddModifier(StatModifier mod)
        {
            var active = new ActiveModifier {mod = mod}; // 初始化列表
            if (mod.durationType == ModifierDuration.Timed)
                active.endTime = Time.time + mod.durationSeconds;

            _mods.Add(active);
            _cache.Clear();         // 属性发生变化，清空缓存
            OnStatsChanged?.Invoke(); // 广播给所有订阅者(如UI,特效)
            // 这里曾经报错！！因为没有加问号，导致没有任何订阅者时调用了null.Invoke()报错
        }


        // 清理本关卡的临时 Buff（由 LevelManager 在打宝箱前调用）
        public void ClearLevelOnlyModifiers()
        {
            int removed = _mods.RemoveAll(a => a.mod.durationType == ModifierDuration.LevelOnly);
            if (removed > 0)
            {
                _cache.Clear();
                OnStatsChanged?.Invoke();
            }
        }

        /// <summary>
        /// 清空全部修改（比如死亡重生、进入新局）。
        /// </summary>
        public void ClearAllModifiers()
        {
            _mods.Clear();
            _cache.Clear();
            OnStatsChanged?.Invoke();
        }

        // 清空本关的所有临时 Buff（LevelOnly 和 Timed）
        public void ClearAllTemporaryModifiers()
        {
            int removed = _mods.RemoveAll(a => 
                a.mod.durationType == ModifierDuration.LevelOnly || 
                a.mod.durationType == ModifierDuration.Timed);
                
            if (removed > 0)
            {
                _cache.Clear();
                OnStatsChanged?.Invoke();
                Debug.Log($"[属性] 清空了 {removed} 个临时/限时加成");
            }
        }

        /// <summary>
        /// 移除某来源的所有修改（比如撤销某张能力卡带来的叠加属性）
        /// </summary>
        public void RemoveBySource(string sourceId)
        {
            // 因为现在的列表里是 ActiveModifier，所以要找 .mod.sourceId
            int removed = _mods.RemoveAll(a => a.mod.sourceId == sourceId);
            if (removed > 0)
            {
                _cache.Clear();
                OnStatsChanged?.Invoke();
                // Debug.Log($"[属性] 移除了 {removed} 个来源为 {sourceId} 的修改");
            }
        }

    }
}