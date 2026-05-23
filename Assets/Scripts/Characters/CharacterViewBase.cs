using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public abstract class CharacterViewBase : MonoBehaviour
{
    protected SpriteRenderer image;
    protected Image effect;
    protected Image hp;
    protected TMP_Text hpText;
    protected StatusEffectsUI statusEffectsUI;

    private Transform CharacterImage;
    private Transform hpEffect;
    private Transform hpValue;
    private Transform text;
    private Transform statusEffectUIs;

    public float MaxHp {  get; protected set; }
    public float CurrentHp { get; protected set; }

    private Coroutine updateCoroutine;
    protected Vector3 originalPosition;

    private Dictionary<StatusEffectType, int> currentStatusEffects = new Dictionary<StatusEffectType, int>();

    [SerializeField] private float durationTime = 1f;


    protected virtual void Awake()
    {
        OnInitCharacterTransform();
    }

    protected virtual void OnEnable()
    {
        
    }

    protected virtual void OnDisable()
    {
        OnClear();
    }

    protected virtual void OnDestroy()
    {
        
    }

    #region 核心方法
    public abstract void Setup<T>(T GD) where T : GameData;
    public void UpdateHealthBar()
    {
        if(hp == null || hpText == null)
        {
            Debug.LogError("CharacterViewBase: UpdateHealthBar - Health bar components not initialized. Please check the hierarchy.");
            return;
        }

        hp.fillAmount = CurrentHp / MaxHp;
        hpText.text = string.Format("{0} / {1}", CurrentHp, MaxHp);

        if (updateCoroutine != null)
        {
            StopCoroutine(updateCoroutine);
        }

        updateCoroutine = StartCoroutine(HealthBarCoroutine());
    }

    public virtual void Damage(float damageAmount)
    {
       float finalDamage = ArmorManager.Instance.CalculateDamageWithArmor(this, damageAmount);

        CurrentHp -= finalDamage;
        if(CurrentHp < 0)
        {
            CurrentHp = 0;
        }
        UpdateHealthBar();

        StartCoroutine(DamageShakeCoroutine());
    }

    public virtual float RestoreLife(float restoreAmount)
    {
        float originalAmount = CurrentHp + restoreAmount;
        float finalAmount = Mathf.Min(originalAmount, MaxHp);
        float finalRestoreAmount = Mathf.Max(0f, finalAmount - CurrentHp);
        CurrentHp = finalAmount;

        UpdateHealthBar();

        return finalRestoreAmount;
    }

    public void AddStatusEffect()
    {
        StartCoroutine(ApplyStatusEffectShakeCoroutine());
    }

    /// <summary>
    /// 添加状态效果
    /// </summary>
    /// <param name="type">状态类型</param>
    /// <param name="stackCount">增加层数</param>
    public void AddStatusEffect(StatusEffectType type, int stackCount)
    {
        if (currentStatusEffects.ContainsKey(type))
        {

            currentStatusEffects[type] += stackCount;
        }
        else
        {
            currentStatusEffects.Add(type, stackCount);
        }
        if (statusEffectsUI != null) statusEffectsUI.UpdateStatusEffectUI(type, currentStatusEffects[type]);
    }

    /// <summary>
    /// 减少状态效果
    /// </summary>
    /// <param name="type">状态类型</param>
    /// <param name="stackCount">减少层数</param>
    public void RemoveStatusEffect(StatusEffectType type, int stackCount)
    {
        if (currentStatusEffects.ContainsKey(type))
        {
            currentStatusEffects[type] -= stackCount;
            if (currentStatusEffects[type] <= 0)
            {
                currentStatusEffects.Remove(type);
            }

            if (statusEffectsUI != null) statusEffectsUI.UpdateStatusEffectUI(type, GetStatusEffectStackCount(type));
        }
    }

    /// <summary>
    /// 获取当前状态效果的层数
    /// </summary>
    /// <param name="type">要获取的状态类型</param>
    /// <returns></returns>
    public int GetStatusEffectStackCount(StatusEffectType type)
    {
        return currentStatusEffects.ContainsKey(type) ? currentStatusEffects[type] : 0;
    }

    #endregion

    #region 内部更新逻辑
    private IEnumerator HealthBarCoroutine()
    {
        yield return new WaitForSeconds(0.5f);

        float effectLength = effect.fillAmount - hp.fillAmount;
        float elapsedTime = 0f;
        while(elapsedTime < durationTime && effectLength != 0f)
        {
            elapsedTime += Time.deltaTime;
            effect.fillAmount = Mathf.Lerp(hp.fillAmount + effectLength, hp.fillAmount, elapsedTime / durationTime);
            yield return null;
        }

        effect.fillAmount = hp.fillAmount;
    }

    private IEnumerator DamageShakeCoroutine()
    {
        Tween tween = transform.DOShakePosition(0.5f, 0.3f);

        yield return tween.WaitForCompletion();

        tween = transform.DOMove(originalPosition, 0.25f);
    }

    private IEnumerator ApplyStatusEffectShakeCoroutine()
    {
        Tween tween = transform.DOShakePosition(0.5f, 0.3f);

        yield return tween.WaitForCompletion();

        tween = transform.DOMove(originalPosition, 0.25f);
    }

    #endregion

        #region 可重写的拓展逻辑
    protected virtual void OnInitCharacterTransform() 
    {
        CharacterImage = transform.Find("CharacterViewBase/Image");
        hpEffect = transform.Find("CharacterViewBase/HealthBar/Effect");
        hpValue = transform.Find("CharacterViewBase/HealthBar/HP");
        text = transform.Find("CharacterViewBase/HealthBar/HPText");
        statusEffectUIs = transform.Find("CharacterViewBase/Status/StatusEffectUIs");
    }
    protected virtual void OnInitCharacterComponent() 
    {
        if(CharacterImage == null || hpEffect == null || hpValue == null || text == null)
        {
            Debug.LogError("CharacterViewBase: OnInitCharacterComponent - Missing child components. Please check the hierarchy.");
            return;
        }

        image = CharacterImage.GetComponent<SpriteRenderer>();
        effect = hpEffect.GetComponent<Image>();
        hp = hpValue.GetComponent<Image>();
        hpText = text.GetComponent<TMP_Text>();
        statusEffectsUI = statusEffectUIs.GetComponent<StatusEffectsUI>();
    }
    protected virtual void OnClear() 
    {
        image = null;
        effect = null;
        hp = null;
        hpText = null;
        statusEffectsUI = null;
        MaxHp = 0;
        CurrentHp = 0;
        updateCoroutine = null;
        originalPosition = Vector3.zero;
        currentStatusEffects.Clear();
    }
    #endregion
}
