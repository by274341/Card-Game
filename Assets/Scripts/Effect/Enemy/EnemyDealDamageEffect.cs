using System.Collections.Generic;
using UnityEngine;

public class EnemyDealDamageEffect : IEffect
{
    public override GameAction GetGameAction(List<CharacterViewBase> targets, CharacterViewBase caster)
    {
        DealDamageGA dealDamageGA = new(targets, caster, FinalAttackDamage(targets, caster));

        return dealDamageGA;
    }

    private List<float> FinalAttackDamage(List<CharacterViewBase> targets, CharacterViewBase caster)
    {
        List<float> finalDamage = new();

        foreach(var target in targets)
        {
            if(caster is EnemyView enemyView && target is HeroView heroView)
            {
                float def = enemyView.EnemyGD.CostType == CostType.Magical ? heroView.HeroGD.MDEF : heroView.HeroGD.PDEF;
                finalDamage.Add(enemyView.EnemyGD.BaseAtk * enemyView.EnemyGD.ATK / def);
            }
        }

        return finalDamage;
    }
}
