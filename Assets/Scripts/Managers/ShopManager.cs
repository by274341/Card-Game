using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class ShopManager : SinglemonoBase<ShopManager>
{
    public List<CardData> ShopCards = new List<CardData>();

    public async void OnShopCardClick(ICard card, UICardView UICardView)
    {
        await CardManager.Instance.AddCard(card.cardData.CardConfig);
        UICardView.RemoveCard();
    }

    public void GetCards(List<CardData> shopCards)
    {
        ShopCards = shopCards;
    }
}
