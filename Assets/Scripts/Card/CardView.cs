using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class CardView : MonoBehaviour
{
    [Header("视图部分")]
    private GameObject Wrapper;
    private SpriteRenderer Icon;
    private SpriteRenderer PHSquare;
    private SpriteRenderer MASquare;
    private TMP_Text Cost;
    private TMP_Text Border;

    private ICard card;
    [Header("图片部分")]
    private Texture2D t;
    private Sprite temp;

    private Vector3 dragStartPosition;
    private Quaternion dragStartRotation;

    [SerializeField] private LayerMask dropLayer;
    private SortingGroup sortingGroup;
    private int originalSortingOrder = 0;
    private bool canInteract = true;

    public ICard Card => card;

    protected virtual void Awake()
    {
        Init();
    }

    
    public void Setup(ICard card)
    {
        this.card = card;

        canInteract = true;
        RefreshUI(card);
    }

    public void InitSortOrderInLayer(int layer)
    {
        sortingGroup.sortingOrder = layer;
        originalSortingOrder = layer;
    }

    public void TopSortOrderInLayer()
    {
        sortingGroup.sortingOrder = 0;
    }

    public void ResetSortOrderInLayer()
    {
        sortingGroup.sortingOrder = originalSortingOrder;
    }

    private void Init()
    {
        Wrapper = transform.Find("Wrapper").gameObject;
        Icon = transform.Find("Wrapper/Icon").GetComponent<SpriteRenderer>();
        PHSquare = transform.Find("Wrapper/Cost/PHSquare").GetComponent<SpriteRenderer>();
        MASquare = transform.Find("Wrapper/Cost/MASquare").GetComponent<SpriteRenderer>();
        Cost = transform.Find("Wrapper/Cost/CostNum").GetComponent<TMP_Text>();
        Border = transform.Find("Wrapper/Border/Text").GetComponent<TMP_Text>();
        sortingGroup = GetComponent<SortingGroup>();
    }

    private void RefreshImage(string imagePath)
    {
        t = Resources.Load<Texture2D>(imagePath);
        temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
        Icon.sprite = temp;
    }

    private void RefreshText(int cost, string cardDescription)
    {
        int temp = 0;
        temp = cost;
        Cost.text = temp.ToString();

        Border.text = cardDescription;
    }

    private void RefreshUI(ICard card)
    {
        if(card.CostType == CostType.Physical)
        {
            PHSquare.gameObject.SetActive(true);
            MASquare.gameObject.SetActive(false);
        }
        else
        {
            PHSquare.gameObject.SetActive(false);
            MASquare.gameObject.SetActive(true);
        }

        Icon.sprite = card.Image;
        RefreshText(card.Cost, card.CardDescription);
    }

    private void OnMouseEnter()
    {
        if (!InteractionManager.Instance.PlayerCanHover() || !canInteract) return;

        Wrapper.SetActive(false);
        Vector3 pos = new(transform.position.x, transform.position.y + 2f, 0);
        HandCardManager.Instance.ShowCardViewHover(card, pos);
    }

    private void OnMouseExit()
    {
        if (!InteractionManager.Instance.PlayerCanHover()) return;

        Wrapper.SetActive(true);
        HandCardManager.Instance.HideCardViewHover();
    }

    private void OnMouseDown()
    {
        if (!InteractionManager.Instance.PlayerCanInteract()) return;

        InteractionManager.Instance.PlayerIsDragging = true;
        canInteract = false;
        Wrapper.SetActive(true);
        HandCardManager.Instance.HideCardViewHover();
        dragStartPosition = transform.position;
        dragStartRotation = transform.rotation;
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        transform.position = MouseUtil.GetMousePositionInWorldSpace(-1f);

        TopSortOrderInLayer();

        if (card.ManualTargetEffect != null)
        {
            StartCoroutine(StartManualTarget());

            return;
        }
    }

    private void OnMouseDrag()
    {
        if (!InteractionManager.Instance.PlayerCanInteract()) return;

        if(card.ManualTargetEffect != null) return;

        transform.position = MouseUtil.GetMousePositionInWorldSpace(-1f);
       
    }

    private void OnMouseUp()
    {
        if (!InteractionManager.Instance.PlayerCanInteract()) return;

        ResetSortOrderInLayer();
        InteractionManager.Instance.PlayerIsDragging = false;

        if(card.ManualTargetEffect != null)
        {
            StartCoroutine(EndManualTarget());

            return;
        }

        if (CostManager.Instance.HasEnoughCost(card.CostType, card.Cost) &&
           Physics.Raycast(MouseUtil.GetMousePositionInWorldSpace(-1f), Vector3.forward, 10f, dropLayer))
        {
            PlayCardGA playCardGA = new(card);
            ActionManager.Instance.Perform(playCardGA);
        }
        else
        {
            StartCoroutine(ResetOriginalPosition());
        }
    }

    private IEnumerator StartManualTarget()
    {
        Vector3 endPosition = new Vector3(0f, -6f, 0f);
        Tween tween = transform.DOMove(endPosition, 0.25f);
        transform.DORotate(new Vector3(0f, 0f, 0f), 0.25f);

        yield return tween.WaitForCompletion();

        if(InteractionManager.Instance.PlayerIsDragging)
        {
            ManualTargetingManager.Instance.StartTargeting(endPosition);
        }
    }

    private IEnumerator EndManualTarget()
    {
        EnemyView enemyView = ManualTargetingManager.Instance.EndTargeting(MouseUtil.GetMousePositionInWorldSpace(-1f));

        if (enemyView != null && CostManager.Instance.HasEnoughCost(card.CostType, card.Cost))
        {
            PlayCardGA playCardGA = new(card, enemyView);
            ActionManager.Instance.Perform(playCardGA);
        }
        else
        {
            yield return ResetOriginalPosition();
        }
    }

    private IEnumerator ResetOriginalPosition()
    {
        Tween tween = transform.DOMove(dragStartPosition, 0.5f);
        transform.DORotate(dragStartRotation.eulerAngles, 0.5f);

        yield return tween.WaitForCompletion();

        canInteract = true;
    }
}
