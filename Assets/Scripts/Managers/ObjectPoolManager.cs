using System;
using System.Collections.Generic;
using UnityEngine;

public interface IPooledObject
{
    void OnObjectSpawn();
    void OnObjectDespawn();
}

public class ObjectPoolManager : SinglemonoBase<ObjectPoolManager>
{
    [SerializeField] private PoolTable poolTable;

    private class ObjectPool
    {
        public Queue<GameObject> inactiveObjects;
        public GameObject prefab;
        public int maxSize;
        public int currentActiveCount;

        public ObjectPool(GameObject prefab, int initialSize, int maxSize)
        {
            this.prefab = prefab;
            this.maxSize = maxSize;
            inactiveObjects = new Queue<GameObject>(initialSize);
            this.currentActiveCount = 0;
        }
    }

    private Dictionary<ObjectMask, ObjectPool> spawnPoolDict = new();

    protected override void Awake()
    {
        base.Awake();

        spawnPoolDict = new();
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        ClearAllPools();
    }

    /// <summary>
    /// 预加载对象池
    /// </summary>
    /// <param name="objectMask">加载对象</param>
    /// <param name="count">加载数量</param>
    /// <param name="maxCapacity">最大加载数量</param>
    public GameObject PreWarm(ObjectMask objectMask, int count, int maxCapacity = 100)
    {
        if (objectMask == null || objectMask.spawnObj == null) return null;

        if(!spawnPoolDict.ContainsKey(objectMask))
        {
            spawnPoolDict.Add(objectMask, new ObjectPool(objectMask.spawnObj, count, maxCapacity));
        }

        ObjectPool pool = spawnPoolDict[objectMask];

        if (count > pool.maxSize) pool.maxSize = count;

        for(int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(pool.prefab);
            obj.SetActive(false);
            pool.inactiveObjects.Enqueue(obj);
        }

        Debug.Log($"[ObjectPool] PreWarm: {objectMask.spawnObj.name} x {count}");
        return pool.prefab;
    }

    /// <summary>
    /// 生成多个目标
    /// </summary>
    /// <param name="spawnMask">要生成的目标</param>
    /// <param name="spawnTransforms">要生成目标的地点</param>
    /// <param name="spawnRotation">要生成目标的角度</param>
    /// <param name="parent">要生成目标的父物体</param>
    /// <param name="count">要生成目标的数量</param>
    /// <returns></returns>
    public List<GameObject> Spawn(ObjectMask spawnMask, List<Transform> spawnTransforms, Quaternion spawnRotation, Transform parent, int count, bool isLocalPosition = false)
    {
        List<GameObject> spawnedObjects = new();
        List<Transform> transforms = new(spawnTransforms);
        if (count <= 0 || spawnMask == null || spawnMask.spawnObj == null) return spawnedObjects;

        EnsurePoolExists(spawnMask, count);
        ObjectPool pool = spawnPoolDict[spawnMask];

        for(int i = 0; i < count; i++)
        {
            GameObject obj = GetFromPool(pool);
            if (obj == null) continue;

            //随机选取（周期不重复）
            Transform targetTransform = null;
            if(spawnTransforms != null && spawnTransforms.Count > 0)
            {
                targetTransform = transforms[UnityEngine.Random.Range(0, spawnTransforms.Count)];
                transforms.Remove(targetTransform);

                if (transforms.Count <= 0) transforms.AddRange(spawnTransforms);
            }

            SetupObject(obj, targetTransform != null ? targetTransform.position : Vector3.zero, spawnRotation, parent, isLocalPosition);
            spawnedObjects.Add(obj);
        }

        return spawnedObjects;
    }

    /// <summary>
    /// 生成目标
    /// </summary>
    /// <param name="spawnMask">要生成的目标</param>
    /// <param name="spawnPosition">要生成目标的地点</param>
    /// <param name="spawnRotation">要生成目标的角度</param>
    /// <param name="parent">要生成目标的父物体</param>
    /// <returns></returns>
    public GameObject Spawn(ObjectMask spawnMask, Vector3 spawnPosition,  Quaternion spawnRotation, Transform parent, bool isLocalPosition = false)
    {

        if (spawnMask == null || spawnMask.spawnObj == null) return null;

        EnsurePoolExists(spawnMask, 1);
        ObjectPool pool = spawnPoolDict[spawnMask];

        GameObject obj = GetFromPool(pool);
        if (obj == null) return null;

        SetupObject(obj, spawnPosition, spawnRotation, parent, isLocalPosition);

        return obj;
    }

