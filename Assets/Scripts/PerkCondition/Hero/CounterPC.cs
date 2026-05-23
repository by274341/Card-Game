using System;
using UnityEngine;

public class CounterPC : PerkCondition
{
    public override void SubscribeCondition(Action<GameAction> reaction)
    {
        ActionManager.Instance.SubscribeReaction<DealDamageGA>(reaction, reactionTiming);
    }

    public override bool SubscribeConditionIsMet(GameAction action)
    {
        return action is DealDamageGA && !action.IsPerkEffect;
    }

    public override void UnsubscribeCondition(Action<GameAction> reaction)
    {
        ActionManager.Instance.UnsubscribeReaction<DealDamageGA>(reaction, reactionTiming);
    }
}
