using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Cards", menuName = "SOData/CardSystem/AllCards")]
public class CardSO : ScriptableObject
{
    public List<CardData> cards;
}