    /// <summary>
    /// 取消目标
    /// </summary>
    /// <param name="objectMask">要取消的目标</param>
    /// <param name="obj">要取消的目标物体</param>
    public void DeSpawn(ObjectMask objectMask, GameObject obj)
    {
        if (obj == null || objectMask == null) return;

        if(!spawnPoolDict.ContainsKey(objectMask))
        {
            Destroy(obj);

            return;
        }

        if (!obj.activeSelf) return;

        ObjectPool pool = spawnPoolDict[objectMask];
        IPooledObject pooledObject = obj.GetComponent<IPooledObject>();
        pooledObject?.OnObjectDespawn();

        obj.SetActive(false);
        obj.transform.SetParent(null, false); 
        obj.transform.position = Vector3.zero; 
        obj.transform.rotation = Quaternion.identity;

        pool.inactiveObjects.Enqueue(obj);
        pool.currentActiveCount = Mathf.Max(0, pool.currentActiveCount - 1);
    }

    public ObjectMask GetObjectByID(ObjectTag objectTag, int ID)
    {
        List<ObjectMask> objectMasks;
        switch(objectTag)
        {
            case ObjectTag.UI:
                objectMasks = poolTable.UIObjectMasks;
                break;
            case ObjectTag.VFX:
                objectMasks = poolTable.VFXObjectMasks;
                break;
            case ObjectTag.ENEMY:
                objectMasks = poolTable.EnemyObjectMasks;
                break;
            case ObjectTag.HERO:
                objectMasks = poolTable.HeroObjectMasks;
                break;
            case ObjectTag.CARD:
                objectMasks = poolTable.CardObjectMasks;
                break;
            case ObjectTag.MAPNODE:
                objectMasks = poolTable.MapNodeObjectMasks;
                break;
            default:
                return null;
        }

        if (objectMasks == null)
        {
            Debug.LogError($"[ObjectPoolManager] ObjectMasks for tag {objectTag} is not configured in PoolTable!");
            return null;
        }

        foreach(var objectMask in objectMasks)
        {
            if(objectMask != null && objectMask.index == ID)
            {
                return objectMask;
            }    
        }    

        return null;
    }

    /// <summary>
    /// 清理使用池
    /// </summary>
    public void ClearAllPools()
    {
        foreach(var pool in spawnPoolDict)
        {
            foreach(var obj in pool.Value.inactiveObjects)
            {
                if(obj != null) Destroy(obj);
            }

            pool.Value.inactiveObjects.Clear();
            pool.Value.currentActiveCount = 0;
        }

        spawnPoolDict.Clear();
    }

    /// <summary>
    /// 清理目标池
    /// </summary>
    /// <param name="objectMask"></param>
    public void ClearPool(ObjectMask objectMask)
    {
        if(spawnPoolDict.TryGetValue(objectMask, out var pool))
        {
            foreach(var obj in pool.inactiveObjects)
            {
                if(obj != null) Destroy(obj);
            }

            pool.inactiveObjects.Clear();
            pool.currentActiveCount = 0;
        }
    }

    /// <summary>
    /// 获取目标核心逻辑
    /// </summary>
    /// <param name="pool"></param>
    /// <returns></returns>
    private GameObject GetFromPool(ObjectPool pool)
    {
        GameObject obj = null;

        while(pool.inactiveObjects.Count > 0)
        {
            obj = pool.inactiveObjects.Dequeue();
            if(obj != null)
            {
                break;
            }
        }

        if(obj == null)
        {
            if (pool.maxSize <= 0 || pool.currentActiveCount < pool.maxSize)
            {
                obj = Instantiate(pool.prefab);
            }
            else
            {
                Debug.LogWarning($"[ObjectPool] Pool limit reached for {pool.prefab.name}");
                return null;
            }
        }

        pool.currentActiveCount++;

        return obj;
    }

    private void SetupObject(GameObject obj, Vector3 position, Quaternion rotation, Transform parent, bool isLocalPosition = false)
    {
        obj.transform.SetParent(parent, false);
        if(isLocalPosition)
        {
            obj.transform.localPosition = position;
            obj.transform.localRotation = rotation;
        }
        else
        {
            obj.transform.position = position;
            obj.transform.rotation = rotation;
        }
        obj.transform.localScale = Vector3.one;
        obj.SetActive(true);

        IPooledObject pooledObject = obj.GetComponent<IPooledObject>();
        pooledObject?.OnObjectSpawn();
    }
    
    //确保池子存在
    private void EnsurePoolExists(ObjectMask objectMask, int demandCount)
    {
        if(!spawnPoolDict.ContainsKey(objectMask))
        {
            //默认加载3个，最多加载100个
            spawnPoolDict.Add(objectMask, new ObjectPool(objectMask.spawnObj, Mathf.Max(3, demandCount), 100));
        }
    }
}

[Serializable]
public class ObjectMask
{
    public int index;
    public GameObject spawnObj;
    public ObjectTag spawnTag;

    public override int GetHashCode()
    {
        return index ^ spawnObj.GetHashCode() ^ spawnTag.GetHashCode();
    }

    public override bool Equals(object obj)
    {
        if (obj is not ObjectMask other) return false;
        return index == other.index && spawnObj == other.spawnObj && spawnTag == other.spawnTag;
    }
}

public enum ObjectTag
{
    UI,
    VFX,
    ENEMY,
    HERO,
    CARD,
    MAPNODE,
}
