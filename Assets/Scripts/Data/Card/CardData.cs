using SerializeReferenceEditor;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "NewCard", menuName = "SOData/CardSystem/NewCard")]
public class CardData : ScriptableObject
{
    [field: SerializeField] public string CardConfig { get; private set; }
    [field: SerializeField] public int CardLevel { get; private set; }
    [field: SerializeField] public Sprite Image { get; private set; }
    [field: SerializeField] public CostType CostType { get; private set; }
    [field: SerializeField] public string CardDescription { get; private set; }
    [field: SerializeField] public int CardVFXIndex { get; private set; }
    [field: SerializeReference, SR] public IEffect ManualTargetEffect { get; private set; }
    [field: SerializeField] public List<AutoTargetEffect> AutoTargetEffects { get; private set; }

    [field: Header("物理攻击属性")]
    [field: SerializeField] public float PhysicalAttackPower { get; private set; }
    [field: Header("魔法攻击属性")]
    [field: SerializeField] public float MagicAttackPower { get; private set; }
    [field: Header("物理防御属性")]
    [field: SerializeField] public float PhysicalDefensePower { get; private set; }
    [field: Header("魔法防御属性")]
    [field: SerializeField] public float MagicDefensePower { get; private set; }
    [field: Header("体力消耗")]
    [field: SerializeField] public int PhysicalCost { get; private set; }
    [field: Header("魔力消耗")]
    [field: SerializeField] public int MagicCost { get; private set; }
    [field: Header("治疗属性")]
    [field: SerializeField] public float HealPower { get; private set; }
    [field: Header("抽卡数量")]
    [field: SerializeField]  public int DrawNum { get; private set; }
}

[Serializable]
public class AutoTargetEffect
{
    [field: Header("效果响应模式")]
    [field: SerializeReference, SR] public TargetMode TargetMode { get; private set; }
    [field: Header("目标效果")]
    [field: SerializeReference, SR] public IEffect TargetEffect { get; private set; }
}

[Serializable]
public enum CostType
{
    Physical,
    Magical,
}