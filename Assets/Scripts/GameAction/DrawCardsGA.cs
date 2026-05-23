using UnityEngine;

public class DrawCardsGA : GameAction
{
    public int Amount { get; set; }

    public DrawCardsGA(int amount)
    {
        Amount = amount;
    }

    public override string GetActionName()
    {
        return "DrawCardsGA";
    }

    public override bool Validate()
    {
        return true;
    }
}
