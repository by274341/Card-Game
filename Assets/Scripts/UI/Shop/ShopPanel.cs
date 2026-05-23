using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopPanel : BasePanel
{
    private Transform CardItems;
    private Transform ReturnBtn;
    private Transform DestoryBtn;

    private Button Return;
    private Button Destory;

    private List<CardData> cardDatas;
    private Dictionary<string, GameObject> objs = new Dictionary<string, GameObject>();

    protected override void BeforeOpenPanel()
    {
        base.BeforeOpenPanel();

        Return.onClick.AddListener(() => MapManager.Instance.ReturnMapPanel(UIConst.ShopPanel, true));

        cardDatas = ShopManager.Instance.ShopCards;
        RefreshShopCards();
    }

    protected override void BeforeClosePanel()
    {
        base.BeforeClosePanel();

        ClearShopCards();
    }

    protected override void InitPanelComponent()
    {
        base.InitPanelComponent();

        Return = ReturnBtn.GetComponent<Button>();
        Destory = DestoryBtn.GetComponent<Button>();
    }

    protected override void InitPanelTransform()
    {
        base.InitPanelTransform();

        CardItems = transform.Find("CardItems");
        ReturnBtn = transform.Find("ReturnBtn");
        DestoryBtn = transform.Find("DestoryCard/DestoryBtn");
    }

    private void RefreshShopCards()
    {
        if (cardDatas == null || cardDatas.Count == 0) return;

        ObjectMask objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.CARD, 2);
        if (objectMask == null || objectMask.spawnObj == null) return;
        foreach (var cardData in cardDatas)
        {
            GameObject obj = ObjectPoolManager.Instance.Spawn(objectMask, Vector3.zero, Quaternion.identity, CardItems);
            objs.Add(cardData.CardConfig, obj);
            UICardView UICardView = obj.GetComponent<UICardView>();
            ICard card = new(cardData);
            UICardView.SetupShop(card);
        }
    }

    public void RemoveShopCard(ICard card)
    {
        if (cardDatas == null || cardDatas.Count == 0) return;

        if(cardDatas.Contains(card.cardData))
        {
            cardDatas.Remove(card.cardData);
        }
    }

    private void ClearShopCards()
    {
        if (cardDatas == null || cardDatas.Count == 0) return;

        ObjectMask objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.CARD, 2);
        if (objectMask == null || objectMask.spawnObj == null) return;
        foreach (var cardData in cardDatas)
        {
            ObjectPoolManager.Instance.DeSpawn(objectMask, objs[cardData.CardConfig]);
        }

        cardDatas.Clear();
    }
}
