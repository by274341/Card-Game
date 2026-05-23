using UnityEngine;

public class TestGA : GameAction
{
    public override string GetActionName()
    {
        return "TestGA";
    }

    public override bool Validate()
    {
        return true;
    }
}
