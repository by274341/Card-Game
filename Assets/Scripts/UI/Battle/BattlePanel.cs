using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattlePanel : BasePanel
{
    private Transform TurnBtn;
    private Transform PhysicialMana;
    private Transform MagicialMana;
    private Transform DrawPile;
    private Transform PerksUI;

    private Button turnBtn;
    private TMP_Text PHText;
    private TMP_Text MAText;
    private TMP_Text DrawPileText;
    private PerksUI perksUI;

    protected override void InitPanelTransform()
    {
        base.InitPanelTransform();

        TurnBtn = transform.Find("TurnBtn");
        PhysicialMana = transform.Find("PhysicialMana");
        MagicialMana = transform.Find("MagicialMana");
        DrawPile = transform.Find("DrawPile");
        PerksUI = transform.Find("PerksUI");
    }

    protected override void InitPanelComponent()
    {
        base.InitPanelComponent();

        turnBtn = TurnBtn.GetComponent<Button>();
        PHText = PhysicialMana.GetComponentInChildren<TMP_Text>();
        MAText = MagicialMana.GetComponentInChildren<TMP_Text>();
        DrawPileText = DrawPile.GetComponentInChildren<TMP_Text>();
        perksUI = PerksUI.GetComponent<PerksUI>();

        turnBtn.onClick.AddListener(OnTurnBtnClick);
    }

    protected override void BeforeOpenPanel()
    {
        base.BeforeOpenPanel();

        CostManager.Instance.InitializeCost(this);

        PerkManager.Instance.PerkEvent += PM_PerkEvent;
        CardManager.Instance.DrawPileCountChangeEvent += UpdateDrawPileUI;
    }

    protected override void OnPanelOpened()
    {
        base.OnPanelOpened();

        PerkManager.Instance.StartPerks(HeroManager.Instance.HeroView);
    }

    protected override void BeforeClosePanel()
    {
        base.BeforeClosePanel();

        PerkManager.Instance.PerkEvent -= PM_PerkEvent;
        CardManager.Instance.DrawPileCountChangeEvent -= UpdateDrawPileUI;
    }

    protected override void ClearPanelResource()
    {
        base.ClearPanelResource();

        if(turnBtn != null )
        {
            turnBtn.onClick.RemoveAllListeners();
        }
    }

    #region 更新方法
    public void UpdateCost(ICard card, int currentMana)
    {
        switch(card.CostType)
        {
            case CostType.Magical:
                MAText.text = currentMana.ToString();
                break;
            case CostType.Physical:
                PHText.text = currentMana.ToString();
                break;
            default:
                break;
        }
    }

    public void ResetCost(Dictionary<CostType, int> costDict)
    {
        foreach(var cost in costDict)
        {
            switch(cost.Key)
            {
                case CostType.Magical:
                    MAText.text = cost.Value.ToString();
                    break;
                case CostType.Physical:
                    PHText.text = cost.Value.ToString();
                    break;
            }    
        }
    }

    public void UpdateDrawPileUI(int currentDrawNum)
    {
        DrawPileText.text = currentDrawNum.ToString();
    }
    #endregion

    private void OnTurnBtnClick()
    {
        Debug.Log("[BattlePanel]面板点击事件");

        TurnGA turnGA = new();
        ActionManager.Instance.Perform(turnGA);
    }

    private void PM_PerkEvent(IPerk perk)
    {
        perksUI.AddPerk(perk);
        perksUI.ShowPerkUI();
    }
}
