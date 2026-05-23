using UnityEngine;

public class DiscardAllCardsGA : GameAction
{
    public override string GetActionName()
    {
        return "DiscardAllCardsGA";
    }

    public override bool Validate()
    {
        return true;
    }
}
