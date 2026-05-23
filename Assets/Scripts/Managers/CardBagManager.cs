using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class CardBagManager : SinglemonoBase<CardBagManager>
{
    private HeroGD heroGD;
    [Header("滚动列表")]
    private RectTransform scrollContent;
    private float cellWidth;
    private float cellHeight;
    private float cellOffsetX;
    private float cellOffsetY;
    private float cellPaddingLeft;
    private int DeckCount;
    private int showColumn;
    private int showRow;
    private int totalRow;
    private int maxShowNum;
    private int preStateIndex;
    private ObjectMask objectMask;
    private List<UICardView> showCardItems = new List<UICardView>();

    [SerializeField]private UICardView selectedUICard;
    private ICard selectedCard;

    public async void OnBagCardClick(ICard card, UICardView cardView)
    {
        if (cardView == null) return;

        Debug.Log($"cardView:{cardView}");
        if (selectedUICard == cardView && selectedCard == card)
        {
            await UnSelectedCard(selectedUICard);
            selectedCard = null;
            selectedUICard = null;
            return;
        }

        if (selectedUICard != null && selectedCard != null)
        {
            await UnSelectedCard(selectedUICard);
        }

        selectedUICard = cardView;
        selectedCard = card;

        await SelectedCard(selectedUICard);
    }

    private async Task SelectedCard(UICardView uICardView)
    {
        uICardView.IsSelected = true;

        RectTransform rectTransform = uICardView.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.DOKill();
            var tween = rectTransform.DOScale(0.8f, 0.2f);
            await tween.AsyncWaitForCompletion();
        }
    }

    private async Task UnSelectedCard(UICardView uICardView)
    {
        uICardView.IsSelected = false;

        RectTransform rectTransform = uICardView.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.DOKill();
            var tween = rectTransform.DOScale(1f, 0.2f);
            await tween.AsyncWaitForCompletion();
        }
    }

    public void InitScrollView(Transform UIScrollView)
    {
        heroGD = GameDataManager.Instance.LoadData<HeroGD>();
        if (heroGD.CurrentDeckConfigs.Count == 0) return;

        DeckCount = heroGD.CurrentDeckConfigs.Count;
        var scrollRect = UIScrollView.GetComponent<ScrollRect>();
        scrollContent = scrollRect.content;
        var rect = UIScrollView.GetComponent<RectTransform>().rect;
        float width = rect.width;
        float height = rect.height;
        GridLayoutGroup group = scrollContent.GetComponent<GridLayoutGroup>();
        if (group == null) return;

        cellWidth = group.cellSize.x;
        cellHeight = group.cellSize.y;
        cellOffsetX = group.spacing.x;
        cellOffsetY = group.spacing.y;
        cellPaddingLeft = group.padding.left;

        showColumn = Mathf.FloorToInt(width / (cellWidth + cellOffsetX)) + 1;
        showRow = Mathf.FloorToInt(height / (cellHeight + cellOffsetY));

        maxShowNum = showColumn * (showRow + 1);
        totalRow = Mathf.CeilToInt((float)DeckCount / showColumn);

        var contentWidth = scrollContent.sizeDelta.x;
        var contentHeight = totalRow * (cellHeight + cellOffsetY);
        var contentSize = new Vector2 (contentWidth, contentHeight);
        scrollContent.sizeDelta = contentSize;

        StartCoroutine(CreateCardCellCoroutine(DeckCount, maxShowNum));

        scrollRect.onValueChanged.AddListener(UpdateScrollView);
    }

    private async void UpdateScrollView(Vector2 pos)
    {
        var y = scrollContent.anchoredPosition.y;
        y = Mathf.Max(0, y);

        var firstRow = Mathf.FloorToInt(y / (cellHeight + cellOffsetY));
        if(firstRow >= 0 && firstRow + showRow < totalRow)
        {
            var firstIndex = firstRow * showColumn;
            if (firstIndex == preStateIndex) return;

            for(int i = firstIndex; i < firstIndex + maxShowNum; i ++)
            {
                await UpdateShowCardItems(i, firstIndex);
            }

            preStateIndex = firstIndex;
        }
    }

    private IEnumerator CreateCardCellCoroutine(int totalNum, int maxShowNum)
    {
        yield return CreateCardCell(totalNum, maxShowNum).AsCoroutine();
    }

    private async Task CreateCardCell(int totalNum, int maxShowNum)
    {
        try
        {
            var showCell = Mathf.Min(totalNum, maxShowNum);
            showCardItems = new List<UICardView>(showCell);
            List<string> deckConfigs = GetDeckConfigs();
            objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.CARD, 2);
            if (objectMask == null || objectMask.spawnObj == null) return;

            for (int i = 0; i < showCell; i++)
            {
                GameObject obj = ObjectPoolManager.Instance.Spawn(objectMask, Vector3.zero, Quaternion.identity, scrollContent);
                var uiCardView = obj.GetComponent<UICardView>();
                showCardItems.Add(uiCardView);
                await UpdateCardItem(i, uiCardView);
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"创建卡牌单元格失败：{ex.Message}");
        }
        
    }

    private async Task UpdateShowCardItems(int index, int firstIndex)
    {
        if (index >= DeckCount)
        {
            Debug.LogError($"超出范围！index：{index}");
            ObjectPoolManager.Instance.DeSpawn(objectMask, showCardItems[index - firstIndex].gameObject);
            return;
        }

        if (index - firstIndex < 0)
        {
            Debug.LogError($"[UpdateShowCardItems] 索引为负数！");
            return;
        }

        if(maxShowNum <= index - firstIndex)
        {
            if (objectMask == null || objectMask.spawnObj == null) return;

            GameObject obj = ObjectPoolManager.Instance.Spawn(objectMask, Vector3.zero, Quaternion.identity, scrollContent);
            var uiCardView = obj.GetComponent<UICardView>();
            showCardItems.Add(uiCardView);
        }

        var cardCell = showCardItems[index - firstIndex];
        if(cardCell == null)
        {
            Debug.LogError($"[UpdateShowCardItems] cardCell为空！");
            return;
        }
        await UpdateCardItem(index, cardCell);
    }

    private List<string> GetDeckConfigs()
    {
        return heroGD.CurrentDeckConfigs;
    }

    private async Task UpdateCardItem(int index, UICardView uICardView)
    {
        List<string> deckConfigs = GetDeckConfigs();
        CardData cardData = await GameDataManager.Instance.LoadConfigAsync<CardData>(deckConfigs[index]);
        ICard card = new(cardData);
        uICardView.SetupBag(card, UpdateCardItemPosition(index));
        uICardView.Index = index;

        await Task.Yield();
    }

    private Vector2 UpdateCardItemPosition(int index)
    {
        var curColumn = index % showColumn;
        var curX = curColumn * (cellWidth + cellOffsetX);
        var curRow = index / showColumn;
        var curY = -curRow * (cellHeight + cellOffsetY);

        return new Vector2(curX + (cellPaddingLeft + cellWidth / 2), curY - cellHeight / 2);
    }
}
