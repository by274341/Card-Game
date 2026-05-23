using System.Collections.Generic;
using UnityEngine;

public class ArmorManager : SinglemonoBase<ArmorManager>
{
    #region 废弃方案
    /*public List<CharacterViewBase> _subscribedTargets { get; private set; } = new();

    protected override void OnEnable()
    {
        base.OnEnable();

        if(ActionManager.Instance != null)
        {
            ActionManager.Instance.SubscribeReaction<DealDamageGA>(DealDamagePreReaction, ReactionTiming.PRE);
        }
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.UnsubscribeReaction<DealDamageGA>(DealDamagePreReaction, ReactionTiming.PRE);
        }
    }

    private void DealDamagePreReaction(DealDamageGA dealDamageGA)
    {
        foreach(var target in dealDamageGA.Targets)
        {
            if(!_subscribedTargets.Contains(target))
            {
                target.OnDamageTaken += ApplyArmorMitigation;
                _subscribedTargets.Add(target);
            }
        }
    }

    private float ApplyArmorMitigation(CharacterViewBase target, float damageAmount)
    {
        if(target == null) return damageAmount;

        int armorStacks = target.GetStatusEffectStackCount(StatusEffectType.ARMOR);

        if(armorStacks <= 0) return damageAmount;

        float damageBlocked = Mathf.Min(armorStacks, damageAmount);
        float finalDamage = damageAmount - damageBlocked;

        int stacksToRemove = Mathf.CeilToInt(damageBlocked);
        stacksToRemove = Mathf.Min(stacksToRemove, armorStacks);

        target.RemoveStatusEffect(StatusEffectType.ARMOR, stacksToRemove);

        return Mathf.Max(finalDamage, 0f);
    }*/

    #endregion

    /// <summary>
    /// 计算经过护甲减免后的伤害，并扣除相应护甲层数
    /// </summary>
    public float CalculateDamageWithArmor(CharacterViewBase target, float originalDamage)
    {
        if (target == null) return originalDamage;

        int armorStacks = target.GetStatusEffectStackCount(StatusEffectType.ARMOR);
        if (armorStacks <= 0) return originalDamage;

        // 计算减免
        float damageBlocked = Mathf.Min(armorStacks, originalDamage);
        float finalDamage = originalDamage - damageBlocked;

        // 计算消耗层数 (向上取整，防止 0.5 伤害不消耗护甲)
        int stacksToRemove = Mathf.CeilToInt(damageBlocked);
        stacksToRemove = Mathf.Min(stacksToRemove, armorStacks);

        // 扣除护甲
        target.RemoveStatusEffect(StatusEffectType.ARMOR, stacksToRemove);

        return Mathf.Max(finalDamage, 0f);
    }
}
