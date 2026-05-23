using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using static UnityEngine.Rendering.STP;

public class MatchSetupManager : SinglemonoBase<MatchSetupManager>
{
    [SerializeField] private HeroData heroData;
    [SerializeField] private List<EnemyData> enemyDatas;
    [SerializeField] private PerkData perkData;

    private IPerk _addedPerk;
    private CharacterViewBase _perkOwner;

    public async Task InitializedBattle(HeroGD heroGD, List<EnemyGD> enemyGDs)
    {
        await CardManager.Instance.Setup(heroGD.CurrentDeckConfigs);
        _addedPerk = new IPerk(perkData);
        _perkOwner = HeroManager.Instance.HeroView;
        PerkManager.Instance.AddPerk(_addedPerk, _perkOwner);
        HeroManager.Instance.Setup(heroGD);
        EnemyManager.Instance.Setup(enemyGDs);
        DrawCardsGA drawCardsGA = new(heroGD.StartDrawNum);
        ActionManager.Instance.Perform(drawCardsGA);

        Debug.Log("[MatchSetupManager] 初始化完成！");
    }

    public void EndingBattle()
    {
        CardManager.Instance.Clearup();
        HeroManager.Instance.Clearup();
        EnemyManager.Instance.Clearup();

        Debug.Log("[MatchSetupManager] 数据清空完成！");
    }

    public void InitializedShop(List<CardData> shopCards)
    {
        ShopManager.Instance.GetCards(shopCards);
    }
}
