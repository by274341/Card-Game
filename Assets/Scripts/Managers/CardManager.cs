using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class CardManager : SinglemonoBase<CardManager>
{
    private readonly List<ICard> drawPile = new();
    private readonly List<ICard> discardPile = new();
    private readonly List<ICard> handPile = new();

    [SerializeField] private Transform drawPilePoint;
    [SerializeField] private Transform discardPilePoint;

    private HeroGD heroGD;

    public event Action<int> DrawPileCountChangeEvent;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        ActionManager.Instance.AttachPerformer<DrawCardsGA>(DrawCardsPerformer);
        ActionManager.Instance.AttachPerformer<DiscardAllCardsGA>(DiscardAllCardsPerformer);
        ActionManager.Instance.AttachPerformer<PlayCardGA>(PlayCardPerformer);
        ActionManager.Instance.SubscribeReaction<PlayCardGA>(PlayCardPreReaction, ReactionTiming.PRE);
        ActionManager.Instance.SubscribeReaction<PlayCardGA>(PlayCardPerformReaction, ReactionTiming.PRE);
    }

    protected override void OnDisable()
    {
        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<DrawCardsGA>();
            ActionManager.Instance.DetachPerformer<DiscardAllCardsGA>();
            ActionManager.Instance.DetachPerformer<PlayCardGA>();
            ActionManager.Instance.UnsubscribeReaction<PlayCardGA>(PlayCardPreReaction, ReactionTiming.PRE);
            ActionManager.Instance.UnsubscribeReaction<PlayCardGA>(PlayCardPerformReaction, ReactionTiming.PRE);
        }

        base.OnDisable();
    }

    public async Task Setup(List<string> deckConfigs)
    {
        foreach(var cardConfig in deckConfigs)
        {
            CardData cardData = await GameDataManager.Instance.LoadConfigAsync<CardData>(cardConfig);
            ICard card = new(cardData);
            drawPile.Add(card);
        }
    }

    public async Task AddCard(string cardConfig)
    {
        CardData cardData = await GameDataManager.Instance.LoadConfigAsync<CardData>(cardConfig);
        ICard card = new(cardData);
        drawPile.Add(card);

        heroGD = GameDataManager.Instance.LoadData<HeroGD>();
        if(heroGD != null)
        {
            heroGD.CurrentDeckConfigs.Add(cardConfig);
            GameDataManager.Instance.SaveData<HeroGD>(heroGD);
        }
    }

    public void RemoveCard(string cardConfig)
    {
        ICard curCard = drawPile.Find(n => n.cardData.CardConfig == cardConfig);
        if(curCard != null)
        {
            drawPile.Remove(curCard);
            heroGD = GameDataManager.Instance.LoadData<HeroGD>();
            if (heroGD != null && heroGD.CurrentDeckConfigs != null && heroGD.CurrentDeckConfigs.Contains(cardConfig))
            {
                heroGD.CurrentDeckConfigs.Remove(cardConfig);
                GameDataManager.Instance.SaveData<HeroGD>(heroGD);
            }
        }
    }

    public void Clearup()
    {
        drawPile.Clear();
        discardPile.Clear();
        handPile.Clear();
        DrawPileCountChangeEvent = null;
    }

    private IEnumerator DrawCardsPerformer(DrawCardsGA drawCardsGA)
    {
        int actualAmount = Mathf.Min(drawCardsGA.Amount, drawPile.Count);
        int notDrawAmount = drawCardsGA.Amount - actualAmount;

        for(int i = 0; i < actualAmount; i ++)
        {
            yield return DrawCard();
        }

        while (notDrawAmount > 0)
        {
            RefillDeck();
            int currentAmount = Mathf.Min(notDrawAmount, drawPile.Count);
            notDrawAmount = notDrawAmount - currentAmount;

            for (int i = 0; i < currentAmount; i++)
            {
                yield return DrawCard();
            }
        }

        DrawPileCountChangeEvent?.Invoke(drawPile.Count);
    }

    private IEnumerator DiscardAllCardsPerformer(DiscardAllCardsGA discardAllCardsGA)
    {
        if (handPile.Count == 0) yield break;

        foreach(ICard card in handPile)
        {
            discardPile.Add(card);
            CardView cardView = HandCardManager.Instance.GetCardView(card);

            yield return DiscardCard(cardView);

            HandCardManager.Instance.RemoveCard(card);
        }

        handPile.Clear();
    }

    private IEnumerator PlayCardPerformer(PlayCardGA playCardGA)
    {
        handPile.Remove(playCardGA.Card);
        discardPile.Add(playCardGA.Card);
        CardView cardView = HandCardManager.Instance.GetCardView(playCardGA.Card);
        yield return DiscardCard(cardView);

        HandCardManager.Instance.RemoveCard(playCardGA.Card);
    }

    private void PlayCardPreReaction(PlayCardGA playCardGA)
    {
        SpendCostGA spendCostGA = new(playCardGA.Card.Cost, playCardGA.Card);
        playCardGA.PreReactions.Add(spendCostGA);
    }

    private void PlayCardPerformReaction(PlayCardGA playCardGA)
    {
        if(playCardGA.Card.ManualTargetEffect != null)
        {
            playCardGA.Card.ManualTargetEffect.SetCard(playCardGA.Card);
            PerformEffectGA performEffectGA = new(playCardGA.Card.ManualTargetEffect, HeroManager.Instance.HeroView,
                new() { playCardGA.ManualTarget}, playCardGA.Card);
            playCardGA.PerformReactions.Add(performEffectGA);
        }

        if (playCardGA.Card.AutoTargetEffects.Count == 0) return;

        foreach(var effect in playCardGA.Card.AutoTargetEffects)
        {
            effect.TargetEffect.SetCard(playCardGA.Card);
            List<CharacterViewBase> targets = effect.TargetMode.GetTargets();
            PerformEffectGA performEffectGA = new(effect.TargetEffect, HeroManager.Instance.HeroView, targets, playCardGA.Card);
            playCardGA.PerformReactions.Add(performEffectGA);
        }
    }

    private IEnumerator DrawCard()
    {
        ICard card = drawPile.Draw();
        handPile.Add(card);
        CardView cardView = HandCardManager.Instance.CreateCard(card, drawPilePoint.position, drawPilePoint.rotation);

        yield return HandCardManager.Instance.AddCard(cardView);
    }

    private IEnumerator DiscardCard(CardView cardView)
    {
        cardView.transform.DOScale(Vector3.zero, 0.15f);
        Tween tween = cardView.transform.DOMove(discardPilePoint.position, 0.15f);

        yield return tween.WaitForCompletion();
    }

    private void RefillDeck()
    {
        drawPile.AddRange(discardPile);
        discardPile.Clear();
    }
}
