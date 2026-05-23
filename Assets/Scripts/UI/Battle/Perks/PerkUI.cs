using UnityEngine;
using UnityEngine.UI;

public class PerkUI : MonoBehaviour
{
    [SerializeField]private Image perkImage;
    public IPerk perk { get; private set; }

    public void Initialize(IPerk perk)
    {
        this.perk = perk;
        perkImage = GetComponent<Image>();
        perkImage.sprite = perk.Image;
    }
}
