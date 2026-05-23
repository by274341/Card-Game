using System.Collections.Generic;
using UnityEngine;

public class AddStatusEffectGA : GameAction
{
    public StatusEffectType StatusEffectType { get; private set; }
    public int StackCount { get; private set; }
    public List<CharacterViewBase> Targets { get; private set; }

    public AddStatusEffectGA(List<CharacterViewBase> targets, StatusEffectType statusEffectType, int stackCount)
    {
        Targets = targets;
        StatusEffectType = statusEffectType;
        StackCount = stackCount;
    }

    public override string GetActionName()
    {
        return "Add Status Effect";
    }

    public override bool Validate()
    {
        if(Targets == null || Targets.Count == 0) return false;

        return true;
    }
}
