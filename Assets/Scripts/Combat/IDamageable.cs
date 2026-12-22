// 受击接口，能被打的目标就实现这个接口
// C#强烈约定，所有接口习惯以I开头

namespace Charge.Combat
{
    /// <summary>
    /// 任何能被打击的对象都应实现这个接口
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(DamageInfo info);

        bool isAlive { get; } 
    }
}