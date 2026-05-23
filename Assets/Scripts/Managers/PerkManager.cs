using System;
using System.Collections.Generic;
using UnityEngine;

public class PerkManager : SinglemonoBase<PerkManager>
{
    public event Action<IPerk> PerkEvent;

    private Dictionary<CharacterViewBase, List<IPerk>> perks = new();

    protected override void Awake()
    {
        base.Awake();
    }

    public void StartPerks(CharacterViewBase perkOwner)
    {
        List<IPerk> ownerPerk = perks[perkOwner];
        foreach(var p in ownerPerk)
        {
            p.OnAdd(perkOwner);
            PerkEvent?.Invoke(p);
        }
    }

    public void AddPerk(IPerk perk, CharacterViewBase perkOwner)
    {
        if(!perks.ContainsKey(perkOwner)) perks.Add(perkOwner, new List<IPerk>());

        if(perks.TryGetValue(perkOwner, out var ownerPerk))
        {
            if(ownerPerk.Find(n => n.Id == perk.Id) == null)
            {
                perks[perkOwner].Add(perk);
                PerkEvent?.Invoke(perk);
                perk.OnAdd(perkOwner);
            }
        }
    }

    public void RemovePerk(IPerk perk, CharacterViewBase perkOwner)
    {
        if (perks.TryGetValue(perkOwner,out var ownerPerk))
        {
            if (ownerPerk.Find(n => n.Id == perk.Id) != null)
            {
                ownerPerk.Remove(perk);
                perk.OnRemove();
            }
        }
    }
}
