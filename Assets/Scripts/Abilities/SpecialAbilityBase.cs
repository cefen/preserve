using UnityEngine;
using Charge.Items;
using Charge.Stats;
using Charge.Combat;

namespace Charge.Abilities
{
    /// <summary>
    /// 所有特殊独立能力卡脚本的基类
    /// </summary>
    public abstract class SpecialAbilityBase : MonoBehaviour
    {
        /// <summary>当卡牌被获得时，将数据传给脚本</summary>
        public virtual void Setup(AbilityData cardData) { }

        /// <summary>
        /// 当玩家挥出攻击时调用。返回要附加的状态，如果没有则返回 null。
        /// </summary>
        public virtual StatusEffectData OnAttackPerform(AttackContext context)
        {
            return null; 
        }

    }
}