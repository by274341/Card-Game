using System.Collections.Generic;
using UnityEngine;

public class PerformEffectGA : GameAction, IHaveCaster
{
    public IEffect Effect { get; private set; }
    public CharacterViewBase Caster { get; private set; }
    public List<CharacterViewBase> Targets { get; private set; }

    public ICard Card { get; private set; }

    public PerformEffectGA(IEffect effect, CharacterViewBase caster, List<CharacterViewBase> targets, ICard card = null)
    {
        Effect = effect;
        Caster = caster;
        Targets = targets;
        Card = card;
    }

    public override string GetActionName()
    {
        return "PerformEffectGA";
    }

    public override bool Validate()
    {
        if(Effect == null) return false;

        return true;
    }
}
