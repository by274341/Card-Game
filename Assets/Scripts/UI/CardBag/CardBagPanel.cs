using UnityEngine;

public class CardBagPanel : BasePanel
{
    private Transform UIScrollView;

    protected override void BeforeOpenPanel()
    {
        base.BeforeOpenPanel();

        CardBagManager.Instance.InitScrollView(UIScrollView);
    }

    protected override void InitPanelTransform()
    {
        base.InitPanelTransform();

        UIScrollView = transform.Find("ScrollView");
    }
}
