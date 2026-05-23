using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeroView : CharacterViewBase
{
    public HeroGD HeroGD {  get; set; }

    public override void Setup<T>(T GD)
    {
        this.HeroGD = GD as HeroGD;

        MaxHp = HeroGD.MaxHp;
        CurrentHp = HeroGD.CurrentHP;
        OnInitCharacterComponent();
        UpdateHealthBar();

        originalPosition = transform.position;
    }

    public override void Damage(float damageAmount)
    {
        base.Damage(damageAmount);

        HeroGD.CurrentHP = CurrentHp;
        GameDataManager.Instance.SaveData<HeroGD>(HeroGD);
    }

    protected override void OnInitCharacterTransform()
    {
       base.OnInitCharacterTransform();
    }

    protected override async void OnInitCharacterComponent()
    {
        base.OnInitCharacterComponent();

        Sprite img = await GameDataManager.Instance.LoadConfigAsync<Sprite>(HeroGD.ImageConfig);
        if (image != null) image.sprite = img;
    }
}
