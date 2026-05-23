using System.Collections.Generic;
using UnityEngine;

public class DrawCardsEffect : IEffect
{
    public override GameAction GetGameAction(List<CharacterViewBase> target, CharacterViewBase attacker)
    {
        DrawCardsGA drawCardsGA = new(card.DrawNum);

        return drawCardsGA;
    }
}
