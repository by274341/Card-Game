using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

public class MapManager : SinglemonoBase<MapManager>
{
    private MapGD mapGD;
    [SerializeField] private MapData mapData;
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private HeroGD heroGD = new HeroGD();
    private Transform mapContainer;

    private Dictionary<int, MapNodeView> nodeViews = new();
    private Dictionary<int, List<EnemyGD>> enemyNodes = new();
    private Dictionary<int, List<CardData>> cardNodes = new();
    private List<MapNodeData> openNode = new();
    private MapNodeData currentNodeData;
    private bool isProcessingNodeClick = false;

    private void Start()
    {
        InitializedMap();

        UIManager.Instance.OpenPanel<CardBagPanel>(UIConst.CardBagPanel, 4);
    }

    private async void InitializedMap()
    {
        heroGD = GameDataManager.Instance.LoadData<HeroGD>();

        if (heroGD?.CurrentDeckConfigs == null || heroGD.CurrentDeckConfigs.Count == 0)
        {
            Debug.Log("[MatchSetupManager] 角色初始化...");

            await heroGD.InitializedData("Enchanter");
            GameDataManager.Instance.SaveData<HeroGD>(heroGD);
            Debug.Log($"[MatchSetupManager] 角色初始化完成：{heroGD.GetDataName()}！");
        }

        mapGD = GameDataManager.Instance.LoadData<MapGD>();
        mapData = mapGD.MapData;

        if (mapData == null || mapData.allNodes.Count == 0)
        {
            Debug.LogWarning("未设置地图数据，正在生成随机地图...");
            MapData generatedMap = await mapGenerator.GenerateMap(heroGD);
            foreach (var node in generatedMap.allNodes)
            {
                node.currentState = NodeState.LOCKED;

                if (node.type == NodeType.START)
                {
                    node.currentState = NodeState.AVAILABLE;
                }


            }
            mapData = generatedMap;
            DataManager.SaveData<MapData>(mapData, "MapData");
        }

        await InitializedNodeItem(mapData.allNodes);

        await CreateMapNodes();
    }

    private async Task InitializedNodeItem(List<MapNodeData> nodes)
    {
        foreach (var node in nodes)
        {
            if(node.type == NodeType.START || node.type == NodeType.BATTLE)
            {
                var handle = Addressables.LoadAssetAsync<EnemyGroupData>(node.NodeConfig[0]);
                await handle.Task;
                if (!enemyNodes.ContainsKey(node.id)) enemyNodes[node.id] = new();

                List<EnemyData> enemyDatas = handle.Result.EnemyConfigs;
                if (enemyNodes[node.id].Count != 0) enemyNodes[node.id].Clear();
                foreach(var enemyData in enemyDatas)
                {
                    EnemyGD enemyGD = new();
                    await enemyGD.InitializedData(enemyData.EnemyConfig);
                    enemyNodes[node.id].Add(enemyGD);
                }
            }
            else if(node.type == NodeType.SHOP)
            {
                List<CardData> cards = new List<CardData>();
                foreach(var config in node.NodeConfig)
                {
                    var handle = Addressables.LoadAssetAsync<CardData>(config);
                    await handle.Task;
                    if(!cardNodes.ContainsKey(node.id)) cardNodes[node.id] = new();

                    cardNodes[node.id].Add(handle.Result);
                }
            }
        }
    }

    private async Task CreateMapNodes()
    {
        if (mapContainer == null) Debug.LogError("[MapManager] mapContain为空！");

        foreach (var nodeData in mapData.allNodes)
        {
            ObjectMask objectMask = ObjectPoolManager.Instance.GetObjectByID(ObjectTag.MAPNODE, 1);
            GameObject obj = ObjectPoolManager.Instance.Spawn(objectMask, nodeData.position, Quaternion.identity, mapContainer, true);
            MapNodeView view = obj.GetComponent<MapNodeView>();
            if (view == null)
            {
                Debug.LogError($"节点预制体缺少 MapNodeView 组件!");
                return;
            }
            await view.Setup(nodeData);
            nodeViews.Add(nodeData.id, view);
        }
    }

    public void SetupMapContainer(Transform mapContainer)
    {
        this.mapContainer = mapContainer;
    }

    public async void OnNodeClicked(MapNodeData clickedNode)
    {
        if (isProcessingNodeClick) return;
        isProcessingNodeClick = true;

        try
        {
            if (clickedNode == null)
            {
                Debug.LogError("OnNodeClicked: 点击的节点数据为空！");
                return;
            }

            if (clickedNode.type == NodeType.START)
            {
                if (mapData?.allNodes == null)
                {
                    Debug.LogError("OnNodeClicked: mapData 或 allNodes 未初始化！");
                    return;
                }

                foreach (var node in mapData.allNodes.Where(n => n.type == NodeType.START))
                {
                    if (node.id != clickedNode.id)
                    {
                        SetNodeState(node, NodeState.LOCKED);
                    }
                }
            }

            if (clickedNode.currentState != NodeState.AVAILABLE)
            {
                Debug.Log($"节点 {clickedNode.id} 未解锁或已完成（当前状态：{clickedNode.currentState}）");
                return;
            }

            await EnterNode(clickedNode);
            Debug.Log($"节点 {clickedNode.id} 进入流程已全部完成");
        }
        finally
        {
            isProcessingNodeClick = false;
        }
    }

