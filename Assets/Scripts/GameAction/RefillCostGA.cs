using UnityEngine;

public class RefillCostGA : GameAction
{
    public override string GetActionName()
    {
        return "RefillCostGA";
    }

    public override bool Validate()
    {
        return true;
    }
}
