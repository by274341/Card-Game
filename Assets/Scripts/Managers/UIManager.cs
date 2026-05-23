using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : SinglemonoBase<UIManager>
{
    #region 核心组件
    private Transform uiRoot;
    //private Dictionary<string, string> pathDict = new();//路径缓存
    private Dictionary<string, GameObject> prefabDict = new();//预制体缓存
    private Dictionary<string, BasePanel> panelDict = new();//已打开面板缓存
    #endregion

    private ObjectMask objectMask;

    #region 初始化
    protected override void Awake()
    {
        base.Awake();

        InitPathDict();
        InitUIRoot();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        //pathDict.Clear();
        prefabDict.Clear();
        panelDict.Clear();

        //pathDict = null;
        prefabDict = null;
        prefabDict = null;
    }

    private void Start()
    {
        //OpenPanel<BattlePanel>("BattlePanel");
    }

    private void InitPathDict()
    {
        //pathDict.Add(UIConst.BattlePanel, "Battle/BattlePanel");
        //pathDict.Add(UIConst.MapPanel, "Map/MapPanel");
        //pathDict.Add(UIConst.ShopPanel, "Shop/ShopPanel");
    }

    /// <summary>
    /// 初始化UI根节点（场景无Canvas则自动创建并配置Canvas）
    /// </summary>
    private void InitUIRoot()
    {
        GameObject canvasObj = GameObject.Find("Canvas");

        if (canvasObj == null)
        {
            canvasObj = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
        }

        uiRoot = canvasObj.transform;
    }

    public Transform UIRoot => uiRoot;

    #endregion

    #region 面板核心方法

    /// <summary>
    /// 打开面板（支持复用已关闭面板，避免重复实例化）
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="panelName">面板名称（对应UIConst）</param>
    /// <param name="panelIndex">面板索引</param>
    /// <returns></returns>
    public T OpenPanel<T>(string panelName, int panelIndex) where T : BasePanel
    {
        if(string.IsNullOrEmpty(panelName))
        {
            Debug.LogError("[UIManager]面板名称不能为空！");

            return null;
        }

        if(panelDict.TryGetValue(panelName, out var panel))
        {
            if(panel.gameObject.activeSelf)
            {
                Debug.LogWarning($"[UIManager]面板{panelName}已经打开，无需重复打开！");

                return panel as T;
            }

            panel.OpenPanel(panelName);

            return panel as T;
        }

       

        objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.UI, panelIndex);
        if (objectMask == null)
        {
            Debug.LogError($"[UIManager]面板{panelName}的ObjectMask未找到，请检查ObjectPoolManager的配置");
            return null;
        }

        if (!prefabDict.TryGetValue(panelName, out var prefab))
        {
            prefab = ObjectPoolManager.Instance.PreWarm(objectMask, 1);
            prefabDict.Add(panelName, prefab);
        }

        if(uiRoot == null)
        {
            InitUIRoot();
        }

        GameObject panelObj = ObjectPoolManager.Instance.Spawn(objectMask, uiRoot.position, Quaternion.identity, uiRoot);
        panelObj.name = panelName;
        T newPanel = panelObj.GetComponent<T>();

        if(newPanel == null)
        {
            Debug.LogError($"[UIManager]面板{panelName}缺少BasePanel子类组件！");
            Object.Destroy(panelObj);

            return null;
        }

        panelDict.Add(panelName, newPanel);
        newPanel.OpenPanel(panelName);
        
        return newPanel;
    }

    /// <summary>
    /// 关闭面板（仅隐藏，不销毁，便于复用）
    /// </summary>
    /// <param name="panelName">面板名称（对应UIConst）</param>
    /// <returns></returns>
    public bool ClosePanel(string panelName)
    {
        if(string.IsNullOrEmpty(panelName))
        {
            Debug.LogError($"[UIManager]面板名称不能为空！");

            return false;
        }

        if(!panelDict.TryGetValue(panelName, out var panel))
        {
            Debug.LogError($"[UIManager]面板{panelName}未打开，无法关闭");

            return false;
        }

        if(!panel.gameObject.activeSelf)
        {
            Debug.LogWarning($"[UIManager]面板{panelName}已处于关闭状态");

            return true;
        }

        panel.ClosePanel();
        if (objectMask != null) ObjectPoolManager.Instance.DeSpawn(objectMask, panel.gameObject);
        panelDict.Remove(panelName);

        return true;
    }

    /// <summary>
    /// 销毁指定面板（彻底移除，释放内存）
    /// </summary>
    /// <param name="panelName">面板名称（对应UIConst）</param>
    /// <returns></returns>
    public bool DestroyPanel(string panelName)
    {
        if(!panelDict.TryGetValue(panelName,out var panel))
        {
            Debug.LogError($"[UIManager]面板{panelName}不存在，无法销毁");

            return false;
        }

        panel.ClosePanel();
        Object.Destroy(panel);
        panelDict.Remove(panelName);
        return true;
    }

    /// <summary>
    /// 获取已经打开过的面板
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="panelName">面板名称（对应UIConst）</param>
    /// <returns></returns>
    public T GetPanel<T>(string panelName) where T : BasePanel
    {
        if(panelDict.TryGetValue(panelName, out var panel))
        {
            return panel as T;
        }

        return null;
    }

    public T GetCurrentPanel<T>(string panelName) where T : BasePanel
    {
        if(panelDict.TryGetValue(panelName, out var panel))
        {
            if(panel.gameObject.activeSelf)
            {
                return panel as T;
            }
        }

        return null;
    }

    /// <summary>
    /// 清空所有面板（场景切换时调用）
    /// </summary>
    public void ClearAllPanel()
    {
        foreach(var panel in panelDict.Values)
        {
            panel.ClosePanel();
            Object.Destroy(panel);
        }

        panelDict.Clear();
    }

    #endregion
}

public static class UIConst
{
    public const string BattlePanel = "BattlePanel";
    public const string MapPanel = "MapPanel";
    public const string ShopPanel = "ShopPanel";
    public const string CardBagPanel = "CardBagPanel";
}
