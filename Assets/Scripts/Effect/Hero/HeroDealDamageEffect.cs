using System.Collections.Generic;
using UnityEngine;

public class HeroDealDamageEffect : IEffect
{
    public override GameAction GetGameAction(List<CharacterViewBase> targets, CharacterViewBase caster)
    {
        DealDamageGA dealDamageGA = new(targets, caster, FinalAttackDamage(targets, caster));

        return dealDamageGA;
    }

    private List<float> FinalAttackDamage(List<CharacterViewBase> targets, CharacterViewBase caster)
    {
        List<float> finalDamage = new();

        foreach (var target in targets)
        {
            if(target is EnemyView enemyView && caster is HeroView heroView)
            {
                float damage = card.cardData.CostType == CostType.Magical ? heroView.HeroGD.MATK : heroView.HeroGD.PATK;
                float def = enemyView.EnemyGD.CostType == CostType.Magical ? enemyView.EnemyGD.MDEF : enemyView.EnemyGD.PDEF;
                finalDamage.Add(damage * card.AttackPower / def);
            }
            else
            {
                finalDamage.Add(0f);
            }
        }

        return finalDamage;
    }
}
