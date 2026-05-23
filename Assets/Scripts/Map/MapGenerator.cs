using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class MapGenerator : MonoBehaviour
{
    [Header("地图生成配置")]
    public MapGenerationConfig config;

    public async Task<MapData> GenerateMap(HeroGD heroGD)
    {
        MapData mapData = new();
        mapData.totalLayers = config.totalLayers;

        List<List<MapNodeData>> layerNodes = new();
        int globalId = 0;
        int shopCount = 0;
        int resetCount = 0;

        int nodeCount = 0;
        int postNodeCount = 0;

        for (int i = 0; i < config.totalLayers; i ++)
        {
            List<MapNodeData> currentLayer = new();

            postNodeCount = nodeCount;
            nodeCount = UnityEngine.Random.Range(config.minNodesPerLayer, config.maxNodesPerLayer + 1);
            if(postNodeCount == nodeCount) nodeCount = Mathf.Max(nodeCount - 1, config.minNodesPerLayer); // 避免连续两层节点数相同

            if (i ==config.totalLayers - 1) nodeCount = 1; // 最后一层只有一个Boss节点
            if(i == 0) nodeCount = UnityEngine.Random.Range(3, 5); // 第一层有三到四个Start节点

            float startX = -((nodeCount - 1) * config.nodeWidth) / 2f;

            for(int j = 0; j < nodeCount; j ++)
            {
                MapNodeData nodeData = new();
                nodeData.id = globalId++;
                nodeData.layerIndex = i;
                nodeData.position = new Vector2(startX + j * config.nodeWidth, i * config.layerHeight - 800f);
                nodeData.nextNodeIds = new();
                nodeData.currentState = NodeState.LOCKED;
                nodeData.type = AssignNodeType(i, ref shopCount, ref resetCount);
                nodeData.NodeConfig = await AssignNodeItemConfig(nodeData.type, i, heroGD);
                currentLayer.Add(nodeData);
            }

            layerNodes.Add(currentLayer);
        }

        // 连接层与层之间的节点
        for (int i = 0; i < layerNodes.Count - 1; i ++)
        {
            ConnectLayers(layerNodes[i], layerNodes[i + 1]);
        }

        foreach(var layer in layerNodes)
        {
            mapData.allNodes.AddRange(layer);
        }

        EnsureConnectivity(mapData.allNodes);

        return mapData;
    }

    private NodeType AssignNodeType(int layerIndex, ref int shopCount, ref int resetCount)
    {
        if(layerIndex == 0) return NodeType.START;
        if(layerIndex == config.totalLayers - 1) return NodeType.BOSS;

        float rand = UnityEngine.Random.value;

        if(rand < config.shopChance && shopCount < config.shopLimit)
        {
            shopCount++;
            return NodeType.SHOP;
        }

        else if(rand < config.shopChance + config.resetChance && resetCount < config.resetLimit)
        {
            resetCount++;
            return NodeType.RESET;
        }
        else if(rand < config.shopChance + config.resetChance + config.eliteChance)
        {
            return NodeType.ELITE;
        }
        else
        {
            return NodeType.BATTLE;
        }
    }

    private async Task<List<string>> AssignNodeItemConfig(NodeType nodeType, int layerIndex, HeroGD heroGD)
    {
        switch (nodeType)
        {
            case NodeType.START:
                var handle = Addressables.LoadAssetsAsync<EnemyGroupData>("EnemyGroup_Start", null);
                await handle.Task;
                try
                {
                    if(handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                    {
                        IList<EnemyGroupData> assets = handle.Result;

                        Debug.Log($"批量加载完成，共加载 {assets.Count} 个资源");

                        int range = UnityEngine.Random.Range(0, assets.Count);
                        string config = assets[range].EnemyGroupConfig;
                        if(string.IsNullOrEmpty(config))
                        {
                            Debug.LogError("[MapGenerator] 获取到EnemyGroupConfig不存在");
                            return new List<string>();
                        }

                        return new List<string>() { config };
                    }

                    return new List<string>();
                }
                catch(Exception e)
                {
                    Debug.LogError($"AssignNodeItemConfig 初始化节点内容失败: {e.Message}\n{e.StackTrace}");
                    return new List<string>();
                }
            case NodeType.BATTLE:
                var handle1 = Addressables.LoadAssetsAsync<EnemyGroupData>("EnemyGroup_Start");
                await handle1.Task;
                try
                {
                    if (handle1.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                    {
                        IList<EnemyGroupData> assets = handle1.Result;

                        Debug.Log($"批量加载完成，共加载 {assets.Count} 个资源");

                        int range = UnityEngine.Random.Range(0, assets.Count);
                        string config = assets[range].EnemyGroupConfig;
                        if (string.IsNullOrEmpty(config))
                        {
                            Debug.LogError("[MapGenerator] 获取到EnemyGroupConfig不存在");
                            return new();
                        }

                        return new List<string>() { config };
                    }

                    return new();
                }
                catch (Exception e)
                {
                    Debug.LogError($"AssignNodeItemConfig 初始化节点内容失败: {e.Message}\n{e.StackTrace}");
                    return new();
                }
            case NodeType.ELITE:
                var handle2 = Addressables.LoadAssetsAsync<EnemyGroupData>("EnemyGroup_Start");
                await handle2.Task;
                try
                {
                    if (handle2.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                    {
                        IList<EnemyGroupData> assets = handle2.Result;

                        Debug.Log($"批量加载完成，共加载 {assets.Count} 个资源");

                        int range = UnityEngine.Random.Range(0, assets.Count);
                        string config = assets[range].EnemyGroupConfig;
                        if (string.IsNullOrEmpty(config))
                        {
                            Debug.LogError("[MapGenerator] 获取到EnemyGroupConfig不存在");
                            return new();
                        }

                        return new List<string>() { config };
                    }

                    return new();
                }
                catch (Exception e)
                {
                    Debug.LogError($"AssignNodeItemConfig 初始化节点内容失败: {e.Message}\n{e.StackTrace}");
                    return new();
                }
            case NodeType.SHOP:
                IList<CardData> cardDatas = await GetCards(heroGD.HeroConfig);
                return GetRandomCardConfigs(cardDatas, 8);
            case NodeType.RESET:
                IList<CardData> resetDatas = await GetCards(heroGD.HeroConfig);
                return GetRandomCardConfigs(resetDatas, 8);
            case NodeType.BOSS:
                var handle3 = Addressables.LoadAssetsAsync<EnemyGroupData>("EnemyGroup_Start");
                await handle3.Task;
                try
                {
                    if (handle3.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
                    {
                        IList<EnemyGroupData> assets = handle3.Result;

                        Debug.Log($"批量加载完成，共加载 {assets.Count} 个资源");

                        int range = UnityEngine.Random.Range(0, assets.Count);
                        string config = assets[range].EnemyGroupConfig;
                        if (string.IsNullOrEmpty(config))
                        {
                            Debug.LogError("[MapGenerator] 获取到EnemyGroupConfig不存在");
                            return new();
                        }

                        return new List<string>() { config };
                    }

                    return new();
                }
                catch (Exception e)
                {
                    Debug.LogError($"AssignNodeItemConfig 初始化节点内容失败: {e.Message}\n{e.StackTrace}");
                    return new();
                }
            default:
                return null;
        }
    }

    private async Task<IList<CardData>> GetCards(string heroConfig)
    {
        string cardsConfig = heroConfig + "Card";
        var handle = Addressables.LoadAssetsAsync<CardData>(cardsConfig);
        await handle.Task;
        if (handle.Result == null) return null;

        return handle.Result;
    }

    private List<string> GetRandomCardConfigs(IList<CardData> cardDatas, int count)
    {
        List<int> indexs = new();
        List<string> cardConfigs = new();
        for (int i = 0; i < count; i++)
        {
            int range = UnityEngine.Random.Range(0, cardDatas.Count);
            if (!indexs.Contains(range))
            {
                indexs.Add(range);
                cardConfigs.Add(cardDatas[range].CardConfig);
            }
        }

        return cardConfigs;
    }

    private void ConnectLayers(List<MapNodeData> currentLayer, List<MapNodeData> nextLayer)
    {
        foreach(var node in currentLayer)
        {
            int connections = UnityEngine.Random.Range(1, Mathf.Min(2, nextLayer.Count) + 1);

            var targets = nextLayer.OrderBy(n => Mathf.Abs(n.position.x - node.position.x)).Take(connections).ToList();

            foreach(var target in targets)
            {
                if(!node.nextNodeIds.Contains(target.id))
                {
                    node.nextNodeIds.Add(target.id);
                }
            }
                
        }
    }

    private void EnsureConnectivity(List<MapNodeData> allNodes)
    {
        var layers = allNodes.GroupBy(n => n.layerIndex).OrderBy(g => g.Key).ToList();

        for(int i = 0; i < layers.Count - 1; i ++)
        {
            var currentLayer = layers[i].ToList();
            var nextLayer = layers[i + 1].ToList();
            foreach(var node in nextLayer)
            {
                bool hasIncoming = currentLayer.Any(n => n.nextNodeIds.Contains(node.id));

                if(!hasIncoming)
                {
                    var closestNode = currentLayer.OrderBy(n => Mathf.Abs(n.position.x - node.position.x)).First();
                    closestNode.nextNodeIds.Add(node.id);

                    Debug.Log($"修复孤立节点：Layer {i + 1} Node {node.id} 连接到 {closestNode.id}");
                }
            }
        }
    }
}
