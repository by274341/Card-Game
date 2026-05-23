using System;
using System.Threading.Tasks;
using UnityEngine;

public abstract class GameData
{
    public abstract string GetDataName();

    public virtual Task InitializedData(string config)
    {
        return Task.CompletedTask;
    }
}
