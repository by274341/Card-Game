using System.Collections.Generic;
using UnityEngine;

public class ICard
{
    public int CardLevel => cardData.CardLevel;
    public Sprite Image => cardData.Image;
    public CostType CostType => cardData.CostType;
    public string CardDescription => cardData.CardDescription;
    public IEffect ManualTargetEffect => cardData.ManualTargetEffect;
    public List<AutoTargetEffect> AutoTargetEffects => cardData.AutoTargetEffects;

    [Header("攻击属性")]
    public float AttackPower;
    [Header("防御属性")]
    public float DefensePower;
    [Header("成本消耗")]
    public int Cost;
    [Header("治疗属性")]
    public float HealPower;
    [Header("抽卡数量")]
    public int DrawNum;

    public CardData cardData;

    public ICard(CardData cardData)
    {
        this.cardData = cardData;

        AttackPower = CostType == CostType.Magical ? cardData.MagicAttackPower : cardData.PhysicalAttackPower;
        DefensePower = CostType == CostType.Magical? cardData.MagicDefensePower : cardData.PhysicalDefensePower;
        Cost = CostType == CostType.Magical? cardData.MagicCost : cardData.PhysicalCost;
        HealPower = cardData.HealPower;
        DrawNum = cardData.DrawNum;
    }
}
