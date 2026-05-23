using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class HandCardManager : SinglemonoBase<HandCardManager>
{
    [SerializeField] private int maxHandSize = 10;
    [SerializeField] private CardView cardViewHover;
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private float dotweenDuration = 0.15f;

    [SerializeField]private int currentHandSize = 0;

    private List<CardView> handCards = new();

    public CardView CardViewHover => cardViewHover;

    public CardView CreateCard(ICard card, Vector3 position, Quaternion rotation)
    {
        ObjectMask objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.CARD, 1);
        GameObject cardObj = ObjectPoolManager.Instance.Spawn(objectMask, position, rotation, null);
        CardView cardView = cardObj.GetComponent<CardView>();
        cardView.transform.localScale = Vector3.zero;
        cardView.transform.DOScale(Vector3.one, dotweenDuration);
        cardView.Setup(card);

        return cardView;
    }

    public List<CardView> ClearCard()
    {
        if (handCards == null || handCards.Count <= 0) return null;

        foreach(var card in handCards.ToList())
        {
            ObjectMask objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.CARD, 1);
            ObjectPoolManager.Instance.DeSpawn(objectMask, card.gameObject);
            handCards.Remove(card);
        }

        currentHandSize = 0;

        return handCards;
    }

    public CardView RemoveCard(ICard card)
    {
        CardView cardView = GetCardView(card);
        handCards.Remove(cardView);
        currentHandSize--;
        StartCoroutine(UpdateCardPosition(dotweenDuration));
        ObjectMask objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.CARD, 1);
        ObjectPoolManager.Instance.DeSpawn(objectMask, cardView.gameObject);
        return cardView;
    }

    public CardView GetCardView(ICard card)
    {
        return handCards.Where(cardView => cardView.Card == card).FirstOrDefault();
    }

    public IEnumerator AddCard(CardView newCard)
    {
        handCards.Add(newCard);
        currentHandSize++;
        yield return UpdateCardPosition(dotweenDuration);
    }

    private IEnumerator UpdateCardPosition(float duration)
    {
        if (handCards.Count == 0) yield break;

        float cardSpacing = 1f / Mathf.Max(currentHandSize, maxHandSize);
        float firstCardPosition = 0.5f - (cardSpacing * (handCards.Count - 1)) / 2f;
        Spline spline = splineContainer.Spline;
        for(int i = 0; i < handCards.Count; i ++)
        {
            float position = firstCardPosition + i * cardSpacing;
            Vector3 cardPosition = spline.EvaluatePosition(position);
            Vector3 forward = spline.EvaluateTangent(position);
            Vector3 up = spline.EvaluateUpVector(position);
            Quaternion cardRotation = Quaternion.LookRotation(up, Vector3.Cross(up, forward).normalized);
            handCards[i].InitSortOrderInLayer(i - 50);
            handCards[i].transform.DOMove(cardPosition, dotweenDuration);
            handCards[i].transform.DOLocalRotateQuaternion(cardRotation, dotweenDuration);
        }

        yield return new WaitForSeconds(duration);
    }

    public void ShowCardViewHover(ICard card, Vector3 position)
    {
        cardViewHover.gameObject.SetActive(true);
        cardViewHover.Setup(card);
        cardViewHover.transform.position = position;
    }

    public void HideCardViewHover()
    {
        cardViewHover.gameObject?.SetActive(false);
    }
}
