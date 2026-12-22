// 控制玩家移动和蓄力减速

using UnityEngine;
using Charge.Stats;

namespace Charge.Player
{
    // 每一个能挂在物体上的脚本，都是MonoBehaviour的子类
     // [RequireComponent] 表示：把本脚本挂到物体上时，
    // Unity 会自动帮你加上 Rigidbody2D 组件（如果还没有的话）。
    // 好处：防止你忘了加，运行时报 NullReferenceException。
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour 
    {

        // [range(min, max)] 将这个float字段在Inspector中显示成滑块，方便调节
        [Tooltip("蓄力期间移速倍率")]
        [Range(0.1f, 1f)]
        public float chargeMoveMultiplier = 0.5f; // 移速-50%

        // 私有字段用 _ 开头
        Rigidbody2D _rb;
        PlayerChargeAttack _chargeAttack;
        EntityStats _stats;

        // 当前帧玩家输入的方向, 会归一化长度为0或1
        Vector2 _input;

        // Awake只在物体被加载时调用一次
        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            // PlayerChargeAttack之后实现
            _chargeAttack = GetComponent<PlayerChargeAttack>();

            // 俯视角，关闭重力
            _rb.gravityScale = 0f;
            // 关掉旋转
            _rb.freezeRotation = true;

            _stats = GetComponent<EntityStats>();
        }

        // 每帧调用一次，适合处理UI、输入
        void Update() 
        {
            _input = new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical")
            ).normalized;
            // .normalized归一化，防止斜着走比直线快
        }

        // 与物理引擎同步，按固定时间步长调用，
        // 实现物理操作:
        void FixedUpdate() 
        {
            float currentBaseSpeed = _stats.Get(StatType.MoveSpeed);
            float speed = currentBaseSpeed;

            if (_chargeAttack != null && _chargeAttack.IsSlowedWhileCharging)
            {
                speed *= chargeMoveMultiplier;
            }
            _rb.linearVelocity = _input * speed;
        }
    }
}