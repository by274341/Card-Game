using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatusEffectUI : MonoBehaviour
{
    private Image image;
    private TMP_Text stackCountText;

    private void Awake()
    {
        image = GetComponent<Image>();
        stackCountText = GetComponentInChildren<TMP_Text>();
    }

    public void Initialize(Sprite sprite, int stackCount)
    {
        image.sprite = sprite;
        stackCountText.text = stackCount.ToString();
    }
}
