using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestoreLifeManager : SinglemonoBase<RestoreLifeManager>
{
    private ObjectMask objectMask;
    private List<GameObject> objs = new();

    protected override void OnEnable()
    {
        base.OnEnable();

        ActionManager.Instance.AttachPerformer<RestoreLifeGA>(RestoreLifePerformer);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if(ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<RestoreLifeGA>();
        }
    }

    private IEnumerator RestoreLifePerformer(RestoreLifeGA restoreLifeGA)
    {
        if(EffectManager.Instance?.ObjectMask != null)
        {
            objectMask = EffectManager.Instance.ObjectMask;
        }

        for(int i = 0; i < restoreLifeGA.Targets.Count; i ++)
        {
            restoreLifeGA.Targets[i].RestoreLife(restoreLifeGA.RestoreAmount);
            if (objectMask != null)
            {
                Vector3 characterPosition = restoreLifeGA.Targets[i].transform.position;
                Vector3 spawnPosition = new Vector3(characterPosition.x + 1.5f, characterPosition.y - 0.5f, characterPosition.z);

                GameObject attackObj = ObjectPoolManager.Instance.Spawn(objectMask,
                    spawnPosition, Quaternion.identity, null);

                objs.Add(attackObj);

                yield return new WaitForSeconds(0.3f);
            }
        }

        EffectManager.Instance.ResetObjectMask();

        yield return new WaitForSeconds(0.5f);

        foreach (var obj in objs)
        {
            if (obj != null) ObjectPoolManager.Instance.DeSpawn(objectMask, obj);
        }
    }
}
