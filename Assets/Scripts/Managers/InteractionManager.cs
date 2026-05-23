using UnityEngine;

public class InteractionManager : SinglemonoBase<InteractionManager>
{
    public bool PlayerIsDragging { get; set; } = false;

    protected override void Awake()
    {
        base.Awake();
    }

    public bool PlayerCanInteract()
    {
        if (!ActionManager.Instance.IsPerforming) return true;
        else return false;
    }

    public bool PlayerCanHover()
    {
        if (PlayerIsDragging || ActionManager.Instance.IsPerforming) return false;
        
        return true;
    }
}
