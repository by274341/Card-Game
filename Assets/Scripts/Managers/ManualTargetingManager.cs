using UnityEngine;

public class ManualTargetingManager : SinglemonoBase<ManualTargetingManager>
{
    [SerializeField] private ArrowView arrowView;
    [SerializeField] private LayerMask targetLayerMask;

    protected override void Awake()
    {
        base.Awake();
    }

    public void StartTargeting(Vector3 startPosition)
    {
        arrowView.gameObject.SetActive(true);
        arrowView.SetupArrow(startPosition);
    }

    public EnemyView EndTargeting(Vector3 endPosition)
    {
        arrowView.gameObject.SetActive(false);

        if(Physics.Raycast(endPosition, Vector3.forward, out RaycastHit hit, 10f, targetLayerMask))
        {
            if(hit.collider != null && hit.transform.TryGetComponent<EnemyView>(out EnemyView enemyView))
            {
                return enemyView;
            }
        }

        return null;
    }
}
