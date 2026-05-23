using System.Threading.Tasks;
using UnityEngine;

public class MapGD : GameData
{
    public string MapName;
    public MapData MapData;
    public override string GetDataName()
    {
        MapName = "MapData";

        return MapName;
    }
}
