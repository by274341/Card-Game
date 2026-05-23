using System.Collections.Generic;
using UnityEngine;

public class PerksUI : MonoBehaviour
{
    private readonly List<PerkUI> perkUIs = new();

    private readonly List<IPerk> perks = new();

    [SerializeField] private PerkUI perkUIPrefab;

    #region ºËÐÄ¹¦ÄÜ

    /// <summary>
    /// 
    /// </summary>
    public void ShowPerkUI()
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }

        foreach (var perk in perks)
        {
            PerkUI perkUI = Instantiate(perkUIPrefab, transform);
            perkUI.Initialize(perk);
            perkUIs.Add(perkUI);
        }
    }

    public void AddPerk(IPerk perk)
    {
        if(!perks.Contains(perk))
        {
            perks.Add(perk);
        }
    }

    public void RemovePerk(IPerk perk)
    {
        if (perks.Contains(perk))
        {
            perks.Remove(perk);
        }
    }

    public void ClearPerks()
    {
        perks.Clear();
    }

    #endregion
}
