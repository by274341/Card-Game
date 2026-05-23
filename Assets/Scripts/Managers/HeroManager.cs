using System;
using UnityEngine;

public class HeroManager : SinglemonoBase<HeroManager>
{
    public Action<TurnGA, HeroView, ReactionTiming> PreHeroEvent;
    [field: SerializeField] public HeroView HeroView { get; private set; }

    private int firstDrawNum;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.SubscribeReaction<TurnGA>(HeroEndReaction, ReactionTiming.PRE);
            ActionManager.Instance.SubscribeReaction<TurnGA>(HeroStartReaction, ReactionTiming.POST);
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.UnsubscribeReaction<TurnGA>(HeroEndReaction, ReactionTiming.PRE);
            ActionManager.Instance.UnsubscribeReaction<TurnGA>(HeroStartReaction, ReactionTiming.POST);
        }
    }

    public void Setup(HeroGD heroGD)
    {
        HeroView.Setup(heroGD);
        firstDrawNum = HeroView.HeroGD.StartDrawNum;
    }

    public void Clearup()
    {
        PreHeroEvent = null;
        firstDrawNum = 0;
    }

    private void HeroEndReaction(TurnGA turnGA)
    {
        DiscardAllCardsGA discardAllCardsGA = new();

        turnGA.PreReactions.Add(discardAllCardsGA);
    }

    private void HeroStartReaction(TurnGA turnGA)
    {
        PreHeroEvent?.Invoke(turnGA, HeroView, ReactionTiming.POST);

        DrawCardsGA drawCardsGA = new(firstDrawNum);
        turnGA.PostReactions.Add(drawCardsGA);
    }
}
