using UnityEngine;

public class TurnGA : GameAction
{
    public override string GetActionName()
    {
        return "TurnGA";
    }

    public override bool Validate()
    {
        return true;
    }
}
