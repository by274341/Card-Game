using System.Collections.Generic;
using UnityEngine;

public class DealDamageGA : GameAction, IHaveCaster
{
    public List<CharacterViewBase> Targets { get; private set; }
    public CharacterViewBase Caster { get; private set; }
    public List<float> Amounts { get; private set; } = new();

    public DealDamageGA(List<CharacterViewBase> targets, CharacterViewBase caster, List<float> amounts)
    {
        Targets = targets;
        Caster = caster;
        Amounts = amounts;
    }

    public override string GetActionName()
    {
        return "DealDamageGA";
    }

    public override bool Validate()
    {
        if (Targets == null || Targets.Count == 0) return false;

        return true;
    }
}
