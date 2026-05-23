using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class MapData
{
    public List<MapNodeData> allNodes = new();
    public int totalLayers;
}
