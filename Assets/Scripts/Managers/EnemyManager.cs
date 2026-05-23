using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyManager : SinglemonoBase<EnemyManager>
{
    [SerializeField] private List<Transform> slots;

    public Action<TurnGA, EnemyView, ReactionTiming> PreEnemyEvent;
    public List<EnemyView> EnemyViews { get; private set; } = new();
    public Dictionary<EnemyView, EnemyActionPattern> CurrentEnemy { get; private set; } = new();

    [SerializeField] private ObjectMask objectMask;
    private EnemyActionPattern bestAction;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.AttachPerformer<KillEnemyGA>(KillEnemyPerformer);
            ActionManager.Instance.SubscribeReaction<TurnGA>(EnemyTurnPerformer, ReactionTiming.PRE);
            ActionManager.Instance.SubscribeReaction<TurnGA>(EnemyTurnEndReaction, ReactionTiming.POST);
        }

        if (ObjectPoolManager.Instance == null) Debug.Log("weikong!");

        ObjectPoolManager.Instance.PreWarm(ObjectPoolManager.Instance.GetObjectByID(ObjectTag.ENEMY, 1), slots.Count);
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (ActionManager.Instance != null)
        {
            ActionManager.Instance.DetachPerformer<KillEnemyGA>();
            ActionManager.Instance.UnsubscribeReaction<TurnGA>(EnemyTurnPerformer, ReactionTiming.PRE);
            ActionManager.Instance.UnsubscribeReaction<TurnGA>(EnemyTurnEndReaction, ReactionTiming.POST);
        }

        objectMask = null;
        bestAction = null;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.K))
        {
            if(EnemyViews.Count > 0)
            {
                StartCoroutine(KillEnemyPerformer(new KillEnemyGA(EnemyViews[EnemyViews.Count - 1])));
            }
        }
    }

    public void Setup(List<EnemyGD> enemyGDs)
    {
        foreach(var enemyGD in enemyGDs)
        {
            AddEnemy(enemyGD);
        }
    }

    public void Clearup()
    {
        PreEnemyEvent = null;
        EnemyViews.Clear();
        CurrentEnemy.Clear();
        objectMask = null;
        bestAction = null;
    }

    private void AddEnemy(EnemyGD enemyGD)
    {
        if (EnemyViews.Count >= slots.Count) return;

        Transform slot = slots[slots.Count - EnemyViews.Count - 1];
        EnemyView enemyView = CreateEnemyView(enemyGD, slot.position, slot.rotation, slot);
        EnemyViews.Add(enemyView);

        foreach (var enemy in EnemyViews)
        {
            IEffect effect = GetBestEffect(enemy);

            if (effect == null) return;

            enemy.UpdateActionPattern(bestAction.actionType);
        }
    }

    private IEnumerator RemoveEnemy(EnemyView enemyView)
    {
        EnemyViews.Remove(enemyView);
        Tween tween = enemyView.transform.DOScale(Vector3.zero, 0.25f);
        yield return tween.WaitForCompletion();
        ObjectPoolManager.Instance.DeSpawn(objectMask, enemyView.gameObject);
    }

    private EnemyView CreateEnemyView(EnemyGD enemyGD, Vector3 position, Quaternion rotation, Transform parent)
    {
        if (objectMask == null || objectMask.spawnObj == null)
        {
            if (ObjectPoolManager.Instance != null)
            {
                objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.ENEMY, 1);
            }
            else
            {
                Debug.LogError("[EnemyManager] ObjectPoolManager Instance 为空！");
                return null;
            }
        }
        GameObject enemyObj = ObjectPoolManager.Instance.Spawn(objectMask, position, rotation, parent);
        EnemyView enemyView = enemyObj.GetComponent<EnemyView>();
        if (enemyView != null) enemyView.Setup(enemyGD);

        return enemyView;
    }

    private IEnumerator KillEnemyPerformer(KillEnemyGA killEnemyGA)
    {
        ActionManager.Instance.IsEnding = true;
        yield return RemoveEnemy(killEnemyGA.EnemyView);

        if(EnemyViews.Count <= 0)
        {
            Debug.Log("[EnemyManager] 击败全部敌人！");

            yield return new WaitForSeconds(1f);

            Win_KillAllEnemys();
        }
    }

    private void Win_KillAllEnemys()
    {
        HandCardManager.Instance.ClearCard();
        MatchSetupManager.Instance.EndingBattle();
        MapManager.Instance.ReturnMapPanel(UIConst.BattlePanel, true);
    }

    private void EnemyTurnPerformer(TurnGA turnGA)
    {
        foreach(var enemyView in EnemyViews)
        {
            PreEnemyEvent?.Invoke(turnGA, enemyView, ReactionTiming.PRE);

            IEffect effect = CurrentEnemy[enemyView].effect;
            if (effect == null) return;

            PerformEffectGA performEffectGA = new(effect, enemyView, CurrentEnemy[enemyView].targetMode.GetTargets());

            turnGA.PreReactions.Add(performEffectGA);
            enemyView.HideActionPattern();
        }
            bestAction = null;
    }

    private void EnemyTurnEndReaction(TurnGA turnGA)
    {
        foreach(var enemyView in EnemyViews)
        {
            IEffect effect = GetBestEffect(enemyView);

            if (effect == null) return;

            enemyView.UpdateActionPattern(bestAction.actionType);
        }
    }

    private IEffect GetBestEffect(EnemyView enemyView)
    {
        List<EnemyActionPattern> validPatterns = new List<EnemyActionPattern>();
        foreach(var pattern in enemyView.EnemyGD.AttackPatterns)
        {
            if(IsPatternValid(pattern, enemyView))
            {
                validPatterns.Add(pattern);
            }
        }

        if(validPatterns.Count == 0)
        {
            bestAction = enemyView.EnemyGD.AttackPatterns[0];
            CurrentEnemy[enemyView] = bestAction;
            return enemyView.EnemyGD.AttackPatterns[0].effect;
        }

        return SelectBestPattern(validPatterns, enemyView);
    }

    private IEffect SelectBestPattern(List<EnemyActionPattern> validPatterns, EnemyView self)
    {
        Dictionary<EnemyActionPattern, int> weightedPatterns = new();

        foreach(var pattern in validPatterns)
        {
            int finalWeight = pattern.baseWeight;

            switch(pattern.actionType)
            {
                case ActionType.Attack:
                    finalWeight = Mathf.RoundToInt(finalWeight * (1 + self.EnemyGD.Aggression));
                    break;
                case ActionType.Survival:
                    finalWeight = Mathf.RoundToInt(finalWeight * (1 + self.EnemyGD.SursurvivalPriority));
                    break;
                case ActionType.Utility:
                    finalWeight = Mathf.RoundToInt(finalWeight * 1f);
                    break;
            }

            if(pattern.actionType == ActionType.Survival)
            {
                if(self.CurrentHp / self.MaxHp == 1f)
                {
                    finalWeight *= 0;
                }

                if(self.CurrentHp / self.MaxHp <= 0.3f)
                {
                    finalWeight *= 2;
                }
            }

            weightedPatterns.Add(pattern, finalWeight);
        }

        int totalWeight = weightedPatterns.Values.Sum();
        int randomValue = UnityEngine.Random.Range(0, totalWeight);
        int current = 0;

        foreach(var pattern in weightedPatterns)
        {
            current += pattern.Value;
            if(current > randomValue)
            {
                if (!CurrentEnemy.ContainsKey(self)) CurrentEnemy.Add(self, pattern.Key);
                else CurrentEnemy[self] = pattern.Key;

                bestAction = pattern.Key;
                return pattern.Key.effect;
            }
        }


        if (!CurrentEnemy.ContainsKey(self)) CurrentEnemy.Add(self, validPatterns[0]);
        else CurrentEnemy[self] = validPatterns[0];

        bestAction = validPatterns[0];

        return validPatterns[0].effect;
    }



    private bool IsPatternValid(EnemyActionPattern enemyActionPattern, EnemyView self)
    {
        if (enemyActionPattern.conditions.Count == 0) return true;

        foreach(var condition in enemyActionPattern.conditions)
        {
            if(condition == null || !condition.Check(self, GetHero()))
            {
                return false;
            }
        }

        return true;
    }

    private HeroView GetHero()
    {
        return HeroManager.Instance.HeroView;
    }
}
