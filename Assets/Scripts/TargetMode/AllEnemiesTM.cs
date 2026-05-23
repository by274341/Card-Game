using System.Collections.Generic;
using UnityEngine;

public class AllEnemiesTM : TargetMode
{
    public override List<CharacterViewBase> GetTargets()
    {
        return new(EnemyManager.Instance.EnemyViews);
    }
}