    public void EnterNewNodePanel(string newPanelName, int panelIndex)
    {
        UIManager.Instance.ClosePanel(UIConst.MapPanel);
        UIManager.Instance.OpenPanel<BasePanel>(newPanelName, panelIndex);
    }

    public void ReturnMapPanel(string currentPanelName, bool isVictroy = false)
    {
        UIManager.Instance.ClosePanel(currentPanelName);
        UIManager.Instance.OpenPanel<MapPanel>(UIConst.MapPanel, 1);

        BattleComplete(isVictroy);
    }

    public void BattleComplete(bool isVictory)
    {
        Debug.Log($"[MapManager] 完成 {(isVictory ? "胜利" : "失败")}!");

        if (isVictory)
        {
            UnLockNextNodes(currentNodeData);
        }
        else
        {
            SetNodeState(currentNodeData, NodeState.AVAILABLE);
        }
    }

    private async Task EnterNode(MapNodeData nodeData)
    {
        if(nodeData == null)
        {
            Debug.LogError("EnterNode: nodeData 不能为空！");
            return;
        }

        currentNodeData = nodeData;
        SetNodeState(nodeData, NodeState.COMPLETED);
        if(openNode != null)
        {
            foreach (var node in openNode)
            {
                if (node == currentNodeData) continue;

                SetNodeState(node, NodeState.LOCKED);
            }
        }

        try
        {
            if(MatchSetupManager.Instance == null)
            {
                Debug.LogError("EnterNode: MatchSetupManager.Instance 为空！");
                return;
            }

            if(nodeData.type == NodeType.START || nodeData.type == NodeType.BATTLE ||
                nodeData.type == NodeType.ELITE || nodeData.type == NodeType.BOSS)
            {
                List<EnemyGD> enemyGDs = enemyNodes[nodeData.id];
                Task handle = MatchSetupManager.Instance.InitializedBattle(heroGD, enemyGDs);
                await handle;
            }
            else if(nodeData.type == NodeType.SHOP)
            {
                List<CardData> cardDatas = cardNodes[nodeData.id];
                MatchSetupManager.Instance.InitializedShop(cardDatas);
            }
            else if(nodeData.type == NodeType.RESET)
            {
                List<CardData> cardDatas = cardNodes[nodeData.id];
                MatchSetupManager.Instance.InitializedShop(cardDatas);
            }
            Debug.Log($"进入节点: {nodeData.id} 类型: {nodeData.type}");

            int panelIndex = GetPanelIndex(currentNodeData);
            string panelName = GetPanelName(currentNodeData);
            EnterNewNodePanel(panelName, panelIndex);
        }
        catch (Exception e)
        {
            Debug.LogError($"EnterNode 初始化战斗失败: {e.Message}\n{e.StackTrace}");
            SetNodeState(nodeData, NodeState.LOCKED);
        }
    }

    private int GetPanelIndex(MapNodeData mapNodeData)
    {
        switch(mapNodeData.type)
        {
            case NodeType.BOSS: return 2;
            case NodeType.ELITE: return 2;
            case NodeType.BATTLE: return 2;
            case NodeType.START: return 2;
            case NodeType.SHOP: return 3;
            case NodeType.RESET: return 3;
            default: return 1;
        }
    }

    private string GetPanelName(MapNodeData mapNodeData)
    {
        switch(mapNodeData.type)
        {
            case NodeType.BOSS: return UIConst.BattlePanel;
            case NodeType.ELITE: return UIConst.BattlePanel;
            case NodeType.BATTLE: return UIConst.BattlePanel;
            case NodeType.START: return UIConst.BattlePanel;
            case NodeType.SHOP: return UIConst.ShopPanel;
            case NodeType.RESET: return UIConst.ShopPanel;
            default: return UIConst.MapPanel;
        }
    }

    private void UnLockNextNodes(MapNodeData currentNode)
    {
        if (currentNode.nextNodeIds == null || currentNode.nextNodeIds.Count <= 0) return;

        foreach(var nextId in currentNode.nextNodeIds)
        {
            if(nodeViews.ContainsKey(nextId))
            {
                MapNodeData nodeData = mapData.allNodes.Find(n => n.id == nextId);
                SetNodeState(nodeData, NodeState.AVAILABLE);
                if(!openNode.Contains(nodeData))
                {
                    openNode.Add(nodeData);
                }
            }
        }
        
        if(currentNode.type == NodeType.BOSS)
        {
            Debug.Log("通关!");
        }

        mapGD.MapData = mapData;
        GameDataManager.Instance.SaveData<MapGD>(mapGD);
    }

    private void SetNodeState(MapNodeData nodeData, NodeState nodeState)
    {
        nodeData.currentState = nodeState;
        if(nodeViews.ContainsKey(nodeData.id))
        {
            nodeViews[nodeData.id].UpdateVisuals(nodeState);
        }
    }
}
