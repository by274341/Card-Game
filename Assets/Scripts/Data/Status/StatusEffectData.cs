using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewStatusEffect", menuName = "SOData/StatusSystem/StatusEffect")]
public class StatusEffectData : ScriptableObject
{
    [Header("×´Ì¬Ãû³Æ")]
    [field: SerializeField] public string StatusName { get; private set; }
    [Header("×´Ì¬ÀàÐÍ")]
    [field: SerializeField] public StatusEffectType StatusEffectType { get; private set; }
    [Header("×´Ì¬Í¼Æ¬")]
    [field: SerializeField] public Sprite StatusImage { get; private set; }
    [Header("×´Ì¬ÌØÐ§ID")]
    [field: SerializeField] public int VFXIndex { get; private set; }
}
