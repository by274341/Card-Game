using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class Condition
{
    public abstract bool Check(EnemyView self, HeroView target);
}
