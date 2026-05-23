using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyView : CharacterViewBase, IPooledObject
{
    public EnemyGD EnemyGD {  get; set; }

    private Transform attackUI;
    private Transform survivalUI;
    private Transform utilityUI;

    private SpriteRenderer attackIcon;
    private SpriteRenderer survivalIcon;
    private SpriteRenderer utilityIcon;

    public override void Setup<T>(T GD)
    {
        this.EnemyGD = GD as EnemyGD;

        MaxHp = EnemyGD.MaxHp;
        CurrentHp = MaxHp;
        OnInitCharacterComponent();
        UpdateHealthBar();

        originalPosition = transform.position;
    }

    protected override void OnInitCharacterTransform()
    {
        base.OnInitCharacterTransform();

        attackUI = transform.Find("AttackUI");
        survivalUI = transform.Find("SurvivalUI");
        utilityUI = transform.Find("UtilityUI");
    }

    protected override void OnInitCharacterComponent()
    {
        base.OnInitCharacterComponent();

        attackIcon = attackUI.GetComponent<SpriteRenderer>();
        survivalIcon = survivalUI.GetComponent<SpriteRenderer>();
        utilityIcon = utilityUI.GetComponent<SpriteRenderer>();

        attackUI.gameObject.SetActive(false);
        survivalUI.gameObject.SetActive(false);
        utilityUI.gameObject.SetActive(false);

        if (image != null) image.sprite = EnemyGD.EnemyImage;
    }

    public void UpdateActionPattern(ActionType actionType)
    {
        switch(actionType)
        {
            case ActionType.Attack:
                attackUI.gameObject.SetActive(true);
                survivalUI.gameObject.SetActive(false);
                utilityUI.gameObject.SetActive(false);
                break;
            case ActionType.Survival:
                attackUI.gameObject.SetActive(false);
                survivalUI.gameObject.SetActive(true);
                utilityUI.gameObject.SetActive(false);
                break;
            case ActionType.Utility:
                attackUI.gameObject.SetActive(false);
                survivalUI.gameObject.SetActive(false);
                utilityUI.gameObject.SetActive(true);
                break;
            default:
                attackUI.gameObject.SetActive(false);
                survivalUI.gameObject.SetActive(false);
                utilityUI.gameObject.SetActive(false);
                break;
        }
    }

    public void HideActionPattern()
    {
        attackUI.gameObject.SetActive(false);
        survivalUI.gameObject.SetActive(false);
        utilityUI.gameObject.SetActive(false);
    }

    public void OnObjectSpawn()
    {
        Debug.Log("[EnemyView] OnObjectSpawn - EnemyView spawned from pool.");
    }

    public void OnObjectDespawn()
    {
        Debug.Log("[EnemyView] OnObjectDespawn - EnemyView returned to pool.");
    }
}
