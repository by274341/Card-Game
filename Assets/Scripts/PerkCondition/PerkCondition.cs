using System;
using UnityEngine;

public abstract class PerkCondition
{
    public ReactionTiming reactionTiming;
    public abstract void SubscribeCondition(Action<GameAction> reaction);
    public abstract void UnsubscribeCondition(Action<GameAction> reaction);
    public abstract bool SubscribeConditionIsMet(GameAction action);
}
