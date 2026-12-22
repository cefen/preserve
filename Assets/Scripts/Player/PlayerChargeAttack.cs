// 核心。蓄力状态机 和 攻击判定

using System;
using UnityEngine;
using Charge.Stats;
using Charge.Combat;
using Charge.Abilities;
using System.Collections.Generic;
namespace Charge.Player
{
    public enum ChargeState
    {
        Idle,
        Charging, 
        Sustained,
        Decaying
    }

    public class PlayerChargeAttack : MonoBehaviour 
    {
        
        [Header("玩家状态面板引用")]    
        public EntityStats stats;

        [Tooltip("攻击起点")]
        public Transform attackOrigin;

        [Tooltip("哪些Layer上的对象会被攻击到")]
        public LayerMask enemyLayer;


        [Header("攻击范围")]
        [Tooltip("攻击长度")]
        public float attackLength = 1.6f;

        [Tooltip("攻击宽度")]
        public float attackWidth = 0.9f;

        [Header("攻击震动")]
        public float shakeRatio = 0.004f;
        public float shakeDecay = 0.5f;
        public float shakeMaxAmount = 0.6f;

        [Header("卡肉时间")]
        public float stopStart = 0.03f;
        public float stopEnd = 0.08f;
        public float stopMaxAmount = 0.15f;

        [Header("满蓄力保持")]
        [Tooltip("满蓄力多久之后才衰减")]
        public float sustainDuration = 0.5f;

        [Header("减速")]
        [Tooltip("蓄力期间是否让玩家减速")]
        public bool slowWhileCharging = true;

        [Header("攻击频率限制")]
        [Tooltip("两次攻击之间的最小间隔（秒），防止连点器卡刀")]
        public float minAttackInterval = 0.35f;

        // 记录下一次允许攻击的时间
        private float _nextAttackTime;

        // 公开状态
        public ChargeState State { get; private set; } = ChargeState.Idle; // 只能在类内改变状态
        public float CurrentIntensity { get; private set; }

        // PlayerController每帧读取，判断是否减速
        public bool IsSlowedWhileCharging => 
            slowWhileCharging && (State == ChargeState.Charging || State == ChargeState.Sustained);
        
        // =============== 事件 =============
        public event Action<float, float> OnIntensityChanged; // 两个参数：当前强度和顶峰强度
        
        public event Action<float> OnAttackReleased;

        public event Action<ChargeState> OnStateChanged;

        // ============ 内部字段 =============
         // 蓄力累计器：从 0 开始，每帧 +chargeSpeed*dt
        float _accum;
        // Sustained 状态的剩余时间
        float _sustainTimer;
        private bool _isChargingBuffered = false; // 处理短蓄力输入缓冲

        void Awake()
        {
            // 如果 Inspector 里没拖引用，就自动从本物体上找
            if (!stats) stats = GetComponent<EntityStats>();
            if (!attackOrigin) attackOrigin = transform;
        }

        void Start()
        {
            BroadcastIntensity();
        }

        // 监听属性变化
        void OnEnable()
        {
            if (stats != null)
                stats.OnStatsChanged += HandleStatsChanged;
        }

        void OnDisable()
        {
            if (stats != null)
                stats.OnStatsChanged -= HandleStatsChanged;
        }

        void HandleStatsChanged()
        {
            // 强制调用一次广播, 刷新蓄力最大值
            BroadcastIntensity();
        }

        void Update()
        {
            HandleInput();              // 读鼠标输入
            TickStateMachine(Time.deltaTime);   // 根据状态推进逻辑
        }

