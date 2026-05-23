using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class EnemyGD : GameData
{
    public string EnemyName;
    public string EnemyConfig;
    public Sprite EnemyImage;
    public Vector3 EnemyScale;
    public float MaxHp;
    public float BaseAtk;
    public float ATK;
    public CostType CostType;
    public float PDEF;
    public float MDEF;
    public List<EnemyActionPattern> AttackPatterns;
    public float Aggression;
    public float SursurvivalPriority;

    public override string GetDataName()
    {
        EnemyName = "EnemyData";

        return EnemyName;
    }

    public override async Task InitializedData(string config)
    {
        EnemyData enemyData = await GameDataManager.Instance.LoadConfigAsync<EnemyData>(config);
        if (enemyData == null) return;

        EnemyConfig = enemyData.EnemyConfig;
        EnemyImage = enemyData.enemyImage;
        EnemyScale = enemyData.enemyScale;
        MaxHp = enemyData?.MaxHp ?? 0;
        BaseAtk = enemyData.BaseAtk;
        ATK = enemyData.ATK;
        CostType = enemyData.CostType;
        PDEF = enemyData.PDEF;
        MDEF = enemyData.MDEF;
        AttackPatterns = enemyData.AttackPatterns;
        Aggression = enemyData.aggression;
        SursurvivalPriority = enemyData.sursurvivalPriority;
    }
}
