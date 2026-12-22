using UnityEngine;
using Charge.Combat;
using Charge.Player;
using Charge.Stats;

namespace Charge.Enemies
{
    public class EnemyTank : EnemyBase
    {
        [Header("坦克机制")]
        public float armorThreshold = 30f;

        [Header("接触伤害")]
        public float contactDamage = 15f;
        public float damageInterval = 1f;
        private float _nextDamageTime;

        private Transform _player;

        protected override void Awake()
        {
            base.Awake();
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;

            _stats = GetComponent<EntityStats>();
        }

        void FixedUpdate()
        {
            if (_player == null || !isAlive) return;

            Vector2 dir = ((Vector2)_player.position - _rb.position).normalized;
            _rb.linearVelocity = dir * CurrentMoveSpeed;
        }

        // 接触伤害
        void OnCollisionStay2D(Collision2D collision)
        {
            if (Time.time < _nextDamageTime) return;
            
            if (collision.collider.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.TakeDamage(new DamageInfo
                {
                    amount = contactDamage,
                    source = gameObject,
                    hitPoint = collision.GetContact(0).point,
                    knockbackDir = Vector2.zero,
                    knockbackForce = 0f
                });

                // 给玩家上状态
                ApplyContactStatus(playerHealth.gameObject);

                _nextDamageTime = Time.time + damageInterval;
            }
        }

        public override void TakeDamage(DamageInfo info)
        {
            float finalDamage = info.amount;

            if (info.amount < armorThreshold)
            {
                finalDamage *= 0.2f; 
                Debug.Log($"[坦克] 护甲触发！伤害从 {info.amount} 减免至 {finalDamage}");
            }
            else
            {
                Debug.Log($"[坦克] 破甲！受到全额伤害 {info.amount}");
            }

            DamageInfo finalInfo = info;
            finalInfo.amount = finalDamage;

            base.TakeDamage(finalInfo);
        }
    }
}