        // ==================== 输入处理 ====================
        void HandleInput()
        {
            // Input.GetMouseButtonDown(0)：鼠标左键"按下的那一帧"返回 true
            // 0 = 左键，1 = 右键，2 = 中键
            // "Down" 只在按下瞬间返回一次 true，不会持续
            if (Input.GetMouseButtonDown(0))
            {
                if (Time.time >= _nextAttackTime)
                    BeginCharge();
                else _isChargingBuffered = true;
            }

            // Input.GetMouseButtonUp(0)：鼠标左键"松开的那一帧"返回 true
            // 2. 核心：如果缓存了按键，且冷却时间一到，立刻取消缓存，进入蓄力
            if (_isChargingBuffered && Time.time >= _nextAttackTime)
            {
                BeginCharge();
                _isChargingBuffered = false; // 消费掉缓存，立刻清空！

                // 如果玩家在冷却期间是按了一下就松开的，
                // 那么此时鼠标已经松开了。我们必须立刻判定释放，否则玩家会卡在蓄力状态。
                if (!Input.GetMouseButton(0))
                {
                    Release();
                }
            }

            // 3. 松开鼠标时
            if (Input.GetMouseButtonUp(0))
            {
                // 如果在蓄力相关状态，释放攻击
                if (State == ChargeState.Charging || State == ChargeState.Sustained || State == ChargeState.Decaying)
                {
                    Release();
                }
            }
        }

        /// <summary>
        /// 开始蓄力。外部系统（比如敌人 debuff）也可以调用。
        /// </summary>
        public void BeginCharge()
        {
            // if (Time.time < _nextAttackTime) return ;

            // 记录下次攻击最早时间， 避免多次连点过热
            _nextAttackTime = Time.time + minAttackInterval;

            SetState(ChargeState.Charging);   // 切换状态
            if (State != ChargeState.Decaying)
                _accum = 0f;// 如果在衰减过程中，允许再次蓄力，其他状态直接清零

            // 强度从 StartIntensity 开始。
            CurrentIntensity = stats.Get(StatType.StartIntensity);
            BroadcastIntensity();             // 广播给 UI

            // Debug.Log($"<color=cyan>[开始蓄力] 当前面板启动强度为: {CurrentIntensity}</color>"); 
        }

        // ==================== 状态机主循环 ====================
        void TickStateMachine(float dt)
        {
            switch (State)
            {
                case ChargeState.Charging:
                    TickCharging(dt);
                    break;
                case ChargeState.Sustained:
                    TickSustained(dt);
                    break;
                case ChargeState.Decaying:
                    TickDecaying(dt);
                    break;
                // Idle 状态什么都不做，直接跳过
            }
        }

        // ==================== 各状态的具体逻辑 ====================

        // 蓄力中：强度上升，到峰值进入 Sustained
        void TickCharging(float dt)
        {
            float speed = stats.Get(StatType.ChargeSpeed);
            float peak  = stats.Get(StatType.PeakIntensity);
            float start = stats.Get(StatType.StartIntensity);

            // 累计器 += 每秒蓄力速度 × 时间步长
            // dt 是"上一帧到这一帧经过了多少秒"，这个写法让"蓄力速度"和帧率无关
            _accum += speed * dt;

            // (float) 转型是为了让左边和右边类型一致
            CurrentIntensity = Mathf.Min(start + _accum, peak);

            BroadcastIntensity();   // 通知 UI 更新

            // 到峰值就进入 Sustained 状态。
            // 因为浮点数相加有误差，用一个小 epsilon 让判断更宽容。
            if (CurrentIntensity >= peak - 0.001f)
            {
                SetState(ChargeState.Sustained);
                _sustainTimer = sustainDuration;   // 启动保持计时器
            }
        }

        // 满蓄力保持中：计时到 0 就进 Decaying
        void TickSustained(float dt)
        {
            // 计时器每帧减 dt
            _sustainTimer -= dt;
  
            // 计时到 0（或以下），进入衰减状态
            if (_sustainTimer <= 0f)
            {
                SetState(ChargeState.Decaying);
            }
            // 这里不需要BroudcastIntensity, 因为sustain期间UI(或者说Intensity本身)不发生变化
        }

