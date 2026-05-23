using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : SinglemonoBase<EffectManager>
{
    public ObjectMask ObjectMask { get; private set; }

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.AttachPerformer<PerformEffectGA>(PerformEffectPerformer);
            ActionManager.Instance.SubscribeReaction<PerformEffectGA>(PerformEffectPerformReaction, ReactionTiming.PRE);
        }
    }

    protected override void OnDisable()
    {
        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<PerformEffectGA>();
            ActionManager.Instance.UnsubscribeReaction<PerformEffectGA>(PerformEffectPerformReaction, ReactionTiming.PRE);
        }

        base.OnDisable();
    }

    public void ResetObjectMask()
    {
        ObjectMask = null;
    }

    public void SetObjectMask(ObjectMask mask)
    {
        ObjectMask = mask;
    }

    private IEnumerator PerformEffectPerformer(PerformEffectGA performEffectGA)
    {
        CharacterViewBase caster = performEffectGA.Caster;

        if(caster.GetType() == typeof(EnemyView))
        {
            EnemyView enemyView = (EnemyView)caster;
            int index = EnemyManager.Instance.CurrentEnemy[enemyView].actionVFXIndex;
            ObjectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.VFX, index);
            ObjectPoolManager.Instance.PreWarm(ObjectMask, 1);
        }

        if(caster.GetType() == typeof(HeroView))
        {
            ICard card = performEffectGA.Card;
            if (card != null)
            {
                ObjectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.VFX, card.cardData.CardVFXIndex);
                ObjectPoolManager.Instance.PreWarm(ObjectMask, 1);
            }
        }

        int dir = caster.transform.rotation.y == 0 ? 1 : -1;
        Tween tween = caster.transform.DOMoveX(caster.transform.position.x - (1.5f * dir), 0.2f);
        yield return tween.WaitForCompletion();
        caster.transform.DOMoveX(caster.transform.position.x + (1.5f * dir), 0.2f);
    }

    private void PerformEffectPerformReaction(PerformEffectGA performEffectGA)
    {
        GameAction effectAction;
        if (performEffectGA.Targets == null || performEffectGA.Targets.Count == 0)
        {
            List<CharacterViewBase> target = new List<CharacterViewBase>() { performEffectGA.Caster };
            effectAction = performEffectGA.Effect.GetGameAction(target, performEffectGA.Caster);
        }
        else
        {
            effectAction = performEffectGA.Effect.GetGameAction(performEffectGA.Targets, performEffectGA.Caster);
        }
        performEffectGA.PerformReactions.Add(effectAction);
    }
}
