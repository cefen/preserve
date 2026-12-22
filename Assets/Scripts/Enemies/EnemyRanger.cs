using UnityEngine;
using Charge.Player;
using Charge.Stats;

namespace Charge.Enemies
{
    public class EnemyRanger : EnemyBase
    {
        [Header("法师 AI 设置")]
        public float preferredDistance = 5f; // 射程
        public float safeDistance = 3f;      // 危险距离

        [Header("攻击设置")]
        public GameObject projectilePrefab;
        public float fireRate = 2f;          // 每 2 秒打一发
        public float shootRange = 8f;        // 在这个范围内就开火

        [Header("附魔状态")]
        public StatusEffectData attackStatus;

        private Transform _player;
        private float _nextFireTime;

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


            Vector2 toPlayer = (Vector2)_player.position - _rb.position;
            float distance = toPlayer.magnitude;
            Vector2 dir = toPlayer.normalized;

            // --- 移动逻辑（走位） ---
            if (distance < safeDistance)
            {
                _rb.linearVelocity = -dir * CurrentMoveSpeed;
            }
            else if (distance > preferredDistance)
            {
                _rb.linearVelocity = dir * CurrentMoveSpeed * 0.5f; 
            }
            else
            {
                _rb.linearVelocity = Vector2.zero;
            }

            // --- 攻击逻辑 ---
            // 只要在射程内，且冷却好了，就开火
            if (distance <= shootRange && Time.time >= _nextFireTime)
            {
                Shoot(dir);
                _nextFireTime = Time.time + fireRate;
            }
        }

        void Shoot(Vector2 dir)
        {
            if (projectilePrefab != null)
            {
                GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                if (proj.TryGetComponent<EnemyProjectile>(out var bullet))
                {
                    bullet.Setup(dir, attackStatus);
                }
                Debug.Log("[法师] 发射火球！");
            }
        }
    }
}