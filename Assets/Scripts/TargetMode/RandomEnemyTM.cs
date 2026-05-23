using System.Collections.Generic;
using UnityEngine;

public class RandomEnemyTM : TargetMode
{
    public override List<CharacterViewBase> GetTargets()
    {
        CharacterViewBase target = EnemyManager.Instance.EnemyViews[Random.Range(0, EnemyManager.Instance.EnemyViews.Count)];

        return new() { target };
    }
}
