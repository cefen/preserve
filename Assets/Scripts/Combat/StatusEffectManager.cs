// 状态管理器，要挂在敌人和玩家上
using System.Collections.Generic;
using UnityEngine;
using Charge.Stats;

namespace Charge.Combat
{
    public class StatusEffectManager : MonoBehaviour
    {
        public class ActiveStatus
        {
            public StatusEffectData data;
            public float endTime;   // 结束时间
            public float nextTickTime;  // 下一次生效的时间
            public float currentDuration; // 剩余时间，供UI读取
            public int stack = 1;   // 叠加层数
        }

        private List<ActiveStatus> _activeStatuses = new List<ActiveStatus>();
        private IDamageable _damageable;
        private EntityStats _stats; 

        public List<ActiveStatus> GetActiveStatuses() => _activeStatuses;

        void Awake()
        {
            _damageable = GetComponent<IDamageable>();
            _stats = GetComponent<EntityStats>(); 
        }

        void Update()
        {
            for (int i = _activeStatuses.Count - 1; i >= 0; i--)
            {
                var status = _activeStatuses[i];
                
                // 1. 更新时间
                status.currentDuration = status.endTime - Time.time;

                // 2. 处理伤害跳字（伤害 = 基础伤害 × 层数）
                if (status.data.tickInterval > 0f && Time.time >= status.nextTickTime)
                {
                    ApplyDamageTick(status);
                    status.nextTickTime = Time.time + status.data.tickInterval;
                }

                // 3. 处理过期
                if (Time.time >= status.endTime)
                {
                    RemoveStatus(status);
                    _activeStatuses.RemoveAt(i);
                }
            }
        }

        // 外部调用的(敌人，陷阱等)添加状态的入口
        public void AddStatus(StatusEffectData newStatus)
        {
            if (newStatus == null) return ;

            var existing = _activeStatuses.Find(s => s.data == newStatus);

            // 如果先前已经存在这个状态，考虑叠加
            if (existing != null)
            {
                switch (newStatus.stackType)
                {
                    case StatusStackType.AddDuration:
                        existing.endTime += newStatus.duration;
                        break;

                    case StatusStackType.RefreshDuration:
                        existing.endTime = Time.time + newStatus.duration;
                        break;

                    case StatusStackType.StackEffect:
                        existing.endTime = Time.time + newStatus.duration;
                        existing.stack++;
                        // 层数变化后要立刻应用属性加成，不要在Update里重复更新
                        // 移除旧的，添加新的
                        if (_stats != null)
                            _stats.RemoveBySource($"Status_{newStatus.statusName}");
                        
                        ApplyStatusEffect(existing);

                        break;

                }
            }
            else    // 先前没有这个状态，添加进去
            {
                var status = new ActiveStatus
                {
                    data = newStatus,
                    endTime = newStatus.duration + Time.time + 0.05f, // 加宽一点点判定
                    nextTickTime = newStatus.tickInterval + Time.time,
                    currentDuration = newStatus.duration,
                    stack = 1
                };
                _activeStatuses.Add(status);
                ApplyStatusEffect(status);
            }
        }

        private void ApplyStatusEffect(ActiveStatus status)
        {
            if (_stats != null && status.data.modifiers != null)
            {
                foreach (var m in status.data.modifiers)
                {
                    var mod = m;
                    mod.value = m.value * status.stack;
                    mod.durationType = ModifierDuration.LevelOnly;
                    mod.sourceId = $"Status_{status.data.statusName}";

                    _stats.AddModifier(mod);
                }
            }
        }

        private void RemoveStatus(ActiveStatus status)
        {
            if (_stats != null)
            {
                _stats.RemoveBySource($"Status_{status.data.statusName}");
            }
            Debug.Log($"[状态] 结束：{status.data.statusName}");
        }

        private void ApplyDamageTick(ActiveStatus status)
        {
            if (_damageable != null && status.data.damagePerTick > 0)
            {
                _damageable.TakeDamage(new DamageInfo
                {
                    amount = status.data.damagePerTick * status.stack,
                    source = gameObject,
                    hitPoint = transform.position,
                    knockbackDir = Vector2.zero, // 能力掉血不击退
                    knockbackForce = 0f
                });
            }
        }



    }
}