using System.Collections.Generic;
using UnityEngine;

public class HeroTM : TargetMode
{
    public override List<CharacterViewBase> GetTargets()
    {
        List<CharacterViewBase> targets = new() { HeroManager.Instance.HeroView };
        return targets;
    }
}
