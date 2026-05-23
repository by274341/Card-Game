using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DealDamageManager : SinglemonoBase<DealDamageManager>
{
    private List<GameObject> objs = new();
    private ObjectMask objectMask;
    private ObjectMask currentObjectMask;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        ActionManager.Instance.AttachPerformer<DealDamageGA>(DealDamagePerformer);
    }

    protected override void OnDisable()
    {

        if (ActionManager.Instance != null) ActionManager.Instance.DetachPerformer<DealDamageGA>();

        base.OnDisable();
    }

    private IEnumerator DealDamagePerformer(DealDamageGA dealDamageGA)
    {
        if(EffectManager.Instance?.ObjectMask != null)
        {
            objectMask = EffectManager.Instance.ObjectMask;
        }

        if (objectMask == null && dealDamageGA.IsPerkEffect) objectMask = currentObjectMask;

        for (int i = 0; i < dealDamageGA.Targets.Count; i ++)
        {
            dealDamageGA.Targets[i].Damage(dealDamageGA.Amounts[i]);
            if (objectMask != null)
            {
                GameObject attackObj = ObjectPoolManager.Instance.Spawn(objectMask, 
                    dealDamageGA.Targets[i].transform.position, Quaternion.identity, null);

                objs.Add(attackObj);

                yield return new WaitForSeconds(0.15f);
            }

            if(dealDamageGA.Targets[i].CurrentHp <= 0f)
            {
                if (dealDamageGA.Targets[i] is EnemyView enemyView)
                {
                    KillEnemyGA killEnemyGA = new(enemyView);
                    dealDamageGA.PostReactions.Add(killEnemyGA);
                }
                else
                {

                }
            }
        }

        currentObjectMask = objectMask;
        EffectManager.Instance.ResetObjectMask();

        yield return new WaitForSeconds(0.15f);

        foreach (var obj in objs)
        {
            if (obj != null) ObjectPoolManager.Instance.DeSpawn(objectMask, obj);
        }
    }
}
