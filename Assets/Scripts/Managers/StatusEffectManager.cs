using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectManager : SinglemonoBase<StatusEffectManager>
{
    [SerializeField] private List<StatusEffectData> statusEffectDatas;

    private GameObject currentStatusEffectVFX;
    private ObjectMask objectMask;
    private List<GameObject> statusObjs = new();

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if(ActionManager.Instance != null)
        {
            ActionManager.Instance.AttachPerformer<AddStatusEffectGA>(AddStatusEffectPerformer);
        }
        
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<AddStatusEffectGA>();
        }
    }

    public StatusEffectData GetStatusEffectDataByType(StatusEffectType type)
    {
        return statusEffectDatas.Find(data => data.StatusEffectType == type);
    }

    private IEnumerator AddStatusEffectPerformer(AddStatusEffectGA addStatusEffectGA)
    {
        foreach (var target in addStatusEffectGA.Targets)
        {
            target.AddStatusEffect(addStatusEffectGA.StatusEffectType, addStatusEffectGA.StackCount);

            int vfxIndex = GetStatusEffectDataByType(addStatusEffectGA.StatusEffectType).VFXIndex;
            objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.VFX, vfxIndex);
            if(objectMask != null)
            {
                currentStatusEffectVFX = ObjectPoolManager.Instance.Spawn(objectMask, target.transform.position, Quaternion.identity, null);
                statusObjs.Add(currentStatusEffectVFX);
                target.AddStatusEffect();
            }

            yield return null;
        }

        yield return new WaitForSeconds(0.75f);

        foreach (var obj in statusObjs)
        {
            if (obj != null) ObjectPoolManager.Instance.DeSpawn(objectMask, obj);
        }
    }
}
