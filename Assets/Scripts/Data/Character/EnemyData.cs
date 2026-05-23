using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "SOData/CharacterSystem/Enemy")]
public class EnemyData : ScriptableObject
{
    [field: SerializeField] public string EnemyConfig { get; private set; }
    [field: Header("人物图片")]
    [field: SerializeField] public Sprite enemyImage { get; private set; }

    [field: Header("人物大小")]
    [field: SerializeField] public Vector3 enemyScale { get; private set; } = Vector3.one;

    [field: Header("最大生命值")]
    [field: SerializeField] public float MaxHp { get; set; } = 30f;

    [field: Header("基础攻击力")]
    [field: SerializeField] public float BaseAtk { get; set; } = 5f;

    [field: Header("攻击力（百分比）")]
    [field: SerializeField] public float ATK { get; set; } = 1f;

    [field: Header("攻击类型")]
    [field: SerializeField] public CostType CostType { get; set; }

    [field: Header("物理防御力（百分比）")]
    [field: SerializeField] public float PDEF { get; set; } = 1f;

    [field: Header("魔法防御力（百分比）")]
    [field: SerializeField] public float MDEF { get; set; } = 1f;

    [field: Header("AI行为配置")]
    [field: Header("行为模式列表")]
    [field: SerializeField] public List<EnemyActionPattern> AttackPatterns { get; private set; }

    [field: Header("攻击倾向（0 - 1）")]
    [field: SerializeField] public float aggression { get; private set; }

    [field: Header("生存优先级（0 - 1）")]
    [field: SerializeField] public float sursurvivalPriority {  get; private set; }
}

[Serializable]
public class EnemyActionPattern
{
    [field: SerializeReference, SR] public IEffect effect; //关联技能效果
    [field: SerializeReference, SR] public List<Condition> conditions; //触发条件
    [field: SerializeReference, SR] public TargetMode targetMode; //施法目标
    public int baseWeight; //基础权重（高权重优先触发）
    public ActionType actionType; //行为类型
    public int actionVFXIndex; //行为特效ID
}

public enum ActionType
{
    Attack, // 攻击类（普通攻击、群体攻击、附加易伤等）
    Survival, // 生存类（回血、加护甲、清debuff、闪避等）
    Utility // 功能性（召唤小怪、洗牌、施加buff等）
}
