using UnityEngine;

public class MapPanel : BasePanel
{
    private Transform mapContainer;

    protected override void InitPanelTransform()
    {
        base.InitPanelTransform();

        mapContainer = transform.Find("ScrollView/Viewport/Content/MapContainer");
        MapManager.Instance.SetupMapContainer(mapContainer);
    }
}
