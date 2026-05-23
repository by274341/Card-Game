using System.Collections.Generic;
using UnityEngine;

public class PerkDealDamageEffect : IEffect
{
    public override GameAction GetGameAction(List<CharacterViewBase> targets, CharacterViewBase caster)
    {
        DealDamageGA dealDamageGA = new(targets, caster, new() { 3f });
        dealDamageGA.IsPerkEffect = true;

        return dealDamageGA;
    }
}
