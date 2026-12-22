using UnityEngine;
using Charge.Combat;
using Charge.Player;
using Charge.Stats;
using System.Threading.Tasks;

namespace Charge.Enemies
{
    public class EnemyProjectile : MonoBehaviour
    {
        [Header("配置")]
        public float speed = 5f;
        public float damage = 10f;
        public float lifeTime = 5f; // 5秒后自动销毁，防内存泄漏
        public LayerMask obstacleLayer; // 碰到墙就销毁（在 Inspector 里设为 Default）

        private Vector2 _direction;

        // 子弹携带的状态
        private StatusEffectData _statusToApply;

        // 初始化方向, 若有状态参数则为带状态的子弹
        public void Setup(Vector2 direction, StatusEffectData status = null)
        {
            _direction = direction.normalized;
            _statusToApply = status;
            
            // 让子弹的朝向跟随飞行方向（可选）
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90f); // 假设你的图朝上
            
            Destroy(gameObject, lifeTime);
        }

        void Update()
        {
            // 每帧按速度移动
            transform.Translate(_direction * speed * Time.deltaTime, Space.World);
        }

        // 碰到玩家或其他物体
        void OnTriggerEnter2D(Collider2D other)
        {
            // 1. 打到玩家了
            if (other.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.TakeDamage(new DamageInfo
                {
                    amount = damage,
                    source = gameObject,
                    hitPoint = transform.position,
                    knockbackDir = _direction,
                    knockbackForce = 2f // 火球击退力度小一点
                });
                
                // 如果带了状态就传给玩家
                if (_statusToApply != null)
                {
                    if (other.TryGetComponent<StatusEffectManager>(out var statusManager))
                    {
                        statusManager.AddStatus(_statusToApply);
                        Debug.Log($"玩家中了{_statusToApply.statusName}效果");
                    }
                }

                Destroy(gameObject);
            }
            // 2. 撞到墙了（Layer 判断）
            else if ((obstacleLayer.value & (1 << other.gameObject.layer)) != 0)
            {
                Destroy(gameObject);
            }
        }
    }
}