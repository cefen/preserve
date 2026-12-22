namespace Charge.Combat
{
    /// <summary>
    /// 攻击上下文：记录本次攻击的各种数据，供能力卡判断
    /// </summary>
    public class AttackContext
    {
        public float Intensity;         // 本次攻击强度
        public bool IsFullCharged;      // 是否满蓄力
        // 未来可以加：当前连击数、是否暴击等
        public int hitCounter;
    }
}