using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BurnManager : SinglemonoBase<BurnManager>
{
    [SerializeField]private ObjectMask objectMask;

    protected override void OnEnable()
    {
        base.OnEnable();

        ActionManager.Instance.AttachPerformer<ApplyBurnGA>(ApplyBurnPerformer);
        ActionManager.Instance.SubscribeReaction<ApplyBurnGA>(ApplyBurnPreReaction, ReactionTiming.PRE);
        
        HeroManager.Instance.PreHeroEvent += PreCharacterEvent_ApplyBurn;
        EnemyManager.Instance.PreEnemyEvent += PreCharacterEvent_ApplyBurn;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if(ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<ApplyBurnGA>();
            ActionManager.Instance.UnsubscribeReaction<ApplyBurnGA>(ApplyBurnPreReaction, ReactionTiming.PRE);
        }

        if (HeroManager.Instance != null) HeroManager.Instance.PreHeroEvent -= PreCharacterEvent_ApplyBurn;
        if (EnemyManager.Instance != null) EnemyManager.Instance.PreEnemyEvent -= PreCharacterEvent_ApplyBurn;

        objectMask = null;
    }

    private IEnumerator ApplyBurnPerformer(ApplyBurnGA applyBurnGA)
    {
        CharacterViewBase target = applyBurnGA.Target;
        target.RemoveStatusEffect(StatusEffectType.BURN, 1);

        yield return null;
    }

    private void ApplyBurnPreReaction(ApplyBurnGA applyBurnGA)
    {
        objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.VFX, 3);
        EffectManager.Instance.SetObjectMask(objectMask);

        DealDamageGA dealDamageGA = new(new() { applyBurnGA.Target}, applyBurnGA.Caster, new() { applyBurnGA.BurnDamage});
        dealDamageGA.IsPerkEffect = true;
        applyBurnGA.PreReactions.Add(dealDamageGA);
    }

    public void PreCharacterEvent_ApplyBurn(TurnGA turnGA, CharacterViewBase target, ReactionTiming reactionTiming)
    {
        if (target == null) return;

        int burnStack = target.GetStatusEffectStackCount(StatusEffectType.BURN);
        if (burnStack <= 0) return;

        ApplyBurnGA applyBurnGA = new(target, null, burnStack);
        if(reactionTiming == ReactionTiming.PRE)
        {
            turnGA.PreReactions.Add(applyBurnGA);
        }
        else
        {
            turnGA.PostReactions.Add(applyBurnGA);
        }
    }
}
