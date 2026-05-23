using System;
using System.IO;
using UnityEngine;

public static class DataManager
{
    private static readonly string BasePath = Application.persistentDataPath + "/SaveData/";

    /// <summary>
    /// 获取文件路径（Application.persistentDataPath + /SaveData/ + 文件名）
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <returns></returns>
    private static string GetFilePath(string fileName)
    {
        if (!fileName.EndsWith(".json"))
        {
            fileName += ".json";
        }

        return Path.Combine(BasePath, fileName);
    }

    /// <summary>
    /// 保存文件（转为Json文件）
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <param name="data">对应数据</param>
    /// <param name="fileName">数据名</param>
    public static void SaveData<T>(T data, string fileName)
    {
        if(data == null)
        {
            Debug.LogWarning($"[Save] 名为 {fileName} 的数据为空，跳过保存！");
            return;
        }

        string filePath = GetFilePath(fileName);
        string directory = Path.GetDirectoryName(filePath);
        if(!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string jsonData = JsonUtility.ToJson(data, true);

        try
        {
            File.WriteAllText(filePath, jsonData, System.Text.Encoding.UTF8);
            Debug.Log($"[Save] 成功保存：{filePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[Save] 保存失败！文件：{fileName}\n错误信息：{e.Message}\n堆栈：{e.StackTrace}");
        }
        
    }

    /// <summary>
    /// 读取文件（读取Json文件并转为对应类型文件）
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <param name="fileName">数据名</param>
    /// <returns></returns>
    public static T LoadData<T>(string fileName) where T : new()
    {
        string filePath = GetFilePath(fileName);

        if(!File.Exists(filePath))
        {
            Debug.Log($"[Load] 文件不存在，返回新实例：{filePath}");
            return new T();
        }

        string jsonData = string.Empty;
        try
        {
            jsonData = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
            if(string.IsNullOrEmpty(jsonData))
            {
                Debug.LogWarning($"[Load] 文件内容为空，返回新实例：{filePath}");
                return new T();
            }

            T data = JsonUtility.FromJson<T>(jsonData);
            if(data == null)
            {
                Debug.LogError($"[Load] JSON 解析结果为 null，可能文件已损坏：{filePath}");
                return new T();
            }

            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"[Load] 读取文件异常！文件：{fileName}\n错误：{e.Message}");

            return new T();
        }
    }

    /// <summary>
    /// 删除文件（删除对应Json文件并清理空目录）
    /// </summary>
    /// <param name="fileName">数据名</param>
    public static void DeleteFile(string fileName)
    {
        string filePath = GetFilePath(fileName);
        if(!File.Exists(filePath))
        {
            Debug.LogWarning($"[Delete] 文件不存在，无需删除：{filePath}");
            return;
        }

        try
        {
            File.Delete(filePath);
            Debug.Log($"[Delete] 成功删除：{filePath}");

            string directory = Path.GetDirectoryName(filePath);
            if(Directory.Exists(directory) && Directory.GetFileSystemEntries(filePath).Length == 0)
            {
                Directory.Delete(directory);
                Debug.Log($"[Delete] 已清理空目录：{directory}");
            }
        }
        catch(Exception e)
        {
            Debug.LogError($"[Delete] 删除失败！文件：{fileName}\n错误：{e.Message}\n堆栈：{e.StackTrace}");
        }
    }
}