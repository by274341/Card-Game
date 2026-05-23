using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class GameAction
{
    public bool IsCompleted { get; set; }
    public bool IsPerkEffect { get; set; } = false;
    public GameObject Source { get; set; }
    public float Timeout { get; set; } = 10f;

    //分阶段嵌套子动作列表
    public List<GameAction> PreReactions { get; private set; } = new();
    public List<GameAction> PerformReactions { get; private set; } = new();
    public List<GameAction> PostReactions { get; private set; } = new();

    public abstract string GetActionName();
    public abstract bool Validate();
}
