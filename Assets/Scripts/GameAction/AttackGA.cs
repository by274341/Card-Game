using UnityEngine;

public class AttackGA : GameAction
{
    public CharacterViewBase Attacker {  get; private set; }

    public AttackGA(CharacterViewBase attacker)
    {
        Attacker = attacker;
    }

    public override string GetActionName()
    {
        return "AttackGA";
    }

    public override bool Validate()
    {
        if(Attacker == null) return false;

        return true;
    }
}
