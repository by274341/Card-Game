using System;
using UnityEngine;

[Serializable]
public class MapGenerationConfig
{
    [Header("地图结构")]
    public int totalLayers = 12;
    public int minNodesPerLayer = 2;
    public int maxNodesPerLayer = 5;
    public float layerHeight = 150f;
    public float nodeWidth = 200f;

    [Header("节点类型概率")]
    [Range(0, 1)] public float battleChance = 0.6f;
    [Range(0, 1)] public float eliteChance = 0.1f;
    [Range(0, 1)] public float resetChance = 0.2f;
    [Range(0, 1)] public float shopChance = 0.1f;

    [Header("特色节点限制")]
    public int shopLimit = 3;
    public int resetLimit = 5;
}
