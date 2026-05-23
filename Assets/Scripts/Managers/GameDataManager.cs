using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class GameDataManager : SinglemonoBase<GameDataManager>
{
    private Dictionary<Type, GameData> GameDataDict = new Dictionary<Type, GameData>();
    private Dictionary<string, UnityEngine.Object> configCache = new Dictionary<string, UnityEngine.Object>();

    public HeroGD CurrentHeroGD;
    public MapGD CurrentMapGD;

   public void SaveData<T>(GameData data) where T : GameData
    {
        Type type = typeof(T);

        if (!GameDataDict.ContainsKey(type)) GameDataDict.Add(type, data);
        else GameDataDict[type] = data;

        DataManager.SaveData<T>((T)data, data.GetDataName());
    }

    public T LoadData<T>() where T : GameData, new()
    {
        Type type = typeof(T);
        if (!GameDataDict.ContainsKey(type)) GameDataDict[type] = new T();
        T data = (T)GameDataDict[type];
        data = DataManager.LoadData<T>(data.GetDataName());
        GameDataDict[type] = data;

        return data;
    }

    public async Task<T> LoadConfigAsync<T>(string config) where T : UnityEngine.Object
    {
        if(configCache.TryGetValue(config, out var cache))
        {
            return (T)cache;
        }

        var handle = Addressables.LoadAssetAsync<T>(config);
        await handle.Task;

        if(handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
        {
            configCache[config] = handle.Result;
            Debug.Log($"加载配置完成：{config}, 类型：{typeof(T).Name}");
            return handle.Result;
        }
        else
        {
            Debug.LogError($"加载配置失败：{config}, 类型：{typeof(T).Name}");
            return null;
        }
    }
}
