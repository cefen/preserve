// 伤害信息打包，攻击时一起传给敌人，后续修改伤害附带属性只需修改这里
// 用struct打包，因为这只是一个数据包，不需要处理数据

using Charge.Stats;
using UnityEngine;

namespace Charge.Combat
{
    /// <summary>
    /// 一次伤害的完整描述
    /// </summar>
    public struct DamageInfo
    {
        // 伤害数值
        public float amount;

        // 攻击来源
        public GameObject source;

        // 命中坐标
        public Vector2 hitPoint;

        // 击退方向(单位向量)
        public Vector2 knockbackDir;

        // 击退力度
        public float knockbackForce;

        public StatusEffectData[] statusesToApply;
    }
}
