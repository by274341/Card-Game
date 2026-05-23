using UnityEngine;

public class PlayCardGA : GameAction
{
    public ICard Card { get; private set; }

    public EnemyView ManualTarget { get; private set; }

    public PlayCardGA(ICard card)
    {
        Card = card;
        ManualTarget = null;
    }

    public PlayCardGA(ICard card, EnemyView manualTarget)
    {
        Card = card;
        ManualTarget = manualTarget;
    }

    public override string GetActionName()
    {
        return "PlayCardGA";
    }

    public override bool Validate()
    {
        if(Card == null) return false;

        return true;
    }
}
