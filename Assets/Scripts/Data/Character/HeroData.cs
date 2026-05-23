using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewHero", menuName = "SOData/CharacterSystem/Hero")]
public class HeroData : ScriptableObject
{
    [field: SerializeField] public string heroConfig { get; private set; }
    [field: Header("人物图片")]
    [field: SerializeField] public string heroImageConfig { get; private set; }

    [field: Header("最大生命值")]
    [field: SerializeField] public float MaxHp { get; private set; } = 30f;

    [field: Header("物理攻击力（百分比）")]
    [field: SerializeField] public float PATK { get; private  set; } = 1f;

    [field: Header("魔法攻击力（百分比）")]
    [field: SerializeField] public float MATK { get; private set; } = 1f;

    [field: Header("物理防御力（百分比）")]
    [field: SerializeField] public float PDEF { get; private set; } = 1f;

    [field: Header("魔法防御力（百分比）")]
    [field: SerializeField] public float MDEF { get; private set; } = 1f;

    [field: Header("初始卡组")]
    [field: SerializeField] public List<CardData> Deck { get; private set; }

    [field: Header("回合抽卡数（默认5张）")]
    [field: SerializeField] public int StartDrawNum { get; private set; } = 5;
}
