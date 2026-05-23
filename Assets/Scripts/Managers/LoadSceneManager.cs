using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneManager : SinglemonoBase<LoadSceneManager>
{
    public bool IsCurrentSceneLoaded(string sceneName)
    {
        Scene currentScene = SceneManager.GetActiveScene();
        return currentScene.name == sceneName;
    }


    private IEnumerator LoadSceneAsync(string sceneName, bool isVictory = false)
    {
        Debug.Log($"[LoadSceneManager] 开始加载场景: {sceneName}");

        int sceneIndex = -1;
        for(int i = 0; i < SceneManager.sceneCountInBuildSettings; i ++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if(name == sceneName)
            {
                sceneIndex = i;
                break;
            }
        }

        if(sceneIndex == -1)
        {
            Debug.LogError($"[LoadSceneManager] 场景 {sceneName} 不存在于Build Settings中!");
            yield break;
        }

        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneIndex);
        asyncOperation.allowSceneActivation = false;

        while(!asyncOperation.isDone)
        {
            Debug.Log($"[LoadSceneManager] 场景 {sceneName} 加载进度: {asyncOperation.progress * 100f}%");

            if(asyncOperation.progress >= 0.9f)
            {
                Debug.Log($"[LoadSceneManager] 场景 {sceneName} 加载完成，正在激活...");
                asyncOperation.allowSceneActivation = true;
            }

            yield return null;
        }

        Debug.Log($"[LoadSceneManager] 场景 {sceneName} 加载完成!");

        yield return new WaitForSeconds(0.5f);
    }
}
