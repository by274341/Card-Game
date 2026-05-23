using UnityEngine;

public class ApplyBurnGA : GameAction
{
    public int BurnDamage { get; private set; }
    public CharacterViewBase Caster { get; private set; }
    public CharacterViewBase Target { get; private set; }

    public ApplyBurnGA(CharacterViewBase target, CharacterViewBase caster, int burnDamage)
    {
        Target = target;
        Caster = caster;
        BurnDamage = burnDamage;
    }

    public override string GetActionName()
    {
        return "ApplyBurnGA";
    }

    public override bool Validate()
    {
        if(Target == null || BurnDamage == 0) return false;

        return true;
    }
}
