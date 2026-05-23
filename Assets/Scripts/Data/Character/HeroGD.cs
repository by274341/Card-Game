using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

[Serializable]
public class HeroGD : GameData
{
    public string HeroName;
    public string HeroConfig;
    public float MaxHp;
    public float PATK;
    public float MATK;
    public float PDEF;
    public float MDEF;
    public int StartDrawNum;
    public float CurrentHP;
    public string ImageConfig;
    public List<string> CurrentDeckConfigs = new List<string>();

    public override string GetDataName()
    {
        HeroName = "HeroData";

        return HeroName;
    }

    public override async Task InitializedData(string config)
    {
        HeroData heroData = await GameDataManager.Instance.LoadConfigAsync<HeroData>(config);
        if (heroData == null) return;

        HeroConfig = heroData.heroConfig;
        MaxHp = heroData.MaxHp;
        PATK = heroData.PATK;
        MATK = heroData.MATK;
        PDEF = heroData.PDEF;
        MDEF = heroData.MDEF;

        foreach(var card in heroData.Deck)
        {
            CurrentDeckConfigs.Add(card.CardConfig);
        }

        StartDrawNum = heroData.StartDrawNum;
        CurrentHP = heroData.MaxHp;
        ImageConfig = heroData.heroImageConfig;
    }
}
