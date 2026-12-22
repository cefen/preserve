using UnityEngine;
using System.Collections.Generic;
using Charge.Items;

[CreateAssetMenu(menuName = "preserve/AbilityDatabase", fileName = "NewAbilityDatabase")]
public class AbilityDatabase : ScriptableObject
{
    public List<AbilityData> allAbilities;

    public AbilityData GetRandomAbility()
    {
        if (allAbilities == null || allAbilities.Count == 0) return null;
        return allAbilities[Random.Range(0, allAbilities.Count)];
    }
}