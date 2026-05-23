using System.Collections;
using UnityEngine;

public class TurnManager : SinglemonoBase<TurnManager>
{
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.AttachPerformer<TurnGA>(TurnEndPerformer);
        }
    }

    protected override void OnDisable()
    {
        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<TurnGA>();
        }

        base.OnDisable();
    }

    private IEnumerator TurnEndPerformer(TurnGA turnGA)
    {
        Debug.Log("End Turn!");
        yield return new WaitForSeconds(0.5f);
        Debug.Log("New Turn!");
    }
}
