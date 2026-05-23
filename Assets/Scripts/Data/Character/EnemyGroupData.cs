using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyGroup", menuName = "SOData/CharacterSystem/EnemyGroup")]
public class EnemyGroupData : ScriptableObject
{
    [field: SerializeField] public string EnemyGroupConfig { get; private set; }
    [field: SerializeField] public List<EnemyData> EnemyConfigs { get; private set; }
}