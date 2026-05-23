using UnityEngine;

public class SpendCostGA : GameAction
{
    public int Amount {  get; set; }
    public ICard Card { get; set; }

    public SpendCostGA(int amount, ICard card)
    {
        Amount = amount;
        Card = card;
    }

    public override string GetActionName()
    {
        return "SpendCostGA";
    }

    public override bool Validate()
    {
        if(Amount > 0)
        {
            return true;
        }

        return false;
    }
}
