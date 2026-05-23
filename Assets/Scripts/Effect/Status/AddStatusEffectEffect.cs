using System.Collections.Generic;
using UnityEngine;

public class AddStatusEffectEffect : IEffect
{
    [SerializeField] private StatusEffectType statusEffectType;
    [SerializeField] private int stackCount;

    public override GameAction GetGameAction(List<CharacterViewBase> targets, CharacterViewBase caster)
    {
        if (statusEffectType == StatusEffectType.None || stackCount == 0) return null;

        AddStatusEffectGA addStatusEffectGA = new(targets, statusEffectType, stackCount);
        return addStatusEffectGA;
    }
}
