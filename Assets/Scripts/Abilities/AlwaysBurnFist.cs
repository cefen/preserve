using Charge.Stats;
using Charge.Combat;
namespace Charge.Abilities
{
    public class AlwaysBurnAbility : SpecialAbilityBase {
    public StatusEffectData burnStatus;
    public override StatusEffectData OnAttackPerform(AttackContext context) {
        return burnStatus;
    }
}

}