        // 衰减中：强度下降，到 0 回 Idle
        void TickDecaying(float dt)
        {
            float decaySpeed = stats.Get(StatType.DecaySpeed);

            // 每帧扣掉 衰减速度 × dt
            CurrentIntensity -= decaySpeed * dt;

            // 到 0 就停住，回到 Idle
            if (CurrentIntensity <= 0f)
            {
                CurrentIntensity = 0;
                SetState(ChargeState.Idle);
            }

            BroadcastIntensity();
        }

        // ==================== 打断（外部调用） ====================
        /// <summary>
        /// 打断蓄力。由 PlayerHealth 在受伤时调用。
        /// 只有正在蓄力或保持时才会被打断进入 Decaying。
        /// </summary>
        public void Interrupt()
        {
            if (State == ChargeState.Charging || State == ChargeState.Sustained)
            {
                SetState(ChargeState.Decaying);
            }
        }


        void SetState(ChargeState newState)
        {
            if (State == newState) return;   // 状态没变，直接返回

            State = newState;
            OnStateChanged?.Invoke(newState);   // 广播状态变化

            // {CurrentIntensity:F1} 里的 :F1 表示"保留一位小数的浮点数"
            
            // Debug.Log($"[蓄力] 状态 → {newState}，强度 = {CurrentIntensity:F1}");
            // $ 前缀表示"这是一个插值字符串"，里面 {变量名} 会被替换成变量的值。{newState} → 会打印 Charging、Sustained 等
        }

        void BroadcastIntensity()
        {
            if (State == ChargeState.Idle)
            {
                CurrentIntensity = stats.Get(StatType.StartIntensity);
            }

            OnIntensityChanged?.Invoke(CurrentIntensity, stats.Get(StatType.PeakIntensity));
        }


                // ==================== 释放攻击 ====================
        void Release()
        {
            float intensity = CurrentIntensity;

            // 攻击判定,并广播攻击释放事件
            PerformAttack(intensity);
            OnAttackReleased?.Invoke(intensity);

            // 清空状态, 广播强度(清零)
            CurrentIntensity = 0;
            SetState(ChargeState.Idle);
            BroadcastIntensity();

            // Debug.Log($"<color=yellow>[释放攻击] 本次打出的基础强度为: {intensity}</color>"); 
        }

        // ==================== 攻击判定 ====================
        // 核心：朝鼠标方向的圆形范围伤害
        void PerformAttack(float intensity)
        {
            // ---------- 1. 算方向 ----------
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;
            Vector2 origin = attackOrigin.position;
            Vector2 dir = ((Vector2)mouseWorld - origin).normalized;

            // ---------- 2. 算矩形中心和角度 ----------
            // 中心 = 玩家 + 朝向 × 长度的一半（矩形从玩家位置往前延伸）
            Vector2 center = origin + dir * (attackLength * 0.5f);

            // 角度（度）：矩形长边朝向 dir
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            // 矩形范围检测 
            // Physics2D.OverlapBoxAll(中心, 尺寸, 旋转角度, 层)
            // 尺寸是 (长, 宽) —— 对应矩形的 x、y 尺寸
            Vector2 size = new Vector2(attackLength, attackWidth);
            Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angleDeg, enemyLayer);

            // ===================== 特殊能力处理 ===============
            // 特殊能力是作为组件直接挂载到玩家身上

            // 查能力
            AttackContext context = new AttackContext
            {
                Intensity = intensity,
                IsFullCharged = (intensity >= stats.Get(StatType.PeakIntensity) - 0.1f)
            };
            // 所有要附加的状态列表
            List<StatusEffectData> statuses = new List<StatusEffectData>();
            // 遍历玩家身上所有特殊能力组件
            var abilities = GetComponents<SpecialAbilityBase>();
            foreach (var ability in abilities)
            {
                // 每张能力卡最多只附带一种效果，保持简洁
                var status = ability.OnAttackPerform(context);
                if (status != null) statuses.Add(status);
            }
            StatusEffectData[] finalStatuses = statuses.ToArray();

