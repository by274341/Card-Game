using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MapNodeData
{
    public int id;
    public int layerIndex;
    public Vector2 position;
    public NodeType type;
    public List<int> nextNodeIds;
    public List<string> NodeConfig;

    public NodeState currentState;
}

[Serializable]
public enum NodeType
{
    START,
    BATTLE,
    RESET,
    SHOP,
    ELITE,
    BOSS,
}

[Serializable]
public enum NodeState
{
    LOCKED,
    AVAILABLE,
    COMPLETED,
}
