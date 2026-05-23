using System.Collections.Generic;
using UnityEngine;

public class RestoreLifeGA : GameAction
{
    public CharacterViewBase Caster {  get; private set; }
    public List<CharacterViewBase> Targets { get; private set; }
    public float RestoreAmount { get; private set; }

    public RestoreLifeGA(CharacterViewBase caster, List<CharacterViewBase> targets, float restoreAmount)
    {
        Caster = caster;
        Targets = targets;
        RestoreAmount = restoreAmount;
    }

    public override string GetActionName()
    {
        return "RestoreLifeGA";
    }

    public override bool Validate()
    {
        foreach(var target in Targets)
        {
            if(target.CurrentHp >= target.MaxHp)
            {
                return false;
            }
        }

        return true;
    }
}