            bool hitSomething = false; // 记录是否打到了东西
            // 施加伤害
            foreach (Collider2D hit in hits)
            {
                if (hit.TryGetComponent<IDamageable>(out var target))
                {
                    target.TakeDamage(new DamageInfo
                    {
                        amount = intensity,
                        source = gameObject,
                        hitPoint = hit.ClosestPoint(center),
                        knockbackDir = dir,
                        knockbackForce = intensity * 0.05f,
                        statusesToApply = finalStatuses
                    });

                    // 记录进全局造成的伤害
                    Core.RunStats.TotalDamageDealt += intensity;
                    hitSomething = true;    // 打到了
                }
            }

            if (hitSomething)
            {
                var abilityManager = GetComponent<Charge.Player.PlayerAbilityManager>();
                // 伤害结算完，先清空旧的一次性Buff
                if (abilityManager != null) abilityManager.ClearSingleUseBuffs();

                // 触发命中事件，可以根据能力卡为下一次攻击加BUFF
                Core.GameEvents.RaisePlayerHitEnemy();

                // 震屏卡肉
                if (Core.CameraShake.Instance != null)
                {
                    // 蓄满力（100）震 0.4，没蓄满（10）震 0.04
                    // 可以设置上限：最大震0.6(相当于150)
                    float shakeAmount = intensity * shakeRatio; 
                    Core.CameraShake.Instance.Shake(Mathf.Min(shakeAmount, shakeMaxAmount), shakeDecay);
                }

                if (Core.HitStopManager.Instance != null)
                {
                    float stopDuration = Mathf.Lerp(stopStart, stopEnd, intensity / 100);
                    // float stopDuration = 1f;
                    Core.HitStopManager.Instance.DoHitStop(stopDuration);
                }   
            }


            // ---------- 5. 调试（画矩形的四条边） ----------
            DrawRectGizmo(origin, dir, Color.yellow, 0.15f);

        }

        // 辅助方法：在 Scene 视图里画矩形（用 4 条线）
        void DrawRectGizmo(Vector2 origin, Vector2 dir, Color color, float duration)
        {
            Vector2 forward = dir;
            Vector2 right = new Vector2(-dir.y, dir.x);   // dir 逆时针转 90 度
            Vector2 center = origin + forward * (attackLength * 0.5f);

            Vector2 halfL = forward * (attackLength * 0.5f);
            Vector2 halfW = right * (attackWidth * 0.5f);

            Vector2 p0 = center - halfL - halfW;
            Vector2 p1 = center + halfL - halfW;
            Vector2 p2 = center + halfL + halfW;
            Vector2 p3 = center - halfL + halfW;

            Debug.DrawLine(p0, p1, color, duration);
            Debug.DrawLine(p1, p2, color, duration);
            Debug.DrawLine(p2, p3, color, duration);
            Debug.DrawLine(p3, p0, color, duration);
        }
        // ==================== 编辑器可视化 ====================
        // OnDrawGizmosSelected：在 Scene 视图里选中这个物体时，
        // Unity 会调用它，让你用 Gizmos 画出辅助图形（只在编辑器里可见，不影响游戏）。
        void OnDrawGizmosSelected()
        {
            // 如果 attackOrigin 没设置，用自己
            Transform origin = attackOrigin != null ? attackOrigin : transform;

            // Gizmos 是 Unity 提供的"编辑器绘图工具"
            // 设置颜色（带透明度，0.3f 是 30% 不透明）
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);

            // 画远端攻击圆（攻击真实范围的参考位置）
            // 默认画在"玩家右边"，因为编辑器里不知道鼠标在哪
            Gizmos.DrawWireSphere(
                origin.position + Vector3.right * attackLength,
                attackWidth);
        }
    }
}