using System.Collections.Generic;
using UnityEngine;

public class IPerk
{
    private readonly PerkData perkData;
    private readonly PerkCondition perkCondition;
    private readonly AutoTargetEffect autoTargetEffect;

    private CharacterViewBase perkOwner;

    public Sprite Image => perkData.Image;
    public int Id => perkData.Id;

    public IPerk(PerkData perkData)
    {
        this.perkData = perkData;
        perkCondition = perkData.PerkCondition;
        autoTargetEffect = perkData.AutoTargetEffect;
    }

    public void OnAdd(CharacterViewBase perkOwner)
    {
        this.perkOwner = perkOwner;
        perkCondition.SubscribeCondition(Reaction);
    }

    public void OnRemove()
    {
        perkCondition.UnsubscribeCondition(Reaction);
    }

    private void Reaction(GameAction gameAction)
    {
        if(perkCondition.SubscribeConditionIsMet(gameAction))
        {
            List<CharacterViewBase> targets = new();
            CharacterViewBase caster = null;

            if(perkData.UseActionCasterAsTarget && gameAction is IHaveCaster haveCaster)
            {
                if (perkOwner == haveCaster.Caster) return;

                caster = haveCaster.Caster;
                targets.Add(haveCaster.Caster);
            }
            if(perkData.UseAutoTarget)
            {
                targets.AddRange(autoTargetEffect.TargetMode.GetTargets());
            }

            GameAction perkEffectGA = autoTargetEffect.TargetEffect.GetGameAction(targets, caster);
            if(perkCondition.reactionTiming == ReactionTiming.POST)
            {
                gameAction.PostReactions.Add(perkEffectGA);
            }
            else
            {
                gameAction.PreReactions.Add(perkEffectGA);
            }
        }
    }
}
