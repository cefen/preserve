using System;
using UnityEngine;
using Charge.Combat;
using Charge.Stats;
using JetBrains.Annotations;

namespace Charge.Player
{
    public class PlayerHealth : MonoBehaviour, IDamageable 
    {
        [Header("受伤反馈")]
        public float invincibleDuration = 0.5f;
        public Color flashColor = Color.red;
        public float flashDuration = 0.1f;

        [Header("UI 反馈")]
        public GameObject damagePopupPrefab;

        // ==================== 事件 ====================
        public event Action<float, float> OnHealthChanged;
        public event Action<float, float> OnShieldChanged; 
        public event Action OnPlayerDamaged;
        public event Action OnDied;

        // ==================== 内部状态 ====================
        float _hp;
        float _shield = 0f;
        float _shieldTimer = 0f;     // 护盾倒计时（>0表示限时，<=0表示无护盾或永久）
        
        float _invincibleTimer;
        float _flashTimer;
        
        PlayerChargeAttack _chargeAttack;
        EntityStats _stats;
        SpriteRenderer _sr;
        Color _originalColor;
        float _currentMaxHealth;

        // ==================== 公开属性 ====================
        public bool isAlive => _hp > 0f;
        public float MaxHealth => _stats.Get(StatType.MaxHealth);
        public float CurrentHealth => _hp;
        public float CurrentShield => _shield;

        void Awake() 
        {
            _stats = GetComponent<EntityStats>();
            _chargeAttack = GetComponent<PlayerChargeAttack>();
            _sr = GetComponent<SpriteRenderer>();
            
            if (_sr != null) _originalColor = _sr.color;

            _currentMaxHealth = MaxHealth;
            _hp = _currentMaxHealth;
            
            _stats.OnStatsChanged += OnStatsUpdated;
        }

        void Start()
        {
            OnHealthChanged?.Invoke(_hp, MaxHealth);
            OnShieldChanged?.Invoke(_shield, MaxHealth);
        }

        void OnDestroy()
        {
            if (_stats != null) _stats.OnStatsChanged -= OnStatsUpdated;
        }

        void Update()
        {
            if (_invincibleTimer > 0f) _invincibleTimer -= Time.deltaTime;

            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                if (_flashTimer <= 0f && _sr != null) _sr.color = _originalColor;
            }

            // 处理限时护盾
            if (_shield > 0f && _shieldTimer > 0f)
            {
                _shieldTimer -= Time.deltaTime;
                if (_shieldTimer <= 0f)
                {
                    _shield = 0f;
                    OnShieldChanged?.Invoke(_shield, MaxHealth);
                    Debug.Log("[护盾] 限时护盾已消失");
                }
            }
        }

        void OnStatsUpdated()
        {
            float oldHp = _hp;
            float newMaxHealth = MaxHealth;

            if (newMaxHealth > _currentMaxHealth)
            {
                // 按比例增加当前血量
                float ratio = newMaxHealth / _currentMaxHealth;
                _hp = Mathf.Min(_hp * ratio, newMaxHealth);
            }
            else if (newMaxHealth < _currentMaxHealth)
            {
                // 血量不按比例减少，但如果超过新上限则截断
                if (_hp > newMaxHealth) _hp = newMaxHealth;
            }

            _currentMaxHealth = newMaxHealth; // 更新记录的上限

            float hpDifference = _hp - oldHp;
            
            if (Mathf.Abs(hpDifference) > 0.01f) 
            {
                InitiatePopup(hpDifference); 
            }

            OnHealthChanged?.Invoke(_hp, newMaxHealth);
        }

        void InitiatePopup(float hpDifference)
        {
            if (damagePopupPrefab == null) return;

            var popup = Instantiate(damagePopupPrefab, transform.position + new Vector3(0, 0.5f, -1f), Quaternion.identity).GetComponent<UI.DamagePopup>();
            
            if (hpDifference >= 0)
            {
                popup.Setup(hpDifference, Color.green);
            }
            else if (hpDifference < 0)
            {
                popup.Setup(Mathf.Abs(hpDifference), Color.red);
            }
        }

        // ==================== 护盾逻辑 ====================
        public void AddShield(float amount, float duration = 0f)
        {
            _shield += amount;
            if (duration > 0f) _shieldTimer = duration; // 设为限时护盾
            else _shieldTimer = 0f;                     // 设为永久护盾
            
            OnShieldChanged?.Invoke(_shield, MaxHealth);
            Debug.Log($"[护盾] 获得 {amount} 护盾，当前: {_shield}，持续: {duration}");
        }

        public void ClearShield()
        {
            _shield = 0f;
            _shieldTimer = 0f;
            OnShieldChanged?.Invoke(0, MaxHealth);
        }

        // ==================== 受击与死亡 ====================
        public void TakeDamage(DamageInfo info)
        {
            if (!isAlive || _invincibleTimer > 0f) return;

            float damage = info.amount;

            // 优先扣除护盾
            if (_shield > 0f)
            {
                float absorbed = Mathf.Min(_shield, damage);
                _shield -= absorbed;
                damage -= absorbed;
                OnShieldChanged?.Invoke(_shield, MaxHealth);

                // 灰色飘字
                if (damagePopupPrefab != null)
                {
                    var popup = Instantiate(damagePopupPrefab, transform.position + new Vector3(0, 0.5f, -1f), Quaternion.identity).GetComponent<Charge.UI.DamagePopup>();
                    popup.Setup(absorbed, new Color(0.6f, 0.6f, 0.6f)); // 灰色
                }
            }

            // 2. 扣除血量
            if (damage > 0f)
            {
                _hp -= damage;
                if (_hp < 0f) _hp = 0f;
                
                if (damagePopupPrefab != null)
                {
                    var popup = Instantiate(damagePopupPrefab, transform.position + new Vector3(0, 0.5f, -1f), Quaternion.identity).GetComponent<Charge.UI.DamagePopup>();
                    popup.Setup(damage, Color.red);
                }

                if (_sr != null) { _sr.color = flashColor; _flashTimer = flashDuration; }
                _invincibleTimer = invincibleDuration;
                _chargeAttack?.Interrupt();
                OnHealthChanged?.Invoke(_hp, MaxHealth);
                
                // 卡肉时间
                float stopDuration = Mathf.Lerp(0.03f, 0.08f, damage / 100);
                Core.HitStopManager.Instance.DoHitStop(stopDuration);

                // 全局记录
                Core.RunStats.TotalDamageTaken += damage;

                if (_hp <= 0f) Die();
            }

            OnPlayerDamaged?.Invoke();
        }

        public void Heal(float amount)
        {
            if (!isAlive || amount == 0) return;

            float HealedAmount = 0f;
            // }
            if (amount + _hp > MaxHealth)
            {
                HealedAmount = MaxHealth - _hp;
                _hp = MaxHealth;
            } else
            {
                HealedAmount = amount;
                _hp = _hp + amount;
            }

            InitiatePopup(HealedAmount);
            OnHealthChanged?.Invoke(_hp, MaxHealth);

            if (HealedAmount > 0f)
                Core.RunStats.TotalHealed += HealedAmount;

            if (_hp <= 0f) Die();
        }
        void Die()
        {
            var controller = GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;
            var attack = GetComponent<PlayerChargeAttack>();
            if (attack != null) attack.enabled = false;
            var rb = GetComponent<Rigidbody2D>();
            if (rb != null) rb.constraints = RigidbodyConstraints2D.FreezePosition;
            var box = GetComponent<BoxCollider2D>();
            if (box != null) box.enabled = false;
            OnDied?.Invoke();
        }
    }
}