using UnityEngine;

public class KillEnemyGA : GameAction
{
    public EnemyView EnemyView {  get; private set; }

    public KillEnemyGA(EnemyView enemyView)
    {
        EnemyView = enemyView;
    }

    public override string GetActionName()
    {
        return "KillEnemyGA";
    }

    public override bool Validate()
    {
        if (EnemyView != null) return false;

        return true;
    }
}
