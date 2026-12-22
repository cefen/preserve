

using Charge.Items;
using Charge.Stats;
using UnityEngine;

namespace Charge.Abilities
{
    public class BurningFist : SpecialAbilityBase
    {
        [Header("触发阈值和状态")]
        public float intensityThreshold = 50f;  // 蓄力强度阈值
        public StatusEffectData burnStatus;

        public override void Setup(AbilityData cardData)
        {
            // base.Setup(cardData);
            burnStatus = cardData.statusToApply[0];
        }

        public override StatusEffectData OnAttackPerform(Charge.Combat.AttackContext context)
        {
            if (context.Intensity > intensityThreshold)
            {
                return burnStatus;
            }
            return null;
        }
    }
}