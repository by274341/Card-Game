using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "PoolTable", menuName = "SOData/PoolSystem/PoolTable")]
public class PoolTable : ScriptableObject
{
    public List<ObjectMask> UIObjectMasks;
    public List<ObjectMask> VFXObjectMasks;
    public List<ObjectMask> EnemyObjectMasks;
    public List<ObjectMask> HeroObjectMasks;
    public List<ObjectMask> CardObjectMasks;
    public List<ObjectMask> MapNodeObjectMasks;
}
