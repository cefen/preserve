using UnityEngine;
using Charge.Player;
using Charge.Combat;
using Charge.Stats;

namespace Charge.Enemies
{
    public class EnemyDasher : EnemyBase
    {
        private enum DashState { Wandering, Windup, Dashing, Stunned }
        private DashState _state = DashState.Wandering;

        [Header("移动与距离")]
        // public float wanderSpeed = 2f;       // 基础移速（调快了一点，方便跑路）
        public float safeDistance = 4f;      // 小于这个距离，它会逃跑
        public float maxChaseDistance = 9f;  // 大于这个距离，它会靠近
        // ... 下面保留原有的 windupTime, dashSpeed 等

        [Header("冲刺配置")]
        public float dashSpeed = 12f;   // 冲刺速度
        public float windupTime = 0.8f;   // 前摇时间   
        public float dashDuration = 0.5f;   // 冲刺持续时间
        public float stunDuration = 1.5f;   // 撞墙后晕眩时间

        [Header("瞄准延迟")]
        [Tooltip("冲刺时瞄准玩家多少秒前的位置（越小越准，越大越容易躲）")]
        public float aimLagTime = 0.4f;

        [Header("接触伤害")]
        public float normalContactDamage = 5f;
        public float dashDamage = 20f;        // 冲刺撞到人的伤害
        public float damageInterval = 1f;
        private float _nextDamageTime;

        [Header("状态组件")]
        private Transform _playerTrans;
        private Vector2 _dashDirection;
        private float _stateTimer;
        private Color _baseColor;

        protected override void Awake()
        {
            base.Awake();
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _playerTrans = playerObj.transform;
            _baseColor = _sr.color;

            _stats = GetComponent<EntityStats>();
        }

        void FixedUpdate()
        {
            if (_playerTrans == null || !isAlive) return;

            _stateTimer -= Time.fixedDeltaTime;

            float wanderSpeed = CurrentMoveSpeed;

            switch (_state)
            {
                case DashState.Wandering:
                    float dist = Vector2.Distance(_rb.position, _playerTrans.position);
                    Vector2 dir = ((Vector2)_playerTrans.position - _rb.position).normalized;

                    if (dist < safeDistance)
                    {
                        // 玩家贴脸了，赶紧往反方向跑（刺客身法）
                        _rb.linearVelocity = -dir * wanderSpeed * 1.5f; // 逃跑时更快
                    }
                    else if (dist > maxChaseDistance)
                    {
                        // 玩家太远了，慢慢靠近
                        _rb.linearVelocity = dir * wanderSpeed;
                    }
                    else
                    {
                        // 在安全距离和最大距离之间，准备冲刺
                        _rb.linearVelocity = Vector2.zero; // 停下来，准备前摇
                        EnterWindup();
                    }
                    break;

                case DashState.Windup:
                    _rb.linearVelocity = Vector2.zero;
                    _sr.color = Color.Lerp(_baseColor, Color.red, 1f - (_stateTimer / windupTime));
                    
                    if (_stateTimer <= 0)
                    {
                        // 修改：前摇结束时，瞄准玩家“过去”的位置
                        Vector2 playerVel = Vector2.zero;
                        if (_playerTrans.TryGetComponent<Rigidbody2D>(out var playerRb))
                            playerVel = playerRb.linearVelocity;
                        
                        // 倒推玩家 aimLagTime 秒前的位置
                        Vector2 lagPosition = (Vector2)_playerTrans.position - (playerVel * aimLagTime);
                        _dashDirection = (lagPosition - _rb.position).normalized;
                        
                        EnterDash();
                    }
                    break;

                case DashState.Dashing:
                    _rb.linearVelocity = _dashDirection * dashSpeed;
                    if (_stateTimer <= 0) EnterStun();
                    break;

                case DashState.Stunned:
                    _rb.linearVelocity = Vector2.zero;
                    _sr.color = Color.gray; 
                    if (_stateTimer <= 0)
                    {
                        _state = DashState.Wandering;
                        _sr.color = _baseColor;
                    }
                    break;
            }
        }

        void EnterWindup()
        {
            _state = DashState.Windup;
            _stateTimer = windupTime;
        }

        void EnterDash()
        {
            _state = DashState.Dashing;
            _stateTimer = dashDuration;
            _sr.color = Color.red; 
        }

        void EnterStun()
        {
            _state = DashState.Stunned;
            _stateTimer = stunDuration;
        }

        //  碰撞处理：冲刺时撞到人伤害高并眩晕；平时像僵尸一样摩擦掉血
        void OnCollisionStay2D(Collision2D collision)
        {
            if (Time.time < _nextDamageTime) return;
            
            if (collision.collider.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                float dmg = (_state == DashState.Dashing) ? dashDamage : normalContactDamage;
                
                playerHealth.TakeDamage(new DamageInfo
                {
                    amount = dmg,
                    source = gameObject,
                    hitPoint = collision.GetContact(0).point,
                    knockbackDir = _dashDirection,
                    knockbackForce = 5f
                });
                // 给玩家上状态
                ApplyContactStatus(playerHealth.gameObject);
                
                _nextDamageTime = Time.time + damageInterval;

                // 如果是冲刺中撞到玩家，自己也眩晕
                if (_state == DashState.Dashing) EnterStun();

            }
            // 如果撞到墙
            else if (_state == DashState.Dashing)
            {
                EnterStun();
            }
        }

            public override void TakeDamage(DamageInfo info)
            {
                base.TakeDamage(info);
                
                // 如果是在前摇时或者冲刺中被打断，进入眩晕
                if (_state == DashState.Windup || _state == DashState.Dashing)
                {
                    EnterStun();
                }
            }
    }
}