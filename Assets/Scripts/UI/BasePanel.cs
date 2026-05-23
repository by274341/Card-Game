using System;
using UnityEngine;

public class BasePanel : MonoBehaviour
{
    public string panelName { get; private set; }

    public PanelType panelType { get; set; } = PanelType.UIPanel;

    public bool IsOpen => gameObject.activeSelf;

    protected virtual void Awake()
    {
        gameObject.SetActive(false);

        OnInitPanelType();
        InitPanelTransform();
    }

    protected virtual void Start()
    {
        //InitPanelComponent();
    }

    protected virtual void OnDestroy()
    {
        ClearPanelResource();
    }

    #region 核心方法
    /// <summary>
    /// 打开面板（外部统一调用入口）
    /// </summary>
    /// <param name="panelName">面板名称（UIConst常量）</param>
    public void OpenPanel(string panelName)
    {
        if(string.IsNullOrEmpty(panelName))
        {
            Debug.LogError($"[BasePanel]面板不能为空！当前面板：{gameObject.name}");
        }

        this.panelName = panelName;
        
        BeforeOpenPanel();
        OnPanelOpened();
        AfterOpenPanel();
    }

    /// <summary>
    /// 关闭面板（外部统一调用入口）
    /// </summary>
    public void ClosePanel()
    {
        if(!IsOpen)
        {
            Debug.LogWarning($"[BasePanel]面板{panelName}已处于关闭状态");
            return;
        }

        BeforeClosePanel();
        OnPanelClosed();
        AfterClosePanel();
    }
    #endregion

    #region 可重写的拓展逻辑（子类自定义逻辑）
    /// <summary>
    /// 初始化面板类型
    /// </summary>
    protected virtual void OnInitPanelType() { }
    /// <summary>
    /// 初始化组件位置
    /// </summary>
    protected virtual void InitPanelTransform() { }
    /// <summary>
    /// 初始化面板组件
    /// </summary>
    protected virtual void InitPanelComponent() { }
    /// <summary>
    /// 打开面板前置处理
    /// </summary>
    protected virtual void BeforeOpenPanel() 
    {
        InitPanelComponent();
    }
    /// <summary>
    /// 打开面板核心逻辑
    /// </summary>
    protected virtual void OnPanelOpened() { }
    /// <summary>
    /// 打开面板后置处理
    /// </summary>
    protected virtual void AfterOpenPanel() { }
    /// <summary>
    /// 关闭面板前置逻辑
    /// </summary>
    protected virtual void BeforeClosePanel() { }
    /// <summary>
    /// 关闭面板核心逻辑
    /// </summary>
    protected virtual void OnPanelClosed() { }
    /// <summary>
    /// 关闭面板后置处理
    /// </summary>
    protected virtual void AfterClosePanel() { }
    /// <summary>
    /// 清理面板资源
    /// </summary>
    protected virtual void ClearPanelResource() { }

    #endregion
}

public enum PanelType
{
    UIPanel,       // 普通UI面板
    PopupPanel,    // 弹窗面板
    LoadingPanel,  // 加载面板
}
