using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionManager : SinglemonoBase<ActionManager>
{
    public bool IsPerforming { get; private set; } = false;

    public bool IsEnding { get; set; } = false;

    private Dictionary<Type, List<Action<GameAction>>> preSubs = new();
    private Dictionary<Type, List<Action<GameAction>>> postSubs = new();
    private Dictionary<Type, Func<GameAction, IEnumerator>> performers = new();

    //回调映射缓存
    private Dictionary<ReactionTiming, Dictionary<Type, Dictionary<Delegate, Action<GameAction>>>> _reactionMappings = new()
    {
        {ReactionTiming.PRE, new Dictionary<Type, Dictionary<Delegate, Action<GameAction>>>()},
        {ReactionTiming.POST, new Dictionary<Type, Dictionary<Delegate, Action<GameAction>>>()},
    };

    //递归深度限制
    private const int MaxRecursionDepth = 10;

    protected override void Awake()
    {
        base.Awake();

        ResetCollections();
    }

    protected override void OnDestroy()
    {
        // 1. 停止所有协程（防止协程残留导致引用）
        StopAllCoroutines();

        // 2. 清空所有委托/集合（切断引用，帮助GC）
        preSubs.Clear();
        postSubs.Clear();
        performers.Clear();
        _reactionMappings.Clear();

        // 3. 置空集合（彻底释放）
        preSubs = null;
        postSubs = null;
        performers = null;
        _reactionMappings = null;

        IsPerforming = false;

        base.OnDestroy();
    }

    private void ResetCollections()
    {
        preSubs = new();
        postSubs = new();
        performers = new();
        _reactionMappings = new()
        {
            {ReactionTiming.PRE, new Dictionary<Type, Dictionary<Delegate, Action<GameAction>>>()},
            {ReactionTiming.POST, new Dictionary<Type, Dictionary<Delegate, Action<GameAction>>>()},
        };
    }

    #region 执行动作
    /// <summary>
    /// 执行动作
    /// </summary>
    /// <param name="action">要执行的具体动作</param>
    /// <param name="OnPerformFinished">执行完成后开始执行的事件（默认为空）</param>
    public void Perform(GameAction action, Action OnPerformFinished = null)
    {
        if (IsPerforming || action == null)
        {
            OnPerformFinished?.Invoke();
            return;
        }
        if(!action.Validate())
        {
            Debug.LogError($"动作{action.GetActionName()}参数校检失败，终止执行");
            IsPerforming = false;
            OnPerformFinished?.Invoke();
            return;
        }

        IsPerforming = true;
        IsEnding = false;
        StartCoroutine(Flow(action, 0, () =>
        {
            IsPerforming = false;
            OnPerformFinished?.Invoke();
        }));
    }

    #endregion

    #region 核心流程
    /// <summary>
    /// 核心执行流程
    /// </summary>
    /// <param name="action">要执行的具体动作</param>
    /// <param name="currentDepth">当前递归深度</param>
    /// <param name="OnFlowFinished">执行完成后开始执行的事件（默认为空）</param>
    /// <returns></returns>
    private IEnumerator Flow(GameAction action, int currentDepth, Action OnFlowFinished = null)
    {
        if(IsEnding)
        {
            OnFlowFinished?.Invoke();
            IsEnding = false;
            yield break;
        }

        if(currentDepth > MaxRecursionDepth)
        {
            Debug.LogError($"动作{action.GetActionName()}递归深度超限（{MaxRecursionDepth}）终止");
            OnFlowFinished?.Invoke();
            yield break;
        }
        if(action == null)
        {
            OnFlowFinished?.Invoke();
            yield break;
        }

        bool isTimeout = false;
        Coroutine timeoutCoroutine = StartCoroutine(TimeoutCoroutine(action, () => isTimeout = true));

        try
        {
            Debug.Log($"开始执行动作：{action.GetActionName()}");

            PerformSubscribers(action, preSubs);
            yield return PerformReactions(action.PreReactions, currentDepth + 1);
            if (isTimeout) yield break;

            yield return PerformPerformer(action);
            if (isTimeout) yield break;
            yield return PerformReactions(action.PerformReactions, currentDepth + 1);
            if (isTimeout) yield break;

            PerformSubscribers(action, postSubs);
            yield return PerformReactions(action.PostReactions, currentDepth + 1);

            action.IsCompleted = !isTimeout;
            Debug.Log($"动作{action.GetActionName()}执行完成");
        }
        finally
        {
            if (timeoutCoroutine != null) StopCoroutine(timeoutCoroutine);

            if(isTimeout)
            {
                Debug.LogWarning($"动作{action.GetActionName()}超时({action.Timeout}s)，终止");
                action.IsCompleted = false;
            }

            OnFlowFinished?.Invoke();
        }
    }

    private IEnumerator TimeoutCoroutine(GameAction action, Action OnTimeout)
    {
        yield return new WaitForSeconds(action.Timeout);
        OnTimeout?.Invoke();
    }

    private IEnumerator PerformPerformer(GameAction action)
    {
        if(action == null) yield break;

        Type type = action.GetType();
        if(performers.TryGetValue(type, out var performer))
        {
            yield return performer(action);
        }
        else
        {
            Debug.LogWarning($"动作{action.GetActionName()}未注册执行器");
        }
    }

    private void PerformSubscribers(GameAction action, Dictionary<Type, List<Action<GameAction>>> subs)
    {
        if (action == null || subs == null) return;

        Type type = action.GetType();
        if(subs.TryGetValue(type, out var subList))
        {
            foreach (var sub in subList.ToArray())
            {
                try
                {
                    sub?.Invoke(action);
                }
                catch (Exception e)
                {
                    Debug.LogError($"动作{action.GetActionName()}回调出错：{e.Message}");
                }
            }
        }
    }

    private IEnumerator PerformReactions(List<GameAction> reactions, int recursionDepth)
    {
        if(reactions == null || reactions.Count == 0) yield break;

        foreach(var reaction in reactions)
        {
            bool isSubFinished = false;
            yield return Flow(reaction, recursionDepth, () => isSubFinished = true);
            if(!isSubFinished) yield break;
        }
    }

    #endregion

    #region 执行器
    /// <summary>
    /// 注册动作执行器
    /// </summary>
    /// <typeparam name="T">具体动作</typeparam>
    /// <param name="performer">返回值为协程的事件</param>
    public void AttachPerformer<T>(Func<T, IEnumerator> performer) where T : GameAction
    {
        Type type = typeof(T);
        IEnumerator wrappedPerformer(GameAction action) => performer((T)action);
        if(performers.ContainsKey(type)) performers[type] = wrappedPerformer;
        else performers.Add(type, wrappedPerformer);
    }

    /// <summary>
    /// 移除动作执行器
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public void DetachPerformer<T>() where T : GameAction
    {
        Type type = typeof(T);
        if(performers.ContainsKey(type)) performers.Remove(type);
    }

    /// <summary>
    /// 注册回调
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="reaction">注册的回调函数</param>
    /// <param name="timing">枚举（前置/后置）</param>
    public void SubscribeReaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        if (reaction == null) return;

        Type actionType = typeof(T);
        Dictionary<Type, List<Action<GameAction>>> subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        var mappingDict = _reactionMappings[timing];

        if (!mappingDict.ContainsKey(actionType)) mappingDict[actionType] = new();
        if (mappingDict[actionType].ContainsKey(reaction)) return;

        Action<GameAction> wrappedReaction = action => reaction((T)action);
        mappingDict[actionType][reaction] = wrappedReaction;

        if (!subs.ContainsKey(actionType)) subs[actionType] = new();
        subs[actionType].Add(wrappedReaction);
    }

    /// <summary>
    /// 移除回调
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="reaction">移除的回调函数</param>
    /// <param name="timing">枚举（前置/后置）</param>
    public void UnsubscribeReaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        if (reaction == null) return;

        Type actionType = typeof(T);
        Dictionary<Type, List<Action<GameAction>>> subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        var mappingDict = _reactionMappings[timing];

        if (!mappingDict.ContainsKey(actionType) || !mappingDict[actionType].ContainsKey(reaction)) return;

        Action<GameAction> wrappedReaction = mappingDict[actionType][reaction];
        if(subs.ContainsKey(actionType)) subs[actionType].Remove(wrappedReaction);

        mappingDict[actionType].Remove(reaction);
        if (mappingDict[actionType].Count == 0) mappingDict.Remove(actionType);
    }
}

#endregion

public enum ReactionTiming
{
    PRE,
    POST,
}
