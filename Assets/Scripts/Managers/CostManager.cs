using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CostManager : SinglemonoBase<CostManager>
{
    private const int MAX_COST = 3;
    private Dictionary<CostType, int> costDict = new() { {CostType.Physical, MAX_COST}, {CostType.Magical, MAX_COST} };

    private BattlePanel battlePanel;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        battlePanel = UIManager.Instance.GetCurrentPanel<BattlePanel>(UIConst.BattlePanel);
        if (battlePanel != null) battlePanel.ResetCost(costDict);
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.AttachPerformer<SpendCostGA>(SpendCostPerformer);
            ActionManager.Instance.AttachPerformer<RefillCostGA>(RefillCostPerformer);
            ActionManager.Instance.SubscribeReaction<TurnGA>(TurnPostReaction, ReactionTiming.POST);
        }
    }

    protected override void OnDisable()
    {
        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<SpendCostGA>();
            ActionManager.Instance.DetachPerformer<RefillCostGA>();
            ActionManager.Instance.UnsubscribeReaction<TurnGA>(TurnPostReaction, ReactionTiming.POST);
        }

        base.OnDisable();

        battlePanel = null;
    }

    public bool HasEnoughCost(CostType costType, int cost)
    {
        return costDict[costType] >= cost;
    }

    public void InitializeCost(BattlePanel battlePanel)
    {
        this.battlePanel = battlePanel;
        battlePanel.ResetCost(costDict);
    }

    private IEnumerator SpendCostPerformer(SpendCostGA spendCostGA)
    {
        costDict[spendCostGA.Card.CostType] -= spendCostGA.Amount;
        if (battlePanel != null) battlePanel.UpdateCost(spendCostGA.Card, costDict[spendCostGA.Card.CostType]);

        yield return null;
    }

    private IEnumerator RefillCostPerformer(RefillCostGA refillCostGA)
    {
        costDict = new() { {CostType.Physical, MAX_COST}, {CostType.Magical, MAX_COST} };
        if (battlePanel != null) battlePanel.ResetCost(costDict);

        yield return null;
    }

    private void TurnPostReaction(TurnGA turnGA)
    {
        RefillCostGA refillCostGA = new();
        turnGA.PostReactions.Add(refillCostGA);
    }
}
