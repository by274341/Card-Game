using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UICardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Transform Icon;
    private Transform CostNum;
    private Transform BorderText;
    private Transform PHSquare;
    private Transform MASquare;
    private Transform Wapper;
    private Transform TextNum;
    private Transform Btn;

    private Image IconImage;
    private TMP_Text Cost;
    private TMP_Text Border;
    private TMP_Text Text;
    private Button button;

    private ICard card;
    [Header("图片部分")]
    private Texture2D t;
    private Sprite temp;

    public bool IsSelected = false;
    public int Index;

    private void Awake()
    {
        InitTransform();
    }

    private void OnEnable()
    {
        InitComponent();
    }

    private void OnDisable()
    {
        button.onClick.RemoveAllListeners();
    }

    public ICard GetCard()
    {
        return card;
    }

    public void SetupShop(ICard card)
    {
        if(this.card != card)
        {
            button.onClick.RemoveAllListeners();
        }
        this.card = card;
        button.onClick.AddListener(() => ShopManager.Instance.OnShopCardClick(card, this));

        if (card.CostType == CostType.Physical)
        {
            PHSquare.gameObject.SetActive(true);
            MASquare.gameObject.SetActive(false);
        }
        else
        {
            PHSquare.gameObject.SetActive(false);
            MASquare.gameObject.SetActive(true);
        }

        button.interactable = true;
        IconImage.sprite = card.Image;
        RefreshText(card.Cost, card.CardDescription);
        RefreshPrice(card);
    }

    public void SetupBag(ICard card, Vector2 pos)
    {
        if(this.card != card)
        {
            button.onClick.RemoveAllListeners();
        }

        this.card = card;
        button.onClick.AddListener(() => CardBagManager.Instance.OnBagCardClick(card, this));

        if (card.CostType == CostType.Physical)
        {
            PHSquare.gameObject.SetActive(true);
            MASquare.gameObject.SetActive(false);
        }
        else
        {
            PHSquare.gameObject.SetActive(false);
            MASquare.gameObject.SetActive(true);
        }

        button.interactable = true;
        IconImage.sprite = card.Image;
        RefreshPos(pos);
        RefreshText(card.Cost, card.CardDescription);
    }

    private void RefreshImage(string imagePath)
    {
        t = Resources.Load<Texture2D>(imagePath);
        temp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
        IconImage.sprite = temp;
    }

    private void RefreshPos(Vector2 pos)
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = pos;
    }

    private void RefreshText(int cost, string cardDescription)
    {
        int temp = 0;
        temp = cost;
        Cost.text = temp.ToString();

        Border.text = cardDescription;
    }

    private void RefreshPrice(ICard card)
    {
        Text.gameObject.SetActive(true);
        int price = 0;

        switch(card.CardLevel)
        {
            case 1:
                price = Random.Range(0, 101);
                break;
            case 2:
                price = Random.Range(100, 151);
                break;
            case 3:
                price = Random.Range(150, 200);
                break;
            default:
                price = 0;
                break;
        }

        Text.text = price.ToString();
    }

    private void InitTransform()
    {
        Icon = transform.Find("Wapper/Top/Icon");
        CostNum = transform.Find("Wapper/Top/Cost/CostNum");
        BorderText = transform.Find("Wapper/Bottom/Border/Text");
        PHSquare = transform.Find("Wapper/Top/Cost/PHSquare");
        MASquare = transform.Find("Wapper/Top/Cost/MASquare");
        Wapper = transform.Find("Wapper");
        TextNum = transform.Find("TextNum");
        Btn = transform.Find("Btn");
    }

    private void InitComponent()
    {
        IconImage = Icon.GetComponent<Image>();
        Cost = CostNum.GetComponent<TMP_Text>();
        Border = BorderText.GetComponent<TMP_Text>();
        Text = TextNum.GetComponent<TMP_Text>();
        button = Btn.GetComponent<Button>();

        Text.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (IsSelected) return;

        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.DOScale(1.2f, 0.2f);
        Debug.Log("鼠标进入");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (IsSelected) return;

        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.DOScale(1f, 0.2f);
        Debug.Log("鼠标离开");
    }

    public void RemoveCard()
    {
        button.interactable = false;
        gameObject.SetActive(false);
    }
}
