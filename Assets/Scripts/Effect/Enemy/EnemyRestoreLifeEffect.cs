using System.Collections.Generic;
using UnityEngine;

public class EnemyRestoreLifeEffect : IEffect
{
    public override GameAction GetGameAction(List<CharacterViewBase> targets, CharacterViewBase caster)
    {
        RestoreLifeGA restoreLifeGA = new(caster, targets, GetRestoreListAmount(caster));

        return restoreLifeGA;
    }

    private float GetRestoreListAmount(CharacterViewBase caster)
    {
        if(caster is EnemyView)
        {
            EnemyView enemyView = caster as EnemyView;
            return Mathf.Max(enemyView.EnemyGD.BaseAtk, enemyView.EnemyGD.BaseAtk * enemyView.EnemyGD.ATK);
        }
        else
        {
            HeroView heroView = caster as HeroView;
            float amount = heroView.HeroGD.MATK + heroView.HeroGD.PATK;
            return amount;
        }
    }
}
