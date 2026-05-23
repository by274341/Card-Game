using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public abstract class IEffect
{
    protected ICard card;

    public void SetCard(ICard card)
    {
        this.card = card;
    }

    public abstract GameAction GetGameAction(List<CharacterViewBase> targets, CharacterViewBase caster);
}
