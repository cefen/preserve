// EnemyZombie.cs
// 会追玩家的僵尸。继承 EnemyBase，加上追击 AI + 接触伤害。

using UnityEngine;
using Charge.Combat;
using Charge.Player;   // PlayerHealth
using Charge.Stats;

namespace Charge.Enemies
{
    public class EnemyZombie : EnemyBase
    {
        // ==================== 追击参数 ====================
        [Header("追击")]
        [Tooltip("停止追击的距离（小于这个距离就不再前进，避免和玩家重叠）")]
        public float stopDistance = 0.8f;

        // ==================== 接触伤害 ====================
        [Header("接触伤害")]
        [Tooltip("碰到玩家时造成的伤害")]
        public float contactDamage = 15f;

        [Tooltip("两次伤害之间的间隔（秒）")]
        public float damageInterval = 0.8f;

        // ==================== 内部 ====================
        Transform _player;
        float _nextDamageTime;   // 下次可以造成伤害的时间点

        protected override void Awake()
        {
            base.Awake();

            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
        }

        protected override void Update()
        {
            base.Update();

            // 这里可以加僵尸特有的每帧逻辑（暂时没有）
        }

        void FixedUpdate()
        {
            if (_player == null) return;

            Vector2 toPlayer = (Vector2)_player.position - _rb.position;
            float distance = toPlayer.magnitude;

            // 距离太近就停下（避免和玩家重叠抖动）
            if (distance < stopDistance)
            {
                _rb.linearVelocity = Vector2.Lerp(_rb.linearVelocity, Vector2.zero, 0.2f);
                return;
            }

            Vector2 dir = toPlayer.normalized;
            _rb.linearVelocity = dir * CurrentMoveSpeed;
        }

        // ==================== 接触伤害 ====================
        void OnCollisionStay2D(Collision2D collision)
        {
            // 时间还没到，跳过
            if (Time.time < _nextDamageTime) return;

            if (collision.collider.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.TakeDamage(new DamageInfo
                {
                    amount = contactDamage,
                    source = gameObject,
                    hitPoint = collision.GetContact(0).point,
                    knockbackDir = Vector2.zero,   // 玩家的击退交给 PlayerHealth 自己决定
                    knockbackForce = 0f,
                });

                ApplyContactStatus(playerHealth.gameObject);

                _nextDamageTime = Time.time + damageInterval;
            }
        }
    }
}